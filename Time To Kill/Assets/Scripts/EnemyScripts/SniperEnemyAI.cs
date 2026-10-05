using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

public class SniperEnemyAI : MonoBehaviour
{
    [Header("Enemy Stats")]
    [SerializeField] private int health;
    [SerializeField] private int damage;

    [SerializeField] [Range(0, 360)] private int defaultFovAngle;
    [SerializeField] [Range(0, 100)] private int defaultFovRadius;
    [SerializeField] [Range(0, 360)] private int aimingFovAngle;
    [SerializeField] [Range(0, 100)] private int aimingFovRadius;

    [Header("Agent")]
    [SerializeField] private NavMeshAgent agent;
    [ReadOnly] [SerializeField] private int currentFovAngle;
    [ReadOnly] [SerializeField] private int currentFovRadius;

    [Header("States")]
    // Idle

    // Alert
    private Vector3 alertPosition;

    // Aim
    [ReadOnly] [SerializeField] private float aimTimer;

    // Shoot

    // Recover

    // Die
    
    enum State { Idle, Alert, Aim, Shoot, Recover, Die }
    [ReadOnly] [SerializeField] private State state;

    void Start()
    {
        // Start in idle state.
        EnterIdle();

        // Set the enemy FOV to the default.
        currentFovAngle = defaultFovAngle;
        currentFovRadius = defaultFovRadius;

        // Get the NavMeshAgent if not assigned.
        if (agent == null) agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        // Enter DieState when health reaches 0 and enemy is not already dying.
        if ((health <= 0) && (state != State.Die)) EnterDie();

        // State machine.
        switch (state)
        {
            case State.Idle:
                IdleState();
                break;

            case State.Alert:
                AlertState();
                break;
            
            case State.Aim:
                AimState();
                break;
            
            case State.Shoot:
                ShootState();
                break;
            
            case State.Recover:
                RecoverState();
                break;
            
            case State.Die:
                DieState();
                break;
            
            default:
                Debug.Log("Sniper AI state not found.");
                break;
        }
    }

    #region States
    private void EnterIdle()
    {
        state = State.Idle;
    }

    private void IdleState()
    {
        // Play idle animation.

        // Does not move while idle.

        // Enters AlertState when player is seen or heard.
    }

    private void EnterAlert() 
    { 
        state = State.Alert;
        // Reset field of vision.
        currentFovAngle = defaultFovAngle;
        currentFovRadius = defaultFovRadius;
    }

    private void AlertState()
    {
        // Get player position or get position of sound.

        // Enters AimState when alert timer reaches zero.
    }

    private void EnterAim()
    {
        state = State.Aim;
        // Reset aim timer

        // Lower field of vision when aiming.
        currentFovAngle = aimingFovAngle;
        currentFovRadius = aimingFovRadius;
    }

    private void AimState()
    {
        // Point weapon and enemy towards the player.

        // Enters ShootState when the aim timer reaches zero.
    }

    private void EnterShoot()
    {
        state = State.Shoot;
    }

    private void ShootState()
    {
        // Shoot at the saved player location.

        // Enters RecoverState after shooting.
    }

    private void EnterRecover()
    {
        state = State.Recover;
        // Reset recover timer.
    }

    private void RecoverState()
    {
        // Recoil from shooting the weapon and reload/ready next shot.

        // Enters AlertState when recover timer reaches zero.
    }

    private void EnterDie()
    {
        state = State.Die;
    }

    private void DieState()
    {
        // Play death animation.

        // Send an event that this enemy has died.

        // Delete the game object.
        Destroy(gameObject);
    }
    #endregion

    #region Support
    private bool isPlayerInView()
    {
        // Determine if the player is in the viewcone.

        return false;
    }
    #endregion

    #region Debug
    private void OnDrawGizmos()
    {
        // Draw the default viewcone of the agent.
        Handles.color = new Color(255f / 255f, 252f / 255f, 0f / 255f, 0.25f);
        Handles.DrawSolidArc(transform.position, Vector3.up, transform.forward, defaultFovAngle / 2, defaultFovRadius);
        Handles.DrawSolidArc(transform.position, Vector3.up, transform.forward, -defaultFovAngle / 2, defaultFovRadius);

        // Draw the aiming viewcone of the agent.
        Handles.color = new Color(70f / 255f, 201f / 255f, 255f / 255f, 0.5f);
        Handles.DrawSolidArc(transform.position, Vector3.up, transform.forward, aimingFovAngle / 2, aimingFovRadius);
        Handles.DrawSolidArc(transform.position, Vector3.up, transform.forward, -aimingFovAngle / 2, aimingFovRadius);
    }
    #endregion
}
