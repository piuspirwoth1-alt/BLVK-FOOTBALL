using UnityEngine;

public class BLVKCameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0f, 9f, -12f);
    [SerializeField] private float smoothSpeed = 6f;
    [SerializeField] private bool broadcastMode;

    public void SetTarget(Transform newTarget) => target = newTarget;
    public void SetBroadcastMode(bool enabled) => broadcastMode = enabled;

    private void LateUpdate()
    {
        if (target == null) return;
        Vector3 desired = broadcastMode
            ? target.position + new Vector3(12f, 8f, -8f)
            : target.position + offset;
        transform.position = Vector3.Lerp(transform.position, desired, smoothSpeed * Time.deltaTime);
        Vector3 lookPoint = target.position + Vector3.up * 1.2f;
        transform.rotation = Quaternion.Slerp(transform.rotation,
            Quaternion.LookRotation(lookPoint - transform.position), smoothSpeed * Time.deltaTime);
    }
}