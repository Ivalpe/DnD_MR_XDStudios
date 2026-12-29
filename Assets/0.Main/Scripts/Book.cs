using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[RequireComponent(typeof(BookPageLoader))]
public class BookController : MonoBehaviour
{
    private const int BlankPageSentinel = -2;

    [Header("Dependencies")]
    [SerializeField] private BookPageLoader pageLoader;
    [SerializeField] private List<Transform> pages; // Page1, Page2, Page3

    [Header("UI Controls (Optional except pages)")]
    [SerializeField] private GameObject backButton;
    [SerializeField] private GameObject forwardButton;
    [SerializeField] private Slider pageSlider;
    [SerializeField] private TMP_Text pageCounterText;

    [Header("Optional Sprites (Auto-generated if empty)")]
    [SerializeField] private Sprite blankInsideCoverSprite;
    [SerializeField] private Sprite fastRifflePaperSprite;

    [Header("Flip Direction & Arc")]
    [Tooltip("True = rotates through +90° into -Z (standard Unity World Space Canvas facing you). Uncheck if your canvas is turned 180°.")]
    [SerializeField] private bool flipPositiveY = true;
    [SerializeField] private float turnLiftDistance = 2f;

    [Header("Speed & Fast Riffle Slider")]
    [SerializeField] private float normalFlipsPerSecond = 1.4f;
    [SerializeField] private float maxRiffleFlipsPerSecond = 10f;
    [Tooltip("If jumping farther than this many spreads, step multiple spreads per visual flip so thick books stay snappy.")]
    [SerializeField] private int riffleSkipThreshold = 10;

    [Header("Modular Events")]
    public UnityEvent onPageFlipStarted;
    public UnityEvent<int, int> onSpreadChanged; // (currentSpread, maxSpread)

    [Header("Audio Settings")]
    AudioSource pageSource;
    public AudioClip[] pageFlipsSFX;

    private Image[] pageImages;
    private Coroutine flipQueueCoroutine;

    private int currentSpread = 0;
    private int targetSpread = 0;
    private int activeLeftSheet = -1;
    private int activeRightSheet = -1;
    private int activeLeftDoc = -1;
    private int activeRightDoc = -1;

    private int MaxSpread
    {
        get
        {
            if (pageLoader == null || pageLoader.PageCount <= 1) return 0;
            return (pageLoader.PageCount + 1) / 2;
        }
    }

    private void Awake()
    {
        if (pageLoader == null)
        {
            pageLoader = GetComponent<BookPageLoader>();
        }

        pageImages = new Image[pages.Count];
        for (int i = 0; i < pages.Count; i++)
        {
            pageImages[i] = pages[i].GetComponentInChildren<Image>(true);
        }

        if (blankInsideCoverSprite == null)
        {
            blankInsideCoverSprite = CreateSolidSprite(new Color(0.96f, 0.94f, 0.89f, 1f));
        }

        if (fastRifflePaperSprite == null)
        {
            fastRifflePaperSprite = CreateSolidSprite(new Color(0.91f, 0.88f, 0.82f, 1f));
        }

        if (pageSlider != null)
        {
            pageSlider.wholeNumbers = true;
            pageSlider.onValueChanged.AddListener(OnSliderValueChanged);
        }

        pageSource = GetComponent<AudioSource>();
    }

    public void OpenBook(string fullFolderPath)
    {
        StopActiveFlips();

        if (!pageLoader.LoadFolder(fullFolderPath)) return;

        StartCoroutine(InitializeBookRoutine());
    }

    public void CloseBook()
    {
        StopActiveFlips();

        for (int i = 0; i < pages.Count; i++)
        {
            pages[i].gameObject.SetActive(false);
            pages[i].localPosition = Vector3.zero;
        }

        activeLeftSheet = -1;
        activeRightSheet = -1;
        activeLeftDoc = -1;
        activeRightDoc = -1;
        currentSpread = 0;
        targetSpread = 0;

        pageLoader.UnloadAll();
    }

    public void RotateForward()
    {
        if (!pageLoader.IsLoaded) return;
        targetSpread = Mathf.Clamp(targetSpread + 1, 0, MaxSpread);
        SyncSliderWithoutNotify();
        StartFlipQueueIfNeeded();
    }

    public void RotateBack()
    {
        if (!pageLoader.IsLoaded) return;
        targetSpread = Mathf.Clamp(targetSpread - 1, 0, MaxSpread);
        SyncSliderWithoutNotify();
        StartFlipQueueIfNeeded();
    }

