using UnityEngine;
using TMPro;

public class AmmeterReading : MonoBehaviour
{
    [SerializeField] private TMP_Text readingText;
    [SerializeField] private PowerSwitch powerSwitch;
    [SerializeField] private CircuitConnectionMonitor connectionMonitor;
    [SerializeField] private string readingLabel = "IN";
    [SerializeField] private float nortonCurrent = 2.4f;
    [SerializeField] private string numberFormat = "F2";
    [SerializeField] private GameObject[] showWhenPowerOn;

    private void OnEnable()
    {
        if (powerSwitch != null)
        {
            powerSwitch.PowerStateChanged += HandlePowerChanged;
        }

        if (connectionMonitor != null)
        {
            connectionMonitor.ConnectionStateChanged += HandleConnectionChanged;
        }

        RefreshReading();
    }

    private void Start()
    {
        RefreshReading();
    }

    private void Update()
    {
        RefreshReading();
    }

    private void OnDisable()
    {
        if (powerSwitch != null)
        {
            powerSwitch.PowerStateChanged -= HandlePowerChanged;
        }

        if (connectionMonitor != null)
        {
            connectionMonitor.ConnectionStateChanged -= HandleConnectionChanged;
        }
    }

    public void SetNortonCurrent(float value)
    {
        nortonCurrent = value;
        RefreshReading();
    }

    private void HandlePowerChanged(bool isOn)
    {
        RefreshReading();
    }

    private void HandleConnectionChanged(bool isConnected)
    {
        RefreshReading();
    }

    private void RefreshReading()
    {
        bool isOn = powerSwitch != null && powerSwitch.powerON;
        bool isConnected = CircuitConnectionUtility.IsCircuitConnected(connectionMonitor);
        bool showReading = isOn && isConnected;

        if (readingText != null)
        {
            readingText.text = showReading
                ? $"{readingLabel} = {nortonCurrent.ToString(numberFormat)} A"
                : string.Empty;
        }

        if (showWhenPowerOn == null)
        {
            return;
        }

        foreach (GameObject target in showWhenPowerOn)
        {
            if (target != null)
            {
                target.SetActive(showReading);
            }
        }
    }
}
