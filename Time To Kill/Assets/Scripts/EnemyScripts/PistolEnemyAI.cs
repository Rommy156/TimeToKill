using UnityEditor;
using UnityEngine;

public class PistolEnemyAI : EnemyBehaviour, IDamagable
{
    [Header("Pistoler States")]
    // Idle
    [SerializeField][Range(0, 10)] private float idleTimerStart;
    [ReadOnly][SerializeField] private float idleTimer;

    // Communicate

    // Shoot
    [SerializeField][Range(0, 5)] private float maxInaccuracy;
    [SerializeField][Range(0, 10)] private float timeBetweenShots;
    private float shotTimer;

    enum State { Idle, Communicate, Alert, Chase, Shoot, Die}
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
    }

    private void CommunicateState()
    {
        // When the player can be seen, enter AlertState and exit CommunicateState.
        if (isPlayerInView()) 
        { 
            EnterAlert();
            return;
        }

        // If close enough to current waypoint, enter IdleState.
        EnterIdle();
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
        // Enter the ChaseState if the alert timer reaches the threshold.
        else if (alertTimer >= 10) EnterChase();
    }

    private void EnterChase()
    {
        state = State.Chase;
    }

    private void ChaseState()
    {
        EnterAlert();
    }

    private void EnterShoot()
    {
        state = State.Shoot;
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
                }
            }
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
    #endregion

    #region Debug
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
    #endregion
}
