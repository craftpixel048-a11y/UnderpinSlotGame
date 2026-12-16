
using UnityEngine;

public class SlotAudioController : MonoBehaviour
{
    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource reelSpinSource;

    [Header("Music")]
    [SerializeField] private AudioClip backgroundMusic;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip leverPullSound;
    [SerializeField] private AudioClip reelSpinSound;
    [SerializeField] private AudioClip reelStopSound;
    [SerializeField] private AudioClip winSound;
    [SerializeField] private AudioClip buttonClickSound;

    private void Start()
    {
        PlayBackgroundMusic();
    }

    public void PlayBackgroundMusic()
    {
        if (musicSource == null || backgroundMusic == null)
            return;

        musicSource.clip = backgroundMusic;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void PlayLeverPull()
    {
        PlaySFX(leverPullSound);
    }

    public void StartReelSpin()
    {
        if (reelSpinSource == null || reelSpinSound == null)
            return;

        reelSpinSource.clip = reelSpinSound;
        reelSpinSource.loop = true;
        reelSpinSource.Play();
    }

    public void StopReelSpin()
    {
        if (reelSpinSource != null)
        {
            reelSpinSource.Stop();
        }
    }

    public void PlayReelStop()
    {
        PlaySFX(reelStopSound);
    }

    public void PlayWin()
    {
        PlaySFX(winSound);
    }

    public void PlayButtonClick()
    {
        PlaySFX(buttonClickSound);
    }

    private void PlaySFX(AudioClip clip)
    {
        if (sfxSource != null && clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }

    private void OnDisable()
    {
        StopReelSpin();
    }
}
