using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class EngineSoundManager : MonoBehaviour
{
    public AudioSource engineSoundSource;
    public AudioClip idleSound, lowSound, medSound, highSound;
    public float maxSpeed = 50f;
    private Rigidbody body;
    private bool isPlayer;
    private CarAudioDistanceManager distance;
    private AudioSource[] layers;
    private float revs;
    private bool started;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        isPlayer = TryGetComponent<CarController>(out _);
        distance = GetComponent<CarAudioDistanceManager>();
        AudioClip[] clips = { idleSound, lowSound, medSound, highSound };
        if (System.Array.Exists(clips, clip => !clip))
        {
            Debug.LogError($"Hiányzó motorhang: {name}", this);
            enabled = false;
            return;
        }
        layers = new AudioSource[clips.Length];
        for (int i = 0; i < clips.Length; i++)
        {
            AudioSource source = i == 0 && engineSoundSource ? engineSoundSource : gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.Stop();
            source.clip = clips[i];
            source.loop = true;
            source.mute = false;
            source.ignoreListenerPause = false;
            source.volume = 0f;
            source.spatialBlend = 0f;
            layers[i] = source;
        }
    }

    private void Update()
    {
        if (!GameManager.Racing) return;
        float speed = Mathf.Clamp01(body.velocity.magnitude / Mathf.Max(1f, maxSpeed));
        revs = Mathf.Lerp(revs, speed, 1f - Mathf.Exp(-6f * Time.deltaTime));
        float volume = isPlayer ? 0.65f : distance ? 0.25f * distance.VolumeAt(transform.position) : 0f;
        float band = revs < 0.3f ? revs / 0.3f : revs < 0.6f ? 1f + (revs - 0.3f) / 0.3f : 2f + (revs - 0.6f) / 0.4f;
        for (int i = 0; i < layers.Length; i++)
        {
            AudioSource source = layers[i];
            float weight = Mathf.Clamp01(1f - Mathf.Abs(band - i));
            source.volume = volume * Mathf.SmoothStep(0f, 1f, weight);
            source.pitch = Mathf.Clamp(0.95f + (band - i) * 0.22f, 0.75f, 1.2f);
            if (!started) source.Play();
        }
        started = true;
    }
}
