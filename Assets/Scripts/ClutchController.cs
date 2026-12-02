using UnityEngine;
using TMPro;

public class ClutchController : MonoBehaviour
{
    public TMP_Text clutchText;

    public void SetIdle()
    {
        clutchText.text = "OFF";
        clutchText.color = Color.white;
    }

    public void SetActive()
    {
        clutchText.text = "ACTIVE";
        clutchText.color = Color.yellow;
    }

    public void SetCompleted()
    {
        clutchText.text = "COMPLETED";
        clutchText.color = Color.green;
    }
}
