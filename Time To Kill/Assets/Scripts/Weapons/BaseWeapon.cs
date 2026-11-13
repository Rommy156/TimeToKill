
using UnityEngine;
using System.Collections;

public class BaseWeapon : MonoBehaviour
{
    //this script for damage, range, fire rate, player camera and hit layers (determines which objects raycast will detect)
    
    [SerializeField] protected float damage = 20f;
    [SerializeField] protected float range = 100f;
    [SerializeField] protected float fireRate = 2f;
    [SerializeField] protected Camera playerCamera;
    [SerializeField] protected LayerMask hitLayers = ~0;
    //ammo settings
    [SerializeField] protected int magazineSize = 15;
    [SerializeField] protected int currentAmmo = 15;
    [SerializeField] protected int reserveAmmo = 60;
    [SerializeField] protected float reloadTime = 2f;

    protected float nextFireTime;
    protected bool isWeaponReloading;

    protected bool TryStartShot()
    {
        if (isWeaponReloading)
            return false;

        if (currentAmmo <= 0)
        {
            Debug.Log("out of ammo! press R to reload");
            return false;
        }

        if (Time.time < nextFireTime)
            return false;

        if (playerCamera == null)
        {
            Debug.LogError("player camera is not assigned", this);
            return false;
        }

        nextFireTime = Time.time + 1f / fireRate;
        currentAmmo--;

        Debug.Log("Ammo: " + currentAmmo + " / " + reserveAmmo);

        return true;
    }


    public virtual void Shoot()
    {
        if (!TryStartShot())
            return;

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        if (Physics.Raycast(ray, out RaycastHit hit, range, hitLayers))
        {
            Debug.Log(
                "Hit: " + hit.collider.name +" | Damage: " + damage);
        }
    }

    public virtual void Reload()
    {
        if (isWeaponReloading)
            return;

        if (currentAmmo >= magazineSize)
            return;

        if (reserveAmmo <= 0)
        {
            Debug.Log("no reserve ammo");
            return;
        }

        StartCoroutine(ReloadRoutine());
    }

    private IEnumerator ReloadRoutine()
    {
        isWeaponReloading = true;

        Debug.Log("Reloading...");

        yield return new WaitForSeconds(reloadTime);
        //this transfer ammo from reserve to magazine
        int ammoNeeded = magazineSize - currentAmmo;
        int ammoToLoad = Mathf.Min(ammoNeeded, reserveAmmo);
        
        currentAmmo += ammoToLoad;
        reserveAmmo -= ammoToLoad;
        isWeaponReloading = false;
        Debug.Log("reload complete Ammo: " + currentAmmo + " / " + reserveAmmo);
    }
}
