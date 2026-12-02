using UnityEditor;
using UnityEngine;

public class PistolEnemyAI : EnemyBehaviour, IDamagable
{
    [Header("Pistoler States")]
    // Idle
    [SerializeField][Range(0, 10)] private float idleTimerStart;
    [ReadOnly][SerializeField] private float idleTimer;

    // Communicate
    private Vector3 alertedPlayerLocation;
    private bool hasPlayerBeenSeen;

    // Shoot
    [SerializeField] private GameObject bullet;
    [SerializeField][Range(0, 5)] private float maxInaccuracy;
    [SerializeField][Range(0, 10)] private float timeBetweenShots;
    private float shotTimer;

    // Chase
    [SerializeField][Range(0, 3)] private float distanceToWaypoint;

    enum State { Idle, Communicate, Alert, Chase, Shoot, Die }
    [ReadOnly][SerializeField] private State state;

    [Header("Debug")]
    [SerializeField] private GameObject shotMarker;
    [SerializeField] private DrawDebug showViewCone;
    enum DrawDebug { Default, None }

    private void Awake()
    {
        SetUpEnemy();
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

        // State machine.
        switch (state)
        {
            case State.Idle:
                IdleState();
                break;

            case State.Communicate:
                CommunicateState();
                break;

            case State.Alert:
                AlertState();
                break;

            case State.Chase:
                ChaseState();
                break;

            case State.Shoot:
                ShootState();
                break;

            case State.Die:
                DieState();
                break;

            default:
                Debug.Log("Pistol AI state not found.");
                break;
        }
    }

    #region States
    private void EnterIdle()
    {
        state = State.Idle;

        // Reset the idle timer.
        idleTimer = idleTimerStart;
    }

    private void IdleState()
    {
        // When the player can be seen, enter AlertState.
        if (isPlayerInView()) EnterAlert();

        // Count down the idle timer.
        idleTimer -= Time.deltaTime;

        // When the idle timer runs out, enter CommunicateState.
        if (idleTimer <= 0) EnterCommunicate();
    }

    private void EnterCommunicate()
    {
        state = State.Communicate;
        hasPlayerBeenSeen = false;
    }

    private void CommunicateState()
    {
        // When the player can be seen, enter AlertState and exit CommunicateState.
        if (isPlayerInView())
        {
            EnterAlert();
            return;
        }

        // If another enemy has seen the player, 
        // enter ChaseState.
        if (hasPlayerBeenSeen) EnterChase();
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

        // Enter the CommunicateState if the alert timer runs out.
        if (alertTimer <= 0) EnterCommunicate();
        // Enter the ChaseState if the alert timer reaches the threshold.
        else if (alertTimer >= 4.5f) EnterShoot();
    }

    private void EnterChase()
    {
        state = State.Chase;

        // Run towards the player location
        agent.SetDestination(alertedPlayerLocation);
    }

    private void ChaseState()
    {
        // If the enemy sees the player while running towards them, stop moving and enter AlertState.
        if (isPlayerInView())
        {
            EnterAlert();
            agent.SetDestination(transform.position);
            return;
        }

        // If the enemy gets to the location where the player was and
        // does not see them, enter CommunicateState.
        if (Vector3.Distance(transform.position, alertedPlayerLocation) <= distanceToWaypoint)
        {
            EnterCommunicate();
        }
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
            transform.LookAt(player.transform.position);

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

            // Shoot a projectile bullet.
            Instantiate(bullet, transform.position, Quaternion.LookRotation(player.transform.position - transform.position + shotInnaccuracy), bulletStorage.transform);
            bullet.GetComponent<EnemyBullet>().SetDamage(damage);

            // Random hitscan shot
            //if (Physics.Raycast(transform.position, player.transform.position - transform.position + shotInnaccuracy, out RaycastHit hit))
            //{
            //    Instantiate(shotMarker, hit.point, Quaternion.identity);

            //    if (hit.collider.gameObject.name == "Player")
            //    {
            //        // Remove time when hitting the player.
            //        gameTimer.RemoveTimer(damage);
            //    }
            //}
        }
        else EnterChase();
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

    public void GetPlayerLocation(Vector3 location)
    {
        alertedPlayerLocation = location;
        hasPlayerBeenSeen = true;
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

        if (state == State.Chase)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(alertedPlayerLocation, 1);
        }
    }
#endif
    #endregion
}
