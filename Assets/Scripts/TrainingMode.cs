using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class TrainingMode : MonoBehaviour
{
    [Header("Required References")]
    public Slider speedSlider;
    public AudioManager audioManager;

    [Header("Stage 3 Coaching Connections")]
    public ClutchController clutchController;   // Drag 'OFF' GameObject here
    public TMP_Text systemStatusText;           // Drag 'READY TO BEGIN SIMULATION' here

    [Header("Gradual Speed Settings")]
    [Tooltip("How fast the speed decreases during braking (in km/h per second)")]
    public float slowdownSpeedPerSecond = 3f;

    [Tooltip("How fast the slider sweeps to the starting 40 km/h speed")]
    public float startupSweepPerSecond = 25f;

    public void StartTraining()
    {
        StopAllCoroutines();
        StartCoroutine(SlowdownScenario());
    }

    // Smoothly moves the slider value to targetSpeed instead of jumping instantly
    IEnumerator MoveSliderGradually(float targetSpeed, float ratePerSecond)
    {
        bool previousWholeNumbers = speedSlider.wholeNumbers;
        speedSlider.wholeNumbers = false; // Allows smooth 60 FPS handle movement

        while (!Mathf.Approximately(speedSlider.value, targetSpeed))
        {
            speedSlider.value = Mathf.MoveTowards(
                speedSlider.value,
                targetSpeed,
                ratePerSecond * Time.deltaTime
            );
            yield return null;
        }

        speedSlider.value = targetSpeed;
        speedSlider.wholeNumbers = previousWholeNumbers;
    }

    IEnumerator SlowdownScenario()
    {
        // Step 1: Smoothly bring speed to 40 km/h (Gear 4)
        if (audioManager != null) audioManager.PlayNotification();
        if (clutchController != null) clutchController.SetIdle();
        if (systemStatusText != null) systemStatusText.text = "TRAINING STARTED: CRUISING AT 40 KM/H";

        yield return StartCoroutine(MoveSliderGradually(40f, startupSweepPerSecond));
        yield return new WaitForSeconds(1.5f);

        // Step 2: Gradually slow down 40 -> 35 km/h (Crosses <40 threshold -> Gear 3 pops)
        if (audioManager != null) audioManager.PlayWarning();
        if (clutchController != null) clutchController.SetActive();
        if (systemStatusText != null) systemStatusText.text = "SLOWING DOWN: PRESS CLUTCH & SHIFT TO GEAR 3";

        yield return StartCoroutine(MoveSliderGradually(35f, slowdownSpeedPerSecond));

        if (clutchController != null) clutchController.SetCompleted();
        if (audioManager != null) audioManager.PlayConfirmation();
        if (systemStatusText != null) systemStatusText.text = "GEAR 3 ENGAGED (35 KM/H)";
        yield return new WaitForSeconds(1.2f);

        // Step 3: Gradually slow down 35 -> 25 km/h (Crosses <30 threshold -> Gear 2 pops)
        if (audioManager != null) audioManager.PlayWarning();
        if (clutchController != null) clutchController.SetActive();
        if (systemStatusText != null) systemStatusText.text = "HAZARD AHEAD: PRESS CLUTCH & SHIFT TO GEAR 2";

        yield return StartCoroutine(MoveSliderGradually(25f, slowdownSpeedPerSecond));

        if (clutchController != null) clutchController.SetCompleted();
        if (audioManager != null) audioManager.PlayConfirmation();
        if (systemStatusText != null) systemStatusText.text = "GEAR 2 ENGAGED (25 KM/H)";
        yield return new WaitForSeconds(1.0f);

        // Step 4: Gradually slow down 25 -> 15 km/h (Approaching low-speed stall boundary)
        if (clutchController != null) clutchController.SetIdle();
        if (systemStatusText != null) systemStatusText.text = "DECELERATING TOWARD 15 KM/H...";

        yield return StartCoroutine(MoveSliderGradually(15f, slowdownSpeedPerSecond));

        // At 15 km/h: Trigger low-speed warning before engine lugs
        if (audioManager != null) audioManager.PlayWarning();
        if (clutchController != null) clutchController.SetActive();
        if (systemStatusText != null) systemStatusText.text = "LOW SPEED (15 KM/H): DOWNSHIFT TO GEAR 1";
        yield return new WaitForSeconds(0.8f);

        // Step 5: Gradually slow down 15 -> 10 km/h (Crosses <15 threshold -> Gear 1 pops)
        yield return StartCoroutine(MoveSliderGradually(10f, slowdownSpeedPerSecond));

        if (clutchController != null) clutchController.SetCompleted();
        if (audioManager != null) audioManager.PlayConfirmation();
        if (systemStatusText != null) systemStatusText.text = "TRAINING COMPLETE: DOWNSHIFT SUCCESSFUL";

        yield return new WaitForSeconds(2f);

        // Reset clutch & status back to ready state
        if (clutchController != null) clutchController.SetIdle();
        if (systemStatusText != null) systemStatusText.text = "READY TO BEGIN SIMULATION";
    }
}