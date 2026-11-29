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

    public void StartTraining()
    {
        StopAllCoroutines();
        StartCoroutine(SlowdownScenario());
    }

    IEnumerator SlowdownScenario()
    {
        // Step 1: Start scenario at 40 km/h (Gear 4 in your SpeedController)
        if (audioManager != null) audioManager.PlayNotification();
        if (clutchController != null) clutchController.SetIdle();
        if (systemStatusText != null) systemStatusText.text = "TRAINING STARTED: CRUISING AT 40 KM/H";

        speedSlider.value = 40;
        yield return new WaitForSeconds(2f);

        // Step 2: Slow down to 35 km/h (Downshift to Gear 3)
        if (audioManager != null) audioManager.PlayWarning();
        if (clutchController != null) clutchController.SetActive();
        if (systemStatusText != null) systemStatusText.text = "SLOWING DOWN: PRESS CLUTCH & SHIFT TO GEAR 3";

        speedSlider.value = 35;
        yield return new WaitForSeconds(1.2f);

        if (clutchController != null) clutchController.SetCompleted();
        if (audioManager != null) audioManager.PlayConfirmation();
        if (systemStatusText != null) systemStatusText.text = "GEAR 3 ENGAGED";
        yield return new WaitForSeconds(1.3f);

        // Step 3: Slow down to 25 km/h (Downshift to Gear 2)
        if (audioManager != null) audioManager.PlayWarning();
        if (clutchController != null) clutchController.SetActive();
        if (systemStatusText != null) systemStatusText.text = "HAZARD AHEAD: PRESS CLUTCH & SHIFT TO GEAR 2";

        speedSlider.value = 25;
        yield return new WaitForSeconds(1.2f);

        if (clutchController != null) clutchController.SetCompleted();
        if (audioManager != null) audioManager.PlayConfirmation();
        if (systemStatusText != null) systemStatusText.text = "GEAR 2 ENGAGED";
        yield return new WaitForSeconds(1.3f);

        // Step 4: Slow down to 15 km/h -> 10 km/h (Downshift to Gear 1 before engine lugs)
        if (audioManager != null) audioManager.PlayWarning();
        if (clutchController != null) clutchController.SetActive();
        if (systemStatusText != null) systemStatusText.text = "LOW SPEED (15 KM/H): DOWNSHIFT TO PREVENT STALL";

        speedSlider.value = 15;
        yield return new WaitForSeconds(1.5f);

        speedSlider.value = 10;
        if (clutchController != null) clutchController.SetCompleted();
        if (audioManager != null) audioManager.PlayConfirmation();
        if (systemStatusText != null) systemStatusText.text = "TRAINING COMPLETE: DOWNSHIFT SUCCESSFUL";

        yield return new WaitForSeconds(2f);

        // Reset clutch & status back to ready state
        if (clutchController != null) clutchController.SetIdle();
        if (systemStatusText != null) systemStatusText.text = "READY TO BEGIN SIMULATION";
    }
}