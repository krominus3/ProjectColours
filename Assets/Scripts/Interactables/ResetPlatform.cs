using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class ResetPlatform : MonoBehaviour
{
    [SerializeField] SaveLoadManager game;

    private void Awake()
    {
        if (game == null) game = FindAnyObjectByType<SaveLoadManager>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            game.ResetLevel(new InputAction.CallbackContext());
        }
    }
}
