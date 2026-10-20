using UnityEngine;

public class WallRotator : MonoBehaviour
{
    [SerializeField] private Transform tp;
    [SerializeField] private float rotationSpeed = 50f;
    [SerializeField] private Vector3 rotationAxis;

    void Update()
    {
        Vector3 targetPoint = tp.position;

        transform.RotateAround(targetPoint, rotationAxis, rotationSpeed * Time.deltaTime);
    }
    
}
