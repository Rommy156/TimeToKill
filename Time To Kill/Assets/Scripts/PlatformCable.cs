/*
 * BY: CIARAN MCILVANEY
 * Platform Cable Script
 * 
 * Makes a cable follow a moving platform while keeping it attached to the ceiling
 */

using UnityEngine;

public class PlatformCable : MonoBehaviour
{
    [Header("Cable References")]
    public Transform ceilingTrolley;
    public Transform platformAnchor;
    public Transform cable;

    [Header("Cable Settings")]
    public float cableWidth;
    public bool followPlatformHorizontally = true;

    void LateUpdate()
    {
        if (followPlatformHorizontally)
        {
            // Makes the ceiling trolley follow the platform
            ceilingTrolley.position = new Vector3(platformAnchor.position.x, ceilingTrolley.position.y, platformAnchor.position.z);
        }

        // Gets the position of both ends of the cable
        Vector3 top = ceilingTrolley.position;
        Vector3 bottom = platformAnchor.position;
        Vector3 direction = bottom - top;

        // Keeps the cable between both points
        cable.position = (top + bottom) / 2f;

        // Rotates the cable to line up with both points
        cable.rotation = Quaternion.FromToRotation(Vector3.up, direction);

        // Adjusts the cable length as the platform moves
        cable.localScale = new Vector3(cableWidth, direction.magnitude / 2f, cableWidth);
    }
}

