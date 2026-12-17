using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[DisallowMultipleComponent]
[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(XRGrabInteractable))]
public class WireController : MonoBehaviour
{
    [Header("Snap Settings")]
    [SerializeField] private bool snapOnRelease = true;

    private readonly HashSet<Collider> invalidContacts = new HashSet<Collider>();

    private Rigidbody rb;
    private Collider wireCollider;
    private XRGrabInteractable grabInteractable;
    private TerminalClick currentCandidate;
    private TerminalClick connectedTerminal;
    private Transform originalParent;

    public TerminalClick ConnectedTerminal => connectedTerminal;
    public bool IsConnected => connectedTerminal != null;

    private void Awake()
    {
        originalParent = transform.parent;

        rb = GetComponent<Rigidbody>();
        wireCollider = GetComponent<Collider>();
        grabInteractable = GetComponent<XRGrabInteractable>();

        ConfigureRigidbody();
        ConfigureCollider();
        ConfigureGrabInteractable();
    }

    private void OnEnable()
    {
        if (grabInteractable != null)
        {
            grabInteractable.selectEntered.AddListener(OnGrabbed);
            grabInteractable.selectExited.AddListener(OnReleased);
        }
    }

    private void OnDisable()
    {
        if (grabInteractable != null)
        {
            grabInteractable.selectEntered.RemoveListener(OnGrabbed);
            grabInteractable.selectExited.RemoveListener(OnReleased);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        ProcessContact(other);
    }

    private void OnTriggerStay(Collider other)
    {
        ProcessContact(other);
    }

    private void OnTriggerExit(Collider other)
    {
        if (other == null)
        {
            return;
        }

        invalidContacts.Remove(other);

        TerminalClick terminal = ResolveTaggedTerminal(other);
        if (terminal != null && terminal == currentCandidate && terminal != connectedTerminal)
        {
            currentCandidate = null;
        }
    }

    private void OnGrabbed(SelectEnterEventArgs args)
    {
        invalidContacts.Clear();
        Unsnap();
    }

    private void OnReleased(SelectExitEventArgs args)
    {
        if (!snapOnRelease)
        {
            return;
        }

        if (TrySnapToCandidate())
        {
            return;
        }

        if (invalidContacts.Count > 0)
        {
            Debug.Log("Invalid Connection");
        }
    }

    public bool TrySnapToCandidate()
    {
        if (currentCandidate == null || !currentCandidate.CanAccept(this))
        {
            return false;
        }

        SnapToTerminal(currentCandidate);
        Debug.Log("Wire Connected");
        return true;
    }

    public void SnapToTerminal(TerminalClick terminal)
    {
        if (terminal == null || !terminal.CanAccept(this))
        {
            return;
        }

        if (connectedTerminal != null && connectedTerminal != terminal)
        {
            connectedTerminal.UnregisterWire(this);
        }

        connectedTerminal = terminal;
        connectedTerminal.RegisterWire(this);

        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;

        Transform target = connectedTerminal.SnapAnchor;
        transform.SetParent(target, true);
        transform.position = target.position;

        if (connectedTerminal.KeepSnapRotation)
        {
            transform.rotation = target.rotation;
        }

        currentCandidate = connectedTerminal;
        invalidContacts.Clear();
    }

    public void Unsnap()
    {
        if (connectedTerminal != null)
        {
            connectedTerminal.UnregisterWire(this);
            connectedTerminal = null;
        }

        transform.SetParent(originalParent, true);
        rb.isKinematic = false;
        currentCandidate = null;
    }

    private void ProcessContact(Collider other)
    {
        if (other == null)
        {
            return;
        }

        TerminalClick terminal = ResolveTaggedTerminal(other);
        if (terminal != null)
        {
            if (terminal.CanAccept(this))
            {
                currentCandidate = terminal;
            }

            invalidContacts.Remove(other);
            return;
        }

        if (invalidContacts.Add(other))
        {
            Debug.Log("Invalid Connection");
        }
    }

    private TerminalClick ResolveTaggedTerminal(Collider other)
    {
        if (other == null)
        {
            return null;
        }

        Transform current = other.transform;
        while (current != null)
        {
            if (current.CompareTag("Terminal"))
            {
                return EnsureTerminalComponent(current.gameObject);
            }

            current = current.parent;
        }

        return null;
    }

    private TerminalClick EnsureTerminalComponent(GameObject terminalObject)
    {
        if (terminalObject == null)
        {
            return null;
        }

        TerminalClick terminal = terminalObject.GetComponent<TerminalClick>();
        if (terminal == null)
        {
            terminal = terminalObject.AddComponent<TerminalClick>();
        }

        return terminal;
    }

    private void ConfigureRigidbody()
    {
        if (rb == null)
        {
            return;
        }

        rb.useGravity = false;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.isKinematic = false;
    }

    private void ConfigureCollider()
    {
        if (wireCollider == null)
        {
            return;
        }

        wireCollider.enabled = true;
    }

    private void ConfigureGrabInteractable()
    {
        if (grabInteractable == null)
        {
            return;
        }

        if (grabInteractable.colliders.Count == 0 && wireCollider != null)
        {
            grabInteractable.colliders.Add(wireCollider);
        }

        grabInteractable.movementType = XRBaseInteractable.MovementType.Kinematic;
        grabInteractable.throwOnDetach = false;
        grabInteractable.trackPosition = true;
        grabInteractable.trackRotation = true;
    }
}