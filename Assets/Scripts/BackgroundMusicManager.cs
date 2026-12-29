using UnityEngine;

public class BackgroundMusicManager : MonoBehaviour
{
    public AudioSource musicSource;
    public AudioClip backgroundMusic;
    private bool started;

    private void Awake()
    {
        if (!musicSource) musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.playOnAwake = false;
        musicSource.Stop();
        musicSource.clip = backgroundMusic;
        musicSource.loop = true;
        musicSource.volume = 0.32f;
    }

    private void Update()
    {
        if (started || !GameManager.Racing || !backgroundMusic) return;
        musicSource.Play();
        started = true;
    }
}
