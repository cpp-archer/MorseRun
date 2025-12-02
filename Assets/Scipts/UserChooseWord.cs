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

    Vector3 card1InitialPos;
    Vector3 card2InitialPos;
    Vector3 card3InitialPos;

    Vector3 card1InitialScale;
    Vector3 card2InitialScale;
    Vector3 card3InitialScale;

    [Header("Animations")]
    public float selectMoveDuration = 0.25f;
    public float selectScaleDuration = 0.18f;
    public float hideScaleDuration = 0.18f;
    public float resetDuration = 0.25f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("non");

        if (wordDisplay != null)
        {
            // store initial local positions & scales to animate back on reset
            card1InitialPos = wordDisplay.card1.transform.localPosition;
            card2InitialPos = wordDisplay.card2.transform.localPosition;
            card3InitialPos = wordDisplay.card3.transform.localPosition;

            card1InitialScale = wordDisplay.card1.transform.localScale;
            card2InitialScale = wordDisplay.card2.transform.localScale;
            card3InitialScale = wordDisplay.card3.transform.localScale;
        }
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
        yield return new WaitForSeconds(timeBetweenClicks);//sinon le choix va se faire d?s le premiers lciqu, donc faut attendre

        //TMP_Text chosenWord = null;
        if (choosen == false)
        {
            GameObject chosenCardObj = null;

            switch (clickCount)
            {
                case 1:

                    chosenWord = wordDisplay.card1Text;
                    chosenCardObj = wordDisplay.card1;
                    Debug.Log("Choix 1");
                    // hide other texts visually via scale animation
                    StartCoroutine(ScaleTo(wordDisplay.card2, Vector3.zero, hideScaleDuration));
                    StartCoroutine(ScaleTo(wordDisplay.card3, Vector3.zero, hideScaleDuration));

                    choosen = true;
                    // move chosen to center (card2 location)
                    // will be animated below

                    break;

                case 2:
                    chosenWord = wordDisplay.card2Text;
                    chosenCardObj = wordDisplay.card2;
                    Debug.Log("Choix 2");
                    StartCoroutine(ScaleTo(wordDisplay.card1, Vector3.zero, hideScaleDuration));
                    StartCoroutine(ScaleTo(wordDisplay.card3, Vector3.zero, hideScaleDuration));
                    choosen = true;

                    break;

                case 3:
                    chosenWord = wordDisplay.card3Text;
                    chosenCardObj = wordDisplay.card3;
                    Debug.Log("Choix 3");
                    StartCoroutine(ScaleTo(wordDisplay.card1, Vector3.zero, hideScaleDuration));
                    StartCoroutine(ScaleTo(wordDisplay.card2, Vector3.zero, hideScaleDuration));
                    choosen = true;

                    break;
            }

            if (chosenWord != null && chosenCardObj != null)
            {
                choosen = true;

                // animate chosen card to center (card2 position) and slightly scale up
                Vector3 targetPos = wordDisplay.card2.transform.localPosition;
                StartCoroutine(MoveTo(chosenCardObj, targetPos, selectMoveDuration));
                StartCoroutine(ScaleTo(chosenCardObj, card2InitialScale * 1.2f, selectScaleDuration));

                // also move text position to look centered (text follows parent scale/pos)
                // set a small punch effect on the chosen text
                StartCoroutine(PunchScale(chosenWord.transform, 1.18f, 0.14f));
            }

        }
        clickCount = 0;
        MorseInputDecoder.isChoosing = false;
    }

    private void OnButtonPressed(InputAction.CallbackContext callbackContext)
    {

        if (choosen == false) {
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
        // reactivate objects (in case they were hidden via SetActive elsewhere)
        wordDisplay.card1.SetActive(true);
        wordDisplay.card2.SetActive(true);
        wordDisplay.card3.SetActive(true);
        wordDisplay.card1Text.gameObject.SetActive(true);
        wordDisplay.card2Text.gameObject.SetActive(true);
        wordDisplay.card3Text.gameObject.SetActive(true);

        // animate back to initial positions & scales
        StartCoroutine(MoveTo(wordDisplay.card1, card1InitialPos, resetDuration));
        StartCoroutine(MoveTo(wordDisplay.card2, card2InitialPos, resetDuration));
        StartCoroutine(MoveTo(wordDisplay.card3, card3InitialPos, resetDuration));

        StartCoroutine(ScaleTo(wordDisplay.card1, card1InitialScale, resetDuration));
        StartCoroutine(ScaleTo(wordDisplay.card2, card2InitialScale, resetDuration));
        StartCoroutine(ScaleTo(wordDisplay.card3, card3InitialScale, resetDuration));

        // rafraichit les mots sur les 3 cartes apr?s r?initialisation
        if (wordDisplay != null)
        {
            wordDisplay.DisplayRandomWords();
        }
    }

    // simple coroutine to move localPosition smoothly
    IEnumerator MoveTo(GameObject go, Vector3 targetLocalPos, float duration)
    {
        if (go == null) yield break;
        Transform t = go.transform;
        Vector3 start = t.localPosition;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float p = Mathf.Clamp01(elapsed / duration);
            t.localPosition = Vector3.Lerp(start, targetLocalPos, EaseOutBack(p));
            yield return null;
        }
        t.localPosition = targetLocalPos;
    }

    // simple coroutine to scale smoothly
    IEnumerator ScaleTo(GameObject go, Vector3 targetScale, float duration)
    {
        if (go == null) yield break;
        Transform t = go.transform;
        Vector3 start = t.localScale;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float p = Mathf.Clamp01(elapsed / duration);
            t.localScale = Vector3.Lerp(start, targetScale, EaseOutQuad(p));
            yield return null;
        }
        t.localScale = targetScale;
    }

    // punch scale effect for a transform (scale up then back)
    IEnumerator PunchScale(Transform t, float punchAmount, float duration)
    {
        if (t == null) yield break;
        Vector3 original = t.localScale;
        float half = duration / 2f;
        // up
        float elapsed = 0f;
        while (elapsed < half)
        {
            elapsed += Time.deltaTime;
            t.localScale = Vector3.Lerp(original, original * punchAmount, EaseOutQuad(elapsed / half));
            yield return null;
        }
        // down
        elapsed = 0f;
        while (elapsed < half)
        {
            elapsed += Time.deltaTime;
            t.localScale = Vector3.Lerp(original * punchAmount, original, EaseInQuad(elapsed / half));
            yield return null;
        }
        t.localScale = original;
    }

    // easing helpers
    float EaseOutQuad(float t) => 1 - (1 - t) * (1 - t);
    float EaseInQuad(float t) => t * t;
    float EaseOutBack(float t)
    {
        float s = 1.70158f;
        t = t - 1f;
        return 1f + t * t * ((s + 1f) * t + s);
    }

    // Update is called once per frame
    void Update()
    {

    }
}
