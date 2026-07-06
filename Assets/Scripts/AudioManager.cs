using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    public AudioClip jumpSound;
    public AudioClip coinSound;
    public AudioClip hurtSound;

    private AudioSource audioSource;

    void Awake()
    {
        instance = this;
        audioSource = GetComponent<AudioSource>();
    }

    public void PlayJump()
    {
        audioSource.PlayOneShot(jumpSound);
    }

    public void PlayCoin()
    {
        audioSource.PlayOneShot(coinSound);
    }

    public void PlayHurt()
    {
        audioSource.PlayOneShot(hurtSound);
    }
}