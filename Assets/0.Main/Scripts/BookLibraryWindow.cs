using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class BookLibraryWindow : MonoBehaviour
{
    [Header("Library Folder inside Assets/StreamingAssets")]
    [SerializeField] private string booksRootFolder = "Books";
    [SerializeField] private bool loadCoverThumbnails = true;

    [Header("Window & Book References")]
    [SerializeField] private GameObject libraryWindowPanel;
    [SerializeField] private Transform buttonContainer;      // e.g. ScrollView Content with Grid/Vertical Layout Group
    [SerializeField] private Button bookButtonPrefab;        // Button with a TMP_Text child (+ optional child named "CoverImage")
    [SerializeField] private GameObject bookRootObject;      // Your Book canvas (or Book + Pages container)
    [SerializeField] private BookController bookController;

    private readonly List<GameObject> spawnedButtons = new List<GameObject>();
    private readonly List<Sprite> coverThumbnails = new List<Sprite>();

    private void Start()
    {
        ShowLibrary();
        RefreshLibrary();
    }

    public void RefreshLibrary()
    {
        ClearSpawnedButtons();

        string rootPath = Path.Combine(Application.streamingAssetsPath, booksRootFolder);
        if (!Directory.Exists(rootPath))
        {
            Debug.LogWarning($"[BookLibraryWindow] Folder missing. Create it and add book subfolders at: {rootPath}");
            return;
        }

        string[] bookFolders = Directory.GetDirectories(rootPath)
            .OrderBy(Path.GetFileName)
            .ToArray();

        foreach (string folderPath in bookFolders)
        {
            string bookTitle = new DirectoryInfo(folderPath).Name;
            Button btn = Instantiate(bookButtonPrefab, buttonContainer);
            btn.gameObject.SetActive(true);
            spawnedButtons.Add(btn.gameObject);

            TMP_Text label = btn.GetComponentInChildren<TMP_Text>(true);
            if (label != null) label.text = bookTitle;

            btn.onClick.AddListener(() => SelectBook(folderPath));

            if (loadCoverThumbnails)
            {
                Transform coverChild = btn.transform.Find("CoverImage");
                Image coverImage = coverChild != null ? coverChild.GetComponent<Image>() : null;
                if (coverImage != null)
                {
                    StartCoroutine(LoadCoverThumbnail(folderPath, coverImage));
                }
            }
        }
    }

    public void SelectBook(string fullFolderPath)
    {
        if (libraryWindowPanel != null) libraryWindowPanel.SetActive(false);
        if (bookRootObject != null) bookRootObject.SetActive(true);

        if (bookController != null)
        {
            bookController.OpenBook(fullFolderPath);
        }
    }

    public void ReturnToLibrary()
    {
        if (bookController != null)
        {
            bookController.CloseBook();
        }

        ShowLibrary();
    }

    private void ShowLibrary()
    {
        if (bookRootObject != null) bookRootObject.SetActive(false);
        if (libraryWindowPanel != null) libraryWindowPanel.SetActive(true);
    }

    private IEnumerator LoadCoverThumbnail(string folderPath, Image targetImage)
    {
        string firstPng = Directory.GetFiles(folderPath, "*.png")
            .OrderBy(f => NaturalSortKey(Path.GetFileNameWithoutExtension(f)))
            .FirstOrDefault();

        if (string.IsNullOrEmpty(firstPng)) yield break;

        string uri = new Uri(firstPng).AbsoluteUri;
        using (UnityWebRequest req = UnityWebRequestTexture.GetTexture(uri, true))
        {
            yield return req.SendWebRequest();

            if (req.result == UnityWebRequest.Result.Success && targetImage != null)
            {
                Texture2D tex = DownloadHandlerTexture.GetContent(req);
                tex.wrapMode = TextureWrapMode.Clamp;

                Sprite sprite = Sprite.Create(
                    tex,
                    new Rect(0f, 0f, tex.width, tex.height),
                    new Vector2(0.5f, 0.5f),
                    100f,
                    0,
                    SpriteMeshType.FullRect
                );

                coverThumbnails.Add(sprite);
                targetImage.sprite = sprite;
                targetImage.preserveAspect = true;
            }
        }
    }

    private void ClearSpawnedButtons()
    {
        StopAllCoroutines();

        foreach (GameObject go in spawnedButtons)
        {
            if (go != null) Destroy(go);
        }
        spawnedButtons.Clear();

        foreach (Sprite sprite in coverThumbnails)
        {
            if (sprite != null)
            {
                if (sprite.texture != null) Destroy(sprite.texture);
                Destroy(sprite);
            }
        }
        coverThumbnails.Clear();
    }

    private static string NaturalSortKey(string input)
    {
        return Regex.Replace(input, @"\d+", m => m.Value.PadLeft(8, '0'));
    }

    private void OnDestroy()
    {
        ClearSpawnedButtons();
    }
}