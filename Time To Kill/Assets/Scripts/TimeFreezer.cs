using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
public class TimeFreezer : MonoBehaviour
{
    [SerializeField] private float duration = 5f;
    [SerializeField] private GameTimer gameTimer;
    /*
    [SerializeField] private float cooldown = 15f;
    [SerializeField] private float damageProtectionDuration = 3f;
    [SerializeField] private float enemySlowMultiplier = 0.5f;
    [SerializeField] private TemporaryRespawn temporaryRespawn;
    [SerializeField] private SniperEnemyAI[] enemies;
    
    private bool isActive;
    private bool isOnCooldown;
    */
    private void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.tKey.wasPressedThisFrame)
        {
            ActivateTimeFreezer();
        }

    }

    public void ActivateTimeFreezer()
    {
        /*
         * if (isActive || isOnCooldown)
            return;

        if (gameTimer == null || temporaryRespawn == null)
        {
            Debug.LogError("TimeFreezer references are missing!");
            return;
        }

        StartCoroutine(TimeManipulationRoutine());
         */
        if (gameTimer == null)
        {
            Debug.LogError("GameTimer is not assigned!");
            return;
        }

        gameTimer.FreezeTimer(duration);
        Debug.Log("Time Freezer activated! Timer frozen.");

    }
}
/*
    private IEnumerator TimeManipulationRoutine()
    {
        isActive = true;
        isOnCooldown = true;

        Debug.Log("Time Manipulation activated!");

        // Freeze the game timer
        gameTimer.FreezeTimer(duration);

        // Activate damage protection
        temporaryRespawn.SetDamageProtection(true);
        StartCoroutine(DamageProtectionRoutine());

        // Slow down enemies
        foreach (SniperEnemyAI enemy in enemies)
        {
            if (enemy != null)
                enemy.SetSlowMotion(enemySlowMultiplier);
        }

        // Ability duration
        yield return new WaitForSeconds(duration);

        // Restore enemy speed
        foreach (SniperEnemyAI enemy in enemies)
        {
            if (enemy != null)
                enemy.SetSlowMotion(1f);
        }

        isActive = false;

        Debug.Log("Time Manipulation ended!");

        // Cooldown
        yield return new WaitForSeconds(cooldown);

        isOnCooldown = false;

        Debug.Log("Time Manipulation ready!");
    }

    private IEnumerator DamageProtectionRoutine()
    {
        yield return new WaitForSeconds(damageProtectionDuration);

        temporaryRespawn.SetDamageProtection(false);
    }
}
*/