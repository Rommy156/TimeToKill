/*
 * BY: CIARAN MCILVANEY
 * Spike Trap Controller
 *
 * This controls all the spikes in a trap. The spikes will stay hidden for a bit then poke out slightly as a initial warning, then shoot all the way up, stay for a bit then go back down
 */

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpikeTrapController : MonoBehaviour
{
    // Parent object which holds all of the Spike objects
    [SerializeField] private Transform spikesParent;

    // How far the spikes come up during the warning
    [SerializeField] private float warningHeight;

    // How far the spikes come out when they are fully active 
    [SerializeField] private float fullHeight;

    // How fast the spikes move up and down
    [SerializeField] private float moveSpeed;

    // How long the trap waits while it is safe
    [SerializeField] private float safeTime;

    // How long the small warning stays visible
    [SerializeField] private float warningTime;

    // How long the spikes stay fully raised
    [SerializeField] private float activeTime;

    // Tells the other scripts if the spikes can currently hurt the player
    public bool IsDangerous {  get; private set; }

    // This stores every SpikeBlade object
    private List<Transform> spikeBlades = new List<Transform>();

    // This list remembers where every spike started, this is needed as we need to know where to return the spike when they go back down
    private List<Vector3> startingPositions = new List<Vector3>();


    private void Start()
    {
        // Go through every Spike object inside the Spikes parent
        foreach (Transform spike in spikesParent)
        {
            // Look inside this Spike object and find the child named "SpikeBlade"
            Transform blade = spike.Find("SpikeBlade");

            // Add the blade to the list of spike blades
            spikeBlades.Add(blade);

            // Save where this blade started
            startingPositions.Add(blade.localPosition);
            
        }

        // Start the trap cycle
        StartCoroutine(SpikeCycle());
    }


    private IEnumerator SpikeCycle()
    {
        // Keep repeating this forever
        while (true)
        {
            // SAFE PART
            //
            // Wait a little bit before doing anything
            IsDangerous = false;
            yield return new WaitForSeconds(safeTime);

            // WARNING PART
            //
            // Raise the spikes a small amount sop the player knows they are about to activate
            yield return StartCoroutine(MoveSpikes(warningHeight));

            // Keep the warning spikes shopwing for however long warningTime is
            yield return new WaitForSeconds(warningTime);

            // DANGER PART
            //
            // Raise all of the spikes to their full height
            IsDangerous = true;
            yield return StartCoroutine(MoveSpikes(fullHeight));

            // Leave the spikes fully raised for however long activeTime is
            yield return new WaitForSeconds(activeTime);

            // RETRACT PART
            //
            // Move all the spikes back down to height 0
            IsDangerous = false;
            yield return StartCoroutine(MoveSpikes(0f));
        }
    }


    private IEnumerator MoveSpikes(float height)
    {
        // Tells if all the spikes have reached the position we want
        bool finished = false;

        // Keep running this code until every spike reaches its target positon
        while (!finished)
        {
            // Assume everything is finished at first
            finished = true;

            // Go through every spike blade in the list
            for (int i = 0; i < spikeBlades.Count; i++)
            {
                // Start with the spikes original position
                Vector3 targetPosition = startingPositions[i];

                // Add the height wanted onto the Y position
                targetPosition.y += height;

                // Move the spike towards the target position
                spikeBlades[i].localPosition = Vector3.MoveTowards(spikeBlades[i].localPosition, targetPosition, moveSpeed * Time.deltaTime);

                // Check if this spike still has some distance left to move
                if (Vector3.Distance(spikeBlades[i].localPosition, targetPosition) > 0.01f)
                {
                    // If this spike is not there yet then we are not finished moving
                    finished = false;
                }
            }

            // Wait until the next frame before moving the spikes again
            yield return null;
        }
    }
}