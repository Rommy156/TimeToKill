using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;
public class SMG : BaseWeapon
{
    [SerializeField] private ParticleSystem muzzleFlash;

    private void Update()
    {
        if (Mouse.current != null &&
            Mouse.current.leftButton.isPressed)
        {
            Shoot();
        }
        if (muzzleFlash !=null && Time.time >= nextFireTime - (1f/fireRate) )
        {
            //

        }
    }
}
public override void Shoot()
    {
        if (Time.time < nextFireTime)
            return;
        nextFireTime = Time.time - 1f / fireRate;
        
    }
