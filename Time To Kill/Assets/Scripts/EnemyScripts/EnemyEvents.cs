using UnityEngine;
using UnityEngine.Events;

public class EnemyEvents : MonoBehaviour
{
    [SerializeField] private UnityEvent<int> OnEnemyHit;

    public void DamageEnemy(int damage)
    {
        OnEnemyHit?.Invoke(damage);
    }
}
