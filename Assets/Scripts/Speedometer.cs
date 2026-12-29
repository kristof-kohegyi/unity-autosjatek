using TMPro;
using UnityEngine;

public class Speedometer : MonoBehaviour
{
    public Rigidbody target;
    public float maxSpeed = 200f, minSpeedArrowAngle = 220f, maxSpeedArrowAngle = -40f;
    public TMP_Text speedLabel;
    public RectTransform arrow;

    private void Update()
    {
        if (!target) return;
        float speed = target.velocity.magnitude * 3.6f;
        if (speedLabel) speedLabel.SetText("{0:0} km/h", speed);
        if (arrow) arrow.localEulerAngles = Vector3.forward * Mathf.Lerp(
            minSpeedArrowAngle, maxSpeedArrowAngle, speed / Mathf.Max(1f, maxSpeed));
    }
}
