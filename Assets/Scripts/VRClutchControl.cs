using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Connects a 3D Virtual Clutch Button/Paddle (at cockpit hand level!) AND
/// VR Controller Left Trigger to VehicleSimulationController.SetClutch(bool).
///
/// WHY HAND-LEVEL + TRIGGER?
/// Quest headset cameras cannot see your feet, and during final demo day
/// having BOTH a pokeable/touchable 3D Clutch Pad next to the wheel AND
/// the Left Controller Index Trigger guarantees 100% reliability!
/// </summary>
public class VRClutchControl : MonoBehaviour
{
    public VehicleSimulationController vehicle;

    [Header("Visual Feedback on 3D Clutch Pad")]
    public Renderer clutchPadRenderer;
    public Color idleColor = new Color(0.15f, 0.25f, 0.35f);
    public Color pressedColor = new Color(0.15f, 0.85f, 0.45f);

    [Header("VR Controller Trigger Backup")]
    [Tooltip("Automatically binds Left VR Controller Trigger so controller users can hold trigger as clutch")]
    public bool allowLeftControllerTrigger = true;

    private InputAction leftTriggerAction;
    private bool triggerHeld = false;
    private int overlappingHands = 0;

    void OnEnable()
    {
        if (allowLeftControllerTrigger)
        {
            leftTriggerAction = new InputAction(
                name: "VRClutchTrigger",
                type: InputActionType.Value,
                binding: "<XRController>{LeftHand}/trigger"
            );
            leftTriggerAction.Enable();
        }
    }

    void OnDisable()
    {
        if (leftTriggerAction != null)
        {
            leftTriggerAction.Disable();
            leftTriggerAction.Dispose();
        }
    }

    void Start()
    {
        UpdateVisual(false);
    }

    void Update()
    {
        if (allowLeftControllerTrigger && leftTriggerAction != null)
        {
            float val = leftTriggerAction.ReadValue<float>();
            bool isDown = val > 0.4f;
            if (isDown != triggerHeld)
            {
                triggerHeld = isDown;
                ApplyClutchState(triggerHeld || overlappingHands > 0);
            }
        }
    }

    // --- Method 1: Wire Meta PokeInteractable / UI Button Events to these ---
    public void PressClutch()
    {
        ApplyClutchState(true);
    }

    public void ReleaseClutch()
    {
        ApplyClutchState(false);
    }

    public void ToggleClutch()
    {
        if (vehicle != null)
            ApplyClutchState(!vehicle.clutchPressed);
    }

    // --- Method 2: Automatic Trigger Zone (Hand or Controller touches the 3D Clutch Pad collider) ---
    private void OnTriggerEnter(Collider other)
    {
        overlappingHands++;
        ApplyClutchState(true);
    }

    private void OnTriggerExit(Collider other)
    {
        overlappingHands = Mathf.Max(0, overlappingHands - 1);
        if (overlappingHands == 0 && !triggerHeld)
        {
            ApplyClutchState(false);
        }
    }

    private void ApplyClutchState(bool pressed)
    {
        if (vehicle != null)
            vehicle.SetClutch(pressed);

        UpdateVisual(pressed);
    }

    private void UpdateVisual(bool pressed)
    {
        if (clutchPadRenderer != null)
        {
            clutchPadRenderer.material.color = pressed ? pressedColor : idleColor;
        }
    }
}
