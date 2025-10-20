using UnityEngine;
using UnityEngine.InputSystem;

public class MorseInputAudio : MonoBehaviour
{
    public InputActionReference userInput;
    private AudioSource beep;

    void OnEnable()
    {
        userInput.action.started += OnPressStarted;
        userInput.action.canceled += OnPressCanceled;

        beep = GetComponent<AudioSource>();
    }

    void OnDisable()
    {
        userInput.action.started += OnPressStarted;
        userInput.action.canceled += OnPressCanceled;
    }

    private void OnPressStarted(InputAction.CallbackContext context)
    {
        beep.Play();
    }

    private void OnPressCanceled(InputAction.CallbackContext context)
    {
        beep.Stop();
    }
}
