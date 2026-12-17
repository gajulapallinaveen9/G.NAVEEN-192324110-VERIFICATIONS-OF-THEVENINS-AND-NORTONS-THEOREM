using UnityEngine;

[DisallowMultipleComponent]
public class VRCanvasFollower : MonoBehaviour
{
    [SerializeField] private float distance = 0.85f;
    [SerializeField] private float heightOffset = -0.05f;
    [SerializeField] private float followSpeed = 8f;

    private Transform targetCamera;

    private void LateUpdate()
    {
        if (targetCamera == null)
        {
            Camera mainCamera = Camera.main;
            if (mainCamera != null)
            {
                targetCamera = mainCamera.transform;
            }
        }

        if (targetCamera == null)
        {
            return;
        }

        Vector3 desiredPosition = targetCamera.position
            + targetCamera.forward * distance
            + targetCamera.up * heightOffset;

        transform.position = Vector3.Lerp(transform.position, desiredPosition, Time.unscaledDeltaTime * followSpeed);
        transform.rotation = Quaternion.Lerp(
            transform.rotation,
            Quaternion.LookRotation(targetCamera.forward, targetCamera.up),
            Time.unscaledDeltaTime * followSpeed);
    }
}
