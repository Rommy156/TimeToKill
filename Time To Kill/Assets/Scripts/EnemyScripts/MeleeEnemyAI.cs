using UnityEditor;
using UnityEngine;

public class MeleeEnemyAI : EnemyBehaviour
{
    [Header("Meleer States")]
    // Idle
    [SerializeField][Range(0, 10)] private float idleTimerStart;
    [ReadOnly][SerializeField] private float idleTimer;

    // Wander
    [SerializeField] private Transform[] wanderWaypoints;

    // Flee
    [SerializeField] private int healthThreshold;

    enum State { Idle, Wander, Alert, Bite, Flee, Heal, Die}
    [ReadOnly][SerializeField] private State state;

    [Header("Debug")]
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
    }

    private void HealState()
    {
        EnterIdle();
    }

    private void EnterDie()
    {
        state = State.Die;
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
