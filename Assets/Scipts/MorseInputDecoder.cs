using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class MorseInputDecoder : MonoBehaviour
{
    public InputActionReference userInput;
    private float durationThreshold = 0.3f;
    private float timeBetweenLetters = 0.5f;

    private float pressStartTime;
    private bool isPressed = false;
    private string currentCode = "";
    private float timeSinceLastPress;

    private string fullCode = "";
    private string fullText = "";

    public TMP_Text morse;
    public TMP_Text text;

    public static bool isChoosing = false;

    [SerializeField] private UserChooseWord chosenWord;

    private int nbErrors = 0;


    private int currentIndex = 0;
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

        morse.text = fullCode;
        text.text = fullText;
    }

    void OnDisable()
    {
        userInput.action.started -= OnPressStarted;
        userInput.action.canceled -= OnPressCanceled;
    }

    private void OnPressStarted(InputAction.CallbackContext context)
    {
        if (isChoosing) return;
        pressStartTime = Time.time;
        
        isPressed = true;
    }

    private void OnPressCanceled(InputAction.CallbackContext context)
    {
        if (isChoosing) return;
        float pressDuration = Time.time - pressStartTime;
        isPressed = false;

        if (pressDuration > durationThreshold)
        {
            currentCode += '-';
            //fullCode += '-';
        }
        else
        {
            currentCode += '.';
            //fullCode += '.';
        }

        timeSinceLastPress = 0f;
    }

    //private void DecodeMorse()
    //{
    //    if (currentCode == "")
    //        return;

    //    char letter = morseCodes.TryGetValue(currentCode, out letter) ? letter : '?';

    //    if (letter != '?')
    //    {
    //        char expectedLetter = chosenWord.chosenWord.text.ToUpper()[currentIndex];


    //        if (expectedLetter == letter)
    //        {
    //            fullCode += currentCode + ' ';
    //            fullText += letter;

    //            morse.text = fullCode;
    //            text.text = fullText;
    //            currentIndex++;
    //        }


    //    }

    //    currentCode = "";
    //}


        private void DecodeMorse()
    {
        if (string.IsNullOrEmpty(currentCode))
            return;

        char letter;
        if (!morseCodes.TryGetValue(currentCode, out letter)) letter = '?';

        if (chosenWord != null && chosenWord.chosenWord != null && !string.IsNullOrEmpty(chosenWord.chosenWord.text))
        {
            string target = chosenWord.chosenWord.text.ToUpper();

            if (currentIndex < target.Length)
            {
                char expectedLetter = target[currentIndex];

                if (letter == expectedLetter)
                {
                    
                    fullCode += currentCode + " ";
                    fullText += letter;

                    morse.text = fullCode;
                    text.text = fullText;

                    currentIndex++;
                    Debug.Log($"Correct: '{letter}' correspond à '{expectedLetter}'");
                }
                else
                {
                    
                    Debug.LogWarning($" Incorrect: attendu '{expectedLetter}', reçu '{letter}'");

                    nbErrors++;
                    if (nbErrors >= 3)
                    {
                        Debug.Log("3 erreurs ! Réinitialisation du mot.");
                        chosenWord.ResetChoice();
                        ResetText();
                        nbErrors = 0;
                    }
                }
            }
        }

        currentCode = "";
    }

    void Update()
    {
        if (!isPressed)
        { 
            timeSinceLastPress += Time.deltaTime;

            if (timeSinceLastPress > timeBetweenLetters)
            { 
                DecodeMorse(); 
            }

        }
    }

    public void ResetText()
    {
        fullText = "";
        text.text = "";
        morse.text = "";
        fullCode = "";
        currentIndex = 0;
    }
}


