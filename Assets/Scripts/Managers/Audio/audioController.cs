using UI.Input;
using UnityEngine;
using UnityEngine.UI;

public class audioController : MonoBehaviour
{
    public Scrollbar _MasterSlider, _musicSlider, _sfxSlider;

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
        audioManager.Instance.MusicVolume(_MasterSlider.value);
        audioManager.Instance.SFXVolume(_MasterSlider.value);
    }


    public void MusicVolume()

    {
        audioManager.Instance.MusicVolume(_musicSlider.value);
    }

    public void SFXVolume()

    {
        audioManager.Instance.SFXVolume(_sfxSlider.value);
    }
}
