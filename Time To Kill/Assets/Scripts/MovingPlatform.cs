/*
 * BY: CIARAN MCILVANEY
 * Moving Platform Script
 * 
 * This script was originally based on and slightly modified from a Youtube tutorial:
 * https://www.youtube.com/watch?v=aJ4bVrrF2xY
 * 
 * The main purpose of this script is to move a platform back and forth between a Point A and a Point B
 */

using System.Collections;
using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    // The first position the platform starts at
    [SerializeField] GameObject pointA;

    // How second position the platform moves towards
    [SerializeField] GameObject pointB;

    // How fast the platform moves
    [SerializeField] float speed = 10f;

    // How long the platform waits before moving back the other way
    [SerializeField] float delay = 1f;

    // The actual platform object that is being moved
    [SerializeField] GameObject platform;

    // Stores which position the platform is currently trying to move towards
    private Vector3 targetPosition;

    private void Start()
    {
        // Platform will start at A when game first loaded
        platform.transform.position = pointA.transform.position;
        
        // The first place we want it to move toward is Point B
        targetPosition = pointB.transform.position;

        // Start the movement loop
        StartCoroutine(MovePlatform());
    }

    private IEnumerator MovePlatform()
    {
        // Keeps it looping forever (Can be changed later if ever needed)
        while (true)
        {
            // Keeps moving the platform until it gets close enough to the target
            while ((targetPosition - platform.transform.position).sqrMagnitude > 0.01f)
            {
                // Moves the platform towards the target positon a little bit every frame
                platform.transform.position = Vector3.MoveTowards(platform.transform.position, targetPosition, speed * Time.deltaTime);

                // Waits until the next frame before moving again
                yield return null;
            }

            // Snaps the platform exactly onto the target position which makes sure it does not stop before it
            platform.transform.position = targetPosition;

            // If at Point A, then move towards Point B, if at Point B, then move towards Point A
            targetPosition = targetPosition == pointA.transform.position ? pointB.transform.position : pointA.transform.position;

            // Wait here for however long the delay is set to
            yield return new WaitForSeconds(delay);
        }
    }
}
