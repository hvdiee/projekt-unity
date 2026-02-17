using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    public AudioMixer audioMixer;
    
    private bool masterMuted = false;
    private bool musicMuted = false;
    private bool SFXMuted = false;

    public void Restart()
    {
        SceneManager.LoadScene("SampleScene");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
    public void ButtonMuteMaster()
    {
        masterMuted = !masterMuted;
        if (masterMuted)
        {
            audioMixer.SetFloat("MasterVolume", -80f);
        }
        else
        {
            audioMixer.SetFloat("MasterVolume", 0f);
        }
    }
    public void ButtonMuteMusic()
    {
        musicMuted = !musicMuted;
        if (musicMuted)
        {
            audioMixer.SetFloat("MusicVolume", -80f);
        }
        else
        {
            audioMixer.SetFloat("MusicVolume", 0f);
        }
    }

            public void ButtonMuteSFX()
            {
                SFXMuted = !SFXMuted;
                if (SFXMuted)
                {
                    audioMixer.SetFloat("SFXVolume", -80f);
                }
                else
                {
                    audioMixer.SetFloat("SFXVolume", 0f);
                }
            }

    public void SetMusicVolume(float sliderValue)
    {
        audioMixer.SetFloat("MusicVolume", Mathf.Log10(sliderValue) *20);
    }

    public void SetSFXVolume(float sliderValue)
    {
        audioMixer.SetFloat("SFXVolume", Mathf.Log10(sliderValue) * 20);
    }
}

