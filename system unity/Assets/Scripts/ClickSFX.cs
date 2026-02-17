using UnityEngine;
using UnityEngine.Audio;
public class ClickSFX : MonoBehaviour
{
    
    public AudioSource audioSourceSFX;
    public AudioClip audioClip;
   
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.X))
        {
            audioSourceSFX.PlayOneShot(audioClip);
        }


    }
}
