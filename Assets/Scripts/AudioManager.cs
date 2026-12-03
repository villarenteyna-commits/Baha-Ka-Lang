using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Clips")]
    [SerializeField] private AudioClip backgroundMusic;
    [SerializeField] private AudioClip buttonClickSound;
    [SerializeField] private AudioClip gameOverSound;

    [Header("Music Settings")]
    [Range(0f, 1f)]
    [SerializeField] private float musicVolume = 0.3f;

    [SerializeField] private float musicStartTime = 1f;

    [Header("Sound Settings")]
    [Range(0f, 1f)]
    [SerializeField] private float soundVolume = 0.8f;

    private AudioSource musicSource;
    private AudioSource soundSource;

    private bool shouldPlayMusic;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        musicSource = gameObject.AddComponent<AudioSource>();
        soundSource = gameObject.AddComponent<AudioSource>();

        musicSource.clip = backgroundMusic;
        musicSource.loop = false;
        musicSource.playOnAwake = false;
        musicSource.volume = musicVolume;

        soundSource.loop = false;
        soundSource.playOnAwake = false;

        // Use the player's saved Settings volume and update it
        // whenever the Settings sliders change.
        ApplySettingsVolume();
        GameSettings.OnSettingsChanged += ApplySettingsVolume;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            GameSettings.OnSettingsChanged -= ApplySettingsVolume;
    }

    // Final volume = volume set in the Inspector x player's Settings slider.
    private void ApplySettingsVolume()
    {
        if (musicSource != null)
            musicSource.volume = musicVolume * GameSettings.MusicVolume;

        if (soundSource != null)
            soundSource.volume = soundVolume * GameSettings.SoundVolume;
    }

    private void Start()
    {
        PlayBackgroundMusic();
    }

    private void Update()
    {
        // Restart the music from the chosen starting time
        // after the track reaches its end.
        if (shouldPlayMusic &&
            backgroundMusic != null &&
            !musicSource.isPlaying)
        {
            StartMusicFromSelectedTime();
        }
    }

    public void PlayButtonClick()
    {
        if (buttonClickSound != null)
        {
            soundSource.PlayOneShot(buttonClickSound);
        }
    }

    public void PlayGameOverSound()
    {
        shouldPlayMusic = false;

        musicSource.Stop();
        soundSource.Stop();

        if (gameOverSound != null)
        {
            soundSource.PlayOneShot(gameOverSound);
        }
    }

    public void PlayBackgroundMusic()
    {
        shouldPlayMusic = true;

        soundSource.Stop();

        if (backgroundMusic != null && !musicSource.isPlaying)
        {
            StartMusicFromSelectedTime();
        }
    }

    private void StartMusicFromSelectedTime()
    {
        float startTime = Mathf.Clamp(
            musicStartTime,
            0f,
            backgroundMusic.length - 0.1f
        );

        musicSource.time = startTime;
        musicSource.Play();
    }
}