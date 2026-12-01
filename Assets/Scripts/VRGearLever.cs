using UnityEngine;

/// <summary>
/// Sequential / Multi-Slot Virtual Gear Lever for VR Hand Tracking + Controllers.
/// Attach to the Gear Stick Pivot object that has Meta's Grab Interaction +
/// OneGrabRotateTransformer (Rotation Axis = Right / X, Min Angle = -35, Max Angle = +35).
///
/// Supports TWO intuitive VR modes (toggleable in Inspector):
///   1. Multi-Stop Lever Angle (-35 deg to +35 deg mapped across Neutral & Gears 1..5) - Easiest in VR!
///   2. Trigger-Gate Slots (place 6 small Sphere Trigger colliders named Gate_N, Gate_1..Gate_5).
/// </summary>
public class VRGearLever : MonoBehaviour
{
    public VehicleSimulationController vehicle;

    public enum ShifterMode
    {
        LinearAngleNotches, // Tilt lever forward/back through notched positions N, 1, 2, 3, 4, 5
        TriggerGates        // Move knob into 3D H-pattern trigger colliders
    }

    [Header("Shifter Mode")]
    public ShifterMode mode = ShifterMode.LinearAngleNotches;

    [Header("Linear Angle Notches (-35 deg to +35 deg on X axis)")]
    public float minLeverAngle = -30f; // Neutral
    public float maxLeverAngle = 30f;  // Gear 5
    public bool snapVisualWhenRejected = true;

    private int lastDetectedSlot = 0;
    private float lastValidAngle = -30f;

    void Start()
    {
        if (mode == ShifterMode.LinearAngleNotches)
        {
            lastValidAngle = GetAngleForGear(0);
            SetLocalXAngle(lastValidAngle);
        }
    }

    void Update()
    {
        if (mode != ShifterMode.LinearAngleNotches || vehicle == null) return;

        float xAngle = transform.localEulerAngles.x;
        if (xAngle > 180f) xAngle -= 360f;

        // Map [minLeverAngle .. maxLeverAngle] -> 6 notches (0 = Neutral, 1..5 = Gears 1..5)
        float t = Mathf.InverseLerp(minLeverAngle, maxLeverAngle, xAngle);
        int candidateGear = Mathf.RoundToInt(t * 5f);

        if (candidateGear != lastDetectedSlot)
        {
            bool accepted = vehicle.TryShiftGear(candidateGear);
            if (accepted)
            {
                lastDetectedSlot = candidateGear;
                lastValidAngle = GetAngleForGear(candidateGear);
            }
            else if (snapVisualWhenRejected)
            {
                // Bounce lever back to previous valid gear if learner forgot clutch!
                SetLocalXAngle(lastValidAngle);
            }
        }
    }

    /// <summary>
    /// Optional H-Pattern mode: Attach SphereColliders (IsTrigger = true) named
    /// "Gate_0", "Gate_1", "Gate_2", "Gate_3", "Gate_4", "Gate_5" around the shifter knob.
    /// </summary>
    private void OnTriggerEnter(Collider other)
    {
        if (mode != ShifterMode.TriggerGates || vehicle == null) return;

        if (other.name.StartsWith("Gate_"))
        {
            if (int.TryParse(other.name.Substring(5), out int gateGear))
            {
                vehicle.TryShiftGear(gateGear);
            }
        }
    }

    private float GetAngleForGear(int gear)
    {
        float normalized = Mathf.Clamp01(gear / 5f);
        return Mathf.Lerp(minLeverAngle, maxLeverAngle, normalized);
    }

    private void SetLocalXAngle(float angle)
    {
        Vector3 e = transform.localEulerAngles;
        e.x = angle;
        transform.localEulerAngles = e;
    }
}
