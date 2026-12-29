using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class CarController : MonoBehaviour
{
    [System.Serializable]
    public class WheelColliders
    {
        public WheelCollider FRWheel, FLWheel, RRWheel, RLWheel;
    }

    [System.Serializable]
    public class WheelMeshes
    {
        public MeshRenderer FRWheel, FLWheel, RRWheel, RLWheel;
    }

    public WheelColliders colliders;
    public WheelMeshes wheelMeshes;
    public GameObject smokePrefab;
    public float motorPower = 1000f, brakePower = 3000f;
    public AnimationCurve steeringCurve;
    private Rigidbody body;
    private WheelCollider[] wheels;
    private float steering;

    private void Start()
    {
        body = GetComponent<Rigidbody>();
        body.mass = 1000f;
        body.centerOfMass = new Vector3(0f, 0.2f, -0.15f);
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.angularDrag = 0.6f;
        wheels = new[] { colliders.FLWheel, colliders.FRWheel, colliders.RLWheel, colliders.RRWheel };
        Transform[] models = { wheelMeshes.FLWheel.transform, wheelMeshes.FRWheel.transform,
            wheelMeshes.RLWheel.transform, wheelMeshes.RRWheel.transform };
        gameObject.AddComponent<WheelHandler>().Configure(wheels, models, smokePrefab, true);
    }

    private void FixedUpdate()
    {
        if (!GameManager.Racing) return;
        float speed = Vector3.Dot(body.velocity, transform.forward);
        float input = Input.GetAxisRaw("Vertical");
        bool braking = input * speed < -0.5f;
        float torque = braking ? 0f : input * motorPower;
        if (speed < -9f && torque < 0f) torque = 0f;
        float brake = braking ? brakePower : input == 0f ? 180f : 0f;
        float limit = steeringCurve.Evaluate(body.velocity.magnitude * 3.6f);
        steering = Mathf.MoveTowards(steering, Input.GetAxisRaw("Horizontal") * limit, 115f * Time.fixedDeltaTime);
        for (int i = 0; i < wheels.Length; i++)
        {
            bool front = i < 2;
            wheels[i].steerAngle = front ? steering : 0f;
            wheels[i].motorTorque = front ? 0f : torque;
            wheels[i].brakeTorque = brake * (front ? 0.35f : 0.15f);
        }
        body.AddForce(-transform.up * body.velocity.sqrMagnitude * 2f, ForceMode.Force);
    }
}
