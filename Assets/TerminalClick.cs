using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Collider))]
public class TerminalClick : MonoBehaviour
{
    [Header("Snap Point")]
    [SerializeField] private Transform snapAnchor;
    [SerializeField] private Collider terminalTrigger;
    [SerializeField] private bool keepSnapRotation = true;

    private WireController connectedWire;

    public Transform SnapAnchor => snapAnchor != null ? snapAnchor : transform;
    public bool KeepSnapRotation => keepSnapRotation;
    public bool IsOccupied => connectedWire != null;

    public bool CanAccept(WireController wire)
    {
        return wire != null && (connectedWire == null || connectedWire == wire);
    }

    public void RegisterWire(WireController wire)
    {
        if (wire == null)
        {
            return;
        }

        connectedWire = wire;
    }

    public void UnregisterWire(WireController wire)
    {
        if (wire == null || connectedWire != wire)
        {
            return;
        }

        connectedWire = null;
    }

    private void Reset()
    {
        AutoAssignReferences();
    }

    private void OnValidate()
    {
        AutoAssignReferences();
    }

    private void AutoAssignReferences()
    {
        if (snapAnchor == null)
        {
            snapAnchor = transform;
        }

        if (terminalTrigger == null)
        {
            terminalTrigger = GetComponent<Collider>();
        }

        if (terminalTrigger != null)
        {
            terminalTrigger.isTrigger = true;
        }
    }
}
