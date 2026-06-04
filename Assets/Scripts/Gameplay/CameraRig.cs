using UnityEngine;

public class CameraRig : MonoBehaviour
{
    public Transform target;
    public float smoothTime     = 0.15f;
    public float height         = 5f;
    public float distance       = 8f;

    private Vector3 _vel;

    void LateUpdate()
    {
        if (!target) return;

        // Позиция: позади машины в мировом пространстве
        // Горизонтальное направление — из forward машины
        Vector3 flatForward = new Vector3(
            target.forward.x, 0f, target.forward.z).normalized;

        // Если машина едет почти вертикально — fallback
        if (flatForward.magnitude < 0.1f)
            flatForward = new Vector3(target.up.x, 0f, target.up.z).normalized;

        Vector3 desired = target.position
                        - flatForward * distance
                        + Vector3.up  * height;

        // Raycast: не проваливаться в меш
        Vector3 toTarget = target.position - desired;
        if (Physics.Raycast(desired, toTarget.normalized,
                            out RaycastHit hit, toTarget.magnitude))
            desired = hit.point - toTarget.normalized * 0.5f;

        transform.position = Vector3.SmoothDamp(
            transform.position, desired, ref _vel, smoothTime);

        transform.LookAt(target.position + Vector3.up * 0.5f);
    }

    public void InvertSmooth(float _) { } // заглушка для TunnelPortal
}