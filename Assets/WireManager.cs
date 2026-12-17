using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class WireManager : MonoBehaviour
{
    public static WireManager Instance { get; private set; }

    public string nodeID;

    private static Transform firstSelectedTerminal;
    private static string firstSelectedName;
    private static Transform lastSelectedTerminal;
    private static int lastSelectedFrame = -1;

    private XRSimpleInteractable interactable;
    private Collider terminalCollider;
    private bool isManagerOnly;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void CreateManager()
    {
        if (Instance != null)
            return;

        GameObject managerObject = new GameObject("WireManager");
        DontDestroyOnLoad(managerObject);
        managerObject.AddComponent<WireManager>();
    }

    private void Awake()
    {
        if (Instance == null || gameObject.name == "WireManager")
            Instance = this;

        isManagerOnly = gameObject.name == "WireManager";
        if (isManagerOnly)
            return;

        if (string.IsNullOrEmpty(nodeID))
            nodeID = gameObject.name;

        SetupForVRSelection();
    }

    private void OnEnable()
    {
        if (isManagerOnly)
            return;

        SetupForVRSelection();
        interactable.selectEntered.RemoveListener(OnSelected);
        interactable.selectEntered.AddListener(OnSelected);
    }

    private void OnDisable()
    {
        if (interactable != null)
            interactable.selectEntered.RemoveListener(OnSelected);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;

        if (interactable != null)
            interactable.selectEntered.RemoveListener(OnSelected);
    }

    private void SetupForVRSelection()
    {
        terminalCollider = GetComponent<Collider>();
        if (terminalCollider == null)
            terminalCollider = gameObject.AddComponent<BoxCollider>();

        terminalCollider.enabled = true;
        terminalCollider.isTrigger = false;

        interactable = GetComponent<XRSimpleInteractable>();

        if (interactable == null)
            interactable = gameObject.AddComponent<XRSimpleInteractable>();

        if (!interactable.colliders.Contains(terminalCollider))
            interactable.colliders.Add(terminalCollider);
    }

    public void SelectTerminal(Terminal terminal)
    {
        if (terminal == null)
            return;

        SelectTerminalObject(terminal.transform, terminal.terminalName);
    }

    private void OnSelected(SelectEnterEventArgs args)
    {
        SelectTerminalObject(transform, nodeID);
    }

    private void OnMouseDown()
    {
        if (!isManagerOnly)
            SelectTerminalObject(transform, nodeID);
    }

    private void SelectTerminalObject(Transform selectedTerminal, string selectedName)
    {
        if (selectedTerminal == null)
            return;

        if (lastSelectedFrame == Time.frameCount && lastSelectedTerminal == selectedTerminal)
            return;

        lastSelectedFrame = Time.frameCount;
        lastSelectedTerminal = selectedTerminal;

        if (string.IsNullOrEmpty(selectedName))
            selectedName = selectedTerminal.name;

        Debug.Log("Selected terminal : " + selectedName);

        if (firstSelectedTerminal == null)
        {
            firstSelectedTerminal = selectedTerminal;
            firstSelectedName = selectedName;
            Debug.Log("First terminal selected : " + firstSelectedName);
            return;
        }

        if (firstSelectedTerminal == selectedTerminal)
        {
            Debug.Log("Select a different terminal to create a wire.");
            return;
        }

        Debug.Log("Connecting " + firstSelectedName + " to " + selectedName);

        CreateWire(
            firstSelectedTerminal.position,
            selectedTerminal.position
        );

        firstSelectedTerminal = null;
        firstSelectedName = null;
    }

    // -----------------------------------
    // Create Wire
    // -----------------------------------
    private void CreateWire(Vector3 start, Vector3 end)
    {
        GameObject wire = new GameObject("Wire");

        LineRenderer lr = wire.AddComponent<LineRenderer>();

        // Positions
        lr.positionCount = 2;
        lr.SetPosition(0, start);
        lr.SetPosition(1, end);

        // Thickness
        lr.startWidth = 0.02f;
        lr.endWidth = 0.02f;

        // Material
        lr.material = new Material(Shader.Find("Sprites/Default"));

        // Color
        lr.startColor = Color.red;
        lr.endColor = Color.red;

        // World Space
        lr.useWorldSpace = true;
    }
}