
using UnityEngine;

public class GameSettingsManager : MonoBehaviour
{
    [Header("Camera")]
    [SerializeField] private PlayerCameraControl cameraControl;
    [SerializeField] private Camera playerCamera;

    // Текущие настройки
    public float MusicVolume { get; private set; }
    public float SFXVolume { get; private set; }
    public float Sensitivity { get; private set; }
    public float FOV { get; private set; }

    private void Awake()
    {
        // Загружаем настройки
        MusicVolume = PlayerPrefs.GetFloat("MusicVolume", 20f);
        SFXVolume = PlayerPrefs.GetFloat("SFXVolume", 20f);

        Sensitivity = PlayerPrefs.GetFloat(
            "MouseSensitivity",
            cameraControl.GetSensitivity()
        );

        FOV = PlayerPrefs.GetFloat(
            "CameraFOV",
            playerCamera.fieldOfView
        );
    }

    private void Start()
    {
        // Применяем настройки
        AudioManager.Instance.SetMusicVolume(MusicVolume / 100f);
        AudioManager.Instance.SetSFXVolume(SFXVolume / 100f);

        cameraControl.SetSensitivity(Sensitivity);
        playerCamera.fieldOfView = FOV;
    }

    public void SetMusicVolume(float value)
    {
        MusicVolume = value;
        AudioManager.Instance.SetMusicVolume(value / 100f);

        PlayerPrefs.SetFloat("MusicVolume", value);
    }

    public void SetSFXVolume(float value)
    {
        SFXVolume = value;
        AudioManager.Instance.SetSFXVolume(value / 100f);

        PlayerPrefs.SetFloat("SFXVolume", value);
    }

    public void SetSensitivity(float value)
    {
        Sensitivity = value;
        cameraControl.SetSensitivity(value);

        PlayerPrefs.SetFloat("MouseSensitivity", value);
    }

    public void SetFOV(float value)
    {
        FOV = value;
        playerCamera.fieldOfView = value;

        PlayerPrefs.SetFloat("CameraFOV", value);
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
