using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;
public class Shotgun : BaseWeapon
{
    [SerializeField] private int pelletCount = 8;
    [SerializeField] private float spreadAngle = 6f;
    [SerializeField] private ParticleSystem muzzleFlash;

    private void Update()
    {
        if (Mouse.current !=null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            Shoot();
            if (muzzleFlash != null)
            {
                muzzleFlash.Play();
            }
        }
    }
    public override void Shoot()
    {
        if (Time.time < nextFireTime)
            return;
        nextFireTime = Time.time + 1f / fireRate;
        if(playerCamera == null)
        {
            Debug.LogError("player camera not assigned", this);
            return;
        }
        for (int i = 0; i < pelletCount; i++)
        {
            Vector3 direction = Quaternion.Euler(
    Random.Range(-spreadAngle, spreadAngle),
    Random.Range(-spreadAngle, spreadAngle),
    0f
) * playerCamera.transform.forward;

            Ray ray = new Ray(
                playerCamera.transform.position,
                direction
            );
            if (Physics.Raycast(ray, out RaycastHit hit, range, hitLayers))
            {
                Debug.Log(
                    "Shotgun hit: " + hit.collider.name +
                    " | Damage: " + damage
                );
            }
        }
    }
}