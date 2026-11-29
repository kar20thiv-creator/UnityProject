using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// LIFESAVER FOR FINAL TESTING DAY!
/// Different testers/professors sitting in a chair will have different heights and facing angles.
/// Press 'R' on keyboard, or wire a UI button to RecenterToDriverSeat(), to instantly align
/// the Meta Quest camera rig's CenterEyeAnchor to your exact DriverHeadTarget inside the car!
/// </summary>
public class SeatedRecenterHelper : MonoBehaviour
{
    [Tooltip("Drag the [BuildingBlock] Camera Rig root object here")]
    public Transform cameraRigRoot;

    [Tooltip("Drag CenterEyeAnchor (inside TrackingSpace of Camera Rig) here")]
    public Transform centerEyeAnchor;

    [Tooltip("Create an Empty GameObject at the exact driver eye position inside the car and drag it here")]
    public Transform driverSeatEyeTarget;

    public bool recenterOnStart = true;

    void Start()
    {
        if (recenterOnStart)
        {
            // Delay 0.5s so XR subsystem finishes initial pose update
            Invoke(nameof(RecenterToDriverSeat), 0.5f);
        }
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            RecenterToDriverSeat();
        }
    }

    public void RecenterToDriverSeat()
    {
        if (cameraRigRoot == null || centerEyeAnchor == null || driverSeatEyeTarget == null) return;

        // 1. Align horizontal yaw (Y rotation) so driver faces straight through the windshield
        float yawDifference = driverSeatEyeTarget.eulerAngles.y - centerEyeAnchor.eulerAngles.y;
        cameraRigRoot.Rotate(0f, yawDifference, 0f, Space.World);

        // 2. Shift rig position so CenterEyeAnchor lands squarely on driverSeatEyeTarget
        Vector3 positionOffset = driverSeatEyeTarget.position - centerEyeAnchor.position;
        cameraRigRoot.position += positionOffset;

        Debug.Log("[SeatedRecenterHelper] Recentered VR headset to Driver Seat!");
    }
}
