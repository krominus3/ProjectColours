
using UnityEngine;
using UnityEngine.InputSystem;

public class AudioTest : MonoBehaviour
{
    private float masterVolume = 1f;
    private float sfxVolume = 1f;
    private float musicVolume = 1f;
    [SerializeField] private AudioClip music1;
    [SerializeField] private AudioClip music2;
    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            AudioManager.Instance.PlaySound("Explosion");
        }

        //if (Keyboard.current.f1Key.wasPressedThisFrame)
        //{
        //    AudioManager.Instance.SetSFXVolume(0.2f);
        //}

        //if (Keyboard.current.f2Key.wasPressedThisFrame)
        //{
        //    AudioManager.Instance.SetSFXVolume(1f);
        //}

        //if (Keyboard.current.f3Key.wasPressedThisFrame)
        //{
        //    AudioManager.Instance.SetMasterVolume(0.2f);
        //}

        //if (Keyboard.current.f4Key.wasPressedThisFrame)
        //{
        //    AudioManager.Instance.SetMasterVolume(1f);
        //}
        //if (Keyboard.current.mKey.wasPressedThisFrame)
        //{
        //    AudioManager.Instance.PlayMusic(testMusic);
        //}

        if (Keyboard.current.nKey.wasPressedThisFrame)
        {
            AudioManager.Instance.StopMusic();
        }

        if (Keyboard.current.f1Key.wasPressedThisFrame)
        {
            masterVolume = 0.3f;
            AudioManager.Instance.SetMasterVolume(masterVolume);
            Debug.Log("Master Volume: 30%");
        }

        if (Keyboard.current.f2Key.wasPressedThisFrame)
        {
            sfxVolume = 0.2f;
            AudioManager.Instance.SetSFXVolume(sfxVolume);
            Debug.Log("SFX Volume: 20%");
        }

        if (Keyboard.current.f3Key.wasPressedThisFrame)
        {
            musicVolume = 0.2f;
            AudioManager.Instance.SetMusicVolume(musicVolume);
            Debug.Log("Music Volume: 20%");
        }

        if (Keyboard.current.f4Key.wasPressedThisFrame)
        {
            masterVolume = 1f;
            sfxVolume = 1f;
            musicVolume = 1f;

            AudioManager.Instance.SetMasterVolume(masterVolume);
            AudioManager.Instance.SetSFXVolume(sfxVolume);
            AudioManager.Instance.SetMusicVolume(musicVolume);

            Debug.Log("All volumes restored to 100%");
        }

        if (Keyboard.current.digit4Key.wasPressedThisFrame)
        {
            AudioManager.Instance.PlayMusic(music1, 2f);
            Debug.Log("Playing Music 1");
        }

        if (Keyboard.current.digit5Key.wasPressedThisFrame)
        {
            AudioManager.Instance.PlayMusic(music2, 2f);
            Debug.Log("Playing Music 2");
        }

        if (Keyboard.current.digit6Key.wasPressedThisFrame)
        {
            AudioManager.Instance.StopMusic(2f);
            Debug.Log("Stopping Music");
        }

        if (Keyboard.current.rightArrowKey.wasPressedThisFrame)
        {
            AudioManager.Instance.NextTrack();
        }

        if (Keyboard.current.leftArrowKey.wasPressedThisFrame)
        {
            AudioManager.Instance.PreviousTrack();
        }
    }
}
