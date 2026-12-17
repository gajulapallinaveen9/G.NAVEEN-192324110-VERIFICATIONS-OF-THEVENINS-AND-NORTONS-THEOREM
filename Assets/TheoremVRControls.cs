using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Adds only the power, voltage and current controls to the existing theorem UI.
/// It does not alter circuit wiring or any existing calculation component.
/// </summary>
[DisallowMultipleComponent]
public class TheoremVRControls : MonoBehaviour
{
    private const float VoltageMaximum = 30f;
    private const float CurrentMaximum = 10f;

    private PowerSwitch powerSwitch;
    private SliderControl sliderControl;
    private Slider voltageSlider;
    private Slider currentSlider;
    private TMP_Text voltageValueText;
    private TMP_Text currentValueText;
    private TMP_Text statusText;
    private float savedVoltage = 12f;
    private float savedCurrent = 2f;

    private void Awake()
    {
        powerSwitch = GetComponent<PowerSwitch>();
        if (powerSwitch == null)
        {
            powerSwitch = gameObject.AddComponent<PowerSwitch>();
        }

        sliderControl = GetComponent<SliderControl>();
        if (sliderControl == null)
        {
            sliderControl = gameObject.AddComponent<SliderControl>();
        }
    }

    private void Start()
    {
        CreateControls();
        powerSwitch.PowerStateChanged += HandlePowerStateChanged;
        ApplyValues(savedVoltage, savedCurrent);
        HandlePowerStateChanged(powerSwitch.powerON);
    }

    private void OnDestroy()
    {
        if (powerSwitch != null)
        {
            powerSwitch.PowerStateChanged -= HandlePowerStateChanged;
        }
    }

    private void CreateControls()
    {
        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas == null)
        {
            canvas = FindFirstObjectByType<Canvas>();
        }

        if (canvas == null)
        {
            Debug.LogError("Theorem controls require the existing world-space Canvas.");
            return;
        }

        GameObject panelObject = new GameObject("Theorem Controls", typeof(RectTransform), typeof(Image));
        panelObject.transform.SetParent(canvas.transform, false);
        RectTransform panel = panelObject.GetComponent<RectTransform>();
        panel.anchorMin = new Vector2(0.5f, 0.5f);
        panel.anchorMax = new Vector2(0.5f, 0.5f);
        panel.pivot = new Vector2(0.5f, 0.5f);
        panel.sizeDelta = new Vector2(440f, 160f);
        panel.anchoredPosition = new Vector2(0f, -170f);
        Image panelImage = panelObject.GetComponent<Image>();
        panelImage.color = new Color(0.05f, 0.09f, 0.13f, 0.9f);
        panelImage.raycastTarget = false;

        voltageSlider = CreateSlider(panel, "VoltageSlider", 42f, 0f, VoltageMaximum, savedVoltage, out voltageValueText, "Voltage");
        currentSlider = CreateSlider(panel, "CurrentSlider", -42f, 0f, CurrentMaximum, savedCurrent, out currentValueText, "Current");

        statusText = CreateText(panel, "PowerStatusText", new Vector2(0f, 72f), new Vector2(400f, 28f), 20f, TextAlignmentOptions.Center, Color.white);

