using UnityEngine;
using UnityEngine.Events;
public class BaseWeapon : MonoBehaviour
{
    //this script for damage, range, fire rate, player camera and hit layers (determines which objects raycast will detect)
    [SerializeField] protected float damage = 20f;
    [SerializeField] protected float range = 100f;
    [SerializeField] protected float fireRate = 2f;

    // How much time the player uses whenever they fire this weapon
    [SerializeField] protected float timeUsed = 2f;

    // ALlows the weapon UI to see how much time a shot costs
    public float TimeUsed => timeUsed;

    // Tells other scripts when the player fires a shot
    [SerializeField] protected UnityEvent<float> onWeaponFired = new UnityEvent<float>();

    [SerializeField] protected Camera playerCamera;
    [SerializeField] protected LayerMask hitLayers = ~0;

    protected float nextFireTime;

    // Lets the weapon HUD See how close the weapon is being ready
    public float GetCooldownProgress()
    {
        // Avoids problems if the fire rate is zero
        if (fireRate <= 0f)
        {
            return 1f;
        }

        // Work out how long the weapon waits between shots
        float cooldownDuration = 1f / fireRate;

        // See how much of that cooldown is still remaining
        float timeRemaining = nextFireTime - Time.time;

        // Return a number between 0 and 1 for the UI barD
        return Mathf.Clamp01(1f - (timeRemaining / cooldownDuration));
    }    

    public virtual void Shoot()
    {
        if (Time.time < nextFireTime)
            return;
        if (Time.timeScale == 0) return;

        nextFireTime = Time.time + 1f / fireRate;
        if (playerCamera == null)
        {
            Debug.LogError("camera is not assigned", this);
            return;
        }

        // Tell the timer how much time this shot should cost
        onWeaponFired.Invoke(timeUsed);
        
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
                hit.collider.gameObject.GetComponent<EnemyEvents>().DamageEnemy((int)damage);
            }
        }
    }
}