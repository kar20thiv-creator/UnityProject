using UnityEngine;

/// <summary>
/// Creates the illusion of driving forward down an endless road WITHOUT moving the car or VR rig!
/// (Moving the road backward instead of moving the car avoids VR motion-sickness & physics bugs.)
///
/// Setup:
/// 1. Create an empty parent GameObject at (0, 0, 0) and attach this script.
/// 2. Place 3 or 4 identical road tiles as children lined up along +Z (e.g., Z = 0, 20, 40, 60).
/// 3. Set tileLength to the Z-length of one tile (e.g., 20).
/// </summary>
public class EndlessRoadScroller : MonoBehaviour
{
    public VehicleSimulationController vehicle;

    [Header("Road Tile Recycling")]
    public Transform[] roadTiles;
    public float tileLength = 20f;
    public float recycleBehindZ = -20f;

    [Header("Subtle Lane Shift from Steering Wheel")]
    public float maxLaneOffset = 1.8f;
    public float steeringResponseSpeed = 2.0f;

    private float currentLateralX = 0f;

    void Update()
    {
        if (vehicle == null || roadTiles == null || roadTiles.Length == 0) return;

        // Convert km/h to meters per second (km/h / 3.6)
        float speedMetersPerSec = vehicle.currentSpeed / 3.6f;

        // Move tiles backward along -Z to make the stationary car feel like it is moving forward
        float deltaZ = speedMetersPerSec * Time.deltaTime;

        for (int i = 0; i < roadTiles.Length; i++)
        {
            if (roadTiles[i] == null) continue;

            roadTiles[i].localPosition -= new Vector3(0f, 0f, deltaZ);

            if (roadTiles[i].localPosition.z <= recycleBehindZ)
            {
                float furthestZ = GetFurthestTileZ();
                Vector3 pos = roadTiles[i].localPosition;
                pos.z = furthestZ + tileLength;
                roadTiles[i].localPosition = pos;
            }
        }

        // Shift road slightly left/right when steering so turning the wheel gives visual feedback!
        if (speedMetersPerSec > 0.2f)
        {
            currentLateralX = Mathf.Clamp(
                currentLateralX - vehicle.steeringAngle * steeringResponseSpeed * Time.deltaTime,
                -maxLaneOffset,
                maxLaneOffset
            );
            Vector3 rootPos = transform.position;
            rootPos.x = currentLateralX;
            transform.position = rootPos;
        }
    }

    private float GetFurthestTileZ()
    {
        float maxZ = float.MinValue;
        for (int i = 0; i < roadTiles.Length; i++)
        {
            if (roadTiles[i] != null && roadTiles[i].localPosition.z > maxZ)
                maxZ = roadTiles[i].localPosition.z;
        }
        return maxZ;
    }
}
