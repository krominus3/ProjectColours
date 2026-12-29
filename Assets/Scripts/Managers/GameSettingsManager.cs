
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSettingsManager : MonoBehaviour
{
    public static GameSettingsManager Instance { get; private set; }

    [Header("Default Settings")]
    [SerializeField] private float defaultMusicVolume = 20f;
    [SerializeField] private float defaultSFXVolume = 20f;
    [SerializeField] private float defaultSensitivity = 0.5f;
    [SerializeField] private float defaultFOV = 90f;

    // Текущие настройки
    public float MusicVolume { get; private set; }
    public float SFXVolume { get; private set; }
    public float Sensitivity { get; private set; }
    public float FOV { get; private set; }

    private PlayerCameraControl cameraControl;
    private Camera playerCamera;

    private void Awake()
    {
        // Проверка Singleton
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Загружаем настройки
        MusicVolume = PlayerPrefs.GetFloat("MusicVolume", defaultMusicVolume);
        SFXVolume = PlayerPrefs.GetFloat("SFXVolume", defaultSFXVolume);
        Sensitivity = PlayerPrefs.GetFloat("MouseSensitivity", defaultSensitivity);
        FOV = PlayerPrefs.GetFloat("CameraFOV", defaultFOV);

        ApplyAudioSettings();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Start()
    {
        ApplyAudioSettings();
        ApplyCameraSettings();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Ищем камеру после загрузки игровой сцены
        ApplyCameraSettings();
    }

    public void ApplyCameraSettings()
    {
        cameraControl = FindAnyObjectByType<PlayerCameraControl>();
        playerCamera = Camera.main;

        if (cameraControl != null)
            cameraControl.SetSensitivity(Sensitivity);

        if (playerCamera != null)
            playerCamera.fieldOfView = FOV;
    }

    private void ApplyAudioSettings()
    {
        if (AudioManager.Instance == null)
            return;

        AudioManager.Instance.SetMusicVolume(MusicVolume / 100f);
        AudioManager.Instance.SetSFXVolume(SFXVolume / 100f);
    }

    public void SetMusicVolume(float value)
    {
        MusicVolume = value;
        PlayerPrefs.SetFloat("MusicVolume", value);

        ApplyAudioSettings();
    }

    public void SetSFXVolume(float value)
    {
        SFXVolume = value;
        PlayerPrefs.SetFloat("SFXVolume", value);

        ApplyAudioSettings();
    }

    public void SetSensitivity(float value)
    {
        Sensitivity = value;
        PlayerPrefs.SetFloat("MouseSensitivity", value);

        if (cameraControl != null)
            cameraControl.SetSensitivity(value);
    }

    public void SetFOV(float value)
    {
        FOV = value;
        PlayerPrefs.SetFloat("CameraFOV", value);

        if (playerCamera != null)
            playerCamera.fieldOfView = value;
    }

    private void OnApplicationQuit()
    {
        PlayerPrefs.Save();
    }

    private void OnApplicationPause(bool pause)
    {
        if (pause)
            PlayerPrefs.Save();
    }
}
