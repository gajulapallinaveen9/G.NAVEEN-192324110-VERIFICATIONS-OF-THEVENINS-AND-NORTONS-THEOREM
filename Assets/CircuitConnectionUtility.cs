using System;
using System.Collections.Generic;
using UnityEngine;

public static class CircuitConnectionUtility
{
    private const float WireEndpointMatchDistance = 0.18f;
    private static readonly string[] RequiredTerminalNames =
    {
        "+",
        "-",
        "A+",
        "A-",
        "R1_T1",
        "R1_T2",
        "R2_T1",
        "R2_T2",
        "RL_T1",
        "RL_T2",
        "v+",
        "v-"
    };

    public static bool IsCircuitConnected(CircuitConnectionMonitor monitor = null)
    {
        if (monitor != null)
        {
            monitor.RefreshConnectionState();
            if (monitor.IsCircuitConnected)
            {
                return true;
            }
        }

        return HasRequiredWireConnections();
    }

    public static bool HasRequiredWireConnections()
    {
        HashSet<string> connectedTerminalNames = new HashSet<string>(System.StringComparer.OrdinalIgnoreCase);

        TerminalClick[] socketTerminals = UnityEngine.Object.FindObjectsByType<TerminalClick>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        for (int i = 0; i < socketTerminals.Length; i++)
        {
            TerminalClick terminalClick = socketTerminals[i];
            if (terminalClick == null || !terminalClick.IsOccupied)
            {
                continue;
            }

            AddTerminalName(connectedTerminalNames, terminalClick.gameObject.name);

            Terminal terminal = terminalClick.GetComponent<Terminal>();
            if (terminal != null)
            {
                AddTerminalName(connectedTerminalNames, terminal.terminalName);
            }

            WireManager wireManager = terminalClick.GetComponent<WireManager>();
            if (wireManager != null)
            {
                AddTerminalName(connectedTerminalNames, wireManager.nodeID);
            }
        }

        WireController[] wires = UnityEngine.Object.FindObjectsByType<WireController>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        for (int i = 0; i < wires.Length; i++)
        {
            WireController wire = wires[i];
            if (wire == null || !wire.IsConnected || wire.ConnectedTerminal == null)
            {
                continue;
            }

            AddTerminalName(connectedTerminalNames, wire.ConnectedTerminal.gameObject.name);

            Terminal terminal = wire.ConnectedTerminal.GetComponent<Terminal>();
            if (terminal != null)
            {
                AddTerminalName(connectedTerminalNames, terminal.terminalName);
            }
        }

        CollectConnectedTerminalNamesFromWireLines(connectedTerminalNames);

        if (connectedTerminalNames.Count == 0)
        {
            return false;
        }

        for (int i = 0; i < RequiredTerminalNames.Length; i++)
        {
            if (!connectedTerminalNames.Contains(RequiredTerminalNames[i]))
            {
                return false;
            }
        }

        return true;
    }

    private static void CollectConnectedTerminalNamesFromWireLines(HashSet<string> connectedTerminalNames)
    {
        LineRenderer[] lineRenderers = UnityEngine.Object.FindObjectsByType<LineRenderer>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        if (lineRenderers == null || lineRenderers.Length == 0)
        {
            return;
        }

        TerminalClick[] terminals = UnityEngine.Object.FindObjectsByType<TerminalClick>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        if (terminals == null || terminals.Length == 0)
        {
            return;
        }

        for (int i = 0; i < lineRenderers.Length; i++)
        {
            LineRenderer lineRenderer = lineRenderers[i];
            if (!IsWireLikeLineRenderer(lineRenderer))
            {
                continue;
            }

            int pointCount = lineRenderer.positionCount;
            if (pointCount < 2)
            {
                continue;
            }

            AddClosestTerminalName(connectedTerminalNames, terminals, GetLinePoint(lineRenderer, 0));
            AddClosestTerminalName(connectedTerminalNames, terminals, GetLinePoint(lineRenderer, pointCount - 1));
        }
    }

    private static bool IsWireLikeLineRenderer(LineRenderer lineRenderer)
    {
        if (lineRenderer == null)
        {
            return false;
        }

        string name = lineRenderer.gameObject.name;
        return !string.IsNullOrWhiteSpace(name) && name.IndexOf("wire", StringComparison.OrdinalIgnoreCase) >= 0;
    }

    private static Vector3 GetLinePoint(LineRenderer lineRenderer, int index)
    {
        Vector3 point = lineRenderer.GetPosition(index);
        return lineRenderer.useWorldSpace ? point : lineRenderer.transform.TransformPoint(point);
    }

    private static void AddClosestTerminalName(HashSet<string> connectedTerminalNames, TerminalClick[] terminals, Vector3 worldPosition)
    {
        TerminalClick closestTerminal = null;
        float closestDistance = WireEndpointMatchDistance;

        for (int i = 0; i < terminals.Length; i++)
        {
            TerminalClick terminal = terminals[i];
            if (terminal == null)
            {
                continue;
            }

            Transform snapAnchor = terminal.SnapAnchor;
            Vector3 terminalPosition = snapAnchor != null ? snapAnchor.position : terminal.transform.position;
            float distance = Vector3.Distance(terminalPosition, worldPosition);
            if (distance <= closestDistance)
            {
                closestDistance = distance;
                closestTerminal = terminal;
            }
        }

        if (closestTerminal == null)
        {
            return;
        }

        AddTerminalName(connectedTerminalNames, closestTerminal.gameObject.name);

        Terminal terminalComponent = closestTerminal.GetComponent<Terminal>();
        if (terminalComponent != null)
        {
            AddTerminalName(connectedTerminalNames, terminalComponent.terminalName);
        }

        WireManager wireManager = closestTerminal.GetComponent<WireManager>();
        if (wireManager != null)
        {
            AddTerminalName(connectedTerminalNames, wireManager.nodeID);
        }
    }

    private static void AddTerminalName(HashSet<string> connectedTerminalNames, string terminalName)
    {
        if (string.IsNullOrWhiteSpace(terminalName))
        {
            return;
        }

        connectedTerminalNames.Add(terminalName.Trim());
    }
}


