using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeSettings : MonoBehaviour
{
    private const string MusicKey = "volume.music";
    private const string SfxKey = "volume.sfx";

    [SerializeField] private AudioMixer mixer;
    [SerializeField] private string musicParameter = "MusicVolume";
    [SerializeField] private string sfxParameter = "SfxVolume";
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    private void Start()
    {
        if (mixer == null)
        {
            Debug.LogError("VolumeSettings: Mixer is not assigned.", this);
            return;
        }

        float music = PlayerPrefs.GetFloat(MusicKey, 1f);
        float sfx = PlayerPrefs.GetFloat(SfxKey, 1f);

        Apply(musicParameter, music);
        Apply(sfxParameter, sfx);

        if (musicSlider != null)
        {
            musicSlider.SetValueWithoutNotify(music);
            musicSlider.onValueChanged.AddListener(SetMusic);
        }

        if (sfxSlider != null)
        {
            sfxSlider.SetValueWithoutNotify(sfx);
            sfxSlider.onValueChanged.AddListener(SetSfx);
        }
    }

    private void OnDisable()
    {
        PlayerPrefs.Save();
    }

    private void SetMusic(float value)
    {
        PlayerPrefs.SetFloat(MusicKey, value);
        Apply(musicParameter, value);
    }

    private void SetSfx(float value)
    {
        PlayerPrefs.SetFloat(SfxKey, value);
        Apply(sfxParameter, value);
    }

    private void Apply(string parameter, float value)
    {
        mixer.SetFloat(parameter, Mathf.Log10(Mathf.Max(0.0001f, value)) * 20f);
    }
}