    public void JumpToSpread(int spread)
    {
        if (!pageLoader.IsLoaded) return;
        targetSpread = Mathf.Clamp(spread, 0, MaxSpread);
        SyncSliderWithoutNotify();
        StartFlipQueueIfNeeded();
    }

    private void OnSliderValueChanged(float value)
    {
        if (!pageLoader.IsLoaded) return;
        targetSpread = Mathf.Clamp(Mathf.RoundToInt(value), 0, MaxSpread);

        // Start preloading the destination spread immediately while the user scrubs
        int destLeft = GetLeftDocIndex(targetSpread);
        int destRight = GetRightDocIndex(targetSpread);
        pageLoader.Prefetch(destLeft, destRight);

        StartFlipQueueIfNeeded();
    }

    private IEnumerator InitializeBookRoutine()
    {
        currentSpread = 0;
        targetSpread = 0;
        activeLeftSheet = -1;
        activeRightSheet = 0;
        activeLeftDoc = -1;
        activeRightDoc = 0;

        for (int i = 0; i < pages.Count; i++)
        {
            pages[i].gameObject.SetActive(false);
            pages[i].localPosition = Vector3.zero;
        }

        if (pageSlider != null)
        {
            pageSlider.minValue = 0;
            pageSlider.maxValue = MaxSpread;
            pageSlider.SetValueWithoutNotify(0);
            pageSlider.interactable = MaxSpread > 0;
        }

        yield return StartCoroutine(pageLoader.EnsureLoaded(0));
        SetupSheet(activeRightSheet, 0f, ResolveSprite(0, false), false);

        // Preload first inner spread right away
        pageLoader.UpdateCacheWindow(0, activeLeftDoc, activeRightDoc);
        UpdateUI();
    }

    private void StartFlipQueueIfNeeded()
    {
        if (flipQueueCoroutine == null && currentSpread != targetSpread)
        {
            flipQueueCoroutine = StartCoroutine(ProcessFlipQueue());
        }
    }

    private void StopActiveFlips()
    {
        StopAllCoroutines();
        flipQueueCoroutine = null;
    }

    private IEnumerator ProcessFlipQueue()
    {
        while (currentSpread != targetSpread)
        {
            int distance = Mathf.Abs(targetSpread - currentSpread);
            bool forward = targetSpread > currentSpread;

            // Keep short flips 1-by-1; skip intermediate spreads on huge jumps so thick books settle fast
            int step = (distance > riffleSkipThreshold)
                ? Mathf.Max(1, Mathf.CeilToInt(distance / 8f))
                : 1;

            int nextSpread = forward
                ? Mathf.Min(currentSpread + step, targetSpread)
                : Mathf.Max(currentSpread - step, targetSpread);

            bool fastMode = distance > 2;

            // Dynamic flip speed: slow and readable near target, rapid riffle when far away
            float speedFactor = Mathf.Clamp01((distance - 1f) / 6f);
            float flipsPerSecond = Mathf.Lerp(normalFlipsPerSecond, maxRiffleFlipsPerSecond, speedFactor);

            int nextLeftDoc = GetLeftDocIndex(nextSpread);
            int nextRightDoc = GetRightDocIndex(nextSpread);

            // When flipping normally or landing on the last 2 spreads, wait for crisp PNG pages
            if (!fastMode)
            {
                yield return StartCoroutine(pageLoader.EnsureLoaded(nextLeftDoc, nextRightDoc));
            }

            // Re-check in case user moved the slider back while loading
            if (currentSpread == targetSpread) break;

            onPageFlipStarted?.Invoke();

            if (forward)
            {
                yield return StartCoroutine(FlipForwardStep(nextSpread, nextLeftDoc, nextRightDoc, flipsPerSecond, fastMode));
            }
            else
            {
                yield return StartCoroutine(FlipBackwardStep(nextSpread, nextLeftDoc, nextRightDoc, flipsPerSecond, fastMode));
            }

            UpdateUI();
        }

        // Guarantee both visible resting pages display crisp real PNGs once the riffle stops
        yield return StartCoroutine(EnsureRestingPagesLoaded());

        pageLoader.UpdateCacheWindow(GetCacheAnchorDoc(), activeLeftDoc, activeRightDoc);
        flipQueueCoroutine = null;

        // If user dragged the slider again during final decode, resume immediately
        if (currentSpread != targetSpread)
        {
            StartFlipQueueIfNeeded();
        }
    }

