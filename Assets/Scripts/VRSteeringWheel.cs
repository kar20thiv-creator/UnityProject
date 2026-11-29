using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Attach to the 3D Steering Wheel mesh object that ALSO has Meta's
/// Grab Interaction + OneGrabRotateTransformer (Rotation Axis = Forward / Z, Min = -120, Max = +120).
/// Works with BOTH bare Hand Tracking, VR Controllers, and A/D keys!
/// </summary>
public class VRSteeringWheel : MonoBehaviour
{
    public VehicleSimulationController vehicle;

    [Header("Steering Settings")]
    [Tooltip("Maximum wheel rotation in degrees left/right (match OneGrabRotateTransformer limits)")]
    public float maxSteeringDegrees = 120f;

    [Tooltip("Local axis around which the steering wheel spins (usually Z / Forward)")]
    public Vector3 localRotationAxis = Vector3.forward;

    [Tooltip("Gently returns wheel toward 0 degrees when keyboard testing")]
    public float keyboardSteerSpeed = 140f;

    private float currentAngle = 0f;

    void Update()
    {
        // Read signed local angle around Z (or chosen axis) rotated by Meta's OneGrabRotateTransformer
        float rawAngle = GetSignedLocalAngle();

        // Optional A/D keyboard steering for quick PC testing without Meta XR Simulator
        var kb = Keyboard.current;
        if (kb != null && (kb.aKey.isPressed || kb.dKey.isPressed))
        {
            float dir = (kb.dKey.isPressed ? -1f : 0f) + (kb.aKey.isPressed ? 1f : 0f);
            rawAngle = Mathf.Clamp(rawAngle + dir * keyboardSteerSpeed * Time.deltaTime, -maxSteeringDegrees, maxSteeringDegrees);
            ApplyLocalAngle(rawAngle);
        }

        currentAngle = Mathf.Clamp(rawAngle, -maxSteeringDegrees, maxSteeringDegrees);

        // Normalize to -1 (Left) .. +1 (Right)
        // Note: Rotating Z clockwise (negative Z angle) turns right in standard Unity coordinates
        float normalizedSteer = -currentAngle / maxSteeringDegrees;

        if (vehicle != null)
        {
            vehicle.SetSteering(normalizedSteer);
        }
    }

    private float GetSignedLocalAngle()
    {
        Vector3 euler = transform.localEulerAngles;
        float angle = (Mathf.Abs(localRotationAxis.z) > 0.5f) ? euler.z :
                      (Mathf.Abs(localRotationAxis.y) > 0.5f) ? euler.y : euler.x;

        if (angle > 180f) angle -= 360f;
        return angle;
    }

    private void ApplyLocalAngle(float angle)
    {
        Vector3 euler = transform.localEulerAngles;
        if (Mathf.Abs(localRotationAxis.z) > 0.5f) euler.z = angle;
        else if (Mathf.Abs(localRotationAxis.y) > 0.5f) euler.y = angle;
        else euler.x = angle;
        transform.localEulerAngles = euler;
    }
}
