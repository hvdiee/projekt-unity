using UnityEngine;
using UnityEngine.Audio;
public class TriggerSFX : MonoBehaviour
{
    public AudioSource audioSourceSFX;
    public AudioClip audioClip;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Sphere"))
        {
            audioSourceSFX.PlayOneShot(audioClip);
        }
    }
}