    private IEnumerator FlipForwardStep(int nextSpread, int nextLeftDoc, int nextRightDoc, float flipsPerSecond, bool fastMode)
    {
        int turningSheet = activeRightSheet;
        int nextRightSheet = -1;

        if (nextRightDoc != -1)
        {
            nextRightSheet = GetFreeSheet(activeLeftSheet, turningSheet);
            Sprite underneathSprite = ResolveSprite(nextRightDoc, fastMode);
            SetupSheet(nextRightSheet, 0f, underneathSprite, false);
            pages[nextRightSheet].SetAsFirstSibling();
        }

        if (activeLeftSheet != -1)
        {
            pages[activeLeftSheet].SetAsFirstSibling();
        }

        pages[turningSheet].SetAsLastSibling();

        float leftAngle = flipPositiveY ? 180f : -180f;
        Sprite backSideSprite = ResolveSprite(nextLeftDoc, fastMode);

        yield return StartCoroutine(AnimateSheet(turningSheet, 0f, leftAngle, true, backSideSprite, flipsPerSecond));

        if (activeLeftSheet != -1) pages[activeLeftSheet].gameObject.SetActive(false);

        activeLeftSheet = turningSheet;
        activeRightSheet = nextRightSheet;
        activeLeftDoc = nextLeftDoc;
        activeRightDoc = nextRightDoc;
        currentSpread = nextSpread;
    }

    private IEnumerator FlipBackwardStep(int nextSpread, int nextLeftDoc, int nextRightDoc, float flipsPerSecond, bool fastMode)
    {
        int turningSheet = activeLeftSheet;
        int prevLeftSheet = -1;
        float leftAngle = flipPositiveY ? 180f : -180f;

        if (nextLeftDoc != -1)
        {
            prevLeftSheet = GetFreeSheet(turningSheet, activeRightSheet);
            Sprite underneathSprite = ResolveSprite(nextLeftDoc, fastMode);
            SetupSheet(prevLeftSheet, leftAngle, underneathSprite, true);
            pages[prevLeftSheet].SetAsFirstSibling();
        }

        if (activeRightSheet != -1)
        {
            pages[activeRightSheet].SetAsFirstSibling();
        }

        pages[turningSheet].SetAsLastSibling();

        Sprite frontSideSprite = ResolveSprite(nextRightDoc, fastMode);

        yield return StartCoroutine(AnimateSheet(turningSheet, leftAngle, 0f, false, frontSideSprite, flipsPerSecond));

        if (activeRightSheet != -1) pages[activeRightSheet].gameObject.SetActive(false);

        activeRightSheet = turningSheet;
        activeLeftSheet = prevLeftSheet;
        activeLeftDoc = nextLeftDoc;
        activeRightDoc = nextRightDoc;
        currentSpread = nextSpread;
    }

    private IEnumerator AnimateSheet(int sheetIndex, float startAngle, float targetAngle, bool landingOnLeft, Sprite otherSideSprite, float flipsPerSecond)
    {
        bool swappedHalfway = false;
        float duration = 1f / Mathf.Max(0.1f, flipsPerSecond);
        float elapsed = 0f;
        float liftZ = flipPositiveY ? -Mathf.Abs(turnLiftDistance) : Mathf.Abs(turnLiftDistance);
        PlayPageTurnSFX();

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            // Slight ease on single flips; linear motion keeps fast riffles feeling fluid
            float eased = (flipsPerSecond <= normalFlipsPerSecond * 1.5f)
                ? Mathf.SmoothStep(0f, 1f, t)
                : t;

            float angle = Mathf.Lerp(startAngle, targetAngle, eased);
            pages[sheetIndex].localRotation = Quaternion.Euler(0f, angle, 0f);

            // Smooth sine arc lifts the turning page toward the camera at midpoint and settles to 0
            float arc = Mathf.Sin(eased * Mathf.PI);
            pages[sheetIndex].localPosition = new Vector3(0f, 0f, liftZ * arc);

            if (!swappedHalfway && eased >= 0.5f)
            {
                swappedHalfway = true;
                
                
                pageImages[sheetIndex].sprite = otherSideSprite;
                SetImageMirroredForLeftSide(sheetIndex, landingOnLeft);
            }

            yield return null;
        }

