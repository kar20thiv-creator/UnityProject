using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

/// <summary>
/// Central source of truth for the VR Driving & Gear Coach Simulator.
/// Bridges 3D VR controls (Steering, Gear Lever, Clutch) with your existing
/// Stage 3 scripts (SpeedController, ClutchController, Gear_Animation, AudioManager).
/// </summary>
public class VehicleSimulationController : MonoBehaviour
{
    [Header("=== Existing Stage 3 Dashboard References ===")]
    [Tooltip("Drag SpeedSlider from GearShift_Stage1/Dashboard here. Driving this slider automatically updates SpeedController & Gear_Animation!")]
    public Slider speedSlider;

    [Tooltip("Drag 'OFF' GameObject (which has ClutchController.cs) here")]
    public ClutchController clutchController;

    [Tooltip("Drag 'SpeedManager' (which has AudioManager.cs) here")]
    public AudioManager audioManager;

    [Tooltip("Drag 'READY TO BEGIN SIMULATION' TMP_Text from StatusPanel here")]
    public TMP_Text systemStatusText;

    [Tooltip("Optional: Add a TMP_Text on the dashboard or gear stick to show the learner's ACTUAL engaged gear")]
    public TMP_Text currentEngagedGearText;

    [Header("=== Optional Extra Realistic Audio Sources ===")]
    [Tooltip("Optional looping engine hum AudioSource (pitch scales with speed/gear mismatch)")]
    public AudioSource engineLoopSource;

    [Tooltip("Optional gear-grinding sound clip when shifting without clutch")]
    public AudioClip gearGrindClip;

    [Tooltip("Optional engine-stall sound clip")]
    public AudioClip engineStallClip;

    [Header("=== Live Vehicle State (Read-Only in Inspector) ===")]
    public float currentSpeed = 0f;          // km/h
    public float targetSpeed = 0f;           // km/h (set by scenario or manual test keys)
    public int currentGear = 0;              // 0 = Neutral, 1..5 = Gears
    public int recommendedGear = 1;          // Matches SpeedController.cs thresholds
    public bool clutchPressed = false;
    public float steeringAngle = 0f;         // -1 (full left) to +1 (full right)
    public bool isEngineStalled = false;

    [Header("=== Simulation Tuning ===")]
    public float accelerationRate = 5f;      // km/h per second
    public float decelerationRate = 4f;      // km/h per second
    public float luggingStallDelay = 4.5f;   // Seconds of severe gear mismatch before stall
    public bool enableKeyboardDebug = true;  // Allows PC testing even without VR Simulator!

    [Header("=== Learner Evaluation Metrics ===")]
    public int correctShifts = 0;
    public int clutchFaults = 0;
    public int wrongGearFaults = 0;
    public int stallCount = 0;

    private float mismatchTimer = 0f;
    private int lastWarnedRecommendedGear = -1;

    void Start()
    {
        if (speedSlider != null)
        {
            // Smooth 72/90 FPS movement in VR (same fix as your stage3 commit 36fc061)
            speedSlider.wholeNumbers = false;
            speedSlider.interactable = false; // Driven by simulation, not manual dragging
        }

        if (clutchController != null)
            clutchController.SetIdle();

        UpdateEngagedGearDisplay();
        SetStatusMessage("SIT COMFORTABLY. PRESS CLUTCH & SHIFT TO GEAR 1 TO START.");
    }

    void Update()
    {
        if (enableKeyboardDebug)
        {
            HandleKeyboardDebugInput();
        }

        // 1. Smoothly move currentSpeed toward targetSpeed (unless stalled)
        if (isEngineStalled)
        {
            currentSpeed = Mathf.MoveTowards(currentSpeed, 0f, decelerationRate * 2.5f * Time.deltaTime);
        }
        else
        {
            float rate = (targetSpeed > currentSpeed) ? accelerationRate : decelerationRate;
            currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, rate * Time.deltaTime);
        }

        // 2. Drive your existing Stage 3 SpeedSlider -> triggers SpeedController & Gear_Animation!
        if (speedSlider != null)
        {
            speedSlider.value = currentSpeed;
        }

        // 3. Compute Recommended Gear using exact same thresholds as SpeedController.cs
        recommendedGear = CalculateRecommendedGear(currentSpeed);

