using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class HuntingRifle : BaseWeapon
{
    //[SerializeField] private float huntingRifleDamage = 90f;
    [SerializeField] private float huntingRifleRange = 200f;
    [SerializeField] private float huntingRifleFireRate = 1.5f;
    [SerializeField] private ParticleSystem muzzleFlash;
    [SerializeField] private BoltAction boltAction;

    private bool isBoltActionReloading;

    private void Update()
    {
        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            Shoot();
        }

        if (Keyboard.current != null &&
            Keyboard.current.rKey.wasPressedThisFrame)
        {
            if (!isBoltActionReloading)
                Reload();
        }
    }

    public override void Shoot()
    {
        if (isBoltActionReloading)
            return;

        // Temporarily apply Hunting Rifle fire rate.
        float originalFireRate = fireRate;
        fireRate = 1f / huntingRifleFireRate;

        bool shotStarted = TryStartShot();

        // Restore the original BaseWeapon fire rate.
        fireRate = originalFireRate;

        if (!shotStarted)
            return;

        if (muzzleFlash != null)
            muzzleFlash.Play();

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        if (Physics.Raycast(
            ray,
            out RaycastHit hit,
            huntingRifleRange,
            hitLayers))
        {
            Debug.Log(
                "Hunting Rifle hit: " + hit.collider.name
            );
        }

        // Start bolt-action animation after a successful shot.
        isBoltActionReloading = true;

        if (boltAction != null)
            boltAction.PlayBoltAction();

        StartCoroutine(WaitForBoltAction());
    }

    private IEnumerator WaitForBoltAction()
    {
        yield return new WaitForSeconds(0.6f);

        isBoltActionReloading = false;
    }
}