        sliderControl.voltageSlider = voltageSlider;
        sliderControl.currentSlider = currentSlider;
    }

    private Slider CreateSlider(RectTransform parent, string name, float y, float min, float max, float value, out TMP_Text valueText, string label)
    {
        GameObject sliderObject = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Slider));
        sliderObject.transform.SetParent(parent, false);
        RectTransform sliderRect = sliderObject.GetComponent<RectTransform>();
        sliderRect.anchorMin = sliderRect.anchorMax = new Vector2(0.5f, 0.5f);
        sliderRect.sizeDelta = new Vector2(220f, 20f);
        sliderRect.anchoredPosition = new Vector2(0f, y);

        Image background = sliderObject.GetComponent<Image>();
        background.color = new Color(0.18f, 0.22f, 0.26f, 1f);

        Slider slider = sliderObject.GetComponent<Slider>();
        slider.minValue = min;
        slider.maxValue = max;
        slider.value = Mathf.Clamp(value, min, max);
        slider.direction = Slider.Direction.LeftToRight;

        GameObject fillArea = new GameObject("Fill Area", typeof(RectTransform));
        fillArea.transform.SetParent(sliderObject.transform, false);
        RectTransform fillAreaRect = fillArea.GetComponent<RectTransform>();
        fillAreaRect.anchorMin = Vector2.zero;
        fillAreaRect.anchorMax = Vector2.one;
        fillAreaRect.offsetMin = new Vector2(6f, 5f);
        fillAreaRect.offsetMax = new Vector2(-18f, -5f);

        GameObject fill = new GameObject("Fill", typeof(RectTransform), typeof(Image));
        fill.transform.SetParent(fillArea.transform, false);
        RectTransform fillRect = fill.GetComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.offsetMin = fillRect.offsetMax = Vector2.zero;
        Image fillImage = fill.GetComponent<Image>();
        fillImage.color = label == "Voltage" ? new Color(0.25f, 0.72f, 1f, 1f) : new Color(0.3f, 1f, 0.55f, 1f);
        fillImage.raycastTarget = false;

        GameObject handleArea = new GameObject("Handle Slide Area", typeof(RectTransform));
        handleArea.transform.SetParent(sliderObject.transform, false);
        RectTransform handleAreaRect = handleArea.GetComponent<RectTransform>();
        handleAreaRect.anchorMin = Vector2.zero;
        handleAreaRect.anchorMax = Vector2.one;
        handleAreaRect.offsetMin = handleAreaRect.offsetMax = Vector2.zero;

        GameObject handle = new GameObject("Handle", typeof(RectTransform), typeof(Image));
        handle.transform.SetParent(handleArea.transform, false);
        RectTransform handleRect = handle.GetComponent<RectTransform>();
        handleRect.sizeDelta = new Vector2(22f, 22f);
        Image handleImage = handle.GetComponent<Image>();
        handleImage.color = Color.white;

        slider.fillRect = fillRect;
        slider.handleRect = handleRect;
        slider.targetGraphic = handleImage;

        CreateText(parent, label + "Label", new Vector2(-165f, y), new Vector2(120f, 30f), 19f, TextAlignmentOptions.Left, Color.white).text = label;
        valueText = CreateText(parent, label + "Value", new Vector2(165f, y), new Vector2(120f, 30f), 19f, TextAlignmentOptions.Right, Color.white);

        slider.onValueChanged.AddListener(_ => HandleSliderChanged());
        return slider;
    }

    private static TMP_Text CreateText(Transform parent, string name, Vector2 position, Vector2 size, float fontSize, TextAlignmentOptions alignment, Color color)
    {
        GameObject textObject = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        textObject.transform.SetParent(parent, false);
        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = position;
        TMP_Text text = textObject.GetComponent<TMP_Text>();
        text.fontSize = fontSize;
        text.alignment = alignment;
        text.color = color;
        text.raycastTarget = false;
        return text;
    }

    private void HandleSliderChanged()
    {
        if (powerSwitch == null || !powerSwitch.powerON)
        {
            return;
        }

        savedVoltage = voltageSlider.value;
        savedCurrent = currentSlider.value;
        ApplyValues(savedVoltage, savedCurrent);
    }

    private void HandlePowerStateChanged(bool isOn)
    {
        voltageSlider.interactable = isOn;
        currentSlider.interactable = isOn;
        statusText.text = isOn ? "POWER ON  |  VERIFIED" : "POWER OFF";

        if (isOn)
        {
            ApplyValues(savedVoltage, savedCurrent);
            return;
        }

        ApplyValues(0f, 0f);
    }

    private void ApplyValues(float voltage, float current)
    {
        if (voltageValueText != null) voltageValueText.text = $"{voltage:F2} V";
        if (currentValueText != null) currentValueText.text = $"{current:F2} A";

        if (sliderControl != null)
        {
            if (sliderControl.voltageSlider != null) sliderControl.voltageSlider.SetValueWithoutNotify(voltage);
            if (sliderControl.currentSlider != null) sliderControl.currentSlider.SetValueWithoutNotify(current);
        }

        ResultDisplay result = FindFirstObjectByType<ResultDisplay>();
        if (result != null)
        {
            result.SetTheveninVoltage(voltage);
            result.SetNortonCurrent(current);
        }

        VoltmeterReading voltmeter = FindFirstObjectByType<VoltmeterReading>();
        if (voltmeter != null) voltmeter.SetTheveninVoltage(voltage);
        AmmeterReading ammeter = FindFirstObjectByType<AmmeterReading>();
        if (ammeter != null) ammeter.SetNortonCurrent(current);

        ReadingDisplay readingDisplay = FindFirstObjectByType<ReadingDisplay>();
        if (readingDisplay != null)
        {
            readingDisplay.voltage = voltage;
            readingDisplay.current = current;
            readingDisplay.SetPowerState(powerSwitch != null && powerSwitch.powerON);
        }

        // The existing board uses these named labels for the theorem readout.
        // This updates only their text values; it does not change wiring or
        // any of the established experiment objects.
        float resistance = current > 0.0001f ? voltage / current : 0f;
        SetBoardText("vth", $"VTH = {voltage:F2} V");
        SetBoardText("Rth", $"RTH = {resistance:F2} Ohm");
        SetBoardText("IN", $"IN = {current:F2} A");
        SetBoardText("RN", $"RN = {resistance:F2} Ohm");
        SetBoardText("IL", $"IL = {current:F2} A");
    }

    private static void SetBoardText(string objectName, string value)
    {
        TMP_Text[] texts = UnityEngine.Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (TMP_Text text in texts)
        {
            if (text != null && text.gameObject.name == objectName)
            {
                text.text = value;
            }
        }
    }
}
