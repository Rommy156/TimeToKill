using UnityEngine;
using UnityEngine.InputSystem;

public class Pistol : BaseWeapon
{
    [SerializeField] private ParticleSystem hitEffect;
    private void Update()
    {
        //shooting
        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            Shoot();
            if (playerCamera == null)
                return;
            Ray ray = playerCamera.ScreenPointToRay(Mouse.current.position.ReadValue());

            if (Physics.Raycast(ray, out RaycastHit hit, range, hitLayers))
            {
                if (hitEffect != null)
                {
                    hitEffect.transform.position = hit.point + hit.normal * 0.05f;
                    hitEffect.transform.rotation =Quaternion.LookRotation(hit.normal);
                    hitEffect.Play();
                }
            }
        }
        //reload
        if (Keyboard.current != null &&
            Keyboard.current.rKey.wasPressedThisFrame)
        {
            Reload();
        }
    }
}

