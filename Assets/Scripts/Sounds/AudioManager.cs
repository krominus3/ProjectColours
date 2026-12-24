using UnityEngine;
using UnityEngine.Audio;
using System.Collections.Generic;
using System.Collections;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [HideInInspector] public bool misicIsOn = true;

    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private AudioMixerGroup sfxGroup;
    [SerializeField] private float cleanupInterval = 10f;
    [SerializeField] private float idleTimeBeforeCleanup = 30f;
    [SerializeField] private int poolSize = 10;
    [SerializeField] private AudioClip[] playlist;



    [System.Serializable]
    public class Sound
    {
        public string name;

        public AudioClip[] clips;

        [Range(0f, 1f)]
        public float volume = 1f;

        [Range(0.1f, 3f)]
        public float pitch = 1f;

        [Range(0f, 0.5f)]
        public float pitchVariation = 0f;
    }

    [SerializeField] private Sound[] sounds;


    private List<AudioSource> audioSources;
    private AudioSource musicSource;
    private int currentTrackIndex = 0;
    private Dictionary<string, Sound> soundLibrary;
    private Coroutine musicFadeCoroutine;
    private Dictionary<AudioSource, float> sourceIdleTimes;


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Создаём Singleton
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // Проверяем Audio Mixer
        if (audioMixer == null)
        {
            Debug.LogError("AudioManager: Audio Mixer is not assigned!", this);
            enabled = false;
            return;
        }

        // Проверяем группу SFX
        if (sfxGroup == null)
        {
            Debug.LogError("AudioManager: SFX Group is not assigned!", this);
            enabled = false;
            return;
        }

        // Проверяем группу Music
        AudioMixerGroup[] musicGroups = audioMixer.FindMatchingGroups("Music");

        if (musicGroups.Length == 0)
        {
            Debug.LogError("AudioManager: Music Group not found in Audio Mixer!", this);
            enabled = false;
            return;
        }

        Instance = this;

        // AudioSource и его пул для звуковых эффектов
        audioSources = new List<AudioSource>();

        for (int i = 0; i < poolSize; i++)
        {
            AudioSource source = gameObject.AddComponent<AudioSource>();

            source.outputAudioMixerGroup = sfxGroup;
            source.playOnAwake = false;

            audioSources.Add(source);
        }

        // AudioSource для музыки
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.outputAudioMixerGroup = musicGroups[0];
        musicSource.loop = false;
        musicSource.playOnAwake = false;

        sourceIdleTimes = new Dictionary<AudioSource, float>();

        foreach (AudioSource source in audioSources)
        {
            sourceIdleTimes[source] = 0f;
        }

        // Создаём библиотеку звуков
        soundLibrary = new Dictionary<string, Sound>();

        foreach (Sound sound in sounds)
        {
            if (sound == null ||
                string.IsNullOrEmpty(sound.name) ||
                sound.clips == null ||
                sound.clips.Length == 0)
                continue;

            if (!soundLibrary.ContainsKey(sound.name))
                soundLibrary.Add(sound.name, sound);
        }

        StartCoroutine(CleanupPool());
        StartCoroutine(CheckMusicEnd());
        if (misicIsOn)
        {
            PlayMusic(playlist[currentTrackIndex]);
        }
    }

    private AudioSource GetFreeAudioSource()
    {
        foreach (AudioSource source in audioSources)
        {
            if (!source.isPlaying)
                return source;
        }

        AudioSource newSource = gameObject.AddComponent<AudioSource>();

        newSource.outputAudioMixerGroup = sfxGroup;
        newSource.playOnAwake = false;

        audioSources.Add(newSource);
        sourceIdleTimes[newSource] = 0f;

        return newSource;
    }

    private IEnumerator CleanupPool()
    {
        while (true)
        {
            yield return new WaitForSeconds(cleanupInterval);

            for (int i = audioSources.Count - 1; i >= poolSize; i--)
            {
                AudioSource source = audioSources[i];

                if (!source.isPlaying)
                {
                    sourceIdleTimes[source] += cleanupInterval;

                    if (sourceIdleTimes[source] >= idleTimeBeforeCleanup)
                    {
                        audioSources.RemoveAt(i);
                        sourceIdleTimes.Remove(source);

                        Destroy(source);
                    }
                }
                else
                {
                    sourceIdleTimes[source] = 0f;
                }
            }
        }
    }

    /// <summary>
    /// Воспроизводит звуковой эффект из библиотеки Sounds.
    /// </summary>
    /// <example>
    /// AudioManager.Instance.PlaySound("Explosion");
    /// </example>
    /// <param name="name">Название звука из Inspector.</param>
    public void PlaySound(string name)
    {
        if (!soundLibrary.TryGetValue(name, out Sound sound))
        {
            Debug.LogWarning($"Sound '{name}' not found!");
            return;
        }

        AudioClip clip = sound.clips[
            Random.Range(0, sound.clips.Length)
        ];

        if (clip == null)
            return;

        float randomPitch = Random.Range(
            sound.pitch - sound.pitchVariation,
            sound.pitch + sound.pitchVariation
        );

        AudioSource source = GetFreeAudioSource();

        if (source == null)
        {
            Debug.LogWarning("No free AudioSource available!");
            return;
        }

        source.pitch = randomPitch;
        source.PlayOneShot(clip, sound.volume);
    }

    /// <summary>
    /// Запускает музыкальную композицию.
    /// </summary>
    /// <example>
    /// AudioManager.Instance.PlayMusic(musicClip, 2f);
    /// </example>
    /// <param name="clip">Музыкальный аудиоклип.</param>
    /// <param name="fadeDuration">Время плавного появления музыки в секундах.</param>
    public void PlayMusic(AudioClip clip, float fadeDuration = 2f)
    {
        if (clip == null)
        {
            Debug.LogWarning("Music clip is null!");
            return;
        }

        if (musicSource.clip == clip && musicSource.isPlaying)
            return;

        if (musicFadeCoroutine != null)
            StopCoroutine(musicFadeCoroutine);

        musicSource.clip = clip;
        musicSource.volume = 0.2f;
        musicSource.Play();

        if (fadeDuration > 0f)
        {
            musicFadeCoroutine = StartCoroutine(FadeIn(fadeDuration));
        }
    }

    /// <summary>
    /// Плавно останавливает воспроизведение музыки.
    /// </summary>
    /// <example>
    /// AudioManager.Instance.StopMusic(2f);
    /// </example>
    /// <param name="fadeDuration">Время затухания музыки в секундах.</param>
    public void StopMusic(float fadeDuration = 2f)
    {
        if (!musicSource.isPlaying)
            return;

        if (musicFadeCoroutine != null)
            StopCoroutine(musicFadeCoroutine);

        if (fadeDuration <= 0f)
        {
            musicSource.Stop();
            musicSource.clip = null;
            musicSource.volume = 1f;
            return;
        }

        musicFadeCoroutine = StartCoroutine(FadeOut(fadeDuration));
    }

    private IEnumerator CheckMusicEnd()
    {
        while (true)
        {
            yield return new WaitForSeconds(0.5f);

            if (musicSource != null &&
                !musicSource.isPlaying &&
                musicSource.clip != null)
            {
                NextTrack();
            }
        }
    }

    /// <summary>
    /// Переключает плейлист на следующую композицию.
    /// </summary>
    /// <example>
    /// AudioManager.Instance.NextTrack();
    /// </example>
    public void NextTrack()
    {
        if (playlist == null || playlist.Length == 0)
            return;

        currentTrackIndex++;

        if (currentTrackIndex >= playlist.Length)
            currentTrackIndex = 0;

        PlayMusic(playlist[currentTrackIndex]);
    }

    /// <summary>
    /// Переключает плейлист на предыдущую композицию.
    /// </summary>
    /// <example>
    /// AudioManager.Instance.PreviousTrack();
    /// </example>
    public void PreviousTrack()
    {
        if (playlist == null || playlist.Length == 0)
            return;

        currentTrackIndex--;

        if (currentTrackIndex < 0)
            currentTrackIndex = playlist.Length - 1;

        PlayMusic(playlist[currentTrackIndex]);
    }

    private IEnumerator FadeIn(float duration)
    {
        float currentVolume = musicSource.volume;
        musicSource.volume = 0f;

        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.deltaTime;

            musicSource.volume = Mathf.Lerp(
                0f,
                currentVolume,
                timer / duration
            );

            yield return null;
        }

        musicSource.volume = currentVolume;
    }

    private IEnumerator FadeOut(float duration)
    {
        float startVolume = musicSource.volume;
        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.deltaTime;

            musicSource.volume = Mathf.Lerp(
                startVolume,
                0f,
                timer / duration
            );

            yield return null;
        }

        musicSource.volume = 0f;
        musicSource.Stop();
        musicSource.clip = null;

        musicFadeCoroutine = null;
    }

    /// <summary>
    /// Изменяет общую громкость игры.
    /// </summary>
    /// <example>
    /// AudioManager.Instance.SetMasterVolume(0.5f);
    /// </example>
    /// <param name="volume">Громкость от 0 до 1.</param>
    public void SetMasterVolume(float volume)
    {
        SetMixerVolume("MasterVolume", volume);
    }

    /// <summary>
    /// Изменяет громкость звуковых эффектов.
    /// </summary>
    /// <example>
    /// AudioManager.Instance.SetSFXVolume(0.5f);
    /// </example>
    /// <param name="volume">Громкость от 0 до 1.</param>
    public void SetSFXVolume(float volume)
    {
        SetMixerVolume("SFXVolume", volume);
    }

    /// <summary>
    /// Изменяет громкость музыки.
    /// </summary>
    /// <example>
    /// AudioManager.Instance.SetMusicVolume(0.5f);
    /// </example>
    /// <param name="volume">Громкость от 0 до 1.</param>
    public void SetMusicVolume(float volume)
    {
        SetMixerVolume("MusicVolume", volume);
    }

    private void SetMixerVolume(string parameter, float volume)
    {
        volume = Mathf.Clamp01(volume);

        // Переводим значение 0–1 в децибелы
        float decibels = volume > 0.0001f
            ? Mathf.Log10(volume) * 20f
            : -80f;

        if (!audioMixer.SetFloat(parameter, decibels))
        {
            Debug.LogWarning(
                $"Mixer parameter '{parameter}' not found!"
            );
        }
    }

}
