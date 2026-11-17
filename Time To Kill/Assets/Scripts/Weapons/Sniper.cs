using UnityEngine;
using UnityEngine.InputSystem;
public class Sniper : BaseWeapon
{
    //[SerializeField] private float sniperDamage = 100f;
    [SerializeField] private float sniperRange = 200f;
    [SerializeField] private float sniperFireRate = 0.8f;
    [SerializeField] private ParticleSystem muzzleFlash;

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
        nextFireTime = Time.time + sniperFireRate;
        if (muzzleFlash != null)
            muzzleFlash.Play();
        if (playerCamera == null)
            return;
        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        if (Physics.Raycast(ray, out RaycastHit hit, sniperRange, hitLayers))
        {
            Debug.Log("Sniper hit: " + hit.collider.name);
            //apply sniper damage to the hit target here
        }
    }
}
