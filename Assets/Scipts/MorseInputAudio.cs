using UnityEngine;
using UnityEngine.InputSystem;

public class MorseInputAudio : MonoBehaviour
{
    public InputActionReference userInput;
    private AudioSource beep;
    private float frequency = 440f;
    private int sampleRate = 48000;

    void OnEnable()
    {
        userInput.action.started += OnPressStarted;
        userInput.action.canceled += OnPressCanceled;

        beep = GetComponent<AudioSource>();
        beep.clip = CreateSineWaveAudioClip(0.1f);
        beep.loop = true;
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

    AudioClip CreateSineWaveAudioClip(float lengthSeconds)
    {
        int sampleCount = (int)(sampleRate * lengthSeconds);
        float[] samples = new float[sampleCount];

        for (int i = 0; i < sampleCount; i++)
        {
            samples[i] = Mathf.Sin(2 * Mathf.PI * frequency * i / sampleRate);
        }

        AudioClip clip = AudioClip.Create("SineWave", sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}
