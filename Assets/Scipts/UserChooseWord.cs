using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System;
using UnityEngine.InputSystem;
using NUnit.Framework;
using System.Diagnostics.Tracing;
using System.Collections.Generic;
using TMPro;

public class UserChooseWord : MonoBehaviour
{
    [SerializeField] WordDisplay_TMP wordDisplay;
    [SerializeField] WordDisplay_TMP wordDisplayCard;
    //public WordDisplay_TMP wordDisplay; 

    public InputActionReference actionClick;

    private int clickCount = 0;


    public float timeBetweenClicks = 0.5f;

    private float lastClickTime;

    private bool choosen = false;

    public TMP_Text chosenWord = null;

    public bool isChoosingWord = false;

    Vector2 card1InitialPos;
     Vector2 card2InitialPos;
     Vector2 card3InitialPos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("non");

       
            card1InitialPos = wordDisplay.card1.transform.position;
            card2InitialPos = wordDisplay.card2.transform.position;
            card3InitialPos = wordDisplay.card3.transform.position;
       


    }

    void OnEnable()
    {
        Debug.Log("test");
        actionClick.action.started += OnButtonPressed;
    }

    void OnDisable()
    {
        Debug.Log("test disable");
        actionClick.action.started -= OnButtonPressed;
    }

    IEnumerator WaitForClick()
    {
        yield return new WaitForSeconds(timeBetweenClicks);//sinon le choix va se faire dès le premiers lciqu, donc faut attendre

        //TMP_Text chosenWord = null;
        if (choosen == false)
        {

            switch (clickCount)
            {
                case 1:

                    chosenWord = wordDisplay.card1Text;
                    Debug.Log("Choix 1");
                    wordDisplay.card2Text.gameObject.SetActive(false);
                    wordDisplay.card3Text.gameObject.SetActive(false);

                    choosen = true;
                    wordDisplay.card3.gameObject.SetActive(false);
                    wordDisplay.card2.gameObject.SetActive(false);
                    wordDisplay.card1.transform.position = wordDisplay.card2.transform.position;

                    break;

                case 2:
                    chosenWord = wordDisplay.card2Text;
                    Debug.Log("Choix 2");
                    wordDisplay.card1Text.gameObject.SetActive(false);
                    wordDisplay.card3Text.gameObject.SetActive(false);
                    choosen = true;
                    wordDisplay.card1.gameObject.SetActive(false);
                    wordDisplay.card3.gameObject.SetActive(false);


                    wordDisplay.card2.transform.position = wordDisplay.card2.transform.position;

                    break;

                case 3:
                    chosenWord = wordDisplay.card3Text;
                    Debug.Log("Choix 3");
                    wordDisplay.card1Text.gameObject.SetActive(false);
                    wordDisplay.card2Text.gameObject.SetActive(false);

                    wordDisplay.card1.gameObject.SetActive(false);
                    wordDisplay.card2.gameObject.SetActive(false);
                    choosen = true;


                    wordDisplay.card3.transform.position = wordDisplay.card2.transform.position;


                    break;
            }

              if(chosenWord != null)
                {
                choosen = true;

                //chosenWord.fontSize *= 2;
                chosenWord.transform.position = wordDisplay.card2Text.transform.position;
                //wordDisplay.card2.transform.position = wordDispla

            }


        }
        clickCount = 0;
        MorseInputDecoder.isChoosing = false;
    }
    
    private void OnButtonPressed(InputAction.CallbackContext callbackContext)
    {

        if(choosen == false) {
            MorseInputDecoder.isChoosing = true;
            clickCount++;

            Debug.Log("bouton presse");

            lastClickTime = Time.time;
        

            StopAllCoroutines();
            StartCoroutine(WaitForClick());
        }

    }


    public void ResetChoice()
    {
        choosen = false;
        chosenWord = null;
        wordDisplay.card1.SetActive(true);
        wordDisplay.card2.SetActive(true);
        wordDisplay.card3.SetActive(true);
        wordDisplay.card1Text.gameObject.SetActive(true);
        wordDisplay.card2Text.gameObject.SetActive(true);
        wordDisplay.card3Text.gameObject.SetActive(true);

        wordDisplay.card1.transform.position = card1InitialPos;
        wordDisplay.card2.transform.position = card2InitialPos;
        wordDisplay.card3.transform.position = card3InitialPos;

        // rafraîchit les mots sur les 3 cartes après réinitialisation
        if (wordDisplay != null)
        {
            wordDisplay.DisplayRandomWords();
        }

        chosenWord = null;
        choosen = false;
    }

    // Update is called once per frame
    void Update()
    {

    }
}
