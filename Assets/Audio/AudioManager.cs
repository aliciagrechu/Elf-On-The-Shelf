using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    public AudioSource musicSource;
    public AudioSource sfxSource;
    public AudioSource walkingSource;

    public AudioClip mainMenuMusic;
    public AudioClip gameplayMusic;
    public AudioClip winMusic;
    public AudioClip loseMusic;
    public AudioClip creditsMusic;

    public AudioClip clickSound;
    public AudioClip walkingSound;
    public AudioClip jumpSound;
    public AudioClip hideSound;
    public AudioClip alarmSound;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        if (!walkingSource || walkingSource == sfxSource)
        {
            walkingSource = gameObject.AddComponent<AudioSource>();
            walkingSource.volume = sfxSource.volume;
        }
        walkingSource.loop = true;
        walkingSource.clip = walkingSound;
        DontDestroyOnLoad(gameObject);
    }

    public void PlayMusic(AudioClip clip)
    {
        musicSource.Stop();
        musicSource.clip = clip;
        musicSource.Play();
    }

    public void PlayClick()
    {
        sfxSource.PlayOneShot(clickSound);
    }

    public void PlayJump()
    {
        sfxSource.PlayOneShot(jumpSound);
    }

    public void PlayHide()
    {
        sfxSource.PlayOneShot(hideSound);
    }

    public void PlayAlarm()
    {
        sfxSource.PlayOneShot(alarmSound);
    }

    public void StartWalking()
    {
        if (!walkingSource.isPlaying)
            walkingSource.Play();
    }

    public void StopWalking()
    {
        if (walkingSource.isPlaying)
            walkingSource.Stop();
    }

    public void PlayMainMenu()
    {
        StopWalking();
        PlayMusic(mainMenuMusic);
    }

    public void PlayGameplay()
    {
        PlayMusic(gameplayMusic);
    }

    public void PlayWin()
    {
        StopWalking();
        sfxSource.PlayOneShot(winMusic);
    }

    public void PlayLose()
    {
        StopWalking();
        sfxSource.PlayOneShot(loseMusic);
    }
}

