using UnityEngine;
using UnityEngine.UI;
public class SliderController : MonoBehaviour
{
    public Text valueText;
    int progress = 0 ;
    public Slider slider;
    
    //public void OnSliderChanged(float value)
    //{
    //    valueText.text = "slider value :" + value.ToString();
    //}


    public void UpdateProgress(int value)
    {
        progress += value;
        slider.value = progress;
    }
}
