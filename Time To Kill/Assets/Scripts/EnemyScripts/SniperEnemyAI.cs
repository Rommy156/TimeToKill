using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

public class SniperEnemyAI : MonoBehaviour
{
    [Header("Enemy Stats")]
    [SerializeField] private int health;
    [SerializeField] private int damage;

    [SerializeField][Range(0, 360)] private int defaultFovHorizontalAngle;
    [SerializeField][Range(0, 360)] private int defaultFovVerticalAngle;
    [SerializeField][Range(0, 100)] private int defaultFovRadius;
    [SerializeField][Range(0, 360)] private int aimingFovHorizontalAngle;
    [SerializeField][Range(0, 360)] private int aimingFovVerticalAngle;
    [SerializeField][Range(0, 100)] private int aimingFovRadius;

    [Header("Agent")]
    [SerializeField] private NavMeshAgent agent;
    [ReadOnly][SerializeField] private int currentFovHorizontalAngle;
    [ReadOnly][SerializeField] private int currentFovVerticalAngle;
    [ReadOnly][SerializeField] private int currentFovRadius;
    [ReadOnly][SerializeField] private Quaternion initialRotation;

    [Header("States")]
    // Idle

    // Alert
    [ReadOnly][SerializeField] private Vector3 alertPosition;
    [SerializeField][Range(0, 50)] private float alertTimerStart;
    [ReadOnly][SerializeField] private float alertTimer;

    // Aim
    [SerializeField][Range(0, 50)] private float aimTimerStart;
    [ReadOnly][SerializeField] private float aimTimer;

    // Shoot

    // Recovery
    [SerializeField][Range(0, 50)] private float recoveryTimerStart;
    [ReadOnly][SerializeField] private float recoveryTimer;

    // Die

    enum State { Idle, Alert, Aim, Shoot, Recovery, Die }
    [ReadOnly][SerializeField] private State state;

    [Header("Links")]
    [SerializeField] private GameObject player;
    [SerializeField] private GameObject weapon;

    [Header("Debug")]
    [SerializeField] private DrawDebug showViewCone;
    enum DrawDebug { Both, Default, Aim, None }

    ////////////////////////////
    [SerializeField] private TemporaryRespawn respawnPoint;
    ////////////////////////////

    void Start()
    {
        // Start in idle state.
        EnterIdle();

        // Set the enemy FOV to the default.
        currentFovHorizontalAngle = defaultFovHorizontalAngle;
        currentFovVerticalAngle = defaultFovVerticalAngle;
        currentFovRadius = defaultFovRadius;

        // Save the starting rotation.
        initialRotation = transform.rotation;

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

            case State.Recovery:
                RecoveryState();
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
        //transform.rotation = initialRotation;
    }

    private void IdleState()
    {
        // Play idle animation.

        // Does not move while idle.

        // Enters AlertState when player is seen or heard.
        if (isPlayerInView()) EnterAlert();
    }

    private void EnterAlert()
    {
        state = State.Alert;
        // Reset field of vision.
        currentFovHorizontalAngle = defaultFovHorizontalAngle;
        currentFovVerticalAngle = defaultFovVerticalAngle;
        currentFovRadius = defaultFovRadius;

        // Reset the alert timer
        alertTimer = alertTimerStart;
    }

    private void AlertState()
    {
        // Get player position or get position of sound.

        // Increment or decrement timer based on if player is in view.
        if (isPlayerInView()) alertTimer += Time.deltaTime;
        else alertTimer -= Time.deltaTime;

        // Enters Idle when alert timer reaches zero.
        if (alertTimer <= 0) EnterIdle();
        // Enters Aim when alert timer reaches ten.
        else if (alertTimer >= 10) EnterAim();
    }

    private void EnterAim()
    {
        state = State.Aim;
        // Reset aim timer
        aimTimer = aimTimerStart;

        // Lower field of vision when aiming.
        currentFovHorizontalAngle = aimingFovHorizontalAngle;
        currentFovVerticalAngle = aimingFovVerticalAngle;
        currentFovRadius = aimingFovRadius;
    }

    private void AimState()
    {
        // Enters AlertState if the player is no longer in view
        //if (!isPlayerInView()) EnterAlert();

        // Point weapon and enemy towards the player.
        alertPosition = player.transform.position;
        transform.LookAt(alertPosition);

        // Enable the aim line.
        weapon.GetComponent<LineRenderer>().enabled = true;
        weapon.GetComponent<LineRenderer>().SetPositions(new Vector3[] { weapon.transform.position, alertPosition });

        // Enters ShootState when the aim timer reaches zero.
        aimTimer -= Time.deltaTime;
        if (aimTimer <= 0) EnterShoot();
    }