        // 4. Prompt learner when recommended gear changes
        CheckGearCoachingPrompt();

        // 5. Check for Engine Lugging / Stall condition
        CheckEngineLugging();

        // 6. Modulate optional engine sound pitch
        UpdateEngineAudio();
    }

    /// <summary>
    /// Exact match with Assets/Scripts/SpeedController.cs thresholds.
    /// </summary>
    public int CalculateRecommendedGear(float speed)
    {
        if (speed < 15f) return 1;
        if (speed < 30f) return 2;
        if (speed < 40f) return 3;
        if (speed <= 55f) return 4;
        return 5;
    }

    /// <summary>
    /// Called by VRClutchControl (3D poke pad, controller trigger, or Space/C key).
    /// </summary>
    public void SetClutch(bool pressed)
    {
        if (clutchPressed == pressed) return;
        clutchPressed = pressed;

        if (clutchController != null)
        {
            if (pressed)
                clutchController.SetActive(); // Yellow "ACTIVE"
            else
                clutchController.SetIdle();   // White "OFF"
        }

        // Recover from engine stall if learner presses clutch and is in Neutral or Gear 1
        if (isEngineStalled && clutchPressed && currentGear <= 1)
        {
            isEngineStalled = false;
            mismatchTimer = 0f;
            if (audioManager != null) audioManager.PlayNotification();
            SetStatusMessage("ENGINE RESTARTED! SHIFT TO RECOMMENDED GEAR.");
        }
    }

    /// <summary>
    /// Called by VRGearLever when the learner moves the virtual gear stick into a slot (0=N, 1..5).
    /// Returns true if the gear shift succeeded, false if blocked due to missing clutch.
    /// </summary>
    public bool TryShiftGear(int requestedGear)
    {
        if (requestedGear == currentGear) return true;

        // RULE 1: Must hold clutch to shift gears!
        if (!clutchPressed)
        {
            clutchFaults++;
            PlayFaultAudio(gearGrindClip);
            if (clutchController != null) clutchController.SetActive();
            SetStatusMessage("FAULT: HOLD CLUTCH BEFORE SHIFTING GEARS!");
            return false;
        }

        // Clutch IS pressed -> engage the new gear
        currentGear = Mathf.Clamp(requestedGear, 0, 5);
        UpdateEngagedGearDisplay();
        mismatchTimer = 0f;

        if (currentGear == 0)
        {
            SetStatusMessage("NEUTRAL ENGAGED.");
            return true;
        }

        // RULE 2: Validate against recommendedGear
        if (currentGear == recommendedGear)
        {
            correctShifts++;
            if (clutchController != null) clutchController.SetCompleted(); // Green "COMPLETED"
            if (audioManager != null) audioManager.PlayConfirmation();
            SetStatusMessage($"GREAT SHIFT! GEAR {currentGear} MATCHES {currentSpeed:0} KM/H");
        }
        else if (currentGear > recommendedGear)
        {
            wrongGearFaults++;
            if (audioManager != null) audioManager.PlayWarning();
            SetStatusMessage($"WARNING: GEAR {currentGear} TOO HIGH FOR {currentSpeed:0} KM/H! DOWNSHIFT TO GEAR {recommendedGear}");
        }
        else
        {
            wrongGearFaults++;
            if (audioManager != null) audioManager.PlayWarning();
            SetStatusMessage($"WARNING: GEAR {currentGear} TOO LOW FOR {currentSpeed:0} KM/H! UPSHIFT TO GEAR {recommendedGear}");
        }

        return true;
    }

    /// <summary>
    /// Called by VRSteeringWheel (-1f full left to +1f full right).
    /// </summary>
    public void SetSteering(float normalizedAngle)
    {
        steeringAngle = Mathf.Clamp(normalizedAngle, -1f, 1f);
    }

    private void CheckGearCoachingPrompt()
    {
        if (isEngineStalled || currentSpeed < 1f) return;

        if (recommendedGear != currentGear && recommendedGear != lastWarnedRecommendedGear)
        {
            lastWarnedRecommendedGear = recommendedGear;
            if (audioManager != null) audioManager.PlayNotification();
            if (clutchController != null && !clutchPressed) clutchController.SetActive();
            SetStatusMessage($"SPEED {currentSpeed:0} KM/H -> PRESS CLUTCH & SHIFT TO GEAR {recommendedGear}");
        }
        else if (recommendedGear == currentGear)
        {
            lastWarnedRecommendedGear = recommendedGear;
        }
    }

    private void CheckEngineLugging()
    {
        // Engine lugs when car is moving slowly in a much higher gear without holding clutch
        bool isLugging = !isEngineStalled
                         && !clutchPressed
                         && currentSpeed > 2f
                         && (currentGear - recommendedGear >= 2 || (currentSpeed < 15f && currentGear >= 3));

        if (isLugging)
        {
            mismatchTimer += Time.deltaTime;
            if (mismatchTimer >= luggingStallDelay)
            {
                TriggerEngineStall();
            }
        }
        else
        {
            mismatchTimer = Mathf.Max(0f, mismatchTimer - Time.deltaTime);
        }
    }

    private void TriggerEngineStall()
    {
        isEngineStalled = true;
        stallCount++;
        targetSpeed = 0f;
        PlayFaultAudio(engineStallClip);
        if (clutchController != null) clutchController.SetActive();
        SetStatusMessage("ENGINE STALLED! HOLD CLUTCH & SHIFT TO GEAR 1 TO RESTART.");
    }

    private void PlayFaultAudio(AudioClip specificClip)
    {
        if (audioManager != null)
        {
            if (specificClip != null && audioManager.audioSource != null)
                audioManager.audioSource.PlayOneShot(specificClip);
            else
                audioManager.PlayWarning();
        }
    }

    private void UpdateEngineAudio()
    {
        if (engineLoopSource == null) return;

        if (isEngineStalled)
        {
            engineLoopSource.pitch = Mathf.Lerp(engineLoopSource.pitch, 0.3f, Time.deltaTime * 5f);
            return;
        }

        // Simulate RPM feel from ratio of speed to current gear
        int effectiveGear = Mathf.Max(1, currentGear);
        float idealSpeedForGear = effectiveGear * 14f;
        float rpmRatio = Mathf.Clamp(currentSpeed / idealSpeedForGear, 0.5f, 2.0f);
        engineLoopSource.pitch = Mathf.Lerp(engineLoopSource.pitch, 0.7f + rpmRatio * 0.65f, Time.deltaTime * 4f);
    }

    private void UpdateEngagedGearDisplay()
    {
        if (currentEngagedGearText != null)
        {
            currentEngagedGearText.text = (currentGear == 0) ? "N" : currentGear.ToString();
        }
    }

    public void SetStatusMessage(string msg)
    {
        if (systemStatusText != null)
            systemStatusText.text = msg;
    }

    public void ResetMetrics()
    {
        correctShifts = 0;
        clutchFaults = 0;
        wrongGearFaults = 0;
        stallCount = 0;
        isEngineStalled = false;
        mismatchTimer = 0f;
    }

    private void HandleKeyboardDebugInput()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        // Hold C for Clutch on PC keyboard
        if (kb.cKey.wasPressedThisFrame) SetClutch(true);
        if (kb.cKey.wasReleasedThisFrame) SetClutch(false);

        // 0 = Neutral, 1-5 = Gears
        if (kb.digit0Key.wasPressedThisFrame) TryShiftGear(0);
        if (kb.digit1Key.wasPressedThisFrame) TryShiftGear(1);
        if (kb.digit2Key.wasPressedThisFrame) TryShiftGear(2);
        if (kb.digit3Key.wasPressedThisFrame) TryShiftGear(3);
        if (kb.digit4Key.wasPressedThisFrame) TryShiftGear(4);
        if (kb.digit5Key.wasPressedThisFrame) TryShiftGear(5);

        // Manual speed nudge with Up/Down arrows for quick desk testing
        if (kb.upArrowKey.isPressed) targetSpeed = Mathf.Clamp(targetSpeed + 15f * Time.deltaTime, 0f, 80f);
        if (kb.downArrowKey.isPressed) targetSpeed = Mathf.Clamp(targetSpeed - 15f * Time.deltaTime, 0f, 80f);
    }
}
