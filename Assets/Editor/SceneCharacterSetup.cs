using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Menambahkan objek UI karakter (Raka & Pak_Wahyu) ke scene-scene yang belum memiliki
/// tampilan karakter serta memasang CharacterTalkAnimator (Normal + Talk) pada Scene01-Scene07.
/// </summary>
[InitializeOnLoad]
public static class SceneCharacterSetup
{
    private const string SessionKey = "SceneCharacterSetup_Applied_v2";
    private const string RakaNormalPath = "Assets/Texture/Raka/Raka_Normal.png";
    private const string RakaTalkPath = "Assets/Texture/Raka/Raka_Talk.png";
    private const string WahyuNormalPath = "Assets/Texture/Pak Wahyu/Wahyu_Normal.png";
    private const string WahyuTalkPath = "Assets/Texture/Pak Wahyu/Wahyu_Talk.png";

    private struct SceneTarget
    {
        public string ScenePath;
        public string ControllerTypeName;
        public bool NeedsRaka;
        public bool NeedsWahyu;
        public bool CreateIfMissing;
    }

    private static readonly SceneTarget[] Targets =
    {
        new SceneTarget { ScenePath = "Assets/Scenes/Scene01.unity", ControllerTypeName = "Scene01", NeedsRaka = true, NeedsWahyu = true,  CreateIfMissing = false },
        new SceneTarget { ScenePath = "Assets/Scenes/Scene02.unity", ControllerTypeName = "Scene02", NeedsRaka = true, NeedsWahyu = false, CreateIfMissing = true  },
        new SceneTarget { ScenePath = "Assets/Scenes/Scene03.unity", ControllerTypeName = "Scene03", NeedsRaka = true, NeedsWahyu = true,  CreateIfMissing = true  },
        new SceneTarget { ScenePath = "Assets/Scenes/Scene04.unity", ControllerTypeName = "Scene04", NeedsRaka = true, NeedsWahyu = false, CreateIfMissing = true  },
        new SceneTarget { ScenePath = "Assets/Scenes/Scene05.unity", ControllerTypeName = "Scene05", NeedsRaka = true, NeedsWahyu = true,  CreateIfMissing = true  },
        new SceneTarget { ScenePath = "Assets/Scenes/Scene06.unity", ControllerTypeName = "Scene06", NeedsRaka = true, NeedsWahyu = false, CreateIfMissing = true  },
        new SceneTarget { ScenePath = "Assets/Scenes/Scene07.unity", ControllerTypeName = "Scene07", NeedsRaka = true, NeedsWahyu = false, CreateIfMissing = true  },
    };

