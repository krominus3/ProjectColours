using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private InputActionReference pauseAction;
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private PlayerCameraControl cameraControl;
    [SerializeField] private SaveLoadManager gameSaver;

    
    [SerializeField] private Button continueButton;
    [SerializeField] private Button saveButton;
    [SerializeField] private Button loadButton;

    private void Awake() {
        if(gameSaver == null) gameSaver = FindAnyObjectByType<SaveLoadManager>();
        pauseMenu.SetActive(false);
        pauseAction.action.performed += PauseAction;
    }

    private void OnEnable() {
        pauseAction.action.Enable();
        pauseAction.action.performed += PauseAction;

        continueButton.onClick.AddListener(Pause);

        saveButton.onClick.AddListener(gameSaver.SaveData);
        saveButton.onClick.AddListener(Pause);

        loadButton.onClick.AddListener(gameSaver.LoadData);
        loadButton.onClick.AddListener(Pause);
    }
    private void OnDisable() {
        pauseAction.action.Disable();
        pauseAction.action.performed -= PauseAction;
        continueButton.onClick.RemoveListener(Pause);
    }
    
    private void PauseAction(InputAction.CallbackContext context)
    {
        Pause();
    }

    private void Pause()
    {
        pauseMenu.SetActive(!pauseMenu.activeInHierarchy);
        Time.timeScale = pauseMenu.activeInHierarchy? 0 : 1;
        Cursor.lockState = pauseMenu.activeInHierarchy? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = pauseMenu.activeInHierarchy;
        cameraControl.enabled = !pauseMenu.activeInHierarchy;
    }
}
