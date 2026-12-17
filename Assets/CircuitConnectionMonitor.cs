using System;
using UnityEngine;

[DisallowMultipleComponent]
public class CircuitConnectionMonitor : MonoBehaviour
{
    [Header("Required Terminals")]
    [SerializeField] private GameObject[] requiredTerminalObjects;

    [Header("Refresh")]
    [SerializeField] private bool checkEveryFrame = true;

    private bool isCircuitConnected;

    public bool IsCircuitConnected => isCircuitConnected;

    public event Action<bool> ConnectionStateChanged;

    private void Start()
    {
        RefreshConnectionState(true);
    }

    private void Update()
    {
        if (checkEveryFrame)
        {
            RefreshConnectionState();
        }
    }

    public void RefreshConnectionState(bool force = false)
    {
        bool nextState = EvaluateConnectionState();
        if (!force && nextState == isCircuitConnected)
        {
            return;
        }

        isCircuitConnected = nextState;
        ConnectionStateChanged?.Invoke(isCircuitConnected);
    }

    private bool EvaluateConnectionState()
    {
        if (requiredTerminalObjects == null || requiredTerminalObjects.Length == 0)
        {
            return false;
        }

        for (int i = 0; i < requiredTerminalObjects.Length; i++)
        {
            TerminalClick terminal = ResolveTerminal(requiredTerminalObjects[i]);
            if (terminal == null || !terminal.IsOccupied)
            {
                return false;
            }
        }

        return true;
    }

    private TerminalClick ResolveTerminal(GameObject terminalObject)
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
}
