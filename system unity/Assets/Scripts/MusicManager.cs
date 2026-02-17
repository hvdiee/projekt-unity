using UnityEngine;
using UnityEngine.Audio;
public class MusicManager : MonoBehaviour
{
    public AudioMixer audioMixer;

    public void MuteMusic()
    {
        audioMixer.SetFloat("MusicVolume", -80f);
    }

    public void UnmuteMusic()
    {
        audioMixer.SetFloat("MusicVolume", 0f);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.M))
        {
            MuteMusic();
        }

        if (Input.GetKeyDown(KeyCode.U))
        {
            UnmuteMusic();
        }
    }
}
