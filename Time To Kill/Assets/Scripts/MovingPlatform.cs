
/*
 * BY: CIARAN MCILVANEY
 * Moving Platform Script
 *
 * This script was originally based on and slightly modified from a Youtube tutorial:
 * https://www.youtube.com/watch?v=aJ4bVrrF2xY
 *
 * The main purpose of this script is to move a platform between multiple points. Once it reaches the last point, it will reverse and go back the other way.
 */

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    // The first position the platform starts at
    [SerializeField] GameObject pointA;

    // The second position the platform moves towards
    [SerializeField] GameObject pointB;

    // Any extra points the platform should visit after Point B
    [SerializeField] GameObject[] extraPoints = new GameObject[0];

    // How fast the platform moves
    [SerializeField] float speed = 10f;

    // How long the platform waits before moving to the next point
    [SerializeField] float delay = 1f;

    // The actual platform object that is being moved
    [SerializeField] GameObject platform;

    // Stores which position the platform is currently trying to move towards
    private Vector3 targetPosition;

    // Stores all the points the platform will travel between
    private List<Transform> points = new List<Transform>();


    private void Start()
    {
        // Add Point A and Point B to our list
        points.Add(pointA.transform);
        points.Add(pointB.transform);

        // Add any extra points assigned in the Inspector
        foreach (GameObject extraPoint in extraPoints)
        {
            points.Add(extraPoint.transform);
        }

        // Platform will start at A when game first loaded
        platform.transform.position = pointA.transform.position;

        // Start the movement loop
        StartCoroutine(MovePlatform());
    }


    private IEnumerator MovePlatform()
    {
        // Keeps track of which point the platform is currently at
        int currentPoint = 0;

        // 1 means going forward through the points, -1 means going backwards
        int direction = 1;

        // Keeps it looping forever (Can be changed later if ever needed)
        while (true)
        {
            // Find which point we should move to next
            int nextPoint = currentPoint + direction;

            // Set the position we want to move towards
            targetPosition = points[nextPoint].position;

            // Keeps moving the platform until it gets close enough to the target
            while ((targetPosition - platform.transform.position).sqrMagnitude > 0.01f)
            {
                // Moves the platform towards the target position a little bit every frame
                platform.transform.position = Vector3.MoveTowards(platform.transform.position, targetPosition, speed * Time.deltaTime);

                // Waits until the next frame before moving again
                yield return null;
            }

            // Snaps the platform exactly onto the target position so it doesn't stop slightly before it
            platform.transform.position = targetPosition;

            // Save which point we have now reached
            currentPoint = nextPoint;

            // If it reached the last point, start going backwards
            if (currentPoint == points.Count - 1)
            {
                direction = -1;
            }

            // If it made it back to Point A, start going forward again
            else if (currentPoint == 0)
            {
                direction = 1;
            }

            // Wait here for however long the delay is set to
            yield return new WaitForSeconds(delay);
        }
    }
}
