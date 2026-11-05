using UnityEngine;
using UnityEngine.InputSystem;
public class Rifle : BaseWeapon
{
    [SerializeField] private ParticleSystem muzzleFlash;
    private void Update()
    {
        if (Mouse.current != null &&
            Mouse.current.leftButton.isPressed)
        {
            Shoot();

        }
    }
    public override void Shoot()
    {
        //fire rate control
        if (Time.time < nextFireTime)
            return;
        nextFireTime = Time.time + 1f / fireRate;
        //camera check
        if (playerCamera == null)
        {
            Debug.LogError("player cam is not assigned", this);
            return;
        }
        //muzzle flash effect
        if (muzzleFlash != null)
        {
            muzzleFlash.Play();

        }

        //raycast shooting
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, range))
        {
            Debug.Log(
                "Rifle hit: " + hit.collider.name + " | Damage: " + damage);
        }
        else
        {
            Debug.Log("rifle raycast didn't hit anything");

        }

    }
}
