using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class RepositionCar : MonoBehaviour
{
    public float resetTime = 3f, stablePositionMemory = 5f;
    public float brakingZoneResetTime = 3f, brakingZoneForwardOffset = 5f;
    public bool InBrakingZone { get; set; }
    private Rigidbody body;
    private WheelCollider[] wheels;
    private readonly Queue<(float time, Pose pose)> history = new Queue<(float, Pose)>();
    private Pose safePose;
    private float nextSample, stuckTime, cooldown;
    private bool moved;

    private void Start()
    {
        body = GetComponent<Rigidbody>();
        wheels = GetComponentsInChildren<WheelCollider>();
        safePose = new Pose(body.position, body.rotation);
    }

    private void FixedUpdate()
    {
        if (!GameManager.Racing) return;
        float now = Time.fixedTime;
        bool tipped = Vector3.Dot(transform.up, Vector3.up) < 0.45f;
        bool stationary = body.velocity.sqrMagnitude < 0.25f && body.angularVelocity.sqrMagnitude < 0.25f;
        if (body.velocity.sqrMagnitude > 1f) moved = true;
        if (!tipped && !stationary && now >= nextSample) SavePosition(now);
        if (now < cooldown || (!tipped && (!moved || !stationary)))
        {
            stuckTime = 0f;
            return;
        }
        stuckTime += Time.fixedDeltaTime;
        if (stuckTime >= (InBrakingZone && !tipped ? brakingZoneResetTime : resetTime)) Recover(tipped);
    }

    private void SavePosition(float now)
    {
        nextSample = now + 0.15f;
        int grounded = 0;
        foreach (WheelCollider wheel in wheels) if (wheel.isGrounded) grounded++;
        if (grounded < 3 || transform.up.y < 0.85f) return;
        history.Enqueue((now, new Pose(body.position, body.rotation)));
        while (history.Count > 1 && now - history.Peek().time > stablePositionMemory) history.Dequeue();
        safePose = history.Peek().pose;
    }

    private void Recover(bool tipped)
    {
        Pose destination = safePose;
        if (!tipped && InBrakingZone)
        {
            Vector3 ahead = body.position + transform.forward * brakingZoneForwardOffset;
            if (Physics.Raycast(ahead + Vector3.up * 3f, Vector3.down, out var hit, 6f, ~0, QueryTriggerInteraction.Ignore)
                && !hit.rigidbody && hit.normal.y > 0.8f)
                destination = new Pose(hit.point, body.rotation);
        }
        body.velocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
        body.position = destination.position + Vector3.up * 1.5f;
        body.rotation = Quaternion.LookRotation(Vector3.ProjectOnPlane(destination.forward, Vector3.up));
        foreach (WheelCollider wheel in wheels)
        {
            wheel.brakeTorque = 0f;
            wheel.motorTorque = 0f;
        }
        history.Clear();
        stuckTime = 0f;
        cooldown = Time.fixedTime + 1.5f;
        moved = false;
        InBrakingZone = false;
        if (TryGetComponent<OpponentCarController>(out var ai)) ai.isBraking = false;
    }
}
