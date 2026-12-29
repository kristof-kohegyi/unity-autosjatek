using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform player;
    public Vector3 Offset;
    public float speed = 5f;
    private Vector3 heading;

    private void Start()
    {
        if (!player) return;
        heading = player.forward;
        Follow(1f);
    }

    private void LateUpdate()
    {
        if (player && GameManager.Racing) Follow(1f - Mathf.Exp(-speed * Time.deltaTime));
    }

    private void Follow(float blend)
    {
        Vector3 forward = Vector3.ProjectOnPlane(player.forward, Vector3.up);
        if (forward.sqrMagnitude > 0.1f) heading = Vector3.Slerp(heading, forward.normalized, blend);
        Vector3 target = player.position + Quaternion.LookRotation(heading) * Offset - heading * 5f;
        transform.position = Vector3.Lerp(transform.position, target, blend);
        transform.LookAt(player.position + Vector3.up * 0.6f);
    }
}
