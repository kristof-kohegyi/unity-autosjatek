using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class OpponentCarController : MonoBehaviour
{
    public List<Transform> waypoints;
    public float maxMotorTorque = 180f, maxSteerAngle = 30f, brakingForce = 700f, waypointRange = 2f;
    [Min(1f)] public float straightSpeed = 28f;
    [Min(1f)] public float cornerSpeed = 14f;
    [Range(-4f, 4f)] public float racingLine = 0f;
    [Range(0.5f, 1.5f)] public float passingTime = 1f;
    public GameObject smokePrefab;
    public WheelCollider frontLeftWheel, frontRightWheel, rearLeftWheel, rearRightWheel;
    public Transform frontLeftMesh, frontRightMesh, rearLeftMesh, rearRightMesh;
    private int index;
    private Rigidbody body;
    private WheelCollider[] wheels;
    private float steering;
    private Rigidbody[] competitors;
    private float lineOffset;
    private float passingLine;
    private float passingUntil;
    private const float TrackLimit = 4f;
    private const float Clearance = 3.2f;
    public bool isBraking { get; set; }

    private void Start()
    {
        body = GetComponent<Rigidbody>();
        if (waypoints == null || waypoints.Count < 2)
        {
            var route = FindObjectOfType<WaypointContainer>();
            if (route) waypoints = route.waypoints;
        }
        if (waypoints == null || waypoints.Count < 2 || waypoints.Exists(point => !point))
        {
            Debug.LogError($"Hiányos útvonal: {name}", this);
            enabled = false;
            return;
        }
        body.mass = 1000f;
        body.centerOfMass = new Vector3(0f, 0.2f, 0f);
        body.angularDrag = 0.6f;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        wheels = new[] { frontLeftWheel, frontRightWheel, rearLeftWheel, rearRightWheel };
        if (System.Array.Exists(wheels, wheel => !wheel || wheel.attachedRigidbody != body))
        {
            Debug.LogError($"Hibás kerékbekötés: {name}", this);
            enabled = false;
            return;
        }
        Transform[] models = { frontLeftMesh, frontRightMesh, rearLeftMesh, rearRightMesh };
        WheelHandler handler = GetComponent<WheelHandler>();
        if (!handler) handler = gameObject.AddComponent<WheelHandler>();
        handler.Configure(wheels, models, smokePrefab, false);
        competitors = System.Array.ConvertAll(FindObjectsOfType<LapCounter>(), car => car.GetComponent<Rigidbody>());
        lineOffset = racingLine;
    }

    private void FixedUpdate()
    {
        if (!GameManager.Racing) return;
        float speed = Vector3.ProjectOnPlane(body.velocity, Vector3.up).magnitude;
        Vector3 target = GetTarget(speed, out Vector3 direction, out float bend);
        float targetSpeed = isBraking ? cornerSpeed : Mathf.Lerp(straightSpeed, cornerSpeed, bend);
        Vector3 right = Vector3.Cross(Vector3.up, direction);
        float currentLine = Vector3.Dot(body.position - target, right);
        float desiredLine = GetPassingLine(direction, right, currentLine, speed, bend, ref targetSpeed);
        lineOffset = Mathf.MoveTowards(lineOffset, desiredLine, 3f * Time.fixedDeltaTime);
        float distance = Vector3.Dot(target - body.position, direction);
        Vector3 aim = direction * Mathf.Clamp(distance, 5f, 10f + speed * 0.6f) + right * (lineOffset - currentLine);
        Vector3 local = transform.InverseTransformDirection(aim);
        float angle = Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg;
        float limit = Mathf.Min(maxSteerAngle, Mathf.Lerp(35f, 12f, speed / 30f));
        steering = Mathf.MoveTowards(steering, Mathf.Clamp(angle, -limit, limit), 100f * Time.fixedDeltaTime);
        targetSpeed = Mathf.Min(targetSpeed, Mathf.Lerp(straightSpeed, cornerSpeed, Mathf.Abs(angle) / 35f));
        float error = targetSpeed - speed;
        float torque = maxMotorTorque * Mathf.Clamp01(error / 3f);
        float brake = brakingForce * Mathf.Clamp01(-error / 5f);
        for (int i = 0; i < wheels.Length; i++)
        {
            wheels[i].steerAngle = i < 2 ? steering : 0f;
            wheels[i].motorTorque = torque;
            wheels[i].brakeTorque = brake;
        }
    }

    private Vector3 GetTarget(float speed, out Vector3 direction, out float bend)
    {
        int previous = (index + waypoints.Count - 1) % waypoints.Count;
        Vector3 target = waypoints[index].position;
        Vector3 segment = Vector3.ProjectOnPlane(target - waypoints[previous].position, Vector3.up);
        Vector3 delta = Vector3.ProjectOnPlane(target - body.position, Vector3.up);
        float lookAhead = Mathf.Max(waypointRange, 5f + speed * 0.4f);
        if (delta.magnitude < lookAhead || Vector3.Dot(delta, segment) < 0f)
        {
            segment = waypoints[(index + 1) % waypoints.Count].position - target;
            index = (index + 1) % waypoints.Count;
            target = waypoints[index].position;
            delta = Vector3.ProjectOnPlane(target - body.position, Vector3.up);
        }
        direction = Vector3.ProjectOnPlane(segment, Vector3.up).normalized;
        Vector3 next = waypoints[(index + 1) % waypoints.Count].position - target;
        float turn = Vector3.Angle(direction, Vector3.ProjectOnPlane(next, Vector3.up));
        float approach = Mathf.InverseLerp(lookAhead + speed * 1.5f, lookAhead, delta.magnitude);
        bend = Mathf.InverseLerp(6f, 30f, turn) * approach;
        return target;
    }

    private float GetPassingLine(Vector3 direction, Vector3 right, float currentLine, float speed, float bend, ref float targetSpeed)
    {
        float desiredLine = Time.fixedTime < passingUntil ? passingLine : racingLine;
        float range = 6f + speed * passingTime;
        foreach (Rigidbody other in competitors)
        {
            if (!other || other == body) continue;
            Vector3 delta = other.position - body.position;
            float ahead = Vector3.Dot(delta, direction);
            float lateral = Vector3.Dot(delta, right);
            if (ahead < -4f || ahead > range) continue;
            float otherLine = currentLine + lateral;
            if (ahead < 5f && Mathf.Abs(otherLine - desiredLine) < Clearance)
                desiredLine = lineOffset;
            if (ahead <= 0f || Mathf.Abs(lateral) > Clearance) continue;
            float otherSpeed = Mathf.Max(0f, Vector3.Dot(other.velocity, direction));
            if (otherSpeed >= targetSpeed) continue;

            if (!isBraking && bend < 0.35f && Time.fixedTime >= passingUntil)
            {
                float side = lateral > 0f ? -1f : 1f;
                float candidate = otherLine + side * Clearance;
                if (Mathf.Abs(candidate) > TrackLimit) candidate -= 2f * side * Clearance;
                if (Mathf.Abs(candidate) <= TrackLimit && IsLineFree(direction, right, candidate - currentLine, range))
                {
                    passingLine = candidate;
                    passingUntil = Time.fixedTime + 3f;
                    desiredLine = passingLine;
                }
            }
            if (ahead < 5f + speed * 0.35f)
                targetSpeed = Mathf.Min(targetSpeed, otherSpeed + Mathf.Max(0f, ahead - 4f) * 0.5f);
        }
        return desiredLine;
    }

    private bool IsLineFree(Vector3 direction, Vector3 right, float offset, float range)
    {
        foreach (Rigidbody other in competitors)
        {
            if (!other || other == body) continue;
            Vector3 delta = other.position - body.position;
            float ahead = Vector3.Dot(delta, direction);
            if (ahead < -6f || ahead > range) continue;
            if (Mathf.Abs(Vector3.Dot(delta, right) - offset) < Clearance) return false;
        }
        return true;
    }
}
