using UnityEngine;
using System.Collections;
using NUnit.Framework;
using System;
public class Comparison : MonoBehaviour
{

    [SerializeField] private UserChooseWord userChosenWord;
    [SerializeField] private MorseInputDecoder morseDecoder;

    private string currentWord;
    private int currentIndex = 0; //savoir o� on en est du mot � taper public char
    private string lastDecodedText = "";
    //public event Action<char> OnLetterDecoded;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(WaitForWordSelection());
    }

    // Update is called once per frame
    void Update()
    {

    }

    IEnumerator WaitForWordSelection()
    {
        while (userChosenWord.chosenWord == null || string.IsNullOrEmpty(userChosenWord.chosenWord.text))
        {
            yield return null;
        }
        //yield return new WaitForEndOfFrame();
        currentWord = userChosenWord.chosenWord.text.ToUpper(); 
        currentIndex = 0;
        lastDecodedText = morseDecoder.text.text;


        while (currentIndex < currentWord.Length) 
              {
            if(morseDecoder.text.text != lastDecodedText)
            {
                string fullDecodedText = morseDecoder.text.text.ToUpper(); // Get the full decoded text and normalize
                char playerLetter = fullDecodedText[fullDecodedText.Length - 1]; // The newest letter is the last character

                char expectedLetter = currentWord[currentIndex];

                if (playerLetter == expectedLetter)
                {
                    Debug.Log("Correct! Letter " + (currentIndex + 1) + ": '" + playerLetter + "' matches '" + expectedLetter + "'.");
                    currentIndex++;
                }
                else
                {
                    Debug.LogWarning("Incorrect! Letter " + (currentIndex + 1) + ": Expected '" + expectedLetter + "', but got '" + playerLetter + "'.");
                    
                }
                lastDecodedText = morseDecoder.text.text; // Update to the new decoded text
            }
            else
            {
                yield return null; // Wait for the next frame if no new letter
            }

        }
        Debug.Log("Word completed successfully! Resetting for new word selection.");

        userChosenWord.ResetChoice();
        morseDecoder.ResetText();
        Debug.Log("Word completed successfully! Resetting for new word selection.");
        StartCoroutine(WaitForWordSelection());
    }
   
     
}