        pages[sheetIndex].localRotation = Quaternion.Euler(0f, targetAngle, 0f);
        pages[sheetIndex].localPosition = Vector3.zero;
    }

    private IEnumerator EnsureRestingPagesLoaded()
    {
        int leftDoc = GetLeftDocIndex(currentSpread);
        int rightDoc = GetRightDocIndex(currentSpread);

        yield return StartCoroutine(pageLoader.EnsureLoaded(leftDoc, rightDoc));

        if (activeLeftSheet != -1 && leftDoc >= 0)
        {
            Sprite s = pageLoader.GetCachedSprite(leftDoc);
            if (s != null) pageImages[activeLeftSheet].sprite = s;
        }

        if (activeRightSheet != -1 && rightDoc >= 0)
        {
            Sprite s = pageLoader.GetCachedSprite(rightDoc);
            if (s != null) pageImages[activeRightSheet].sprite = s;
        }
    }

    void PlayPageTurnSFX()
    {
        pageSource.pitch = Random.Range(0.5f, 1.5f);
        pageSource.volume = Random.Range(0.8f, 1.2f);
        pageSource.PlayOneShot(pageFlipsSFX[Random.Range(0, pageFlipsSFX.Length)]);

    }

    // --- Spread Mapping ---

    private int GetLeftDocIndex(int spread)
    {
        if (spread <= 0 || !pageLoader.IsLoaded) return -1;
        if (spread >= MaxSpread) return pageLoader.PageCount - 1; // Back Cover
        return (2 * spread) - 1;
    }

    private int GetRightDocIndex(int spread)
    {
        if (!pageLoader.IsLoaded || spread >= MaxSpread) return -1;
        if (spread <= 0) return 0; // Front Cover
        int docIdx = 2 * spread;
        return (docIdx < pageLoader.PageCount - 1) ? docIdx : BlankPageSentinel;
    }

    private int GetCacheAnchorDoc()
    {
        if (activeLeftDoc >= 0) return activeLeftDoc;
        if (activeRightDoc >= 0) return activeRightDoc;
        return 0;
    }

    private Sprite ResolveSprite(int docIndex, bool allowPlaceholder)
    {
        if (docIndex == BlankPageSentinel) return blankInsideCoverSprite;
        if (docIndex < 0) return null;

        Sprite cached = pageLoader.GetCachedSprite(docIndex);
        if (cached != null) return cached;

        return allowPlaceholder ? fastRifflePaperSprite : blankInsideCoverSprite;
    }

    // --- UI & Sheet Helpers ---

    private void SetupSheet(int sheetIndex, float yAngle, Sprite sprite, bool onLeftSide)
    {
        pages[sheetIndex].gameObject.SetActive(true);
        pages[sheetIndex].localPosition = Vector3.zero;
        pages[sheetIndex].localRotation = Quaternion.Euler(0f, yAngle, 0f);
        pageImages[sheetIndex].sprite = sprite;
        SetImageMirroredForLeftSide(sheetIndex, onLeftSide);
    }

    private void SetImageMirroredForLeftSide(int sheetIndex, bool onLeftSide)
    {
        pageImages[sheetIndex].rectTransform.localRotation = Quaternion.Euler(0f, onLeftSide ? 180f : 0f, 0f);
    }

    private int GetFreeSheet(int usedA, int usedB)
    {
        for (int i = 0; i < pages.Count; i++)
        {
            if (i != usedA && i != usedB) return i;
        }
        return 0;
    }

    private void SyncSliderWithoutNotify()
    {
        if (pageSlider != null)
        {
            pageSlider.SetValueWithoutNotify(targetSpread);
        }
    }

    private void UpdateUI()
    {
        if (backButton != null) backButton.SetActive(currentSpread > 0);
        if (forwardButton != null) forwardButton.SetActive(currentSpread < MaxSpread);

        if (pageCounterText != null)
        {
            if (currentSpread == 0)
            {
                pageCounterText.text = "Front Cover";
            }
            else if (currentSpread >= MaxSpread)
            {
                pageCounterText.text = "Back Cover";
            }
            else
            {
                int leftDoc = GetLeftDocIndex(currentSpread);
                int rightDoc = GetRightDocIndex(currentSpread);
                if (rightDoc == BlankPageSentinel || rightDoc < 0)
                {
                    pageCounterText.text = $"{leftDoc + 1} / {pageLoader.PageCount}";
                }
                else
                {
                    pageCounterText.text = $"{leftDoc + 1}–{rightDoc + 1} / {pageLoader.PageCount}";
                }
            }
        }

        onSpreadChanged?.Invoke(currentSpread, MaxSpread);
    }

    private static Sprite CreateSolidSprite(Color color)
    {
        Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        tex.SetPixels(new[] { color, color, color, color });
        tex.Apply();
        return Sprite.Create(tex, new Rect(0f, 0f, 2f, 2f), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
    }

    private void OnDestroy()
    {
        if (pageSlider != null)
        {
            pageSlider.onValueChanged.RemoveListener(OnSliderValueChanged);
        }
    }
}