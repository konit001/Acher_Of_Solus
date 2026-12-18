using UI.Input;
using UnityEngine;
using UnityEngine.UI;

public class audioController : MonoBehaviour
{
    public Scrollbar _MasterSlider, _musicSlider, _sfxSlider;

    void Start()
    {
        if (_musicSlider == null || _sfxSlider == null) return;

        if (_MasterSlider != null)
        {
            _MasterSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat("MasterVolume", 1f));
            _musicSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat("MusicVolume", 1f));
            _sfxSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat("SFXVolume", 1f));
            MasterVolume();
        }

        if (_MasterSlider != null)
        {
            _MasterSlider.onValueChanged.AddListener(_ => MasterVolume());
            _musicSlider.onValueChanged.AddListener(_ => MusicVolume());
            _sfxSlider.onValueChanged.AddListener(_ => SFXVolume());
        }
    }

    public void ToggleMusic()

    {
        audioManager.Instance.ToggleMusic();
    }

    public void ToggleSFX()

    {
        audioManager.Instance.ToggleSFX();
    }
    public void MasterVolume()

    {
        if (_MasterSlider != null) PlayerPrefs.SetFloat("MasterVolume", _MasterSlider.value);
        MusicVolume();
        SFXVolume();
    }


    public void MusicVolume()

    {
        float master = _MasterSlider != null ? _MasterSlider.value : 1f;
        PlayerPrefs.SetFloat("MusicVolume", _musicSlider.value);
        audioManager.Instance.MusicVolume(_musicSlider.value * master);
    }

    public void SFXVolume()

    {
        float master = _MasterSlider != null ? _MasterSlider.value : 1f;
        PlayerPrefs.SetFloat("SFXVolume", _sfxSlider.value);
        audioManager.Instance.SFXVolume(_sfxSlider.value * master);
    }
}
