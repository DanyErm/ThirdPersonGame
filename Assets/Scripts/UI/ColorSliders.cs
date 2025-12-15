using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ColorSlides : MonoBehaviour
{
    [SerializeField] private Slider sliderR;
    [SerializeField] private Slider sliderG;
    [SerializeField] private Slider sliderB;

    void Start()
    {
        SetSliderMinMax(sliderR, 0, 1);
        SetSliderMinMax(sliderG, 0, 1);
        SetSliderMinMax(sliderB, 0, 1);

        sliderR.GetComponent<Slider>().value = GetComponent<Image>().color.r;
        sliderG.GetComponent<Slider>().value = GetComponent<Image>().color.g;
        sliderB.GetComponent<Slider>().value = GetComponent<Image>().color.b;

        sliderR.onValueChanged.AddListener((valueR) => GetComponent<Image>().color = new Color(valueR, sliderG.value, sliderB.value));
        sliderG.onValueChanged.AddListener((valueG) => GetComponent<Image>().color = new Color(sliderR.value, valueG, sliderB.value));
        sliderB.onValueChanged.AddListener((valueB) => GetComponent<Image>().color = new Color(sliderR.value, sliderG.value, valueB));
    }


    private void SetSliderMinMax(Slider slider, float min, float max)
    {
        slider.minValue = min;
        slider.maxValue = max;
    }
}