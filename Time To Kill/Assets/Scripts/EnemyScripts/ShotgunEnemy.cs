using UnityEditor;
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
    [SerializeField] private GameObject bullet;
    [SerializeField][Range(1, 10)] private int bulletAmount;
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
        if (isPlayerInView())
        {
            EnterShoot();
        }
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
