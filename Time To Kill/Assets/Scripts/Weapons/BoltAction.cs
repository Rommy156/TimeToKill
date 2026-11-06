using UnityEngine;
using System.Collections;

public class BoltAction : MonoBehaviour
{
    [SerializeField] private Transform bolt;
    [SerializeField] private float pullBackDistance = 0.12f;
    [SerializeField] private float animationSpeed = 2f;

    private Vector3 originalPosition;
    private bool isAnimating;

    private void Awake()
    {
        if (bolt != null)
            originalPosition = bolt.localPosition;
    }

    public void PlayBoltAction()
    {
        if (!isAnimating && bolt != null)
            StartCoroutine(BoltAnimation());
    }
    private IEnumerator BoltAnimation()
    {
        isAnimating = true;
        Vector3 pulledPosition = originalPosition
            + Vector3.back * pullBackDistance;
        //pull bolt backwards
        yield return MoveBolt(pulledPosition);
        //push bolt forward
        yield return MoveBolt(originalPosition);
        isAnimating = false;
    }

    private IEnumerator MoveBolt(Vector3 targetPosition)
    {
        while (Vector3.Distance(bolt.localPosition, targetPosition) > 0.001f)
        {
            bolt.localPosition = Vector3.MoveTowards(bolt.localPosition,targetPosition,animationSpeed * Time.deltaTime);
            yield return null;
        }

        bolt.localPosition = targetPosition;


    }

}
