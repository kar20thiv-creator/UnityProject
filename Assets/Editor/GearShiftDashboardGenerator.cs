
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using TMPro;
using UnityEngine.EventSystems;

public class GearShiftDashboardGenerator
{
    private static Transform canvasTransform;

//    [MenuItem("GearShift/Generate Dashboard")]
    public static void GenerateDashboard()
    {
        // Remove an older generated dashboard first.
        GameObject oldDashboard =
            GameObject.Find("GearShiftDashboard_Generated");

        if (oldDashboard != null)
        {
            Undo.DestroyObjectImmediate(oldDashboard);
        }

        // Create the root object.
        GameObject root =
            new GameObject("GearShiftDashboard_Generated");

        Undo.RegisterCreatedObjectUndo(root, "Generate GearShift Dashboard");

        // Create Canvas.
        GameObject canvasObject = new GameObject(
            "Canvas",
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster)
        );

        canvasObject.transform.SetParent(root.transform, false);

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler =
            canvasObject.GetComponent<CanvasScaler>();

        scaler.uiScaleMode =
            CanvasScaler.ScaleMode.ScaleWithScreenSize;

        scaler.referenceResolution = new Vector2(1080, 1920);
        scaler.matchWidthOrHeight = 0.5f;

        canvasTransform = canvasObject.transform;

        // Background.
        CreatePanel(
            "Background",
            canvasTransform,
            new Vector2(0, 0),
            new Vector2(1, 1),
            new Vector2(0.5f, 0.5f),
            Vector2.zero,
            Vector2.zero,
            "#101D2B"
        );

        // Header.
        GameObject header = CreatePanel(
            "HeaderPanel",
            canvasTransform,
            new Vector2(0, 1),
            new Vector2(1, 1),
            new Vector2(0.5f, 1),
            new Vector2(0, -35),
            new Vector2(-60, 140),
            "#1D3042"
        );

        CreateText(
            "AppTitle",
            header.transform,
            "GEARSHIFT",
            48,
            "#FFFFFF",
            new Vector2(0, 0.12f),
            new Vector2(1, 0.95f)
        );

        CreateText(
            "Subtitle",
            header.transform,
            "SMART DRIVING COACH",
            21,
            "#69D9E8",
            new Vector2(0, 0.02f),
            new Vector2(1, 0.35f)
        );

        // Speed panel.
        GameObject speedPanel = CreatePanel(
            "SpeedPanel",
            canvasTransform,
            new Vector2(0.5f, 1),
            new Vector2(0.5f, 1),
            new Vector2(0.5f, 1),
            new Vector2(0, -230),
            new Vector2(900, 420),
            "#1D3042"
        );

        CreateText(
            "SpeedLabel",
            speedPanel.transform,
            "CURRENT SPEED",
            25,
            "#9AB2C6",
            new Vector2(0, 0.68f),
            new Vector2(1, 0.95f)
        );

        CreateText(
            "SpeedValue",
            speedPanel.transform,
            "32",
            160,
            "#FFFFFF",
            new Vector2(0, 0.20f),
            new Vector2(1, 0.75f)
        );

        CreateText(
            "SpeedUnit",
            speedPanel.transform,
            "KM/H",
            28,
            "#69D9E8",
            new Vector2(0, 0.05f),
            new Vector2(1, 0.25f)
        );

        // Gear panel.
        GameObject gearPanel = CreatePanel(
            "GearPanel",
            canvasTransform,
            new Vector2(0.25f, 1),
            new Vector2(0.25f, 1),
            new Vector2(0.5f, 1),
            new Vector2(0, -700),
            new Vector2(430, 260),
            "#1D3042"
        );

        CreateText(
            "GearLabel",
            gearPanel.transform,
            "GEAR DISPLAY",
            24,
            "#9AB2C6",
            new Vector2(0, 0.65f),
            new Vector2(1, 0.95f)
        );

