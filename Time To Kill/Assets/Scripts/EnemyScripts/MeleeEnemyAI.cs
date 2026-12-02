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

    // Bite
    [SerializeField] private GameObject attackArea;
    [SerializeField][Range(1, 10)] private float attackDistance;
    [SerializeField] private float attackRate;
    [SerializeField][ReadOnly] private float attackTimer;
    private float attackingLockout;
    private bool isAttacking;

    // Flee
    [SerializeField] private int healthThreshold;
    [SerializeField] private int maxHealth;

    // Heal
    [SerializeField][Range(0, 10)] private float healDistance;
    private float healTimer;

    enum State { Idle, Wander, Alert, Bite, Flee, Heal, Die }
    [ReadOnly][SerializeField] private State state;

    [Header("Debug")]
    [SerializeField] private DrawDebug showViewCone;
    [SerializeField] private Transform wanderSphereLocation;
    enum DrawDebug { Default, None }

    private void Awake()
    {
        SetUpEnemy();
        maxHealth = health;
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
            randomLocation = wanderSphereLocation.transform.position + Random.insideUnitSphere * Random.Range(1, 15);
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
        agent.destination = transform.position;
    }

    private void AlertState()
    {
        if (isPlayerInView()) alertTimer += Time.deltaTime;
        else alertTimer -= Time.deltaTime;

        // Enter the IdleState if the alert timer runs out.
        if (alertTimer <= 0) EnterIdle();
        // Enter the BiteState if the alert timer reaches the threshold.
        else if (alertTimer >= 4.5f) EnterBite();
    }

    private void EnterBite()
    {
        state = State.Bite;

        // Reset the attack timer.
        attackTimer = 0f;
        attackingLockout = 0f;
        isAttacking = false;
        attackArea.gameObject.SetActive(false);

        // Walk towards the player.
        agent.SetDestination(player.transform.position);
    }

    private void BiteState()
    {
        // When health is below half the maximum, enter FleeState.
        if (health < (maxHealth / 2))
        {
            EnterFlee();
            return;
        }

        // Increment the attack timer.
        attackTimer += Time.deltaTime;

        // If close enough to the player, stop moving and attack.
        // When the player moves away, follow them.
        if ((Vector3.Distance(transform.position, player.transform.position) <= attackDistance) && !isAttacking)
        {
            // Stop moving
            agent.SetDestination(transform.position);

            // Try to attack the player. Enable the collider in front of the enemy.
            attackArea.gameObject.SetActive(true);
            isAttacking = true;
        }
        else if (!isAttacking)
        {
            agent.SetDestination(player.transform.position);
        }

        if (isAttacking && attackingLockout <= 2) 
        { 
            attackingLockout += Time.deltaTime;
        }
        else EnterBite();

        // When the player gets too far away, enter AlertState.
        if (!isPlayerInView() && (Vector3.Distance(player.transform.position, transform.position) > healDistance))
        {
            EnterAlert();
        }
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
        // Reset heal timer.
        healTimer = 0f;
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

        healTimer += Time.deltaTime;
        if (healTimer >= 2f)
        {
            health += 1;
            healTimer = 0f;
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

    public float GetDamage()
    {
        return damage;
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

        if (wanderSphereLocation != null) Gizmos.DrawWireSphere(wanderSphereLocation.transform.position, 15);
    }
#endif
    #endregion
}
