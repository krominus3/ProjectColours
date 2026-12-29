using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private InputActionReference pauseAction;
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private GameObject saveMenu;
    [SerializeField] private PlayerCameraControl cameraControl;
    [SerializeField] private SaveLoadManager gameSaver;
    
    [SerializeField] private Button continueButton;
    [SerializeField] private Button exitButton;

    [SerializeField] private GameObject settingsMenu;
    [SerializeField] private Button settingsMenuButton;
    [SerializeField] private Button settingsBackButton;

    [SerializeField] private Button saveMenuButton;
    [SerializeField] private Button loadMenuButton;
    [SerializeField] private Button backButton;

    [SerializeField] private GameObject saveName;
    [SerializeField] private GameObject loadName;

    [SerializeField] private Button saveButton1;
    [SerializeField] private Button saveButton2;
    [SerializeField] private Button saveButton3;

    private bool isSaving;
    private Action<int> saveInSlot;
    private Action<int> loadFromSlot;

    private void Awake() {
        if(gameSaver == null) gameSaver = FindAnyObjectByType<SaveLoadManager>();
        pauseMenu.SetActive(false);
        settingsMenu.SetActive(false);
        saveMenu.SetActive(false);
        pauseAction.action.performed += PauseAction;
    }

    private void OnEnable() {
        pauseAction.action.Enable();
        pauseAction.action.performed += PauseAction;

        continueButton.onClick.AddListener(Pause);

        settingsMenuButton.onClick.AddListener(OpenSettings);
        settingsBackButton.onClick.AddListener(CloseSettings);

        saveMenuButton.onClick.AddListener(OpenSaveMenu);
        loadMenuButton.onClick.AddListener(OpenLoadMenu);

        saveInSlot += gameSaver.SaveData;
        loadFromSlot += gameSaver.LoadData;

        exitButton.onClick.AddListener(Exit);

        saveButton1.onClick.AddListener(SaveSlot1);
        saveButton2.onClick.AddListener(SaveSlot2);
        saveButton3.onClick.AddListener(SaveSlot3);
        backButton.onClick.AddListener(Pause);
        saveButton1.onClick.AddListener(Pause);
        saveButton2.onClick.AddListener(Pause);
        saveButton3.onClick.AddListener(Pause);
    }
    private void OnDisable() {
        pauseAction.action.Disable();
        pauseAction.action.performed -= PauseAction;

        continueButton.onClick.RemoveListener(Pause);

        settingsMenuButton.onClick.RemoveListener(OpenSettings);
        settingsBackButton.onClick.RemoveListener(CloseSettings);

        saveMenuButton.onClick.RemoveListener(OpenSaveMenu);
        loadMenuButton.onClick.RemoveListener(OpenLoadMenu);

        saveInSlot -= gameSaver.SaveData;
        loadFromSlot -= gameSaver.LoadData;

        saveButton1.onClick.RemoveListener(SaveSlot1);
        saveButton2.onClick.RemoveListener(SaveSlot2);
        saveButton3.onClick.RemoveListener(SaveSlot3);
        saveButton1.onClick.RemoveListener(Pause);
        saveButton2.onClick.RemoveListener(Pause);
        saveButton3.onClick.RemoveListener(Pause);
    }
    
    private void SaveSlot1()
    {
        if(isSaving) saveInSlot?.Invoke(1);
        else loadFromSlot?.Invoke(1);
    }
    
    private void SaveSlot2()
    {
        if(isSaving) saveInSlot?.Invoke(2);
        else loadFromSlot?.Invoke(2);
    }
    
    private void SaveSlot3()
    {
        if(isSaving) saveInSlot?.Invoke(3);
        else loadFromSlot?.Invoke(3);
    }

    private void PauseAction(InputAction.CallbackContext context) => Pause();

    private void Pause()
    {
        pauseMenu.SetActive(!pauseMenu.activeInHierarchy);
        settingsMenu.SetActive(false);
        saveMenu.SetActive(false);
        Time.timeScale = pauseMenu.activeInHierarchy? 0 : 1;
        Cursor.lockState = pauseMenu.activeInHierarchy? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = pauseMenu.activeInHierarchy;
        cameraControl.enabled = !pauseMenu.activeInHierarchy;
    }

    private void OpenSettings()
    {
        pauseMenu.SetActive(false);
        saveMenu.SetActive(false);
        settingsMenu.SetActive(true);
    }

    private void CloseSettings()
    {
        settingsMenu.SetActive(false);
        pauseMenu.SetActive(true);
    }

    private void Exit() => SceneManager.LoadScene("MainMenu");

    private void OpenLoadMenu()
    {
        isSaving = false;
        loadName.SetActive(!isSaving);
        saveName.SetActive(isSaving);
        saveMenu.SetActive(!saveMenu.activeInHierarchy);
        pauseMenu.SetActive(!saveMenu.activeInHierarchy);
    }

    private void OpenSaveMenu()
    {
        isSaving = true;
        loadName.SetActive(!isSaving);
        saveName.SetActive(isSaving);
        saveMenu.SetActive(!saveMenu.activeInHierarchy);
        pauseMenu.SetActive(!saveMenu.activeInHierarchy);
    }
}
