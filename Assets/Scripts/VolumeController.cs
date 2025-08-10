using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;

public class VolumeController : MonoBehaviour
{
    public AudioMixer audioMixer;
    public Slider musicSlider;
    public Slider sfxSlider;

    void Start()
    {
        // Set default slider values
        musicSlider.value = 0.8f;
        sfxSlider.value = 0.8f;

        // Apply initial volume
        SetMusicVolume(musicSlider.value);
        SetSFXVolume(sfxSlider.value);

        // Listen to changes
        musicSlider.onValueChanged.AddListener(SetMusicVolume);
        sfxSlider.onValueChanged.AddListener(SetSFXVolume);
    }

    public void SetMusicVolume(float volume)
    {
        Debug.Log("Slider changed Music");
        audioMixer.SetFloat("MusicVolume", Mathf.Log10(Mathf.Clamp(volume, 0.001f, 1)) * 20);
    }

    public void SetSFXVolume(float volume)
    {
        Debug.Log("Slider changed SFX");
        audioMixer.SetFloat("SFXVolume", Mathf.Log10(Mathf.Clamp(volume, 0.001f, 1)) * 20);
    }
}
