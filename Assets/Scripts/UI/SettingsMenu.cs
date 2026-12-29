
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour
{
    [Header("Settings Manager")]
    [SerializeField] private GameSettingsManager settingsManager;

    [Header("Sliders")]
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Slider sensitivitySlider;
    [SerializeField] private Slider fovSlider;

    [Header("Slider Values")]
    [SerializeField] private TMP_Text musicValueText;
    [SerializeField] private TMP_Text sfxValueText;
    [SerializeField] private TMP_Text sensitivityValueText;
    [SerializeField] private TMP_Text fovValueText;

    private void Start()
    {
        if (settingsManager == null)
            settingsManager = GameSettingsManager.Instance;

        if (settingsManager == null)
        {
            Debug.LogError("GameSettingsManager не найден!");
            return;
        }

        // Диапазоны
        musicSlider.minValue = 0f;
        musicSlider.maxValue = 100f;
        musicSlider.wholeNumbers = true;

        sfxSlider.minValue = 0f;
        sfxSlider.maxValue = 100f;
        sfxSlider.wholeNumbers = true;

        sensitivitySlider.minValue = 0f;
        sensitivitySlider.maxValue = 1f;
        sensitivitySlider.wholeNumbers = false;

        fovSlider.minValue = 60f;
        fovSlider.maxValue = 120f;
        fovSlider.wholeNumbers = true;

        // Загружаем значения
        musicSlider.SetValueWithoutNotify(settingsManager.MusicVolume);
        sfxSlider.SetValueWithoutNotify(settingsManager.SFXVolume);
        sensitivitySlider.SetValueWithoutNotify(settingsManager.Sensitivity);
        fovSlider.SetValueWithoutNotify(settingsManager.FOV);

        UpdateSliderTexts();

        // Подписки
        musicSlider.onValueChanged.AddListener(settingsManager.SetMusicVolume);
        sfxSlider.onValueChanged.AddListener(settingsManager.SetSFXVolume);
        sensitivitySlider.onValueChanged.AddListener(settingsManager.SetSensitivity);
        fovSlider.onValueChanged.AddListener(settingsManager.SetFOV);

        musicSlider.onValueChanged.AddListener(value =>
            musicValueText.text = Mathf.RoundToInt(value) + "%");

        sfxSlider.onValueChanged.AddListener(value =>
            sfxValueText.text = Mathf.RoundToInt(value) + "%");

        sensitivitySlider.onValueChanged.AddListener(value =>
            sensitivityValueText.text = value.ToString("F2"));

        fovSlider.onValueChanged.AddListener(value =>
            fovValueText.text = Mathf.RoundToInt(value) + "°");
    }

    private void UpdateSliderTexts()
    {
        musicValueText.text = Mathf.RoundToInt(musicSlider.value) + "%";
        sfxValueText.text = Mathf.RoundToInt(sfxSlider.value) + "%";
        sensitivityValueText.text = sensitivitySlider.value.ToString("F2");
        fovValueText.text = Mathf.RoundToInt(fovSlider.value) + "°";
    }
}
