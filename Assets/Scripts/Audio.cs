using UnityEngine;
using UnityEngine.Audio;

public class Audio : MonoBehaviour
{
    public static Audio instance;

    [Header("Mixer")]
    [SerializeField] private AudioMixer mainMixer;

    [Header("SFX Sources")]
    public AudioSource SWAP;
    public AudioSource unlock;
    public AudioSource ccountdown;
    public AudioSource itemUse;
    public AudioSource lobbyClick;
    public AudioSource catAppear;
    public AudioSource bullet;
    public AudioSource win;
    public AudioSource lose;
    public AudioSource trash;
    public AudioSource zomattack;
    public AudioSource zomdie;
       
    public AudioSource trans;








    private const string SFX_KEY = "sfx_volume";
    private const string MUSIC_KEY = "music_volume";

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        LoadVolumeSettings();
    }

    void Start()
    {

    }

    void LoadVolumeSettings()
    {
        float sfx = PlayerPrefs.GetFloat(SFX_KEY, 1f);
        float music = PlayerPrefs.GetFloat(MUSIC_KEY, 1f);

        SetSfxVolume(sfx);
        SetMusicVolume(music);
    }

    public void PlaySound(AudioSource audio)
    {
        if (audio == null) return;
        audio.Stop();
        audio.Play();
    }

    public void PlayOneShot(AudioSource audio, AudioClip clip)
    {
        if (audio == null || clip == null) return;
        audio.PlayOneShot(clip);
    }

    public void SetSfxVolume(float value)
    {
        PlayerPrefs.SetFloat(SFX_KEY, value);
        PlayerPrefs.Save();

        float dB = value > 0.0001f ? Mathf.Log10(value) * 20f : -80f;
        bool success = mainMixer.SetFloat("SFX_Volume", dB);

        Debug.Log($"[MIXER] SetFloat SFX_Volume = {dB} dB, success = {success}");
    }

    public void SetMusicVolume(float value)
    {
        PlayerPrefs.SetFloat(MUSIC_KEY, value);
        PlayerPrefs.Save();

        float dB = value > 0.0001f ? Mathf.Log10(value) * 20f : -80f;
        mainMixer.SetFloat("Music_Volume", dB);
    }

    public float GetSfxVolume() => PlayerPrefs.GetFloat(SFX_KEY, 1f);
    public float GetMusicVolume() => PlayerPrefs.GetFloat(MUSIC_KEY, 1f);
}