using UnityEngine;

public sealed class ThirdPersonCamera : MonoBehaviour
{
    [SerializeField] private float distance = 7f;
    [SerializeField] private float height = 2.4f;
    [SerializeField] private float lookSensitivity = 0.12f;
    [SerializeField] private float followSharpness = 12f;
    [SerializeField] private float minPitch = -15f;
    [SerializeField] private float maxPitch = 65f;

    private Transform target;
    private float yaw;
    private float pitch = 18f;

    public Transform AimTransform => transform;

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
        if (target) yaw = target.eulerAngles.y;
    }

    public void AddLookInput(Vector2 delta)
    {
        yaw += delta.x * lookSensitivity;
        pitch = Mathf.Clamp(pitch - delta.y * lookSensitivity, minPitch, maxPitch);
    }

    private void LateUpdate()
    {
        if (!target) return;

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 focus = target.position + Vector3.up * height;
        Vector3 desired = focus - rotation * Vector3.forward * distance;

        if (Physics.Linecast(focus, desired, out RaycastHit hit, ~0, QueryTriggerInteraction.Ignore))
            desired = hit.point + hit.normal * 0.2f;

        float blend = 1f - Mathf.Exp(-followSharpness * Time.deltaTime);
        transform.position = Vector3.Lerp(transform.position, desired, blend);
        transform.rotation = Quaternion.Slerp(transform.rotation, rotation, blend);
    }
}
