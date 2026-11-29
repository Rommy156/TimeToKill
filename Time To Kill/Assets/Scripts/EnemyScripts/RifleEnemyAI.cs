using UnityEditor;
using UnityEngine;

public class RifleEnemyAI : EnemyBehaviour, IDamagable
{
    [Header("Rifler States")]
    // Idle
    [SerializeField][Range(0, 10)] private float idleTimerStart;
    [ReadOnly][SerializeField] private float idleTimer;

    // Patrol
    [SerializeField] private Transform patrolWaypointStorage;
    private Vector3[] patrolWaypoints;
    private int patrolIndex = 0;
    [SerializeField][Range(1, 10)] private float waypointCloseness;

    // Shoot
    [SerializeField][Range(0, 5)] private float maxInaccuracy;
    [SerializeField][Range(0, 10)] private float timeBetweenShots;
    private float shotTimer;

    enum State { Idle, Patrol, Alert, Shoot, Die }
    [ReadOnly][SerializeField] private State state;

    [Header("Debug")]
    [SerializeField] private GameObject shotMarker;
    [SerializeField] private DrawDebug showViewCone;
    [ReadOnly][SerializeField] private float healthTimer = 3;
    enum DrawDebug { Default, None }

    private void Awake()
    {
        SetUpEnemy();
        // Get all the waypoints in order.
        patrolWaypoints = new Vector3[patrolWaypointStorage.childCount];
        foreach (Transform child in patrolWaypointStorage)
        {
            patrolWaypoints[patrolIndex] = child.transform.position;
            patrolIndex++;
        }
    }

    void Start()
    {
        // Start in the idle state.
        EnterIdle();
    }

    void Update()
    {
        //healthTimer -= Time.deltaTime;
        // Enter DieState when health reaches 0 and enemy is not already dying.
        if ((health <= 0 || healthTimer <= 0) && (state != State.Die)) EnterDie();

        // State machine.
        switch (state)
        {
            case State.Idle:
                IdleState();
                break;

            case State.Patrol:
                PatrolState();
                break;

            case State.Alert:
                AlertState();
                break;

            case State.Shoot:
                ShootState();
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

        // Reset the idle timer.
        idleTimer = idleTimerStart;

        // Stop moving
        agent.destination = gameObject.transform.position;
    }

    private void IdleState()
    {
        // When the player can be seen, enter AlertState.
        if (isPlayerInView()) EnterAlert();

        // Count down the idle timer.
        idleTimer -= Time.deltaTime;

        // When the idle timer runs out, enter PatrolState.
        if (idleTimer <= 0) EnterPatrol();
    }

    private void EnterPatrol()
    {
        state = State.Patrol;

        patrolIndex++;
        // Reset the index when at the end of array.
        if (patrolIndex >= patrolWaypoints.Length) patrolIndex = 0;
        // Move towards the next waypoint.
        agent.destination = patrolWaypoints[patrolIndex];
    }

    private void PatrolState()
    {
        // Face the way the agent is moving.
        transform.LookAt(agent.steeringTarget);

        // When the player can be seen, enter AlertState and exit PatrolState.
        if (isPlayerInView())
        {
            EnterAlert();
            return;
        }

        // If close enough to current waypoint, enter IdleState.
        if (Vector3.Distance(transform.position, patrolWaypoints[patrolIndex]) <= waypointCloseness) EnterIdle();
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
        if (alertTimer <= 0) EnterPatrol();
        // Enter the ShootState if the alert timer reaches the threshold.
        else if (alertTimer >= 5f) EnterShoot();
    }

    private void EnterShoot()
    {
        state = State.Shoot;

        // Let pistol enemies know the player has been seen.
        OnSeePlayer?.Invoke(player.transform.position);
    }

    private void ShootState()
    {
        // Shoot at the player while they are in view.
        // Accuracy is based on a given variable.
        if (isPlayerInView())
        {
            // Shoot based on a timer
            if (shotTimer > 0)
            {
                shotTimer -= Time.deltaTime;
                return;
            }
            shotTimer = timeBetweenShots;

            // Create an inaccurate shot
            float randomX = Random.Range(-maxInaccuracy, maxInaccuracy);
            float randomY = Random.Range(-maxInaccuracy, maxInaccuracy);
            Vector3 shotInnaccuracy = new Vector3(randomX, randomY, 0);

            if (Physics.Raycast(transform.position, player.transform.position - transform.position + shotInnaccuracy, out RaycastHit hit))
            {
                Instantiate(shotMarker, hit.point, Quaternion.identity);

                if (hit.collider.gameObject.name == "Player")
                {
                    // If yes then simple teleport
                    //respawnPoint.RespawnPlayer();
                    gameTimer.RemoveTimer(damage);
                }
            }
        }
        else EnterAlert();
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
    }
#endif
    #endregion
}
