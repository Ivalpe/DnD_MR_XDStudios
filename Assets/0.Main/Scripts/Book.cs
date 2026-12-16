using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class book : MonoBehaviour
{
    [Header("Folder inside Assets/StreamingAssets")]
    [SerializeField] string bookFolderName = "Players Handbook (2024)";

    [Header("3 Recycled Page Sheets")]
    [SerializeField] float pageSpeed = 0.5f;
    [SerializeField] List<Transform> pages; // Page1, Page2, Page3
    [SerializeField] Sprite blankInsideCoverSprite; // Optional; auto-generated if left empty

    [Header("Navigation Buttons")]
    [SerializeField] GameObject backButton;
    [SerializeField] GameObject forwardButton;

    private Image[] pageImages;
    private List<string> pageUris = new List<string>();
    private Dictionary<int, Sprite> pageCache = new Dictionary<int, Sprite>();
    private HashSet<int> loadingIndices = new HashSet<int>();

    private int leftPageIndex = -1; // -1 = closed on front cover
    private int activeLeftSheet = -1;
    private int activeRightSheet = -1;
    private bool rotate = false;

    // Odd total page counts need one extra step so the Back Cover lands on the left when closed
    private int ClosedBackLeftIndex => (pageUris.Count % 2 == 0) ? pageUris.Count - 1 : pageUris.Count;

    private void Awake()
    {
        pageImages = new Image[pages.Count];
        for (int i = 0; i < pages.Count; i++)
        {
            pageImages[i] = pages[i].GetComponentInChildren<Image>(true);
        }

        // Create a fallback off-white sprite if none was assigned for odd-page inside back covers
        if (blankInsideCoverSprite == null)
        {
            Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            Color paperColor = new Color(0.96f, 0.94f, 0.89f, 1f);
            tex.SetPixels(new[] { paperColor, paperColor, paperColor, paperColor });
            tex.Apply();
            blankInsideCoverSprite = Sprite.Create(tex, new Rect(0, 0, 2, 2), new Vector2(0.5f, 0.5f));
        }
    }

    private IEnumerator Start()
    {
        yield return StartCoroutine(BuildFileList());
        yield return StartCoroutine(InitialStateRoutine());
    }

    public void InitialState()
    {
        StopAllCoroutines();
        loadingIndices.Clear();
        StartCoroutine(InitialStateRoutine());
    }

    private IEnumerator InitialStateRoutine()
    {
        if (pageUris.Count == 0 || pages.Count < 3) yield break;

        leftPageIndex = -1;
        activeLeftSheet = -1;
        activeRightSheet = 0;
        rotate = false;

        for (int i = 0; i < pages.Count; i++)
        {
            pages[i].gameObject.SetActive(false);
        }

        // Load Front Cover (index 0) and display it closed on the right side
        yield return StartCoroutine(LoadPageIfNeeded(0));
        UpdateCacheWindow();

        SetupSheet(activeRightSheet, 0f, GetCachedSprite(0), false);
        UpdateButtons();
    }

    public void RotateForward()
    {
        if (rotate || pageUris.Count <= 1 || leftPageIndex >= ClosedBackLeftIndex) return;
        StartCoroutine(PrepareAndRotateForward());
    }

    private IEnumerator PrepareAndRotateForward()
    {
        rotate = true;

        int nextLeftIndex = leftPageIndex + 2;
        bool closingOntoBackCover = (nextLeftIndex == ClosedBackLeftIndex);
        int landingLeftDocIndex = closingOntoBackCover ? (pageUris.Count - 1) : nextLeftIndex;
        int nextRightDocIndex = nextLeftIndex + 1;

        // Preload textures needed for this turn
        yield return StartCoroutine(LoadPageIfNeeded(landingLeftDocIndex));
        if (!closingOntoBackCover && nextRightDocIndex < pageUris.Count - 1)
        {
            yield return StartCoroutine(LoadPageIfNeeded(nextRightDocIndex));
        }

        int turningSheet = activeRightSheet;
        int nextRightSheet = -1;

        // Only place an underneath right sheet if the book stays open after this turn
        if (!closingOntoBackCover)
        {
            nextRightSheet = GetFreeSheet(activeLeftSheet, turningSheet);
            Sprite underneathRightSprite = (nextRightDocIndex < pageUris.Count - 1)
                ? GetCachedSprite(nextRightDocIndex)
                : blankInsideCoverSprite;

            SetupSheet(nextRightSheet, 0f, underneathRightSprite, false);
            pages[nextRightSheet].SetAsFirstSibling();
        }

        if (activeLeftSheet != -1)
        {
            pages[activeLeftSheet].SetAsFirstSibling();
        }

        pages[turningSheet].SetAsLastSibling();

        Sprite backSideSprite = GetCachedSprite(landingLeftDocIndex);
        yield return StartCoroutine(RotateSheet(turningSheet, 180f, true, backSideSprite, nextRightSheet, nextLeftIndex));
    }

    public void RotateBack()
    {
        if (rotate || leftPageIndex < 1) return;
        StartCoroutine(PrepareAndRotateBack());
    }

    private IEnumerator PrepareAndRotateBack()
    {
        rotate = true;

        int prevLeftIndex = leftPageIndex - 2;
        int landingRightDocIndex = prevLeftIndex + 1;

        if (landingRightDocIndex < pageUris.Count - 1)
        {
            yield return StartCoroutine(LoadPageIfNeeded(landingRightDocIndex));
        }
        if (prevLeftIndex >= 1)
        {
            yield return StartCoroutine(LoadPageIfNeeded(prevLeftIndex));
        }

        int turningSheet = activeLeftSheet;
        int prevLeftSheet = -1;

        // Only place an underneath left sheet if we aren't closing back onto the Front Cover
        if (prevLeftIndex >= 1)
        {
            prevLeftSheet = GetFreeSheet(turningSheet, activeRightSheet);
            SetupSheet(prevLeftSheet, 180f, GetCachedSprite(prevLeftIndex), true);
            pages[prevLeftSheet].SetAsFirstSibling();
        }

        if (activeRightSheet != -1)
        {
            pages[activeRightSheet].SetAsFirstSibling();
        }

        pages[turningSheet].SetAsLastSibling();

        Sprite frontSideSprite = (landingRightDocIndex < pageUris.Count - 1)
            ? GetCachedSprite(landingRightDocIndex)
            : blankInsideCoverSprite;

        yield return StartCoroutine(RotateSheet(turningSheet, 0f, false, frontSideSprite, prevLeftSheet, prevLeftIndex));
    }

    private IEnumerator RotateSheet(int turningSheet, float targetAngle, bool forward, Sprite otherSideSprite, int underneathSheet, int newLeftIndex)
    {
        bool swappedHalfway = false;
        Quaternion targetRotation = Quaternion.Euler(0f, targetAngle, 0f);
        float degreesPerSecond = pageSpeed * 360f;

        while (Quaternion.Angle(pages[turningSheet].localRotation, targetRotation) > 0.1f)
        {
            pages[turningSheet].localRotation = Quaternion.RotateTowards(
                pages[turningSheet].localRotation,
                targetRotation,
                degreesPerSecond * Time.deltaTime
            );

            // Swap sprite and flip child image at the 90-degree midpoint so text isn't mirrored
            if (!swappedHalfway && Quaternion.Angle(pages[turningSheet].localRotation, targetRotation) <= 90f)
            {
                swappedHalfway = true;
                if (otherSideSprite != null)
                {
                    pageImages[turningSheet].sprite = otherSideSprite;
                }
                SetImageMirroredForLeftSide(turningSheet, forward);
            }

            yield return null;
        }

        pages[turningSheet].localRotation = targetRotation;

        if (forward)
        {
            if (activeLeftSheet != -1) pages[activeLeftSheet].gameObject.SetActive(false);
            activeLeftSheet = turningSheet;
            activeRightSheet = underneathSheet;
        }
        else
        {
            if (activeRightSheet != -1) pages[activeRightSheet].gameObject.SetActive(false);
            activeRightSheet = turningSheet;
            activeLeftSheet = underneathSheet;
        }

        leftPageIndex = newLeftIndex;
        rotate = false;
        UpdateButtons();
        UpdateCacheWindow();
    }

    // --- Streaming & RAM Cleanup ---

    private IEnumerator BuildFileList()
    {
        pageUris.Clear();
        string folderPath = Path.Combine(Application.streamingAssetsPath, bookFolderName);

        if (Directory.Exists(folderPath))
        {
            string[] files = Directory.GetFiles(folderPath, "*.png")
                .OrderBy(f => NaturalSortKey(Path.GetFileNameWithoutExtension(f)))
                .ToArray();

            foreach (string file in files)
            {
                pageUris.Add(new Uri(file).AbsoluteUri);
            }
        }
        else
        {
            // Fallback for Android / Meta Quest APK builds using manifest.txt
            string manifestUri = folderPath + "/manifest.txt";
            using (UnityWebRequest req = UnityWebRequest.Get(manifestUri))
            {
                yield return req.SendWebRequest();
                if (req.result == UnityWebRequest.Result.Success)
                {
                    string[] lines = req.downloadHandler.text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                    foreach (string fileName in lines)
                    {
                        pageUris.Add(folderPath + "/" + fileName.Trim());
                    }
                }
                else
                {
                    Debug.LogError($"Book folder or manifest.txt not found at: {folderPath}");
                }
            }
        }
    }

    private void UpdateCacheWindow()
    {
        int docCenter = Mathf.Clamp(leftPageIndex, 0, pageUris.Count - 1);
        int minKeep = Mathf.Max(0, docCenter - 3);
        int maxKeep = Mathf.Min(pageUris.Count - 1, docCenter + 4);

        List<int> toRemove = new List<int>();
        foreach (var kvp in pageCache)
        {
            if (kvp.Key < minKeep || kvp.Key > maxKeep)
            {
                if (kvp.Value != null)
                {
                    if (kvp.Value.texture != null) Destroy(kvp.Value.texture);
                    Destroy(kvp.Value);
                }
                toRemove.Add(kvp.Key);
            }
        }
        foreach (int key in toRemove) pageCache.Remove(key);

        for (int i = minKeep; i <= maxKeep; i++)
        {
            if (!pageCache.ContainsKey(i) && !loadingIndices.Contains(i))
            {
                StartCoroutine(LoadPageIfNeeded(i));
            }
        }
    }

    private IEnumerator LoadPageIfNeeded(int index)
    {
        if (index < 0 || index >= pageUris.Count || pageCache.ContainsKey(index)) yield break;

        while (loadingIndices.Contains(index))
        {
            yield return null;
        }

        if (pageCache.ContainsKey(index)) yield break;

        loadingIndices.Add(index);

        using (UnityWebRequest req = UnityWebRequestTexture.GetTexture(pageUris[index], true))
        {
            yield return req.SendWebRequest();

            if (req.result == UnityWebRequest.Result.Success)
            {
                Texture2D tex = DownloadHandlerTexture.GetContent(req);
                tex.wrapMode = TextureWrapMode.Clamp;
                pageCache[index] = Sprite.Create(
                    tex,
                    new Rect(0, 0, tex.width, tex.height),
                    new Vector2(0.5f, 0.5f)
                );
            }
            else
            {
                Debug.LogWarning($"Failed to load page {index}: {req.error}");
            }
        }

        loadingIndices.Remove(index);
    }

    private Sprite GetCachedSprite(int index)
    {
        return pageCache.TryGetValue(index, out Sprite s) ? s : null;
    }

    private static string NaturalSortKey(string input)
    {
        return Regex.Replace(input, @"\d+", m => m.Value.PadLeft(8, '0'));
    }

    // --- Sheet Helpers ---

    private void SetupSheet(int sheetIndex, float yAngle, Sprite sprite, bool onLeftSide)
    {
        pages[sheetIndex].gameObject.SetActive(true);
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

    private void UpdateButtons()
    {
        backButton.SetActive(leftPageIndex >= 1);
        forwardButton.SetActive(pageUris.Count > 1 && leftPageIndex < ClosedBackLeftIndex);
    }

    private void OnDestroy()
    {
        foreach (var kvp in pageCache)
        {
            if (kvp.Value != null)
            {
                if (kvp.Value.texture != null) Destroy(kvp.Value.texture);
                Destroy(kvp.Value);
            }
        }
        pageCache.Clear();
    }
}