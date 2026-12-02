using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public AudioSource audioSource;

    public AudioClip notification;
    public AudioClip warning;
    public AudioClip confirmation;

    public void PlayNotification()
    {
        if (audioSource != null && notification != null)
        {
            audioSource.PlayOneShot(notification);
        }
    }

    public void PlayWarning()
    {
        if (audioSource != null && warning != null)
        {
            audioSource.PlayOneShot(warning);
        }
    }

    public void PlayConfirmation()
    {
        if (audioSource != null && confirmation != null)
        {
            audioSource.PlayOneShot(confirmation);
        }
    }
}