    private void EnterShoot()
    {
        state = State.Shoot;
    }

    private void ShootState()
    {
        // Shoot at the saved player location.
        if (Physics.Raycast(transform.position, alertPosition - transform.position, out RaycastHit hit))
        {
            Debug.Log(hit.collider.gameObject.name);

            if (hit.collider.gameObject.name == "Player")
            {
                // If yes then simple teleport
                respawnPoint.RespawnPlayer();
            }
        }

        // Enters RecoverState after shooting.
        EnterRecovery();
    }

    private void EnterRecovery()
    {
        state = State.Recovery;
        // Reset recover timer.
        recoveryTimer = recoveryTimerStart;

        // Disable the aim line.
        weapon.GetComponent<LineRenderer>().enabled = false;
    }

    private void RecoveryState()
    {
        // Recoil from shooting the weapon and reload/ready next shot.

        // Enters AlertState when recover timer reaches zero.
        recoveryTimer -= Time.deltaTime;
        if (recoveryTimer <= 0) EnterAim();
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
        // Get the enemy and player positions.
        Vector3 enemyPosition = transform.position;
        Vector3 playerPosition = player.transform.position;

        // Get distance from enemy to the player.
        Vector3 enemyToPlayerDistance = playerPosition - enemyPosition;
        float distance = enemyToPlayerDistance.magnitude;

        // Get horizontal angle from enemy to the player.
        Vector3 directionToPlayer = enemyToPlayerDistance.normalized;
        float horizontalAngle = Vector3.Angle(transform.forward, directionToPlayer);

        // Get the vertical angle from the enemy to the player, using trigonometry.
        // Side opposite of theta.
        float sideA = Vector3.Distance(enemyPosition, new Vector3(playerPosition.x, enemyPosition.y, playerPosition.z));
        // Bottom of the triangle.
        //float sideB = player.transform.position.y - transform.position.y;
        float sideB = playerPosition.y - enemyPosition.y;
        // Calculate theta(B) using the arctangent.
        float verticalAngle = Mathf.Atan(sideB / sideA) * Mathf.Rad2Deg;

        // Return false when player is not in the view angle of the enemy.
        if (horizontalAngle > currentFovHorizontalAngle * 0.5 ) return false;

        //enemyPosition.y = 0.5f;
        //playerPosition.y = 0.5f;

        // Raycast from enemy to the direction of the player with the current view distance.
        if (Physics.Raycast(enemyPosition, playerPosition - enemyPosition, out RaycastHit hit, currentFovRadius))
        {
            return hit.collider.gameObject == player;
        }

        // Player is not in view.
        return false;
    }
    #endregion

    /*
    
    #region Debug
    private void OnDrawGizmos()
    {
        // Draw the default viewcone of the agent.
        if (showViewCone == DrawDebug.Both || showViewCone == DrawDebug.Default)
        {
            // Yellow color
            Handles.color = new Color(255f / 255f, 252f / 255f, 0f / 255f, 0.25f);
            Handles.DrawSolidArc(transform.position, Vector3.up, transform.forward, defaultFovHorizontalAngle / 2, defaultFovRadius);
            Handles.DrawSolidArc(transform.position, Vector3.up, transform.forward, -defaultFovHorizontalAngle / 2, defaultFovRadius);
            Handles.DrawSolidArc(transform.position, Vector3.right, transform.forward, defaultFovVerticalAngle / 2, defaultFovRadius);
            Handles.DrawSolidArc(transform.position, Vector3.right, transform.forward, -defaultFovVerticalAngle / 2, defaultFovRadius);
        }

        // Draw the aiming viewcone of the agent.
        if (showViewCone == DrawDebug.Both || showViewCone == DrawDebug.Aim)
        {
            // Blue color
            Handles.color = new Color(70f / 255f, 201f / 255f, 255f / 255f, 0.5f);
            Handles.DrawSolidArc(transform.position, Vector3.up, transform.forward, aimingFovHorizontalAngle / 2, aimingFovRadius);
            Handles.DrawSolidArc(transform.position, Vector3.up, transform.forward, -aimingFovHorizontalAngle / 2, aimingFovRadius);
            Handles.DrawSolidArc(transform.position, Vector3.right, transform.forward, aimingFovVerticalAngle / 2, aimingFovRadius);
            Handles.DrawSolidArc(transform.position, Vector3.right, transform.forward, -aimingFovVerticalAngle / 2, aimingFovRadius);
        }

        //if (isPlayerInView())
        //{
        //    Handles.color = Color.red;
        //    Handles.DrawLine(transform.position, player.transform.position);
        //}
    }
    #endregion

   */
}