    static SceneCharacterSetup()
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
        SetupCharactersInAllScenes();
    }

    [MenuItem("Tools/Setup Characters in All Scenes")]
    public static void SetupCharactersInAllScenes()
    {
        EnsureSpriteImport(RakaTalkPath);
        EnsureSpriteImport(WahyuTalkPath);

        Sprite rakaNormal = AssetDatabase.LoadAssetAtPath<Sprite>(RakaNormalPath);
        Sprite rakaTalk = AssetDatabase.LoadAssetAtPath<Sprite>(RakaTalkPath);
        Sprite wahyuNormal = AssetDatabase.LoadAssetAtPath<Sprite>(WahyuNormalPath);
        Sprite wahyuTalk = AssetDatabase.LoadAssetAtPath<Sprite>(WahyuTalkPath);

        if (rakaNormal == null || wahyuNormal == null)
        {
            Debug.LogError("[SceneCharacterSetup] Sprite Normal Raka atau Pak Wahyu tidak ditemukan.");
            return;
        }

        int modifiedScenes = 0;

        foreach (SceneTarget target in Targets)
        {
            Scene existing = SceneManager.GetSceneByPath(target.ScenePath);
            bool wasAlreadyLoaded = existing.IsValid() && existing.isLoaded;

            Scene scene = wasAlreadyLoaded
                ? existing
                : EditorSceneManager.OpenScene(target.ScenePath, OpenSceneMode.Additive);

            if (!scene.IsValid())
            {
                Debug.LogWarning("[SceneCharacterSetup] Gagal membuka scene: " + target.ScenePath);
                continue;
            }

            bool sceneModified = false;
            Transform textBox = FindTransformByName(scene, "TextBox");
            if (textBox == null)
            {
                Debug.LogWarning("[SceneCharacterSetup] TextBox tidak ditemukan di " + target.ScenePath);
                if (!wasAlreadyLoaded)
                {
                    EditorSceneManager.CloseScene(scene, true);
                }
                continue;
            }

            GameObject rakaObj = null;
            GameObject wahyuObj = null;

            if (target.NeedsRaka)
            {
                rakaObj = EnsureCharacterImage(textBox, "Raka", rakaNormal, 0, target.CreateIfMissing, ref sceneModified);
                if (rakaObj != null)
                {
                    EnsureTalkAnimator(rakaObj, rakaNormal, rakaTalk, ref sceneModified);
                }
            }

            if (target.NeedsWahyu)
            {
                int siblingIndex = target.NeedsRaka ? 1 : 0;
                wahyuObj = EnsureCharacterImage(textBox, "Pak_Wahyu", wahyuNormal, siblingIndex, target.CreateIfMissing, ref sceneModified);
                if (wahyuObj != null)
                {
                    EnsureTalkAnimator(wahyuObj, wahyuNormal, wahyuTalk, ref sceneModified);
                }
            }

            MonoBehaviour controller = FindControllerInScene(scene, target.ControllerTypeName);
            if (controller != null)
            {
                SerializedObject so = new SerializedObject(controller);
                bool wired = false;

                if (rakaObj != null)
                {
                    SerializedProperty rakaProp = so.FindProperty("raka");
                    if (rakaProp != null && rakaProp.objectReferenceValue != rakaObj)
                    {
                        rakaProp.objectReferenceValue = rakaObj;
                        wired = true;
                    }
                }

                if (wahyuObj != null)
                {
                    SerializedProperty wahyuProp = so.FindProperty("wahyu");
                    if (wahyuProp != null && wahyuProp.objectReferenceValue != wahyuObj)
                    {
                        wahyuProp.objectReferenceValue = wahyuObj;
                        wired = true;
                    }
                }

                if (wired)
                {
                    so.ApplyModifiedPropertiesWithoutUndo();
                    EditorUtility.SetDirty(controller);
                    sceneModified = true;
                }
            }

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
        Debug.Log($"[SceneCharacterSetup] Selesai! Karakter & animasi bicara dipasang pada {modifiedScenes} scene.");
    }

    private static void EnsureSpriteImport(string assetPath)
    {
        TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
        if (importer == null)
        {
            return;
        }

        bool changed = false;
        if (importer.textureType != TextureImporterType.Sprite)
        {
            importer.textureType = TextureImporterType.Sprite;
            changed = true;
        }
        if (!importer.alphaIsTransparency)
        {
            importer.alphaIsTransparency = true;
            changed = true;
        }

        if (changed)
        {
            importer.SaveAndReimport();
        }
    }

    private static GameObject EnsureCharacterImage(
        Transform textBox,
        string objectName,
        Sprite sprite,
        int siblingIndex,
        bool createIfMissing,
        ref bool modified)
    {
        Transform existing = textBox.Find(objectName);
        GameObject go;

        if (existing != null)
        {
            go = existing.gameObject;
            if (!createIfMissing)
            {
                return go;
            }
        }
        else
        {
            if (!createIfMissing)
            {
                return null;
            }

            go = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.layer = 5; // UI
            go.transform.SetParent(textBox, false);
            modified = true;
        }

        RectTransform rt = go.GetComponent<RectTransform>();
        if (rt != null)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.zero;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(250f, 300f);
            rt.sizeDelta = new Vector2(370f, 900f);
            rt.localScale = Vector3.one;
            rt.localRotation = Quaternion.identity;
        }

        Image img = go.GetComponent<Image>();
        if (img != null)
        {
            if (img.sprite != sprite)
            {
                img.sprite = sprite;
                modified = true;
            }
            img.color = Color.white;
            img.raycastTarget = false;
        }

        if (go.transform.GetSiblingIndex() != siblingIndex)
        {
            go.transform.SetSiblingIndex(siblingIndex);
            modified = true;
        }

        return go;
    }

    private static void EnsureTalkAnimator(
        GameObject characterObj,
        Sprite normalSprite,
        Sprite talkSprite,
        ref bool modified)
    {
        CharacterTalkAnimator animator = characterObj.GetComponent<CharacterTalkAnimator>();
        if (animator == null)
        {
            animator = characterObj.AddComponent<CharacterTalkAnimator>();
            modified = true;
        }

        SerializedObject so = new SerializedObject(animator);
        SerializedProperty normalProp = so.FindProperty("normalSprite");
        SerializedProperty talkProp = so.FindProperty("talkSprite");

        bool propChanged = false;
        if (normalProp != null && normalProp.objectReferenceValue != normalSprite)
        {
            normalProp.objectReferenceValue = normalSprite;
            propChanged = true;
        }
        if (talkProp != null && talkSprite != null && talkProp.objectReferenceValue != talkSprite)
        {
            talkProp.objectReferenceValue = talkSprite;
            propChanged = true;
        }

        if (propChanged)
        {
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(animator);
            modified = true;
        }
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

    private static MonoBehaviour FindControllerInScene(Scene scene, string typeName)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            MonoBehaviour[] components = root.GetComponentsInChildren<MonoBehaviour>(true);
            foreach (MonoBehaviour mb in components)
            {
                if (mb != null && string.Equals(mb.GetType().Name, typeName, StringComparison.Ordinal))
                {
                    return mb;
                }
            }
        }
        return null;
    }
}
