using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using TMPro;

[DisallowMultipleComponent]
public class PowerSwitch : MonoBehaviour
{
    [SerializeField] private bool startPoweredOn;
    [SerializeField] private GameObject[] activateWhenOn;
    [SerializeField] private Behaviour[] enableBehavioursWhenOn;
    [SerializeField] private Transform switchHandle;
    [SerializeField] private Vector3 offLocalEulerAngles;
    [SerializeField] private Vector3 onLocalEulerAngles = new Vector3(-25f, 0f, 0f);
    [SerializeField] private TMP_Text powerStateLabel;
    [SerializeField] private Graphic powerStateGraphic;
    [SerializeField] private Color powerOnColor = new Color(0.12f, 0.70f, 0.32f, 1f);
    [SerializeField] private Color powerOffColor = new Color(0.75f, 0.18f, 0.18f, 1f);

    private XRSimpleInteractable xrInteractable;
    private Button uiButton;
    private Collider switchCollider;

    public bool powerON { get; private set; }
    public event Action<bool> PowerStateChanged;

    private void Awake()
    {
        EnsureXRSetup();
        uiButton = GetComponent<Button>();
        AutoResolveVisuals();
    }

    private void OnEnable()
    {
        if (xrInteractable != null)
        {
            xrInteractable.selectEntered.RemoveListener(OnXRSelected);
            xrInteractable.selectEntered.AddListener(OnXRSelected);
        }

        if (uiButton != null)
        {
            uiButton.onClick.RemoveListener(TogglePower);
            uiButton.onClick.AddListener(TogglePower);
        }
    }

    private void Start() => ApplyPowerState(startPoweredOn, true);

    private void OnDisable()
    {
        if (xrInteractable != null) xrInteractable.selectEntered.RemoveListener(OnXRSelected);
        if (uiButton != null) uiButton.onClick.RemoveListener(TogglePower);
    }

    public void TogglePower() => ApplyPowerState(!powerON);
    public void SetPower(bool isOn) => ApplyPowerState(isOn);
    private void OnXRSelected(SelectEnterEventArgs args) => TogglePower();

    private void ApplyPowerState(bool isOn, bool force = false)
    {
        if (!force && powerON == isOn) return;
        powerON = isOn;

        if (activateWhenOn != null)
            foreach (GameObject target in activateWhenOn)
                if (target != null) target.SetActive(powerON);

        if (enableBehavioursWhenOn != null)
            foreach (Behaviour behaviour in enableBehavioursWhenOn)
                if (behaviour != null) behaviour.enabled = powerON;

        AutoResolveVisuals();
        if (switchHandle != null) switchHandle.localEulerAngles = powerON ? onLocalEulerAngles : offLocalEulerAngles;
        if (powerStateLabel != null) powerStateLabel.text = powerON ? "POWER ON" : "POWER OFF";
        if (powerStateGraphic != null) powerStateGraphic.color = powerON ? powerOnColor : powerOffColor;
        PowerStateChanged?.Invoke(powerON);
    }

    private void EnsureXRSetup()
    {
        switchCollider = GetComponent<Collider>();
        if (switchCollider == null) switchCollider = gameObject.AddComponent<BoxCollider>();

        xrInteractable = GetComponent<XRSimpleInteractable>();
        if (xrInteractable == null) xrInteractable = gameObject.AddComponent<XRSimpleInteractable>();
        if (!xrInteractable.colliders.Contains(switchCollider)) xrInteractable.colliders.Add(switchCollider);
    }

    private void AutoResolveVisuals()
    {
        if (powerStateGraphic == null)
            powerStateGraphic = uiButton != null ? uiButton.targetGraphic : GetComponent<Graphic>();
    }
}
