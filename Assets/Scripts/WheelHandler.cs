using UnityEngine;

public class WheelHandler : MonoBehaviour
{
    private WheelCollider[] wheels;
    private Transform[] meshes;
    private Quaternion[] offsets;
    private ParticleSystem[] smoke;
    private const float SmokeThreshold = 0.46f;
    private const float SmokeStopThreshold = 0.32f;

    public void Configure(WheelCollider[] colliders, Transform[] models, GameObject prefab, bool player)
    {
        wheels = colliders;
        meshes = models;
        offsets = new Quaternion[wheels.Length];
        smoke = new ParticleSystem[wheels.Length];
        for (int i = 0; i < wheels.Length; i++)
        {
            WheelCollider wheel = wheels[i];
            if (!wheel) continue;
            if (meshes[i]) offsets[i] = Quaternion.Inverse(wheel.transform.rotation) * meshes[i].rotation;
            WheelFrictionCurve forward = wheel.forwardFriction;
            forward.stiffness = player ? 1.45f : 1.2f;
            wheel.forwardFriction = forward;
            WheelFrictionCurve side = wheel.sidewaysFriction;
            side.stiffness = player ? 2.15f : 2.4f;
            wheel.sidewaysFriction = side;
            if (!prefab) continue;
            smoke[i] = CreateSmoke(prefab, wheel);
        }
    }

    private static ParticleSystem CreateSmoke(GameObject prefab, WheelCollider wheel)
    {
        var effect = Instantiate(prefab, wheel.transform).GetComponent<ParticleSystem>();
        if (!effect) return null;
        effect.transform.localScale = Vector3.one;
        var settings = effect.main;
        settings.simulationSpace = ParticleSystemSimulationSpace.World;
        settings.loop = true;
        settings.playOnAwake = false;
        settings.startLifetime = new ParticleSystem.MinMaxCurve(0.18f, 0.32f);
        settings.startSize = new ParticleSystem.MinMaxCurve(0.18f, 0.4f);
        settings.startSpeed = 0.35f;
        settings.startColor = new Color(0.85f, 0.85f, 0.85f, 0.2f);
        settings.maxParticles = 12;
        var emission = effect.emission;
        emission.rateOverTime = 0f;
        emission.rateOverDistance = 0f;
        effect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        return effect;
    }

    private void LateUpdate()
    {
        if (wheels == null || !GameManager.Racing) return;
        for (int i = 0; i < wheels.Length; i++)
        {
            WheelCollider wheel = wheels[i];
            if (!wheel) continue;
            wheel.GetWorldPose(out Vector3 position, out Quaternion rotation);
            if (meshes[i]) meshes[i].SetPositionAndRotation(position, rotation * offsets[i]);
            ParticleSystem effect = smoke[i];
            if (!effect) continue;
            UpdateSmoke(wheel, effect);
        }
    }

    private static void UpdateSmoke(WheelCollider wheel, ParticleSystem effect)
    {
        bool grounded = wheel.GetGroundHit(out WheelHit hit);
        float slip = grounded ? Mathf.Max(Mathf.Abs(hit.forwardSlip), Mathf.Abs(hit.sidewaysSlip)) : 0f;
        float threshold = effect.isEmitting ? SmokeStopThreshold : SmokeThreshold;
        if (slip < threshold)
        {
            if (effect.isEmitting) effect.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            return;
        }

        effect.transform.position = hit.point + hit.normal * 0.06f;
        var emission = effect.emission;
        emission.rateOverTime = Mathf.Lerp(7f, 24f, Mathf.InverseLerp(SmokeThreshold, 1.2f, slip));
        if (!effect.isEmitting) effect.Play();
    }
}
