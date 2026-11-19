using UnityEngine;

public class ShotgunEnemy : EnemyBehaviour, IDamagable
{
    [Header("Shotgunner States")]
    // Idle
    [SerializeField][Range(0, 10)] private float idleTimerStart;
    [ReadOnly][SerializeField] private float idleTimer;

    // Sprint

    // Surprise

    // Shoot
    [SerializeField][Range(0, 5)] private float maxInaccuracy;
    [SerializeField][Range(0, 10)] private float timeBetweenShots;
    private float shotTimer;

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
    }

    private void IdleState()
    {

    }

    private void EnterAlert()
    {
        state = State.Alert;
    }

    private void AlertState()
    {

    }

    private void EnterSurprise()
    {
        state = State.Surprise;
    }

    private void SurpriseState()
    {

    }

    private void EnterSprint()
    {
        state = State.Sprint;
    }

    private void SprintState()
    {

    }

    private void EnterShoot()
    {
        state = State.Shoot;

        // Let pistol enemies know the player has been seen.
        OnSeePlayer?.Invoke(player.transform.position);
    }

    private void ShootState()
    {

    }

    private void EnterRecovery()
    {
        state = State.Recovery;
    }

    private void RecoveryState()
    {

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

    #endregion
}
