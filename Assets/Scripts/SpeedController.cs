using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SpeedController : MonoBehaviour
{
    public Slider speedSlider;

    public TMP_Text speedText;
    public TMP_Text gearText;
    public TMP_Text statusText;

    void Start()
    {
        speedSlider.onValueChanged.AddListener(UpdateSpeed);
        UpdateSpeed(speedSlider.value);
    }

    void UpdateSpeed(float speed)
    {
        Debug.Log(speed);

        speedText.text = speed.ToString("0") + " km/h";

        if ((speed < 10))
        {
            gearText.text = "1";
            statusText.text = "1st gear";
        }
        else if ((speed >= 10) && (speed < 20))
        {
            gearText.text = "2";
            statusText.text = "2nd gear";
        }
        else if ((speed >= 20) && (speed < 30))
        {
            gearText.text = "3";
            statusText.text = "3rd gear";
        }
        else if ((speed >= 30) && (speed <= 40))
        {
            gearText.text = "4";
            statusText.text = "4th gear";
        }
        else if ((speed >= 40) && (speed <= 50))
        {
            gearText.text = "5";
            statusText.text = "5th gear";
        }
    }
}