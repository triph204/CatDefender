using UnityEngine;
using UnityEngine.UI;

public class VolumeSettingsUI : MonoBehaviour
{
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Slider musicSlider;

    void Start()
    {
        if (Audio.instance == null) return;

        sfxSlider.value = Audio.instance.GetSfxVolume();
        musicSlider.value = Audio.instance.GetMusicVolume();

        sfxSlider.onValueChanged.AddListener(Audio.instance.SetSfxVolume);
        musicSlider.onValueChanged.AddListener(Audio.instance.SetMusicVolume);
    }
}