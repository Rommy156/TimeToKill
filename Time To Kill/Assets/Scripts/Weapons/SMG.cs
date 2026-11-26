using UnityEngine;
using UnityEngine.InputSystem;
public class SMG : BaseWeapon
{
    [SerializeField] private ParticleSystem muzzleFlash;

    private void Update()
    {
        Debug.Log("SMG working");
        if (Mouse.current != null &&
            Mouse.current.leftButton.isPressed)
        {
            Shoot();
            if (muzzleFlash != null && Time.time >= nextFireTime - (1f / fireRate))
            {
                //muzzle playing by shoot()
            }

        }
    }
    public override void Shoot()
    {
        //fire rate control
        Debug.Log("1 shoot started");
        //cam control
        if(playerCamera == null)
        {
            Debug.LogError("Player camera not assigned", this);
            return;
        }
        Debug.Log("2 camera check passed");

        Debug.Log("SMG called");
        Debug.Log("Player camera assigned:" + (playerCamera != null));
        if (Time.time < nextFireTime)
            return;
        nextFireTime = Time.time + 1f / fireRate;
        if (playerCamera == null)
        {
            Debug.LogError("Player cam is not assigned", this );
            return;
        }
        if (muzzleFlash != null)
        {
            muzzleFlash.Play();
        }
        Vector3 direction = playerCamera.transform.forward;
        Ray ray = new Ray(
            playerCamera.transform.position,
            direction
        );

        Debug.Log("Camera:" + playerCamera.name);
        Debug.Log("Ray direction: " + playerCamera.transform.forward);
        if (Physics.Raycast(ray,out RaycastHit hit, range))
        {
            Debug.Log(
                "SMG hit:" + hit.collider.name +
                " | Damage:" + damage
                );
        }
        else
        {
            Debug.Log("smg raycast didn't hit anything");
        }
    }
}