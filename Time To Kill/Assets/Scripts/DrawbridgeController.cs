/*
 * BY: CIARAN MCILVANEY
 * Drawbridge Controller
 * 
 * Control two different drawbridge halves and when activated by a lever, both sides are going to lower until they meet in the middle
 */

using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class DrawbridgeController : MonoBehaviour
{
    [SerializeField] private Transform leftHinge;

    [SerializeField] private Transform rightHinge;

    [SerializeField] private Vector3 leftLowerRotation = new Vector3(90f, 0f, 0f);
    [SerializeField] private Vector3 rightLowerRotation = new Vector3(-90f, 0f, 0f);

    [SerializeField] private float lowerDuration;

    [SerializeField] private float startDelay;

    private Quaternion leftStartRotation;
    private Quaternion rightStartRotation;

    private Quaternion leftEndRotation;
    private Quaternion rightEndRotation;

    private bool activated = false;

    private void Start()
    {
        leftStartRotation = leftHinge.localRotation;
        rightStartRotation = rightHinge.localRotation;

        leftEndRotation = leftStartRotation * Quaternion.Euler(leftLowerRotation);
        rightEndRotation = rightStartRotation * Quaternion.Euler(rightLowerRotation);
    }

    public void LowerBridge()
    {
        if (activated)
        {
            return;
        }

        activated = true;

        StartCoroutine(LowerBridgeMovement());
    }

    private IEnumerator LowerBridgeMovement()
    {
        yield return new WaitForSeconds(startDelay);

        float timer = 0f;

        while (timer < lowerDuration)
        {
            timer += Time.deltaTime;

            float progress = Mathf.Clamp01(timer / Mathf.Max(lowerDuration, 0.01f));

            float smoothProgress = Mathf.SmoothStep(0f, 1f, progress);

            leftHinge.localRotation = Quaternion.Slerp(leftStartRotation, leftEndRotation, smoothProgress);

            rightHinge.localRotation = Quaternion.Slerp(rightStartRotation, rightEndRotation, smoothProgress);

            yield return null;
        }

        leftHinge.localRotation = leftEndRotation;
        rightHinge.localRotation = rightEndRotation;
    }
}
