/*
 * BY: CIARAN MCILVANEY
 * Saw Movement Script
 * 
 * Moves the saw back and forth between two points. The saw will pause for a short amount of time when it reaches either side before moving
 */

using System.Collections;
using UnityEngine;

public class SawMovement : MonoBehaviour
{
    // The first position the saw starts at
    [SerializeField] private Transform pointA;

    // The second position the saw moves towards
    [SerializeField] private Transform pointB;

    // How fast the saw moves
    [SerializeField] private float speed = 4f;

    // How long the saw waits before moving back the other way
    [SerializeField] private float delay = 0.5f;

    // The point the saw is currently moving towards
    private Transform currentTarget;


    private void Start()
    {
        // Starts the saw at Point A
        transform.position = pointA.position;

        // First move towards Point B
        currentTarget = pointB;

        // Start moving
        StartCoroutine(MoveSaw());
    }


    private IEnumerator MoveSaw()
    {
        // Keeps it looping forever (Can be changed later if ever needed)
        while (true)
        {
            // Move towards the current target until reached
            while (Vector3.Distance(transform.position, currentTarget.position) > 0.01f)
            {   
                transform.position = Vector3.MoveTowards(transform.position, currentTarget.position, speed * Time.deltaTime);

                // Wait until the next frame
                yield return null;
            }

            // Make sure the saw lands on the point
            transform.position = currentTarget.position;

            // Wait for a moment before going back
            yield return new WaitForSeconds(delay);

            // Switch which point its moving towards
            if (currentTarget == pointA)
            {
                currentTarget = pointB;
            }
            else
            {
                currentTarget = pointA;
            }
        }
    }
}




