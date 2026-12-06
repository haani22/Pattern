using UnityEngine;

public class SFXManager : MonoBehaviour
{
    public static SFXManager Instance;
    public AudioSource sfxSource;
    public AudioClip flapClip;
    public AudioClip scoreClip;
    public AudioClip crashClip;
    public AudioClip coinClip;
    public AudioClip buyClip;
    public AudioClip buttonClip;

    void Awake()
    {
        Instance = this;
    }

    public void PlayFlap() { if (flapClip) sfxSource.PlayOneShot(flapClip);}
    public void PlayScore() { if (scoreClip) sfxSource.PlayOneShot(scoreClip);}
    public void PlayCrash() { if (crashClip) sfxSource.PlayOneShot(crashClip);}
    public void PlayCoin() { if (coinClip) sfxSource.PlayOneShot(coinClip);}
    public void PlayBuy() { if (buyClip) sfxSource.PlayOneShot(buyClip);}
    public void PlayButton() { if (buttonClip) sfxSource.PlayOneShot(buttonClip);}
}