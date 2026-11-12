using UnityEngine;
using UnityEngine.InputSystem;

public class HuntingRifle : BaseWeapon
{
    //[SerializeField] private float huntingRifleDamage = 90f;
    [SerializeField] private float huntingRifleRange = 200f;
    [SerializeField] private float huntingRifleFireRate = 1.5f;
    [SerializeField] private ParticleSystem muzzleFlash;
    [SerializeField] private BoltAction boltAction;

    private bool isReloading;

    private void Update()
    {
        if (Mouse.current == null)
            return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            FireHuntingRifle();
        }

    }

    private void FireHuntingRifle()
    {
        if (isReloading || Time.time < nextFireTime)
            return;
        if (playerCamera == null)
            return;
        nextFireTime = Time.time + huntingRifleFireRate;
        if (muzzleFlash != null)
            muzzleFlash.Play();

        Ray ray = new Ray(
            playerCamera.transform.position, playerCamera.transform.forward
        );

        if (Physics.Raycast(ray, out RaycastHit hit, huntingRifleRange, hitLayers))
        {
            Debug.Log("Hunting Rifle hit: " + hit.collider.name);
        }
        if (boltAction != null)
        {
            isReloading = true;
            boltAction.PlayBoltAction();
            StartCoroutine(WaitForBoltAction());
        }
    }

    private System.Collections.IEnumerator WaitForBoltAction()
    {
        yield return new WaitForSeconds(0.6f);
        isReloading = false;
    }
}
