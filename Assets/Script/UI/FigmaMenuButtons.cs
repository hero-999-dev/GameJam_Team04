using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityFigmaBridge.Runtime.UI;

public class FigmaMenuButtons : MonoBehaviour
{
    public string gameScene = "Game";

    Button backButton;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Init()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
        FindMenus();
    }

    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        FindMenus();
    }

    static void FindMenus()
    {
        foreach (PrototypeFlowController flow in FindObjectsByType<PrototypeFlowController>(FindObjectsSortMode.None))
        {
            if (flow.OnScreenChanged != null) flow.OnScreenChanged.AddListener(AddToScreen);
            if (flow.CurrentScreenInstance != null) AddToScreen(flow.CurrentScreenInstance.name, flow.CurrentScreenInstance);
        }
    }

    static void AddToScreen(string screenName, GameObject screen)
    {
        if (screen.GetComponent<FigmaMenuButtons>() == null) screen.AddComponent<FigmaMenuButtons>();
    }

    void Awake()
    {
        GetComponent<RectTransform>().pivot = new Vector2(0.5f, 0.5f);

        foreach (TMP_Text text in GetComponentsInChildren<TMP_Text>(true))
        {
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.overflowMode = TextOverflowModes.Overflow;

            if (text.transform.parent == null) continue;
            Button button = text.transform.parent.GetComponent<Button>();
            if (button == null) continue;

            text.text = text.text.Trim();
            ContentSizeFitter fitter = text.GetComponent<ContentSizeFitter>();
            if (fitter != null) fitter.enabled = false;
            RectTransform rt = text.rectTransform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = Vector2.zero;
            text.alignment = TextAlignmentOptions.Center;

            string label = text.text.Trim().ToUpper();
            if (label == "ENTER GAME") button.onClick.AddListener(EnterGame);
            if (label == "YES") button.onClick.AddListener(QuitGame);
            if (label == "BACK" || label == "NO") backButton = button;
        }

        if (FindChild("slidevol") != null && GetComponent<SettingsMenu>() == null)
            gameObject.AddComponent<SettingsMenu>();
    }

    IEnumerator Start()
    {
        FitToScreen();
        yield return null;
        FitToScreen();
    }

    void Update()
    {
        if (backButton != null && Input.GetKeyDown(KeyCode.Escape))
            backButton.onClick.Invoke();
    }

    void OnRectTransformDimensionsChange()
    {
        if (isActiveAndEnabled) FitToScreen();
    }

    void FitToScreen()
    {
        RectTransform screen = GetComponent<RectTransform>();
        RectTransform parent = screen.parent as RectTransform;
        Canvas canvas = GetComponentInParent<Canvas>();
        if (parent == null || canvas == null) return;
        RectTransform canvasRect = canvas.rootCanvas.GetComponent<RectTransform>();

        if (parent != canvasRect && parent.anchoredPosition != Vector2.zero)
        {
            parent.anchorMin = Vector2.zero;
            parent.anchorMax = Vector2.one;
            parent.pivot = new Vector2(0.5f, 0.5f);
            parent.anchoredPosition = Vector2.zero;
            parent.sizeDelta = Vector2.zero;
            parent.localScale = Vector3.one;
        }

        Vector3 move = GetCenter(canvasRect) - GetCenter(screen);
        move.z = 0;
        if (move.magnitude > 0.1f) screen.position += move;
    }

    Vector3 GetCenter(RectTransform rect)
    {
        Vector3[] corners = new Vector3[4];
        rect.GetWorldCorners(corners);
        return (corners[0] + corners[2]) / 2f;
    }

    Transform FindChild(string childName)
    {
        foreach (Transform child in GetComponentsInChildren<Transform>(true))
            if (child.name == childName) return child;
        return null;
    }

    void EnterGame()
    {
        SceneManager.LoadScene(gameScene);
    }

    void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
