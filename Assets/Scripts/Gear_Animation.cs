using UnityEngine;
using TMPro;
using System.Collections;


public class Gear_Animation : MonoBehaviour
{
    public TMP_Text gearText;

    public float animationDuration = 0.25f;
    public float scaleAmount = 1.4f;

    private Vector3 originalScale;
    private string previousGear = "";

    void Start()
    {
        originalScale = gearText.transform.localScale;
    }

    void Update()
    {
         if (gearText.text != previousGear)
        {
            previousGear = gearText.text;

            StopAllCoroutines();

            StartCoroutine(PopAnimation());
        }
    }

    IEnumerator PopAnimation()
    {
        float timer = 0f;

        while (timer < animationDuration)
        {
            float progress = timer / animationDuration;

            gearText.transform.localScale = Vector3.Lerp(
                originalScale,
                originalScale * scaleAmount,
                progress
            );

            timer += Time.deltaTime;

            yield return null;
        }

        gearText.transform.localScale = originalScale;
    }
}
