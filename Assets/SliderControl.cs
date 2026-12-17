using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SliderControl : MonoBehaviour
{
    [Header("Sliders")]
    public Slider voltageSlider;
    public Slider currentSlider;

    [Header("Reading Labels")]
    public TMP_Text vthText;
    public TMP_Text inText;

    [Header("Optional Sync Targets")]
    public ResultDisplay readingDisplay;
    public VoltmeterReading voltmeterDisplay;
    public AmmeterReading ammeterDisplay;

    private void OnEnable()
    {
        if (voltageSlider != null)
        {
            voltageSlider.onValueChanged.AddListener(HandleVoltageChanged);
        }

        if (currentSlider != null)
        {
            currentSlider.onValueChanged.AddListener(HandleCurrentChanged);
        }

        RefreshAll();
    }

    private void Start()
    {
        RefreshAll();
    }

    private void OnDisable()
    {
        if (voltageSlider != null)
        {
            voltageSlider.onValueChanged.RemoveListener(HandleVoltageChanged);
        }

        if (currentSlider != null)
        {
            currentSlider.onValueChanged.RemoveListener(HandleCurrentChanged);
        }
    }

    private void HandleVoltageChanged(float value)
    {
        if (readingDisplay != null)
        {
            readingDisplay.SetTheveninVoltage(value);
        }
        else if (vthText != null)
        {
            vthText.text = $"THEVENIN VOLTAGE : {value:F1} V";
        }

        if (voltmeterDisplay != null)
        {
            voltmeterDisplay.SetTheveninVoltage(value);
        }
    }

    private void HandleCurrentChanged(float value)
    {
        if (readingDisplay != null)
        {
            readingDisplay.SetNortonCurrent(value);
        }
        else if (inText != null)
        {
            inText.text = $"NORTON CURRENT : {value:F1} A";
        }

        if (ammeterDisplay != null)
        {
            ammeterDisplay.SetNortonCurrent(value);
        }
    }

    private void RefreshAll()
    {
        if (voltageSlider != null)
        {
            HandleVoltageChanged(voltageSlider.value);
        }

        if (currentSlider != null)
        {
            HandleCurrentChanged(currentSlider.value);
        }
    }
}
