using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Networking;

public class BookPageLoader : MonoBehaviour
{
    [Header("Cache Window (around active spread)")]
    [SerializeField] private int keepBefore = 4;
    [SerializeField] private int keepAfter = 6;

    public int PageCount => pagePaths.Count;
    public string CurrentBookName { get; private set; } = string.Empty;
    public bool IsLoaded => pagePaths.Count > 0;

    private readonly List<string> pagePaths = new List<string>();
    private readonly Dictionary<int, Sprite> pageCache = new Dictionary<int, Sprite>();
    private readonly HashSet<int> loadingIndices = new HashSet<int>();
    private int loadGeneration = 0;

    public bool LoadFolder(string fullFolderPath)
    {
        UnloadAll();

        if (string.IsNullOrEmpty(fullFolderPath) || !Directory.Exists(fullFolderPath))
        {
            Debug.LogError($"[BookPageLoader] Book folder not found: {fullFolderPath}");
            return false;
        }

        string[] files = Directory.GetFiles(fullFolderPath, "*.png")
            .OrderBy(f => NaturalSortKey(Path.GetFileNameWithoutExtension(f)))
            .ToArray();

        if (files.Length == 0)
        {
            Debug.LogWarning($"[BookPageLoader] No PNG files found in: {fullFolderPath}");
            return false;
        }

        pagePaths.AddRange(files);
        CurrentBookName = new DirectoryInfo(fullFolderPath).Name;
        return true;
    }

    public Sprite GetCachedSprite(int index)
    {
        return pageCache.TryGetValue(index, out Sprite sprite) ? sprite : null;
    }

    public void Prefetch(params int[] indices)
    {
        foreach (int idx in indices)
        {
            if (IsValidIndex(idx) && !pageCache.ContainsKey(idx) && !loadingIndices.Contains(idx))
            {
                StartCoroutine(LoadPageCoroutine(idx, loadGeneration));
            }
        }
    }

    public IEnumerator EnsureLoaded(params int[] indices)
    {
        int gen = loadGeneration;

        foreach (int idx in indices)
        {
            if (IsValidIndex(idx) && !pageCache.ContainsKey(idx) && !loadingIndices.Contains(idx))
            {
                StartCoroutine(LoadPageCoroutine(idx, gen));
            }
        }

        bool pending = true;
        while (pending && gen == loadGeneration)
        {
            pending = false;
            foreach (int idx in indices)
            {
                if (IsValidIndex(idx) && !pageCache.ContainsKey(idx) && loadingIndices.Contains(idx))
                {
                    pending = true;
                    break;
                }
            }

            if (pending) yield return null;
        }
    }

    public void UpdateCacheWindow(int centerIndex, int protectedA = -1, int protectedB = -1, int protectedC = -1)
    {
        if (pagePaths.Count == 0) return;

        int clamped = Mathf.Clamp(centerIndex, 0, pagePaths.Count - 1);
        int minKeep = Mathf.Max(0, clamped - keepBefore);
        int maxKeep = Mathf.Min(pagePaths.Count - 1, clamped + keepAfter);

        List<int> toRemove = new List<int>();
        foreach (var kvp in pageCache)
        {
            int key = kvp.Key;
            bool isProtected = key == protectedA || key == protectedB || key == protectedC;
            if (!isProtected && (key < minKeep || key > maxKeep))
            {
                DestroySpriteAndTexture(kvp.Value);
                toRemove.Add(key);
            }
        }

        foreach (int key in toRemove)
        {
            pageCache.Remove(key);
        }

        for (int i = minKeep; i <= maxKeep; i++)
        {
            if (!pageCache.ContainsKey(i) && !loadingIndices.Contains(i))
            {
                StartCoroutine(LoadPageCoroutine(i, loadGeneration));
            }
        }
    }

    public void UnloadAll()
    {
        loadGeneration++;
        StopAllCoroutines();
        loadingIndices.Clear();

        foreach (var kvp in pageCache)
        {
            DestroySpriteAndTexture(kvp.Value);
        }

        pageCache.Clear();
        pagePaths.Clear();
        CurrentBookName = string.Empty;
    }

    private IEnumerator LoadPageCoroutine(int index, int generation)
    {
        if (!IsValidIndex(index) || pageCache.ContainsKey(index) || loadingIndices.Contains(index))
            yield break;

        loadingIndices.Add(index);
        string uri = new Uri(pagePaths[index]).AbsoluteUri;

        using (UnityWebRequest req = UnityWebRequestTexture.GetTexture(uri, true))
        {
            yield return req.SendWebRequest();

            if (generation != loadGeneration)
            {
                loadingIndices.Remove(index);
                //if (req.result == UnityWebRequest.Result.Success)
                //{
                //    Texture2D staleTex = DownloadHandlerTexture.GetContent(req);
                //    if (staleTex != null) Destroy(staleTex);
                //}
                yield break;
            }

            if (req.result == UnityWebRequest.Result.Success)
            {
                byte[] imageBytes = req.downloadHandler.data;

                Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, true);
                //Texture2D tex = DownloadHandlerTexture.GetContent(req);
                tex.LoadImage(imageBytes, false);

                tex.wrapMode = TextureWrapMode.Clamp;

                tex.filterMode = FilterMode.Trilinear;
                tex.anisoLevel = 16;

                tex.Apply(true, true);

                Sprite sprite = Sprite.Create(
                    tex,
                    new Rect(0f, 0f, tex.width, tex.height),
                    new Vector2(0.5f, 0.5f),
                    100f,
                    0,
                    SpriteMeshType.FullRect
                );

                pageCache[index] = sprite;
            }
            else
            {
                Debug.LogWarning($"[BookPageLoader] Failed to load page {index}: {req.error}");
            }
        }

        loadingIndices.Remove(index);
    }

    private bool IsValidIndex(int index) => index >= 0 && index < pagePaths.Count;

    private static string NaturalSortKey(string input)
    {
        return Regex.Replace(input, @"\d+", m => m.Value.PadLeft(8, '0'));
    }

    private static void DestroySpriteAndTexture(Sprite sprite)
    {
        if (sprite == null) return;
        if (sprite.texture != null) Destroy(sprite.texture);
        Destroy(sprite);
    }

    private void OnDestroy()
    {
        UnloadAll();
    }
}