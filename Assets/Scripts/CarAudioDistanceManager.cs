using UnityEngine;

public class CarAudioDistanceManager : MonoBehaviour
{
    public Transform playerCar;
    public float maxHearingDistance = 15f;
    public float minHearingDistance = 10f;

    public float VolumeAt(Vector3 position)
    {
        if (!playerCar) return 0f;
        float distance = Vector3.Distance(position, playerCar.position);
        return Mathf.InverseLerp(maxHearingDistance, minHearingDistance, distance);
    }
}
