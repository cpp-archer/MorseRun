using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class MorseMachineVisualUI : MonoBehaviour
{
    [Header("Références des images")]
    [SerializeField] private GameObject morseBase;     // Image normale
    [SerializeField] private GameObject morsePressed;  // Image appuyée

    [Header("Entrée du joueur (même que le MorseInputDecoder)")]
    [SerializeField] private InputActionReference morseInput;

    void Start()
    {
        // S'assurer que l'état initial est correct
        morseBase.SetActive(true);
        morsePressed.SetActive(false);
    }

    void OnEnable()
    {
        morseInput.action.started += OnPress;
        morseInput.action.canceled += OnRelease;
    }

    void OnDisable()
    {
        morseInput.action.started -= OnPress;
        morseInput.action.canceled -= OnRelease;
    }

    private void OnPress(InputAction.CallbackContext ctx)
    {
        morseBase.SetActive(false);
        morsePressed.SetActive(true);
    }

    private void OnRelease(InputAction.CallbackContext ctx)
    {
        morseBase.SetActive(true);
        morsePressed.SetActive(false);
    }
}
