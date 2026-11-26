using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

public class ShotgunEnemy : EnemyBehaviour, IDamagable
{
    [Header("Shotgunner States")]
    // Idle
    [SerializeField][Range(0, 10)] private float idleTimerStart;
    [ReadOnly][SerializeField] private float idleTimer;
    private Vector3 spawnPosition;

    // Sprint
    [SerializeField][Range(0, 10)] private float distToSprintLocation;
    private Vector3 sprintLocation;

    // Surprise
    [SerializeField][Range(0, 5)] private float howLongSurprised;
    private float surpriseTimer;
    private bool hasSurprised;

    // Shoot
    [SerializeField] private GameObject bullet;
    [SerializeField][Range(1, 10)] private int bulletAmount;
    [SerializeField][Range(0, 5)] private float maxInaccuracy;
    [SerializeField][Range(0, 10)] private float timeBetweenShots;
    private float shotTimer;

    // Recovery
    [SerializeField][Range(0, 5)] private float recoveryTimeStart;
    private float recoveryTimer;
    [ReadOnly] private bool isRecovering;

    enum State { Idle, Alert, Surprise, Sprint, Shoot, Recovery, Die }
    [ReadOnly][SerializeField] private State state;

    [Header("Debug")]
    [SerializeField] private GameObject shotMarker;
    [SerializeField] private DrawDebug showViewCone;
    enum DrawDebug { Default, None }

    void Awake()
    {
        SetUpEnemy();
    }

    private void Start()
    {
        // Start in the idle state
        state = State.Idle;

        hasSurprised = false;
        isRecovering = false;
        spawnPosition = transform.position;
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

            case State.Surprise:
                SurpriseState();
                break;

            case State.Sprint:
                SprintState();
                break;

            case State.Shoot:
                ShootState();
                break;

            case State.Recovery:
                RecoveryState();
                break;

            case State.Die:
                DieState();
                break;

            default:
                Debug.Log("Shotgun AI state not found.");
                break;
        }
    }

    #region States
    private void EnterIdle()
    {
        state = State.Idle;
        agent.destination = transform.position;
        //transform.rotation = Quaternion.Lerp(transform.rotation, initialRotation, 1f);
        transform.rotation = initialRotation;
    }

    private void IdleState()
    {
        if (isPlayerInView())
        {
            if (hasSurprised) EnterSprint();
            else EnterSurprise();
        }
    }

    private void EnterAlert()
    {
        state = State.Alert;
        agent.speed = 3.5f;
        alertTimer = alertTimerStart;
    }

    private void AlertState()
    {
        if (isPlayerInView()) EnterSprint();

        alertTimer -= Time.deltaTime;
        if (alertTimer <= 0)
        {
            // Return to start position, then enter Idle.
            agent.destination = spawnPosition;
            if (Vector3.Distance(transform.position, spawnPosition) <= 1f)
            {
                EnterIdle();
                return;
            }
        }
    }

    private void EnterSurprise()
    {
        state = State.Surprise;
        hasSurprised = true;
        surpriseTimer = howLongSurprised;
    }

    private void SurpriseState()
    {
        surpriseTimer -= Time.deltaTime;
        // Sprint at the player when done surprising.
        if (surpriseTimer <= 0)
        {
            EnterSprint();
            return;
        }
        
        // Surprise!
    }

    private void EnterSprint()
    {
        state = State.Sprint;
        agent.speed = 20f;

        transform.LookAt(player.transform);

        // Get the difference between the player and enemy Y value;
        float verticalDistance = transform.position.y - player.transform.position.y;
        Vector3 startPosition = new Vector3(transform.position.x, transform.position.y + verticalDistance, transform.position.z);

        // Shoot a raycast forward until it hits something.
        // Then, quickly run towards the hit point.
        if (Physics.Raycast(startPosition, transform.forward, out RaycastHit rayHit))
        {
            if (NavMesh.SamplePosition(rayHit.point, out NavMeshHit navHit, 5f, NavMesh.AllAreas))
            {
                sprintLocation = navHit.position;
                agent.destination = sprintLocation;
            }
        }
    }

    private void SprintState()
    {
        // When close to the thing it is sprinting to, enter RecoverState.
        if (Vector3.Distance(transform.position, sprintLocation) <= distToSprintLocation)
        {
            EnterRecovery();
            return;
        }

        EnterShoot();
    }

    private void EnterShoot()
    {
        state = State.Shoot;
        transform.LookAt(player.transform);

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
                // Go back to SprintState or RecoveryState
                if (isRecovering) state = State.Recovery;
                else state = State.Sprint;
                return;
            }
            shotTimer = timeBetweenShots;

            // Shoot a bunch of bullets to emulate a shotgun.
            for (int i = 0; i < bulletAmount; i++)
            {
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
        }
        else EnterAlert();
    }

    private void EnterRecovery()
    {
        state = State.Recovery;
        agent.destination = transform.position;
        recoveryTimer = recoveryTimeStart;
        isRecovering = true;
    }

    private void RecoveryState()
    {
        recoveryTimer -= Time.deltaTime;

        // When recovery time is over, enter AlertState.
        if (recoveryTimer <= 0)
        {
            isRecovering = false;
            EnterAlert();
            return;
        }

        EnterShoot();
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
