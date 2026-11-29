using System.Collections;
using UnityEngine;

/// <summary>
/// Upgraded VR version of your Stage 3 TrainingMode.cs!
/// Programs vehicle speed like a driving lesson (acceleration, cruising, hazard slowdown, speed-breaker)
/// while grading the learner's REAL VR clutch + gear-shifting actions.
/// Wire your StartTrainingBtn OnClick() to StartVRScenario().
/// </summary>
public class VRDrivingScenario : MonoBehaviour
{
    public VehicleSimulationController vehicle;

    [System.Serializable]
    public struct ScenarioPhase
    {
        public string instruction;
        public float targetSpeedKmh;
        public float holdDurationSeconds;
    }

    [Header("Configurable Indian Road Coaching Scenario")]
    public ScenarioPhase[] phases = new ScenarioPhase[]
    {
        new ScenarioPhase { instruction = "PHASE 1: PULLING AWAY -> SHIFT TO GEAR 1", targetSpeedKmh = 12f, holdDurationSeconds = 5f },
        new ScenarioPhase { instruction = "PHASE 2: ACCELERATING -> UPSHIFT TO GEAR 2", targetSpeedKmh = 24f, holdDurationSeconds = 6f },
        new ScenarioPhase { instruction = "PHASE 3: CLEAR ROAD -> UPSHIFT TO GEAR 3", targetSpeedKmh = 35f, holdDurationSeconds = 6f },
        new ScenarioPhase { instruction = "PHASE 4: HIGHWAY CRUISE -> UPSHIFT TO GEAR 4", targetSpeedKmh = 46f, holdDurationSeconds = 6f },
        new ScenarioPhase { instruction = "PHASE 5: TRAFFIC AHEAD! SLOWING TO 33 KM/H -> DOWNSHIFT TO GEAR 3", targetSpeedKmh = 33f, holdDurationSeconds = 6f },
        new ScenarioPhase { instruction = "PHASE 6: SPEED BREAKER AHEAD! SLOWING TO 20 KM/H -> DOWNSHIFT TO GEAR 2", targetSpeedKmh = 20f, holdDurationSeconds = 6f },
        new ScenarioPhase { instruction = "PHASE 7: HEAVY CRAWL (10 KM/H) -> DOWNSHIFT TO GEAR 1 BEFORE STALL!", targetSpeedKmh = 10f, holdDurationSeconds = 6f },
        new ScenarioPhase { instruction = "PHASE 8: STOPPING SAFELY -> HOLD CLUTCH & SHIFT TO NEUTRAL", targetSpeedKmh = 0f, holdDurationSeconds = 3f }
    };

    private Coroutine activeRoutine;

    public void StartVRScenario()
    {
        if (vehicle == null) return;

        if (activeRoutine != null)
            StopCoroutine(activeRoutine);

        activeRoutine = StartCoroutine(RunScenarioRoutine());
    }

    private IEnumerator RunScenarioRoutine()
    {
        vehicle.ResetMetrics();
        if (vehicle.audioManager != null)
            vehicle.audioManager.PlayNotification();

        vehicle.SetStatusMessage("VR DRIVING LESSON STARTING...");
        yield return new WaitForSeconds(2f);

        foreach (var phase in phases)
        {
            // Wait if stalled until learner recovers
            while (vehicle.isEngineStalled)
            {
                yield return null;
            }

            vehicle.SetStatusMessage(phase.instruction);
            vehicle.targetSpeed = phase.targetSpeedKmh;

            // Wait until vehicle reaches near target speed, then give learner holdDurationSeconds
            while (!vehicle.isEngineStalled && Mathf.Abs(vehicle.currentSpeed - phase.targetSpeedKmh) > 1.5f)
            {
                yield return null;
            }

            float timer = 0f;
            while (timer < phase.holdDurationSeconds)
            {
                if (!vehicle.isEngineStalled)
                    timer += Time.deltaTime;
                yield return null;
            }
        }

        // Calculate final evaluation score (out of 100)
        int penalty = (vehicle.clutchFaults * 10) + (vehicle.wrongGearFaults * 8) + (vehicle.stallCount * 20);
        int finalScore = Mathf.Clamp(100 - penalty, 0, 100);

        if (vehicle.audioManager != null)
            vehicle.audioManager.PlayConfirmation();

        vehicle.SetStatusMessage(
            $"LESSON COMPLETE! SCORE: {finalScore}/100 | GOOD SHIFTS: {vehicle.correctShifts} | CLUTCH FAULTS: {vehicle.clutchFaults} | STALLS: {vehicle.stallCount}"
        );
    }
}
