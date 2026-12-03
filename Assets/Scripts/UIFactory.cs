using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// ------------------------------------------------------------
// UIFactory
// Small helper that creates UI elements (canvas, panels, text,
// buttons, sliders, input fields) from code. MainMenuExtras and
// ResultBanner use it to build their screens, so no extra
// prefabs or Inspector wiring are needed.
// ------------------------------------------------------------
public static class UIFactory
{
    public static readonly Color PanelColor = new Color(0.22f, 0.14f, 0.08f, 0.96f);
    public static readonly Color DimColor = new Color(0f, 0f, 0f, 0.6f);
    public static readonly Color ButtonColor = new Color(0.96f, 0.62f, 0.2f, 1f);
    public static readonly Color TextColor = new Color(1f, 0.96f, 0.86f, 1f);
    public static readonly Color DarkTextColor = new Color(0.2f, 0.12f, 0.05f, 1f);

    private static TMP_FontAsset gameFont;

    // Reuses the font already used in the scene (Pixelify Sans),
    // so the new screens match the rest of the game.
    private static TMP_FontAsset Font
    {
        get
        {
            if (gameFont == null)
            {
                TMP_Text existing = Object.FindAnyObjectByType<TMP_Text>();
                if (existing != null)
                    gameFont = existing.font;
            }
            return gameFont;
        }
    }

    public static Canvas CreateOverlayCanvas(string name, int sortingOrder)
    {
        GameObject go = new GameObject(name);

        Canvas canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = sortingOrder;

        CanvasScaler scaler = go.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        go.AddComponent<GraphicRaycaster>();

        EnsureEventSystem();
        return canvas;
    }

    // Adds a full-screen container inside the scene's existing
    // Canvas, so the new buttons use the same Canvas and input
    // setup as the scene's original buttons. If the scene has
    // no Canvas, a new one is created instead.
    public static RectTransform CreateRootInSceneCanvas(string name)
    {
        Canvas sceneCanvas = null;

        // Look through the top-level objects of the current scene.
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        foreach (GameObject go in scene.GetRootGameObjects())
        {
            Canvas c = go.GetComponent<Canvas>();
            if (c != null && c.gameObject.activeInHierarchy)
            {
                sceneCanvas = c;
                break;
            }
        }

        Transform parent = sceneCanvas != null
            ? sceneCanvas.transform
            : CreateOverlayCanvas(name + "Canvas", 50).transform;

        RectTransform root = CreateRect(parent, name);
        Stretch(root);
        root.SetAsLastSibling(); // draw on top of the scene's UI

        EnsureEventSystem();
        return root;
    }

    // Buttons cannot be clicked without an EventSystem.
    public static void EnsureEventSystem()
    {
        if (Object.FindAnyObjectByType<EventSystem>() != null)
            return;

        GameObject es = new GameObject("EventSystem");
        es.AddComponent<EventSystem>();
        es.AddComponent<StandaloneInputModule>();
    }

    public static RectTransform CreateRect(Transform parent, string name)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }

    public static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    // Full-screen dark background + centered panel with a
    // vertical layout. Returns the panel; the root is its parent.
    public static RectTransform CreatePopup(Transform canvas, string name, Vector2 size)
    {
        RectTransform root = CreateRect(canvas, name);
        Stretch(root);
        root.gameObject.AddComponent<Image>().color = DimColor; // also blocks clicks behind

        RectTransform panel = CreateRect(root, "Panel");
        panel.sizeDelta = size;
        panel.gameObject.AddComponent<Image>().color = PanelColor;

        VerticalLayoutGroup layout = panel.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.padding = new RectOffset(50, 50, 40, 40);
        layout.spacing = 18;
        layout.childAlignment = TextAnchor.UpperCenter;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;

        return panel;
    }

    public static TMP_Text CreateText(Transform parent, string text, float fontSize,
        TextAlignmentOptions alignment = TextAlignmentOptions.Center, float height = -1f)
    {
        RectTransform rt = CreateRect(parent, "Text");
        TextMeshProUGUI tmp = rt.gameObject.AddComponent<TextMeshProUGUI>();

        if (Font != null)
            tmp.font = Font;

        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.color = TextColor;
        tmp.alignment = alignment;
        tmp.textWrappingMode = TextWrappingModes.Normal;
        tmp.raycastTarget = false;

        if (height > 0)
            SetHeight(rt, height);

        return tmp;
    }

    public static Button CreateButton(Transform parent, string label, UnityAction onClick,
        float height = 70f, float fontSize = 32f)
    {
        RectTransform rt = CreateRect(parent, label + "Button");
        rt.sizeDelta = new Vector2(300, height);
        SetHeight(rt, height);

        Image image = rt.gameObject.AddComponent<Image>();
        image.color = ButtonColor;

        Button button = rt.gameObject.AddComponent<Button>();
        button.targetGraphic = image;

        if (onClick != null)
            button.onClick.AddListener(onClick);

        // Same click sound as the other buttons in the game.
        rt.gameObject.AddComponent<ButtonSound>();

        TMP_Text text = CreateText(rt, label, fontSize);
        text.color = DarkTextColor;
        Stretch((RectTransform)text.transform);

        return button;
    }

    public static Slider CreateSlider(Transform parent, float value, UnityAction<float> onChanged)
    {
        GameObject go = DefaultControls.CreateSlider(new DefaultControls.Resources());
        go.transform.SetParent(parent, false);
        SetHeight((RectTransform)go.transform, 40f);

        Slider slider = go.GetComponent<Slider>();
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.value = value;
        slider.onValueChanged.AddListener(onChanged);

        // Color the parts so they are visible on the dark panel.
        Transform fill = go.transform.Find("Fill Area/Fill");
        if (fill != null) fill.GetComponent<Image>().color = ButtonColor;

        Transform handle = go.transform.Find("Handle Slide Area/Handle");
        if (handle != null) handle.GetComponent<Image>().color = TextColor;

        return slider;
    }

    public static TMP_InputField CreateInputField(Transform parent, string startText, int characterLimit)
    {
        GameObject go = TMP_DefaultControls.CreateInputField(new TMP_DefaultControls.Resources());
        go.transform.SetParent(parent, false);
        SetHeight((RectTransform)go.transform, 80f);

        TMP_InputField input = go.GetComponent<TMP_InputField>();
        input.characterLimit = characterLimit;
        input.text = startText;
        input.pointSize = 36;

        if (Font != null)
        {
            input.fontAsset = Font;
            if (input.placeholder is TMP_Text placeholder)
                placeholder.font = Font;
        }

        if (input.placeholder is TMP_Text ph)
            ph.text = "Enter your name...";

        return input;
    }

    public static void SetHeight(RectTransform rt, float height)
    {
        LayoutElement le = rt.GetComponent<LayoutElement>();
        if (le == null)
            le = rt.gameObject.AddComponent<LayoutElement>();

        le.minHeight = height;
        le.preferredHeight = height;
    }
}
