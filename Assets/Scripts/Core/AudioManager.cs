using UnityEngine;
public class AudioManager : MonoBehaviour
{
    public static AudioManager I { get; private set; }
    public AudioSource musicSource;
    public AudioSource sfxSource;

    void Awake()
    {
        if (I != null && I != this) { Destroy(gameObject); return; }
        I = this; DontDestroyOnLoad(gameObject);
    }

    void OnEnable() => GameEvents.OnPlaySound += PlaySound;
    void OnDisable() => GameEvents.OnPlaySound -= PlaySound;

    public void PlayMusic(AudioClip clip, bool loop = true)
    {
        musicSource.clip = clip; musicSource.loop = loop; musicSource.Play();
    }

    public void PlaySfx(AudioClip clip)
    {
        sfxSource.PlayOneShot(clip);
    }

    void PlaySound(string id)
    {
        Debug.Log("AudioManager PlaySound: " + id);
    }
}
