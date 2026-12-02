using Unity.VisualScripting;
using UnityEngine;

public class MeleeAttack : MonoBehaviour
{
    [SerializeField] private GameTimer gameTimer;
    [SerializeField] private MeleeEnemyAI enemyAI;
    private float damage;

    private void Start()
    {
        if (gameTimer == null) gameTimer = Object.FindFirstObjectByType<GameTimer>();
        gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        damage = enemyAI.GetDamage();
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Triggered");
        if (other.name == "Player")
        {
            gameTimer.RemoveTimer(damage);
        }
    }
}
