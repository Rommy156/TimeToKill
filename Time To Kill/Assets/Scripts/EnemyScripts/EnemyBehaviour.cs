using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

public class EnemyBehaviour : MonoBehaviour
{
    [Header("Enemy Stats")]
    public int health;
    public float damage;

    [Range(0, 360)] public int defaultFovHorizontalAngle;
    [Range(0, 360)] public int defaultFovVerticalAngle;
    [Range(0, 100)] public int defaultFovRadius;

    [Header("Agent")]
    public NavMeshAgent agent;
    [ReadOnly] public Quaternion initialRotation;

    [Header("States")]
    // Alert
    [ReadOnly] public Vector3 alertPosition;
    [Range(0, 5)] public float alertTimerStart;
    [ReadOnly] public float alertTimer;

    [Header("Links")]
    public GameObject player;
    public GameTimer gameTimer;
    public UnityEvent OnEnemyDeath;
    public UnityEvent<Vector3> OnSeePlayer;
    public GameObject bulletStorage;

    #region States
    public void DieState()
    {
        // Play death animation.

        // Send an event that this enemy has died.
        OnEnemyDeath.Invoke();

        // Delete the game object.
        Destroy(gameObject);
    }
    #endregion

    #region Support
    public void SetUpEnemy()
    {
        // Save the starting rotation.
        initialRotation = transform.rotation;

        // Get the NavMeshAgent if not assigned.
        if (agent == null) agent = GetComponent<NavMeshAgent>();

        // Get the player if not assigned.
        if (player == null) player = GameObject.Find("Player");

        // Get the game timer if not assigned.
        if (gameTimer == null) gameTimer = Object.FindFirstObjectByType<GameTimer>();

        // Get the bullet storage if not assigned.
        if (bulletStorage == null) bulletStorage = GameObject.Find("BulletStorage");
    }

    public virtual bool isPlayerInView()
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
        float sideB = playerPosition.y - enemyPosition.y;
        // Calculate theta(B) using the arctangent.
        float verticalAngle = Mathf.Atan(sideB / sideA) * Mathf.Rad2Deg;

        // Return false when player is not in the view angle of the enemy.
        if (horizontalAngle > defaultFovHorizontalAngle * 0.5) return false;
        if (verticalAngle > defaultFovVerticalAngle * 0.5) return false;

        // Raycast from enemy to the direction of the player with the current view distance.
        if (Physics.Raycast(enemyPosition, playerPosition - enemyPosition, out RaycastHit hit, defaultFovRadius))
        {
            return hit.collider.gameObject == player;
        }

        // Player is not in view.
        return false;
    }
    #endregion
}