        CreateText(
            "GearNumber",
            gearPanel.transform,
            "3",
            110,
            "#69D9E8",
            new Vector2(0, 0.05f),
            new Vector2(1, 0.75f)
        );

        // Clutch panel.
        GameObject clutchPanel = CreatePanel(
            "ClutchPanel",
            canvasTransform,
            new Vector2(0.75f, 1),
            new Vector2(0.75f, 1),
            new Vector2(0.5f, 1),
            new Vector2(0, -700),
            new Vector2(430, 260),
            "#1D3042"
        );

        CreateText(
            "ClutchLabel",
            clutchPanel.transform,
            "CLUTCH STATUS",
            24,
            "#9AB2C6",
            new Vector2(0, 0.65f),
            new Vector2(1, 0.95f)
        );

        CreateText(
            "ClutchStatus",
            clutchPanel.transform,
            "READY",
            65,
            "#FFFFFF",
            new Vector2(0, 0.05f),
            new Vector2(1, 0.75f)
        );

        // Coaching message panel.
        GameObject statusPanel = CreatePanel(
            "StatusPanel",
            canvasTransform,
            new Vector2(0.5f, 1),
            new Vector2(0.5f, 1),
            new Vector2(0.5f, 1),
            new Vector2(0, -1030),
            new Vector2(900, 220),
            "#1D3042"
        );

        CreateText(
            "StatusTitle",
            statusPanel.transform,
            "COACHING MESSAGE",
            24,
            "#69D9E8",
            new Vector2(0.04f, 0.55f),
            new Vector2(0.96f, 0.90f)
        );

        CreateText(
            "StatusMessage",
            statusPanel.transform,
            "Training simulation active",
            30,
            "#FFFFFF",
            new Vector2(0.04f, 0.10f),
            new Vector2(0.96f, 0.60f)
        );

        // Speed slider panel.
        GameObject sliderPanel = CreatePanel(
            "SpeedControlPanel",
            canvasTransform,
            new Vector2(0.5f, 1),
            new Vector2(0.5f, 1),
            new Vector2(0.5f, 1),
            new Vector2(0, -1320),
            new Vector2(900, 240),
            "#1D3042"
        );

        CreateText(
            "SliderLabel",
            sliderPanel.transform,
            "SIMULATED SPEED",
            25,
            "#9AB2C6",
            new Vector2(0.05f, 0.58f),
            new Vector2(0.95f, 0.92f)
        );

        CreateSpeedSlider(sliderPanel.transform);

        // Create EventSystem if missing.
        if (Object.FindFirstObjectByType<EventSystem>() == null)
        {
            GameObject eventSystem = new GameObject(
                "EventSystem",
                typeof(EventSystem),
                typeof(StandaloneInputModule)
            );

            eventSystem.transform.SetParent(root.transform, false);
            Undo.RegisterCreatedObjectUndo(
                eventSystem, "Create EventSystem");
        }

        Selection.activeGameObject = root;

        Debug.Log("GearShift dashboard generated successfully!");

