using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour
{
    RectTransform bar;
    RectTransform knob;
    TMP_Text volumeText;
    GameObject tick;
    bool fullscreen;

    [RuntimeInitializeOnLoadMethod]
    static void LoadVolume()
    {
        AudioListener.volume = PlayerPrefs.GetFloat("volume", 1f);
    }

    void Start()
    {
        AddBackground();

        bar = FindChild("slidevol").GetComponent<RectTransform>();
        knob = FindChild("handle").GetComponent<RectTransform>();
        Image box = FindChild("Togglescreen").GetComponent<Image>();
        Transform tickObject = FindChild("tick");

        foreach (TMP_Text text in GetComponentsInChildren<TMP_Text>(true))
        {
            string label = text.text.Trim();
            int number;
            if (int.TryParse(label, out number)) volumeText = text;

            Button button = text.GetComponentInParent<Button>();
            if (button != null && label.ToUpper() == "APPLY") button.onClick.AddListener(Apply);
        }

        bar.gameObject.AddComponent<VolumeDrag>().settings = this;
        knob.gameObject.AddComponent<VolumeDrag>().settings = this;
        bar.GetComponent<Image>().raycastTarget = true;
        knob.GetComponent<Image>().raycastTarget = true;
        UpdateVolume(AudioListener.volume);

        if (tickObject != null)
        {
            tick = tickObject.gameObject;
            RectTransform rt = tick.GetComponent<RectTransform>();
            rt.SetParent(box.transform, false);
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = Vector2.zero;
            rt.localRotation = Quaternion.identity;
            rt.localScale = Vector3.one;
            foreach (Image image in tick.GetComponentsInChildren<Image>(true))
                image.raycastTarget = false;
        }

        if (PlayerPrefs.HasKey("fullscreen"))
            fullscreen = PlayerPrefs.GetInt("fullscreen") == 1;
        else
            fullscreen = Screen.fullScreen;
        ShowTick();

        box.raycastTarget = true;
        box.gameObject.AddComponent<Button>().onClick.AddListener(ToggleFullscreen);
    }

    void ToggleFullscreen()
    {
        fullscreen = !fullscreen;
        ShowTick();
    }

    void ShowTick()
    {
        if (tick != null) tick.SetActive(fullscreen);
    }

    public void SetVolume(Vector2 mousePosition)
    {
        Vector2 local;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(bar, mousePosition, null, out local);
        float volume = Mathf.InverseLerp(bar.rect.xMin, bar.rect.xMax, local.x);
        AudioListener.volume = volume;
        UpdateVolume(volume);
    }

    void UpdateVolume(float volume)
    {
        Vector3[] corners = new Vector3[4];
        bar.GetWorldCorners(corners);
        float left = Mathf.Min(corners[0].x, corners[2].x);
        float right = Mathf.Max(corners[0].x, corners[2].x);

        knob.GetWorldCorners(corners);
        float knobMiddle = (corners[0].x + corners[2].x) / 2f;
        knob.position += new Vector3(Mathf.Lerp(left, right, volume) - knobMiddle, 0, 0);

        if (volumeText != null) volumeText.text = Mathf.RoundToInt(volume * 100).ToString();
    }

    void Apply()
    {
        Screen.fullScreen = fullscreen;
        PlayerPrefs.SetFloat("volume", AudioListener.volume);
        PlayerPrefs.SetInt("fullscreen", fullscreen ? 1 : 0);
        PlayerPrefs.Save();
    }

    void AddBackground()
    {
        foreach (Transform child in GetComponentsInChildren<Transform>(true))
            if (child.name.ToLower().Contains("background")) return;

        Sprite sprite = Resources.Load<Sprite>("SettingsBackground");
        if (sprite == null) return;
        sprite.texture.filterMode = FilterMode.Point;

        GameObject background = new GameObject("Background", typeof(RectTransform), typeof(Image));
        RectTransform rt = background.GetComponent<RectTransform>();
        rt.SetParent(transform, false);
        rt.SetAsFirstSibling();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = Vector2.zero;
        rt.localScale = new Vector3(1, -1, 1);

        Image image = background.GetComponent<Image>();
        image.sprite = sprite;
        image.raycastTarget = false;
    }

    Transform FindChild(string childName)
    {
        foreach (Transform child in GetComponentsInChildren<Transform>(true))
            if (child.name == childName) return child;
        return null;
    }
}

public class VolumeDrag : MonoBehaviour, IPointerDownHandler, IDragHandler
{
    public SettingsMenu settings;

    public void OnPointerDown(PointerEventData eventData)
    {
        settings.SetVolume(eventData.position);
    }

    public void OnDrag(PointerEventData eventData)
    {
        settings.SetVolume(eventData.position);
    }
}
