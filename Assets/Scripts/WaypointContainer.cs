using System.Collections.Generic;
using UnityEngine;

public class WaypointContainer : MonoBehaviour
{
    public List<Transform> waypoints = new List<Transform>();

    private void Awake()
    {
        waypoints.Clear();
        foreach (Transform child in transform) waypoints.Add(child);
    }
}
