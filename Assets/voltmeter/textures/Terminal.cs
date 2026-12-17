using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[DefaultExecutionOrder(-10000)]
[RequireComponent(typeof(Collider))]
public class Terminal : MonoBehaviour
{
    [Header("Terminal Name")]
    public string terminalName;

    private XRSimpleInteractable interactable;
    private Collider terminalCollider;

    private int lastSelectFrame = -1;

    private void Awake()
    {
        SetupTerminal();
    }

    private void OnEnable()
    {
        SetupTerminal();

        interactable.selectEntered.RemoveListener(OnSelectEntered);
        interactable.selectEntered.AddListener(OnSelectEntered);
    }

    private void OnDisable()
    {
        if (interactable != null)
        {
            interactable.selectEntered.RemoveListener(OnSelectEntered);
        }
    }

    // Mouse support for editor testing
    private void OnMouseDown()
    {
        SelectThisTerminal();
    }

    // XR Controller support
    private void OnSelectEntered(SelectEnterEventArgs args)
    {
        SelectThisTerminal();
    }

    void SelectThisTerminal()
    {
        // Prevent double select in same frame
        if (lastSelectFrame == Time.frameCount)
            return;

        lastSelectFrame = Time.frameCount;

        if (WireManager.Instance != null)
        {
            // FIXED:
            // Send Terminal instead of GameObject
            WireManager.Instance.SelectTerminal(this);

            Debug.Log("Selected Terminal : " + terminalName);
        }
        else
        {
            Debug.LogWarning("WireManager Instance Missing");
        }
    }

    void SetupTerminal()
    {
        // Ensure collider exists
        terminalCollider = GetComponent<Collider>();

        if (terminalCollider == null)
        {
            terminalCollider = gameObject.AddComponent<BoxCollider>();
        }

        terminalCollider.enabled = true;
        terminalCollider.isTrigger = true;

        // Ensure tag
        gameObject.tag = "Terminal";

        // Ensure XR interactable
        interactable = GetComponent<XRSimpleInteractable>();

        if (interactable == null)
        {
            interactable = gameObject.AddComponent<XRSimpleInteractable>();
        }

        // Add collider to interactable list
        if (!interactable.colliders.Contains(terminalCollider))
        {
            interactable.colliders.Add(terminalCollider);
        }
    }
}