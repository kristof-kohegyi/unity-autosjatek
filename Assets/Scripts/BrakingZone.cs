using UnityEngine;

public class BrakingZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other) => SetBraking(other, true);
    private void OnTriggerExit(Collider other) => SetBraking(other, false);

    private void SetBraking(Collider other, bool value)
    {
        if (!other.attachedRigidbody) return;
        if (other.attachedRigidbody.TryGetComponent<OpponentCarController>(out var car)) car.isBraking = value;
        if (other.attachedRigidbody.TryGetComponent<RepositionCar>(out var recovery)) recovery.InBrakingZone = value;
    }
}
