using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Menyesuaikan layout TextBox (papan kayu berada di depan karakter Raka/Pak_Wahyu,
/// dengan margin kiri/kanan/bawah, teks narasi rapi di dalam papan, dan NextButton
/// di pojok kanan bawah papan kayu) pada semua scene cerita.
/// </summary>
[InitializeOnLoad]
public static class TextBoxLayoutSetup
{
    private const string SessionKey = "TextBoxLayoutSetup_Applied_v1";
    private const string BackgroundTexturePath = "Assets/UI/TextBoxBackground.png";

    private static readonly string[] TargetScenes =
    {
        "Assets/Scenes/Opening.unity",
        "Assets/Scenes/Prolog.unity",
        "Assets/Scenes/Scene01.unity",
        "Assets/Scenes/Scene02.unity",
        "Assets/Scenes/Scene03.unity",
        "Assets/Scenes/Scene04.unity",
        "Assets/Scenes/Scene05.unity",
        "Assets/Scenes/Scene06.unity",
        "Assets/Scenes/Scene07.unity",
        "Assets/Scenes/EndingA.unity",
        "Assets/Scenes/EndingB.unity",
        "Assets/Scenes/EndingC.unity",
    };

    static TextBoxLayoutSetup()
    {
        EditorApplication.delayCall += RunOnceIfNeeded;
    }

    private static void RunOnceIfNeeded()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || SessionState.GetBool(SessionKey, false))
        {
            return;
        }

        SessionState.SetBool(SessionKey, true);
        ApplyLayoutToAllScenes();
    }

    [MenuItem("Tools/Setup TextBox Layout in All Scenes")]
    public static void ApplyLayoutToAllScenes()
    {
        Texture2D bgTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(BackgroundTexturePath);
        if (bgTexture == null)
        {
            Debug.LogError("[TextBoxLayoutSetup] Texture tidak ditemukan di: " + BackgroundTexturePath);
            return;
        }

        int modifiedScenes = 0;

        foreach (string scenePath in TargetScenes)
        {
            Scene existing = SceneManager.GetSceneByPath(scenePath);
            bool wasAlreadyLoaded = existing.IsValid() && existing.isLoaded;

            Scene scene = wasAlreadyLoaded
                ? existing
                : EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Additive);

            if (!scene.IsValid())
            {
                Debug.LogWarning("[TextBoxLayoutSetup] Gagal membuka scene: " + scenePath);
                continue;
            }

            bool sceneModified = ApplyToScene(scene, bgTexture);

            if (sceneModified)
            {
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                modifiedScenes++;
            }

            if (!wasAlreadyLoaded)
            {
                EditorSceneManager.CloseScene(scene, true);
            }
        }

        AssetDatabase.SaveAssets();
        Debug.Log($"[TextBoxLayoutSetup] Selesai! Layout TextBox diterapkan pada {modifiedScenes} scene.");
    }

    private static bool ApplyToScene(Scene scene, Texture2D bgTexture)
    {
        Transform textBox = FindTransformByName(scene, "TextBox");
        if (textBox == null)
        {
            return false;
        }

        bool modified = false;

        // 1. Nonaktifkan RawImage pada container TextBox agar papan kayu bisa dirender
        //    setelah karakter (Raka & Pak_Wahyu) melalui child TextBoxBg.
        RawImage parentRaw = textBox.GetComponent<RawImage>();
        if (parentRaw != null && parentRaw.enabled)
        {
            parentRaw.enabled = false;
            EditorUtility.SetDirty(parentRaw);
            modified = true;
        }

        // 2. Pastikan child TextBoxBg ada dan berada tepat setelah karakter (Raka / Pak_Wahyu)
        Transform bgTransform = textBox.Find("TextBoxBg");
        GameObject bgObj;
        if (bgTransform == null)
        {
            bgObj = new GameObject("TextBoxBg", typeof(RectTransform), typeof(CanvasRenderer), typeof(RawImage));
            bgObj.layer = 5; // UI
            bgObj.transform.SetParent(textBox, false);
            bgTransform = bgObj.transform;
            modified = true;
        }
        else
        {
            bgObj = bgTransform.gameObject;
        }

        RectTransform bgRt = bgObj.GetComponent<RectTransform>();
        if (bgRt != null)
        {
            bgRt.anchorMin = new Vector2(0.5f, 0.5f);
            bgRt.anchorMax = new Vector2(0.5f, 0.5f);
            bgRt.pivot = new Vector2(0.5f, 0.5f);
            bgRt.anchoredPosition = new Vector2(0f, 58f);
            bgRt.sizeDelta = new Vector2(1800f, 324f);
            bgRt.localScale = Vector3.one;
            bgRt.localRotation = Quaternion.identity;
            EditorUtility.SetDirty(bgRt);
            modified = true;
        }

        RawImage bgRaw = bgObj.GetComponent<RawImage>();
        if (bgRaw == null)
        {
            bgRaw = bgObj.AddComponent<RawImage>();
        }
        bgRaw.texture = bgTexture;
        bgRaw.color = Color.white;
        bgRaw.raycastTarget = false;
        EditorUtility.SetDirty(bgRaw);

        // Hitung posisi sibling tepat setelah karakter (Raka / Pak_Wahyu)
        int targetSiblingIndex = 0;
        for (int i = 0; i < textBox.childCount; i++)
        {
            Transform child = textBox.GetChild(i);
            if (child == bgTransform) continue;
            if (child.name == "Raka" || child.name == "Pak_Wahyu")
            {
                targetSiblingIndex++;
            }
        }
        if (bgTransform.GetSiblingIndex() != targetSiblingIndex)
        {
            bgTransform.SetSiblingIndex(targetSiblingIndex);
            modified = true;
        }

        // 3. Posisikan CharText, Splitter, dan SpeakText agar rapi di dalam papan kayu
        Transform charText = textBox.Find("CharText");
        if (charText != null)
        {
            RectTransform rt = charText.GetComponent<RectTransform>();
            if (rt != null)
            {
                rt.anchoredPosition = new Vector2(-430f, 168f);
                rt.sizeDelta = new Vector2(800f, 50f);
                EditorUtility.SetDirty(rt);
                modified = true;
            }
        }

        Transform splitter = textBox.Find("Splitter");
        if (splitter != null)
        {
            RectTransform rt = splitter.GetComponent<RectTransform>();
            if (rt != null)
            {
                rt.anchoredPosition = new Vector2(-630f, 136f);
                rt.sizeDelta = new Vector2(400f, 5f);
                EditorUtility.SetDirty(rt);
                modified = true;
            }
        }

        Transform speakText = textBox.Find("SpeakText");
        if (speakText != null)
        {
            RectTransform rt = speakText.GetComponent<RectTransform>();
            if (rt != null)
            {
                rt.anchoredPosition = new Vector2(-110f, 24f);
                rt.sizeDelta = new Vector2(1440f, 190f);
                EditorUtility.SetDirty(rt);
                modified = true;
            }
        }

        // 4. Posisikan NextButton di pojok kanan bawah di dalam papan kayu
        Transform nextButton = FindTransformByName(scene, "NextButton");
        if (nextButton != null)
        {
            RectTransform rt = nextButton.GetComponent<RectTransform>();
            if (rt != null)
            {
                rt.anchoredPosition = new Vector2(760f, -412f);
                EditorUtility.SetDirty(rt);
                modified = true;
            }
        }

        return modified;
    }

    private static Transform FindTransformByName(Scene scene, string targetName)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            Transform found = FindRecursive(root.transform, targetName);
            if (found != null)
            {
                return found;
            }
        }
        return null;
    }

    private static Transform FindRecursive(Transform current, string targetName)
    {
        if (current.name == targetName)
        {
            return current;
        }

        for (int i = 0; i < current.childCount; i++)
        {
            Transform found = FindRecursive(current.GetChild(i), targetName);
            if (found != null)
            {
                return found;
            }
        }

        return null;
    }
}
