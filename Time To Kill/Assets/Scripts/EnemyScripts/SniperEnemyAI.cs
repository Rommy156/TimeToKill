using UnityEditor;
using UnityEngine;

public class SniperEnemyAI : EnemyBehaviour, IDamagable
{
    [Header("Sniper FOV")]
    [SerializeField][Range(0, 360)] private int aimingFovHorizontalAngle;
    [SerializeField][Range(0, 360)] private int aimingFovVerticalAngle;
    [SerializeField][Range(0, 100)] private int aimingFovRadius;

    [SerializeField][ReadOnly] private int currentFovHorizontalAngle;
    [SerializeField][ReadOnly] private int currentFovVerticalAngle;
    [SerializeField][ReadOnly] private int currentFovRadius;

    [Header("Sniper States")]
    // Aim
    [SerializeField][Range(0, 50)] private float aimTimerStart;
    [SerializeField][ReadOnly] private float aimTimer;
    [SerializeField] private GameObject weapon;

    // Shoot
    private Vector3 shootPosition;
    [SerializeField][Range(0, 3)] private float shootGracePeriod;
    [SerializeField][ReadOnly] private float shootGraceTimer;

    // Recovery
    [SerializeField][Range(0, 50)] private float recoveryTimerStart;
    [SerializeField][ReadOnly] private float recoveryTimer;

    enum State { Idle, Alert, Aim, Shoot, Recovery, Die }
    [SerializeField][ReadOnly] private State state;

    [Header("Debug")]
    [SerializeField] private GameObject shotMarker;
    [SerializeField] private DrawDebug showViewCone;
    enum DrawDebug { Both, Default, Aim, None }

    private void Awake()
    {
        // Set the enemy FOV to the default.
        currentFovHorizontalAngle = defaultFovHorizontalAngle;
        currentFovVerticalAngle = defaultFovVerticalAngle;
        currentFovRadius = defaultFovRadius;

        SetUpEnemy();
    }

    void Start()
    {
        // Start in idle state.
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
        transform.rotation = initialRotation;
    }

    private void IdleState()
    {
        // Play idle animation.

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
        if (alertTimer <= 3) EnterIdle();
        // Enters Aim when alert timer reaches ten.
        else if (alertTimer >= 4.5f) EnterAim();
    }

    private void EnterAim()
    {
        state = State.Aim;
        // Reset aim timer
        aimTimer = aimTimerStart;

        // Lower field of vision when aiming.
        //currentFovHorizontalAngle = aimingFovHorizontalAngle;
        //currentFovVerticalAngle = aimingFovVerticalAngle;
        //currentFovRadius = aimingFovRadius;

        // Let pistol enemies know the player has been seen.
        OnSeePlayer?.Invoke(player.transform.position);
    }

    private void AimState()
    {
        // Point weapon and enemy towards the player.
        alertPosition = player.transform.position;

        // Enable the aim line.
        weapon.GetComponent<LineRenderer>().enabled = true;
        // Stop the line at a wall
        Vector3 lineHit;
        if (Physics.Raycast(weapon.transform.position, alertPosition - weapon.transform.position, out RaycastHit hit))
        {
            lineHit = hit.point;
            weapon.GetComponent<LineRenderer>().SetPositions(new Vector3[] { weapon.transform.position, lineHit });
            transform.LookAt(hit.point);
        }

        // Enters ShootState when the aim timer reaches zero and the player is in view.
        // Enters AlertState when the player is not in view and the enemy wants to shoot.
        aimTimer -= Time.deltaTime;
        if (aimTimer <= 0 && isPlayerInView())
        {
            EnterShoot();
        }
        else if (aimTimer <= 0 && !isPlayerInView())
        {
            weapon.GetComponent<LineRenderer>().enabled = false;
            EnterAlert();
        }
    }

    private void EnterShoot()
    {
        state = State.Shoot;
        shootPosition = player.transform.position;
        shootGraceTimer = shootGracePeriod;
    }

    private void ShootState()
    {
        // Wait a moment before shooting so the player has time to dodge.
        shootGraceTimer -= Time.deltaTime;
        if (shootGraceTimer > 0) return;

        // Shoot at the saved player location.
        if (Physics.Raycast(transform.position, shootPosition - transform.position, out RaycastHit hit))
        {
            Instantiate(shotMarker, hit.point, Quaternion.identity);

            if (hit.collider.gameObject.name == "Player")
            {
                gameTimer.RemoveTimer(damage);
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
        // Recoil animation from shooting the weapon and reload/ready next shot.

        // Enters AimState when recover timer reaches zero if the player is still in view.
        // Otherwise, enter AlertState.
        recoveryTimer -= Time.deltaTime;
        if (recoveryTimer <= 0 && isPlayerInView()) EnterAim();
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

    public override bool isPlayerInView()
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
        if (horizontalAngle > currentFovHorizontalAngle * 0.5) return false;
        if (verticalAngle > currentFovVerticalAngle * 0.5) return false;

        // Raycast from enemy to the direction of the player with the current view distance.
        if (Physics.Raycast(enemyPosition, playerPosition - enemyPosition, out RaycastHit hit, currentFovRadius))
        {
            return hit.collider.gameObject == player;
        }

        // Player is not in view.
        return false;
    }
    #endregion

    #region Debug
#if UNITY_EDITOR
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
    }
#endif
    #endregion
}
