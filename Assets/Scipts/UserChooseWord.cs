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

    public InputActionReference actionClick;

    private int clickCount = 0;

    //public textmeshprougui word1;
    //public textmeshprougui word2;
    //public textmeshprougui word3;
    //public textmeshprougui chosenword;

    public float timeBetweenClicks = 0.5f;

    private float lastClickTime;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("non");

    }

    void OnEnable()
    {
        Debug.Log("test");
        actionClick.action.performed += OnButtonPressed;
    }

    void OnDisable()
    {
        Debug.Log("test disable");
        actionClick.action.performed -= OnButtonPressed;
    }

    IEnumerator WaitForClick()
    {
        yield return new WaitForSeconds(timeBetweenClicks);//sinon le choix va se faire dès le premiers lciqu, donc faut attendre

        
            switch (clickCount)
            {
                case 1:
                    //chosenWord = word1.text;
                    Debug.Log("Choix 1");

                    break;

                case 2:
                    //chosenWord = word2.text;
                    Debug.Log("Choix 2");

                    break;

                case 3:
                    //chosenWord = word3.text;
                    Debug.Log("Choix 3");
                    break;
            }
        
        clickCount = 0;
    }

    private void OnButtonPressed(InputAction.CallbackContext callbackContext)
    {
        clickCount++;

        Debug.Log("bouton presse");

        lastClickTime = Time.time;

        StopAllCoroutines();
        StartCoroutine(WaitForClick());

    }

    // Update is called once per frame
    void Update()
    {

    }
}
