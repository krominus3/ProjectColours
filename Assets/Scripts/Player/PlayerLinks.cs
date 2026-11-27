using UnityEngine;

public class PlayerLinks : MonoBehaviour
{
    [SerializeField] private CharacterController characterController;
    [SerializeField] private PlayerCameraControl cameraControl;
    [SerializeField] private LensInventory inventory;
    [SerializeField] private PlayerMovement movement;
    [SerializeField] private PlayerDash dash;
    
    public CharacterController CharacterController => characterController;
    public PlayerCameraControl CameraControl => cameraControl;
    public LensInventory Inventory => inventory;
    public PlayerMovement Movement => movement;
    public PlayerDash Dash => dash;

    private void Awake() {
        if (characterController == null)
            gameObject.GetComponent<CharacterController>();
        if (cameraControl == null)
            gameObject.GetComponent<PlayerCameraControl>();
        if (inventory == null)
            gameObject.GetComponent<LensInventory>();
        if (movement == null)
            gameObject.GetComponent<PlayerMovement>();
        if (dash == null)
            gameObject.GetComponent<PlayerDash>();
    }
}
