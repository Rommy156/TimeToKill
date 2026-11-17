using UnityEngine;
using UnityEngine.Events;
public class BaseWeapon : MonoBehaviour
{
    //this script for damage, range, fire rate, player camera and hit layers (determines which objects raycast will detect)
    [SerializeField] protected float damage = 20f;
    [SerializeField] protected float range = 100f;
    [SerializeField] protected float fireRate = 2f;
    [SerializeField] protected Camera playerCamera;
    [SerializeField] protected LayerMask hitLayers = ~0;

    protected float nextFireTime;
    public virtual void Shoot()
    {
        if (Time.time < nextFireTime)
            return;
        nextFireTime = Time.time + 1f / fireRate;
        if (playerCamera == null)
        {
            Debug.LogError("camera is not assigned", this);
            return;
        }
        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
            );
        if (Physics.Raycast(ray, out RaycastHit hit, range, hitLayers))
        {
            // Check if the shot hit an enemy.
            if (hit.collider.gameObject.tag.Equals("Enemy"))
            {
                // Kill enemy.
                hit.collider.gameObject.GetComponent<EnemyEvents>().DamageEnemy(1);
            }
        }
    }
}