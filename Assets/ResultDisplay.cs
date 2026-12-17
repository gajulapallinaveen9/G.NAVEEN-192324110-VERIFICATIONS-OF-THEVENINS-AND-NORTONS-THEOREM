using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ResultDisplay : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PowerSwitch powerSwitch;
    [SerializeField] private CircuitConnectionMonitor connectionMonitor;
    [SerializeField] private GameObject readingPanelRoot;
    [SerializeField] private TMP_Text theveninVoltageText;
    [SerializeField] private TMP_Text nortonCurrentText;
    [SerializeField] private TMP_Text powerStatusText;
    [SerializeField] private TMP_Text warningText;
    [SerializeField] private TMP_Text resultMessageText;

    [Header("Display Values")]
    [SerializeField] private float theveninVoltage = 12f;
    [SerializeField] private float nortonCurrent = 2f;
    [SerializeField] private string numberFormat = "F2";
    [SerializeField] private string verifiedMessage = "Thevenin's and Norton's theorem verified successfully";

    [Header("Behaviour")]
    [SerializeField] private bool hidePanelWhenPowerOff = true;
    [SerializeField] private bool showWarningWhenIncorrect = true;

    private Canvas readingCanvas;

    private void Awake()
    {
        AutoResolveReferences();

        if (readingPanelRoot != null)
        {
            readingCanvas = readingPanelRoot.GetComponent<Canvas>();
        }
    }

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

        RefreshDisplay();
    }

    private void Start()
    {
        RefreshDisplay();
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

    public void SetTheveninVoltage(float value)
    {
        theveninVoltage = value;
        RefreshDisplay();
    }

    public void SetNortonCurrent(float value)
    {
        nortonCurrent = value;
        RefreshDisplay();
    }

    private void HandlePowerChanged(bool isOn)
    {
        RefreshDisplay();
    }

    private void HandleConnectionChanged(bool isConnected)
    {
        RefreshDisplay();
    }

    private void RefreshDisplay()
    {
        AutoResolveReferences();

        bool isOn = powerSwitch != null && powerSwitch.powerON;
        bool isConnected = CircuitConnectionUtility.IsCircuitConnected(connectionMonitor);
        bool showReadings = isOn && isConnected;
        bool showWarning = isOn && !isConnected && showWarningWhenIncorrect;
        bool showPanel = showReadings || showWarning || powerStatusText != null || !hidePanelWhenPowerOff;

        if (readingCanvas != null)
        {
            readingCanvas.enabled = showPanel;
        }
        else if (readingPanelRoot != null && readingPanelRoot != gameObject)
        {
            readingPanelRoot.SetActive(showPanel);
        }

        if (theveninVoltageText != null)
        {
            theveninVoltageText.text = showReadings
                ? $"THEVENIN VOLTAGE : {theveninVoltage.ToString(numberFormat)} V"
                : string.Empty;
        }

        if (nortonCurrentText != null)
        {
            nortonCurrentText.text = showReadings
                ? $"NORTON CURRENT : {nortonCurrent.ToString(numberFormat)} A"
                : string.Empty;
        }

        if (powerStatusText != null)
        {
            powerStatusText.text = isOn ? "POWER ON" : "POWER OFF";
        }

        if (warningText != null)
        {
            warningText.text = showWarning ? "CONNECT CIRCUIT PROPERLY" : string.Empty;
        }

        if (resultMessageText != null)
        {
            resultMessageText.text = showReadings ? verifiedMessage : string.Empty;
        }
    }

    private void AutoResolveReferences()
    {
        if (powerSwitch == null)
        {
            powerSwitch = FindFirstObjectByType<PowerSwitch>();
        }

        if (readingPanelRoot == null)
        {
            Canvas namedCanvas = FindCanvasByName("Reading Canvas");
            if (namedCanvas != null)
            {
                readingPanelRoot = namedCanvas.gameObject;
            }
        }

        if (readingPanelRoot != null && readingCanvas == null)
        {
            readingCanvas = readingPanelRoot.GetComponent<Canvas>();
        }

        TMP_Text[] texts = FindObjectsByType<TMP_Text>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);

        if (theveninVoltageText == null)
        {
            theveninVoltageText = FindText(texts, "voltage text", "vth =");
        }

        if (nortonCurrentText == null)
        {
            nortonCurrentText = FindText(texts, "current text", "in =");
        }

        if (powerStatusText == null)
        {
            powerStatusText = FindText(texts, "power status", "power on", "power off");
        }

        if (powerStatusText == null && readingPanelRoot != null)
        {
            TMP_Text template = theveninVoltageText != null ? theveninVoltageText : nortonCurrentText;
            powerStatusText = CreateStatusText("Power Status Text", template, new Vector2(0f, 62f));
        }
    }

    private static Canvas FindCanvasByName(string targetName)
    {
        Canvas[] canvases = FindObjectsByType<Canvas>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        for (int i = 0; i < canvases.Length; i++)
        {
            if (canvases[i].name == targetName)
            {
                return canvases[i];
            }
        }

        return null;
    }

    private TMP_Text FindText(TMP_Text[] texts, params string[] patterns)
    {
        for (int i = 0; i < texts.Length; i++)
        {
            TMP_Text text = texts[i];
            if (readingPanelRoot != null && !text.transform.IsChildOf(readingPanelRoot.transform))
            {
                continue;
            }

            string candidate = (text.name + " " + text.text).ToLowerInvariant();
            for (int j = 0; j < patterns.Length; j++)
            {
                if (candidate.Contains(patterns[j]))
                {
                    return text;
                }
            }
        }

        return null;
    }

    private TMP_Text CreateStatusText(string objectName, TMP_Text template, Vector2 anchoredPosition)
    {
        GameObject statusObject = new GameObject(objectName, typeof(RectTransform));
        statusObject.transform.SetParent(readingPanelRoot.transform, false);

        RectTransform rectTransform = statusObject.GetComponent<RectTransform>();
        rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        rectTransform.pivot = new Vector2(0.5f, 0.5f);
        rectTransform.sizeDelta = new Vector2(340f, 46f);
        rectTransform.anchoredPosition = anchoredPosition;

        TMP_Text status = statusObject.AddComponent<TextMeshProUGUI>();
        status.raycastTarget = false;

        if (template != null)
        {
            status.font = template.font;
            status.fontSharedMaterial = template.fontSharedMaterial;
            status.fontSize = template.fontSize;
            status.color = template.color;
            status.alignment = template.alignment;
        }
        else
        {
            status.fontSize = 30f;
            status.color = Color.white;
            status.alignment = TextAlignmentOptions.Center;
        }

        return status;
    }
}
