using UnityEngine;

public class WallRotator : MonoBehaviour
{
    [SerializeField] private Transform transform;
    [SerializeField] private float rotationSpeed = 50f;

    void Update()
    {
        Vector3 targetPoint = transform.position;
        Vector3 rotationAxis = Vector3.right;

        transform.RotateAround(targetPoint, rotationAxis, rotationSpeed * Time.deltaTime);
    }
    
}
