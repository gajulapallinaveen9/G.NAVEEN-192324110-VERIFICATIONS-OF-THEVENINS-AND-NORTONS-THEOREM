using System.Collections.Generic;
using UnityEngine;

public class FinalCircuitOutput : MonoBehaviour
{
    private const string RootName = "Final Output - Connected Circuit";
    private static readonly Color Red = new Color(1f, 0.02f, 0.02f, 1f);
    private static readonly Color Black = new Color(0.01f, 0.01f, 0.01f, 1f);
    private static readonly Color Blue = new Color(0.02f, 0.2f, 1f, 1f);

    private readonly List<WireLink> links = new List<WireLink>();

    private class WireLink
    {
        public Transform Start;
        public Transform End;
        public LineRenderer Line;
        public float Lift;
    }

    public static void CreateForResult()
    {
        GameObject oldRoot = GameObject.Find(RootName);
        if (oldRoot != null)
        {
            Destroy(oldRoot);
        }

        GameObject root = new GameObject(RootName);
        root.AddComponent<FinalCircuitOutput>().Build();
    }

    private void Build()
    {
        Material wireMaterial = new Material(Shader.Find("Sprites/Default"));

        AddWire("Power (+) to Ammeter A+", "+", "A+", Red, wireMaterial, 0.18f);
        AddWire("Ammeter A- to R1_T1", "A-", "R1_T1", Red, wireMaterial, 0.16f);
        AddWire("R1_T2 to R2_T1 jumper", "R1_T2", "R2_T1", Blue, wireMaterial, 0.10f);
        AddWire("R2_T2 to Load RL_T1", "R2_T2", "RL_T1", Red, wireMaterial, 0.12f);
        AddWire("Load RL_T2 to Power (-)", "RL_T2", "-", Black, wireMaterial, 0.16f);
        AddWire("Voltmeter V+ to Load RL_T1", "v+", "RL_T1", Red, wireMaterial, 0.24f);
        AddWire("Voltmeter V- to Load RL_T2", "v-", "RL_T2", Black, wireMaterial, 0.22f);

        AddReading("Power Supply: 12.0 V", "+", new Vector3(0.12f, 0.18f, 0f), Red);
        AddReading("Ammeter: 4.00 mA", "A+", new Vector3(0.08f, 0.16f, 0f), Red);
        AddReading("Voltmeter: 4.00 V", "v+", new Vector3(0.1f, 0.2f, 0f), Blue);
        AddReading("Load Voltage = 4.00 V", "RL_T1", new Vector3(0f, 0.22f, 0f), Color.white);
        AddReading("R1 = 1 k ohm   R2 = 1 k ohm   RL = 1 k ohm", "R1_T2", new Vector3(0f, 0.18f, 0f), Color.white);
    }

    private void LateUpdate()
    {
        foreach (WireLink link in links)
        {
            if (link.Start == null || link.End == null || link.Line == null)
            {
                continue;
            }

            Vector3 start = link.Start.position;
            Vector3 end = link.End.position;
            Vector3 mid = (start + end) * 0.5f + Vector3.up * link.Lift;

            link.Line.SetPosition(0, start);
            link.Line.SetPosition(1, mid);
            link.Line.SetPosition(2, end);
        }
    }

    private void AddWire(string label, string startName, string endName, Color color, Material material, float lift)
    {
        Transform start = FindTerminal(startName);
        Transform end = FindTerminal(endName);
        if (start == null || end == null)
        {
            Debug.LogWarning("Final circuit wire skipped: " + label);
            return;
        }

        GameObject wireObject = new GameObject("Wire - " + label);
        wireObject.transform.SetParent(transform, false);

        LineRenderer line = wireObject.AddComponent<LineRenderer>();
        line.useWorldSpace = true;
        line.positionCount = 3;
        line.startWidth = 0.026f;
        line.endWidth = 0.026f;
        line.numCornerVertices = 8;
        line.numCapVertices = 8;
        line.material = material;
        line.startColor = color;
        line.endColor = color;

        links.Add(new WireLink
        {
            Start = start,
            End = end,
            Line = line,
            Lift = lift
        });
    }

    private void AddReading(string text, string terminalName, Vector3 offset, Color color)
    {
        Transform terminal = FindTerminal(terminalName);
        if (terminal == null)
        {
            return;
        }

        GameObject label = new GameObject("Reading - " + text);
        label.transform.SetParent(transform, false);
        label.transform.position = terminal.position + offset;
        label.transform.rotation = Quaternion.Euler(65f, 0f, 0f);

        TextMesh mesh = label.AddComponent<TextMesh>();
        mesh.text = text;
        mesh.characterSize = 0.065f;
        mesh.fontSize = 42;
        mesh.anchor = TextAnchor.MiddleCenter;
        mesh.alignment = TextAlignment.Center;
        mesh.color = color;
    }

    private Transform FindTerminal(string terminalName)
    {
        GameObject found = GameObject.Find(terminalName);
        return found != null ? found.transform : null;
    }
}