        EditorUtility.DisplayDialog(
            "GearShift",
            "Your dashboard has been generated!\n\n" +
            "Check the Game view to see it.",
            "Awesome!"
        );
    }

    private static GameObject CreatePanel(
        string name,
        Transform parent,
        Vector2 anchorMin,
        Vector2 anchorMax,
        Vector2 pivot,
        Vector2 position,
        Vector2 size,
        string hexColor)
    {
        GameObject panel = new GameObject(
            name,
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image)
        );

        panel.transform.SetParent(parent, false);

        RectTransform rect =
            panel.GetComponent<RectTransform>();

        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = pivot;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        Image image = panel.GetComponent<Image>();
        image.color = Hex(hexColor);

        return panel;
    }

    private static GameObject CreateText(
        string name,
        Transform parent,
        string content,
        float fontSize,
        string hexColor,
        Vector2 anchorMin,
        Vector2 anchorMax)
    {
        GameObject textObject = new GameObject(
            name,
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(TextMeshProUGUI)
        );

        textObject.transform.SetParent(parent, false);

        RectTransform rect =
            textObject.GetComponent<RectTransform>();

        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        TextMeshProUGUI text =
            textObject.GetComponent<TextMeshProUGUI>();

        text.text = content;
        text.fontSize = fontSize;
        text.color = Hex(hexColor);
        text.alignment = TextAlignmentOptions.Center;
        text.fontStyle = FontStyles.Bold;
        text.enableAutoSizing = true;
        text.fontSizeMin = 12;
        text.fontSizeMax = fontSize;

        if (TMP_Settings.defaultFontAsset != null)
        {
            text.font = TMP_Settings.defaultFontAsset;
        }

        return textObject;
    }

    private static void CreateSpeedSlider(Transform parent)
    {
        GameObject sliderObject = new GameObject(
            "SpeedSlider",
            typeof(RectTransform),
            typeof(Slider)
        );

        sliderObject.transform.SetParent(parent, false);

        RectTransform sliderRect =
            sliderObject.GetComponent<RectTransform>();

        sliderRect.anchorMin = new Vector2(0.08f, 0.15f);
        sliderRect.anchorMax = new Vector2(0.92f, 0.48f);
        sliderRect.offsetMin = Vector2.zero;
        sliderRect.offsetMax = Vector2.zero;

        // Slider background.
        GameObject background = CreatePanel(
            "Background",
            sliderObject.transform,
            Vector2.zero,
            Vector2.one,
            new Vector2(0.5f, 0.5f),
            Vector2.zero,
            Vector2.zero,
            "#52687A"
        );

        // Fill area.
        GameObject fillArea = new GameObject(
            "Fill Area",
            typeof(RectTransform)
        );

        fillArea.transform.SetParent(sliderObject.transform, false);

        RectTransform fillAreaRect =
            fillArea.GetComponent<RectTransform>();

        fillAreaRect.anchorMin = Vector2.zero;
        fillAreaRect.anchorMax = Vector2.one;
        fillAreaRect.offsetMin = new Vector2(0, 0);
        fillAreaRect.offsetMax = new Vector2(-20, 0);

        GameObject fill = CreatePanel(
            "Fill",
            fillArea.transform,
            Vector2.zero,
            Vector2.one,
            new Vector2(0, 0.5f),
            Vector2.zero,
            Vector2.zero,
            "#69D9E8"
        );

        // Handle area.
        GameObject handleArea = new GameObject(
            "Handle Slide Area",
            typeof(RectTransform)
        );

        handleArea.transform.SetParent(sliderObject.transform, false);

        RectTransform handleAreaRect =
            handleArea.GetComponent<RectTransform>();

        handleAreaRect.anchorMin = Vector2.zero;
        handleAreaRect.anchorMax = Vector2.one;
        handleAreaRect.offsetMin = new Vector2(10, 0);
        handleAreaRect.offsetMax = new Vector2(-10, 0);

        GameObject handle = CreatePanel(
            "Handle",
            handleArea.transform,
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            Vector2.zero,
            new Vector2(35, 55),
            "#FFFFFF"
        );

        Slider slider = sliderObject.GetComponent<Slider>();

        slider.minValue = 0;
        slider.maxValue = 100;
        slider.value = 32;
        slider.wholeNumbers = true;
        slider.direction = Slider.Direction.LeftToRight;

        slider.fillRect = fill.GetComponent<RectTransform>();
        slider.handleRect = handle.GetComponent<RectTransform>();
        slider.targetGraphic = handle.GetComponent<Image>();

        // Keep background visible behind the fill.
        background.transform.SetAsFirstSibling();
    }

    private static Color Hex(string hex)
    {
        Color color;

        if (ColorUtility.TryParseHtmlString(hex, out color))
            return color;

        return Color.white;
    }
}
