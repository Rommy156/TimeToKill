using UnityEngine;
using UnityEngine.InputSystem;

public class Revolver : MonoBehaviour
{
    //[SerializeField] private float damage = 65f;
    [SerializeField] private float range = 100f;
    [SerializeField] private float fireRate = 0.5f;
    [SerializeField] private Camera playerCamera;
    [SerializeField] private LayerMask hitLayers;
    [SerializeField] private ParticleSystem muzzleFlash;

    private float nextFireTime;

    private void Update()
    {
        if (Mouse.current == null)
            return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Shoot();
        }
    }
    private void Shoot()
    {
        if (Time.time < nextFireTime)
            return;

        nextFireTime = Time.time + fireRate;

        if (muzzleFlash != null)
            muzzleFlash.Play();

        if (playerCamera == null)
            return;

        Ray ray = new Ray(
            playerCamera.transform.position,playerCamera.transform.forward
        );

        if (Physics.Raycast(ray, out RaycastHit hit, range, hitLayers))
        {
            Debug.Log("Revolver hit: " + hit.collider.name);
        }
    }
}
