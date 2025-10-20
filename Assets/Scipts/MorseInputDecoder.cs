using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class MorseInputDecoder : MonoBehaviour
{
    public InputActionReference userInput;

    private float pressStartTime;
    private bool isPressed = false;
    private string currentCode = "";
    private float durationThreshold = 0.4f;
    private float timeBetweenLetters = 1f;
    private float timeSinceLastPress;

    private Dictionary<string, char> morseCodes = new Dictionary<string, char>()
    {
        {".-", 'A'},
        {"-...", 'B'},
        {"-.-.", 'C'},
        {"-..", 'D'},
        {".", 'E'},
        {"..-.", 'F'},
        {"--.", 'G'},
        {"....", 'H'},
        {"..", 'I'},
        {".---", 'J'},
        {"-.-", 'K'},
        {".-..", 'L'},
        {"--", 'M'},
        {"-.", 'N'},
        {"---", 'O'},
        {".--.", 'P'},
        {"--.-", 'Q'},
        {".-.", 'R'},
        {"...", 'S'},
        {"-", 'T'},
        {"..-", 'U'},
        {"...-", 'V'},
        {".--", 'W'},
        {"-..-", 'X'},
        {"-.--", 'Y'},
        {"--..", 'Z'}
    };

    void OnEnable()
    {
        userInput.action.started += OnPressStarted;
        userInput.action.canceled += OnPressCanceled;
    }

    void OnDisable()
    {
        userInput.action.started += OnPressStarted;
        userInput.action.canceled += OnPressCanceled;
    }

    private void OnPressStarted(InputAction.CallbackContext context)
    {
        pressStartTime = Time.time;
        isPressed = true;
    }

    private void OnPressCanceled(InputAction.CallbackContext context)
    {
        float pressDuration = Time.time - pressStartTime;
        isPressed = false;

        if (pressDuration > durationThreshold)
            currentCode += '-';
        else
            currentCode += '.';

        timeSinceLastPress = 0f;

        //Debug.Log(currentCode);
    }

    private void DecodeMorse()
    {
        if (currentCode == "")
            return;

        char letter = morseCodes.TryGetValue(currentCode, out letter) ? letter : '?';

        if (letter != '?')
            Debug.Log("Lettre : " + letter);

        currentCode = "";
    }

    void Start()
    {

    }

    void Update()
    {
        if (!isPressed)
            timeSinceLastPress += Time.deltaTime;

        if (timeSinceLastPress > timeBetweenLetters)
            DecodeMorse();
    }
}
