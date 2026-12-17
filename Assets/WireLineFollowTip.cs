using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class WireLineFollowTip : MonoBehaviour
{
    public Transform tip;
    [SerializeField] private Transform startPoint;

    private LineRenderer lineRenderer;

    private void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();

        if (startPoint == null)
        {
            startPoint = transform;
        }

        if (tip == null)
        {
            Transform foundTip = transform.Find("Wire Tip");
            if (foundTip != null)
            {
                tip = foundTip;
            }
        }

        if (tip != null && tip.GetComponent<WireController>() == null)
        {
            tip.gameObject.AddComponent<WireController>();
        }
    }

    private void LateUpdate()
    {
        if (lineRenderer == null || tip == null)
        {
            return;
        }

        if (lineRenderer.positionCount < 2)
        {
            lineRenderer.positionCount = 2;
        }

        lineRenderer.useWorldSpace = true;
        lineRenderer.SetPosition(0, startPoint != null ? startPoint.position : transform.position);
        lineRenderer.SetPosition(1, tip.position);
    }
}