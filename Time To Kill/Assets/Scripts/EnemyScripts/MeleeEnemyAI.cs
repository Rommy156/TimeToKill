using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

public class MeleeEnemyAI : EnemyBehaviour, IDamagable
{
    [Header("Meleer States")]
    // Idle
    [SerializeField][Range(0, 10)] private float idleTimerStart;
    [ReadOnly][SerializeField] private float idleTimer;

    // Wander
    [ReadOnly][SerializeField] private Vector3 wanderWaypoint;
    [SerializeField][Range(1, 10)] private float wanderSearchDistance;
    [SerializeField][Range(1, 10)] private float waypointCloseness;

    // Flee
    [SerializeField] private int healthThreshold;

    // Heal
    [SerializeField][Range(0, 10)] private float healDistance;

    enum State { Idle, Wander, Alert, Bite, Flee, Heal, Die }
    [ReadOnly][SerializeField] private State state;

    [Header("Debug")]
    [SerializeField] private DrawDebug showViewCone;
    [SerializeField][ReadOnly] private Vector3 spawnPoint;
    enum DrawDebug { Default, None }

    private void Awake()
    {
        SetUpEnemy();
        spawnPoint = transform.position;
    }

    void Start()
    {
        // Start in the idle state.
        EnterIdle();
    }

    void Update()
    {
        // Enter DieState when health reaches 0 and enemy is not already dying.
        if ((health <= 0) && (state != State.Die)) EnterDie();
        else if ((health <= healthThreshold) && (state != State.Die)) EnterFlee();

        // State machine.
        switch (state)
        {
            case State.Idle:
                IdleState();
                break;

            case State.Wander:
                WanderState();
                break;

            case State.Alert:
                AlertState();
                break;

            case State.Bite:
                BiteState();
                break;

            case State.Flee:
                FleeState();
                break;

            case State.Heal:
                HealState();
                break;

            case State.Die:
                DieState();
                break;

            default:
                Debug.Log("Melee AI state not found.");
                break;
        }
    }

    #region States
    private void EnterIdle()
    {
        state = State.Idle;

        // Reset the idle timer.
        idleTimer = idleTimerStart;

        // Stop moving
        agent.destination = transform.position;
    }

    private void IdleState()
    {
        // When the player can be seen, enter AlertState.
        if (isPlayerInView()) EnterAlert();

        // Count down the idle timer.
        idleTimer -= Time.deltaTime;

        // When the idle timer runs out, enter WanderState.
        if (idleTimer <= 0) EnterWander();
    }

    private void EnterWander()
    {
        state = State.Wander;

        bool isLocationValid = false;
        Vector3 randomLocation;

        // Choose a random spot in a sphere around the enemy's spawn to try to walk to.
        // If the position is on the navmash, navigate to destination.
        while (!isLocationValid)
        {
            randomLocation = spawnPoint + Random.insideUnitSphere * Random.Range(1, 15);
            Debug.DrawRay(randomLocation, Vector3.up, Color.red, 3.0f);

            // Get the nearest point on the NavMesh.
            NavMeshHit hit;
            if (NavMesh.SamplePosition(randomLocation, out hit, wanderSearchDistance, NavMesh.AllAreas))
            {
                wanderWaypoint = hit.position;
                isLocationValid = true;
                // Debug to see where the AI wants to go
                Debug.DrawRay(hit.position, Vector3.up, Color.yellow, 3.0f);
            }
        }
        agent.destination = wanderWaypoint;
    }

    private void WanderState()
    {
        // When the player can be seen, enter AlertState and exit WanderState.
        if (isPlayerInView())
        {
            EnterAlert();
            return;
        }

        // If close enough to current waypoint, enter IdleState.
        if (Vector3.Distance(transform.position, wanderWaypoint) <= waypointCloseness) EnterIdle();
    }

    private void EnterAlert()
    {
        state = State.Alert;

        // Reset the alert timer.
        alertTimer = alertTimerStart;
    }

    private void AlertState()
    {
        if (isPlayerInView()) alertTimer += Time.deltaTime;
        else alertTimer -= Time.deltaTime;

        // Enter the IdleState if the alert timer runs out.
        if (alertTimer <= 0) EnterIdle();
        // Enter the BiteState if the alert timer reaches the threshold.
        else if (alertTimer >= 10) EnterBite();
    }

    private void EnterBite()
    {
        state = State.Bite;
    }

    private void BiteState()
    {
        EnterAlert();
    }

    private void EnterFlee()
    {
        state = State.Flee;
    }

    private void FleeState()
    {
        EnterHeal();
    }

    private void EnterHeal()
    {
        state = State.Heal;
        // Stop moving.
        agent.destination = transform.position;
    }

    private void HealState()
    {
        // Return to Fleeing if the enemy can see the player close to them.
        if (isPlayerInView() && Vector3.Distance(transform.position, player.transform.position) <= healDistance)
        {
            EnterFlee();
            return;
        }

        // After healing, return to Alert if the player can be seen.
        // Otherwise, return to Idle.
        if (health > healthThreshold)
        {
            if (isPlayerInView()) EnterAlert();
            else EnterIdle();
        }
    }

    private void EnterDie()
    {
        state = State.Die;
    }
    #endregion

    #region Support
    public void TakeDamage(int damage)
    {
        health -= damage;
    }
    #endregion

    #region Debug
#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        // Draw the default viewcone of the agent.
        if (showViewCone == DrawDebug.Default)
        {
            // Yellow color
            Handles.color = new Color(255f / 255f, 252f / 255f, 0f / 255f, 0.25f);
            Handles.DrawSolidArc(transform.position, Vector3.up, transform.forward, defaultFovHorizontalAngle / 2, defaultFovRadius);
            Handles.DrawSolidArc(transform.position, Vector3.up, transform.forward, -defaultFovHorizontalAngle / 2, defaultFovRadius);
            Handles.DrawSolidArc(transform.position, Vector3.right, transform.forward, defaultFovVerticalAngle / 2, defaultFovRadius);
            Handles.DrawSolidArc(transform.position, Vector3.right, transform.forward, -defaultFovVerticalAngle / 2, defaultFovRadius);
        }

        Gizmos.DrawWireSphere(spawnPoint, 15);
    }
#endif
    #endregion
}
