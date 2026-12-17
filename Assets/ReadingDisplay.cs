using UnityEngine;
using TMPro;

public class ReadingDisplay : MonoBehaviour
{
    public TextMeshProUGUI voltageText;
    public TextMeshProUGUI currentText;
    public TextMeshProUGUI powerStatusText;
    public PowerSwitch linkedPowerSwitch;

    public bool powerON = false;

    public float voltage = 12f;
    public float current = 2f;

    void Start()
    {
        UpdateDisplay();
    }

    public void TogglePower()
    {
        if (linkedPowerSwitch != null)
        {
            linkedPowerSwitch.TogglePower();
            powerON = linkedPowerSwitch.powerON;
            UpdateDisplay();
            return;
        }

        powerON = !powerON;
        UpdateDisplay();
    }

    public void SetPowerState(bool isOn)
    {
        powerON = isOn;
        UpdateDisplay();
    }

    void UpdateDisplay()
    {
        bool showReadings = powerON && CircuitConnectionUtility.IsCircuitConnected();

        if (voltageText != null)
        {
            voltageText.text = showReadings ? "Voltage : " + voltage + " V" : string.Empty;
        }

        if (currentText != null)
        {
            currentText.text = showReadings ? "Current : " + current + " A" : string.Empty;
        }

        if (powerStatusText != null)
        {
            powerStatusText.text = powerON ? "POWER : ON" : "POWER : OFF";
        }
    }
}
