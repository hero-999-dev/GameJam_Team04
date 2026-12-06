using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.UI;
using UnityFigmaBridge.Runtime.UI;

[InitializeOnLoad]
public static class FigmaMenuSetup
{
    public const string ScreensFolder = "Assets/Figma/Screens";
    const string FontFile = "Assets/Font/LowGothic_8x10_Regular.ttf";
    const string SdfFontFile = "Assets/Font/LowGothic_8x10_Regular SDF.asset";
    const string MenuScene = "Assets/Scenes/MainMenu.unity";
    const string GameScene = "Assets/Scenes/Game.unity";

    static FigmaMenuSetup()
    {
        EditorApplication.delayCall += Run;
        EditorApplication.playModeStateChanged += OnPlayModeChanged;
    }

    [MenuItem("Tools/Figma Menu/Fix Screens")]
    public static void Run()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling) return;

        TMP_FontAsset font = GetSdfFont();
        if (Directory.Exists(ScreensFolder))
        {
            foreach (string file in Directory.GetFiles(ScreensFolder, "*.prefab"))
                FixScreen(file.Replace('\\', '/'), font);
        }
        FixScreensInScene();
        SetupGameScene();
    }

    static TMP_FontAsset GetSdfFont()
    {
        TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(SdfFontFile);
        if (font != null) return font;

        Font source = AssetDatabase.LoadAssetAtPath<Font>(FontFile);
        if (source == null) return null;

        font = TMP_FontAsset.CreateFontAsset(source, 90, 9, GlyphRenderMode.SDFAA, 1024, 1024, AtlasPopulationMode.Dynamic, false);
        font.name = "LowGothic_8x10_Regular SDF";
        AssetDatabase.CreateAsset(font, SdfFontFile);
        font.atlasTextures[0].name = font.name + " Atlas";
        AssetDatabase.AddObjectToAsset(font.atlasTextures[0], font);
        font.material.name = font.name + " Material";
        AssetDatabase.AddObjectToAsset(font.material, font);

        string letters = "–—’‘“”…";
        for (int i = 32; i < 127; i++) letters += (char)i;
        string missing;
        font.TryAddCharacters(letters, out missing);

        EditorUtility.SetDirty(font);
        AssetDatabase.SaveAssets();
        return font;
    }

    static void FixScreen(string file, TMP_FontAsset font)
    {
        GameObject screen = PrefabUtility.LoadPrefabContents(file);
        bool changed = false;

        RectTransform rt = screen.GetComponent<RectTransform>();
        if (rt.pivot != new Vector2(0.5f, 0.5f))
        {
            rt.pivot = new Vector2(0.5f, 0.5f);
            changed = true;
        }

        if (FixBackground(screen)) changed = true;

        foreach (TMP_Text text in screen.GetComponentsInChildren<TMP_Text>(true))
        {
            if (FixText(text, font)) changed = true;
        }

        if (screen.GetComponent<FigmaMenuButtons>() == null)
        {
            screen.AddComponent<FigmaMenuButtons>();
            changed = true;
        }

        if (changed) PrefabUtility.SaveAsPrefabAsset(screen, file);
        PrefabUtility.UnloadPrefabContents(screen);
    }

    static bool FixBackground(GameObject screen)
    {
        Image fill = screen.GetComponent<Image>();
        if (fill == null || fill.sprite == null || !fill.enabled) return false;
        if (screen.transform.localScale.y >= 0) return false;
        if (screen.transform.Find("Background (upright)") != null) return false;

        GameObject background = new GameObject("Background (upright)", typeof(RectTransform), typeof(Image));
        RectTransform rt = background.GetComponent<RectTransform>();
        rt.SetParent(screen.transform, false);
        rt.SetAsFirstSibling();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = Vector2.zero;
        rt.localScale = new Vector3(1, -1, 1);

        Image image = background.GetComponent<Image>();
        image.sprite = fill.sprite;
        image.color = fill.color;
        image.raycastTarget = false;
        fill.enabled = false;
        return true;
    }

    static bool FixText(TMP_Text text, TMP_FontAsset font)
    {
        bool changed = false;

        if (font != null && text.font != null && text.font != font && text.font.name.StartsWith("LowGothic"))
        {
            text.font = font;
            text.fontSharedMaterial = font.material;
            changed = true;
        }
        if (text.textWrappingMode != TextWrappingModes.NoWrap)
        {
            text.textWrappingMode = TextWrappingModes.NoWrap;
            changed = true;
        }
        if (text.overflowMode != TextOverflowModes.Overflow)
        {
            text.overflowMode = TextOverflowModes.Overflow;
            changed = true;
        }

        if (text.transform.parent == null || text.transform.parent.GetComponent<Button>() == null) return changed;

        if (text.text != text.text.Trim())
        {
            text.text = text.text.Trim();
            changed = true;
        }

        ContentSizeFitter fitter = text.GetComponent<ContentSizeFitter>();
        if (fitter != null && fitter.enabled)
        {
            fitter.enabled = false;
            changed = true;
        }

        RectTransform rt = text.rectTransform;
        if (rt.anchorMin != Vector2.zero || rt.anchorMax != Vector2.one || rt.pivot != new Vector2(0.5f, 0.5f)
            || rt.anchoredPosition != Vector2.zero || rt.sizeDelta != Vector2.zero)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = Vector2.zero;
            changed = true;
        }

        if (text.alignment != TextAlignmentOptions.Center)
        {
            text.alignment = TextAlignmentOptions.Center;
            changed = true;
        }
        return changed;
    }

    static void FixScreensInScene()
    {
        foreach (PrototypeFlowController flow in Object.FindObjectsByType<PrototypeFlowController>(FindObjectsSortMode.None))
        {
            RectTransform area = flow.ScreenParentTransform;
            if (area != null && area.anchoredPosition != Vector2.zero)
            {
                area.anchorMin = Vector2.zero;
                area.anchorMax = Vector2.one;
                area.pivot = new Vector2(0.5f, 0.5f);
                area.anchoredPosition = Vector2.zero;
                area.sizeDelta = Vector2.zero;
                area.localScale = Vector3.one;
                EditorUtility.SetDirty(area);
                EditorSceneManager.MarkSceneDirty(flow.gameObject.scene);
            }

            if (flow.CurrentScreenInstance == null) continue;
            RectTransform screen = flow.CurrentScreenInstance.GetComponent<RectTransform>();
            RectTransform parent = screen.parent as RectTransform;
            bool changed = false;

            if (screen.pivot != new Vector2(0.5f, 0.5f))
            {
                screen.pivot = new Vector2(0.5f, 0.5f);
                changed = true;
            }

            if (parent != null)
            {
                Vector3 move = GetCenter(parent) - GetCenter(screen);
                move.z = 0;
                if (move.magnitude > 0.1f)
                {
                    screen.position += move;
                    changed = true;
                }
            }

            if (changed)
            {
                PrefabUtility.RecordPrefabInstancePropertyModifications(screen);
                EditorSceneManager.MarkSceneDirty(flow.gameObject.scene);
            }
        }
    }

    static Vector3 GetCenter(RectTransform rect)
    {
        Vector3[] corners = new Vector3[4];
        rect.GetWorldCorners(corners);
        return (corners[0] + corners[2]) / 2f;
    }

    static void SetupGameScene()
    {
        if (!File.Exists(GameScene))
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Additive);
            EditorSceneManager.SaveScene(scene, GameScene);
            EditorSceneManager.CloseScene(scene, true);
        }

        List<EditorBuildSettingsScene> scenes = new List<EditorBuildSettingsScene>();
        scenes.Add(new EditorBuildSettingsScene(MenuScene, true));
        scenes.Add(new EditorBuildSettingsScene(GameScene, true));
        foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
        {
            if (scene.path == MenuScene || scene.path == GameScene) continue;
            if (!File.Exists(scene.path) || scene.path.EndsWith("SampleScene.unity")) continue;
            scenes.Add(scene);
        }

        bool same = EditorBuildSettings.scenes.Length == scenes.Count;
        for (int i = 0; same && i < scenes.Count; i++)
        {
            if (EditorBuildSettings.scenes[i].path != scenes[i].path || EditorBuildSettings.scenes[i].enabled != scenes[i].enabled)
                same = false;
        }
        if (!same) EditorBuildSettings.scenes = scenes.ToArray();
    }

    static void OnPlayModeChanged(PlayModeStateChange state)
    {
        if (state != PlayModeStateChange.ExitingEditMode) return;

        if (EditorSceneManager.GetActiveScene().path == MenuScene)
            EditorSceneManager.playModeStartScene = null;
        else
            EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(MenuScene);
    }
}

public class FigmaScreenPostprocessor : AssetPostprocessor
{
    static bool waiting;

    static void OnPostprocessAllAssets(string[] imported, string[] deleted, string[] moved, string[] movedFrom)
    {
        if (waiting) return;

        bool screenChanged = false;
        foreach (string file in imported)
        {
            if (file.StartsWith(FigmaMenuSetup.ScreensFolder) && file.EndsWith(".prefab")) screenChanged = true;
        }
        if (!screenChanged) return;

        waiting = true;
        EditorApplication.delayCall += RunLater;
    }

    static void RunLater()
    {
        waiting = false;
        FigmaMenuSetup.Run();
    }
}
