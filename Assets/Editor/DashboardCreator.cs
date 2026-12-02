
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEditor;

public class DashboardCreator
{
    static Color background = new Color32(8, 17, 30, 255);
    static Color panel = new Color32(17, 34, 53, 255);
    static Color cyan = new Color32(40, 220, 255, 255);
    static Color white = new Color32(235, 245, 255, 255);
    static Color muted = new Color32(135, 165, 190, 255);

//    [MenuItem("GearShift/Build Stage 1 Dashboard")]
    public static void BuildDashboard()
    {
        Canvas canvas = Object.FindFirstObjectByType<Canvas>();

        if (canvas == null)
        {
            GameObject canvasObject = new GameObject("GearShift_Stage1");
            canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObject.AddComponent<CanvasScaler>();
            canvasObject.AddComponent<GraphicRaycaster>();

            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
        }

        canvas.gameObject.name = "GearShift_Stage1";

        Transform old = canvas.transform.Find("Dashboard");
        if (old != null)
            Object.DestroyImmediate(old.gameObject);

        GameObject root = new GameObject("Dashboard");
        root.transform.SetParent(canvas.transform, false);

        RectTransform rootRect = root.AddComponent<RectTransform>();
        rootRect.anchorMin = Vector2.zero;
        rootRect.anchorMax = Vector2.one;
        rootRect.offsetMin = Vector2.zero;
        rootRect.offsetMax = Vector2.zero;

        Panel(root.transform, "Background", background,
            new Vector2(0, 0), new Vector2(1920, 1080));

        Label(root.transform, "GEARSHIFT",
            new Vector2(0, 460), new Vector2(500, 65),
            42, cyan);

        Label(root.transform, "DRIVER TRAINING SIMULATOR",
            new Vector2(0, 415), new Vector2(500, 35),
            18, muted);

        Panel(root.transform, "SpeedPanel", panel,
            new Vector2(0, 90), new Vector2(650, 440));

        Label(root.transform, "CURRENT SPEED",
            new Vector2(0, 250), new Vector2(500, 45),
            24, muted);

        Label(root.transform, "000",
            new Vector2(0, 140), new Vector2(500, 140),
            110, cyan);

        Label(root.transform, "KM/H",
            new Vector2(0, 65), new Vector2(300, 45),
            25, white);

        Label(root.transform, "━━━━━━ ● ━━━━━━",
            new Vector2(0, -5), new Vector2(500, 45),
            22, cyan);

        Panel(root.transform, "GearPanel", panel,
            new Vector2(-610, 90), new Vector2(300, 350));

        Label(root.transform, "GEAR",
            new Vector2(-610, 210), new Vector2(250, 50),
            25, muted);

        Label(root.transform, "N",
            new Vector2(-610, 90), new Vector2(250, 140),
            100, cyan);

        Label(root.transform, "NEUTRAL",
            new Vector2(-610, -5), new Vector2(250, 40),
            20, white);

        Panel(root.transform, "ClutchPanel", panel,
            new Vector2(610, 90), new Vector2(300, 350));

        Label(root.transform, "CLUTCH",
            new Vector2(610, 210), new Vector2(250, 50),
            25, muted);

        Label(root.transform, "OFF",
            new Vector2(610, 90), new Vector2(250, 100),
            65, cyan);

        Label(root.transform, "SIMULATION",
            new Vector2(610, -5), new Vector2(250, 40),
            18, white);

        Panel(root.transform, "StatusPanel", panel,
            new Vector2(0, -210), new Vector2(900, 100));

        Label(root.transform, "SYSTEM STATUS",
            new Vector2(0, -180), new Vector2(400, 35),
            18, muted);

        Label(root.transform, "READY TO BEGIN SIMULATION",
            new Vector2(0, -220), new Vector2(700, 40),
            24, cyan);

        Label(root.transform, "SPEED CONTROL",
            new Vector2(0, -305), new Vector2(400, 40),
            20, white);

        CreateSlider(root.transform);

        Label(root.transform, "GEARSHIFT | DRIVER TRAINING HUD",
            new Vector2(0, -465), new Vector2(700, 35),
            16, muted);

        Debug.Log("Dashboard created successfully!");
    }

    static GameObject Panel(Transform parent, string name,
        Color color, Vector2 position, Vector2 size)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);

        RectTransform rect = obj.AddComponent<RectTransform>();
        rect.sizeDelta = size;
        rect.anchoredPosition = position;

        Image image = obj.AddComponent<Image>();
        image.color = color;

        return obj;
    }

    static void Label(Transform parent, string value,
        Vector2 position, Vector2 size, int fontSize, Color color)
    {
        GameObject obj = new GameObject(value);
        obj.transform.SetParent(parent, false);

        RectTransform rect = obj.AddComponent<RectTransform>();
        rect.sizeDelta = size;
        rect.anchoredPosition = position;

        TMP_Text text = obj.AddComponent<TextMeshProUGUI>();
        text.text = value;
        text.fontSize = fontSize;
        text.color = color;
        text.fontStyle = FontStyles.Bold;
        text.alignment = TextAlignmentOptions.Center;
        text.enableWordWrapping = false;
    }

    static void CreateSlider(Transform parent)
    {
        GameObject obj = new GameObject("SpeedSlider");
        obj.transform.SetParent(parent, false);

        RectTransform rect = obj.AddComponent<RectTransform>();
        rect.sizeDelta = new Vector2(600, 35);
        rect.anchoredPosition = new Vector2(0, -355);

        Slider slider = obj.AddComponent<Slider>();
        slider.minValue = 0;
        slider.maxValue = 100;
        slider.value = 0;
        slider.wholeNumbers = true;

        GameObject track = new GameObject("Background");
        track.transform.SetParent(obj.transform, false);

        RectTransform trackRect = track.AddComponent<RectTransform>();
        trackRect.anchorMin = Vector2.zero;
        trackRect.anchorMax = Vector2.one;
        trackRect.offsetMin = Vector2.zero;
        trackRect.offsetMax = Vector2.zero;

        Image trackImage = track.AddComponent<Image>();
        trackImage.color = muted;

        GameObject fill = new GameObject("Fill");
        fill.transform.SetParent(obj.transform, false);

        RectTransform fillRect = fill.AddComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.offsetMin = Vector2.zero;
        fillRect.offsetMax = Vector2.zero;

        Image fillImage = fill.AddComponent<Image>();
        fillImage.color = cyan;

        GameObject handle = new GameObject("Handle");
        handle.transform.SetParent(obj.transform, false);

        RectTransform handleRect = handle.AddComponent<RectTransform>();
        handleRect.sizeDelta = new Vector2(25, 40);

        Image handleImage = handle.AddComponent<Image>();
        handleImage.color = white;

        slider.fillRect = fillRect;
        slider.handleRect = handleRect;
        slider.targetGraphic = handleImage;
    }
}
