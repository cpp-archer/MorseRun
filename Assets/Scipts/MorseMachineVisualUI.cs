using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class MorseMachineVisualUI : MonoBehaviour
{
    [Header("Références des images")]
    [SerializeField] private GameObject morseBase;
    [SerializeField] private GameObject morsePressed;

    [Header("Entrée du joueur")]
    [SerializeField] private InputActionReference morseInput;

    [Header("Shake")]
    public float shakeMagnitude = 5f;   // en pixels
    public float shakeDuration = 0.1f;  // durée du shake

    private Coroutine pressRoutine;
    private RectTransform baseRect;
    private Vector3 baseOriginalPos;

    void Start()
    {
        if (morseBase != null)
        {
            morseBase.SetActive(true);
            baseRect = morseBase.GetComponent<RectTransform>();
            if (baseRect != null) baseOriginalPos = baseRect.anchoredPosition;
        }

        if (morsePressed != null) morsePressed.SetActive(false);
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
        if (pressRoutine != null) StopCoroutine(pressRoutine);
        pressRoutine = StartCoroutine(PlayPress(true));
    }

    private void OnRelease(InputAction.CallbackContext ctx)
    {
        if (pressRoutine != null) StopCoroutine(pressRoutine);
        pressRoutine = StartCoroutine(PlayPress(false));
    }

    IEnumerator PlayPress(bool pressed)
    {
        if (morseBase == null || morsePressed == null) yield break;

        // Basique → pressée
        morseBase.SetActive(!pressed);
        morsePressed.SetActive(pressed);

        // Shake uniquement sur la base
        if (pressed && baseRect != null)
        {
            float elapsed = 0f;
            while (elapsed < shakeDuration)
            {
                elapsed += Time.deltaTime;
                float x = Random.Range(-shakeMagnitude, shakeMagnitude);
                float y = Random.Range(-shakeMagnitude, shakeMagnitude);
                baseRect.anchoredPosition = baseOriginalPos + new Vector3(x, y, 0);
                yield return null;
            }
            baseRect.anchoredPosition = baseOriginalPos;
        }

        pressRoutine = null;
    }
}
