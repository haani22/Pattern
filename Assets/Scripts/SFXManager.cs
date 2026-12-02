using UnityEngine;

public class SFXManager : MonoBehaviour
{
    public static SFXManager Instance;
    public AudioSource sfxSource;
    public AudioClip flapClip;
    public AudioClip scoreClip;
    public AudioClip crashClip;

    void Awake()
    {
        Instance = this;
    }

    public void PlayFlap() { if (flapClip) sfxSource.PlayOneShot(flapClip);}
    public void PlayScore() { if (scoreClip) sfxSource.PlayOneShot(scoreClip);}
    public void PlayCrash() { if (crashClip) sfxSource.PlayOneShot(crashClip);}
}