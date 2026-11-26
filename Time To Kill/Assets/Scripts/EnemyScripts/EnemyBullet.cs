using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    [SerializeField][Range(0, 20)] private float speed;
    [SerializeField] private GameObject hitMarker;
    [SerializeField] private GameTimer gameTimer;
    [SerializeField][ReadOnly] private float damage;
    [SerializeField] private GameObject bulletStorage;
    private float lifeTimer;

    private void Start()
    {
        if (gameTimer == null) gameTimer = Object.FindFirstObjectByType<GameTimer>();
        if (bulletStorage == null) bulletStorage = GameObject.Find("BulletStorage");
        lifeTimer = 0;
    }

    void Update()
    {
        transform.position += transform.forward * Time.deltaTime * speed;

        lifeTimer += Time.deltaTime;
        if (lifeTimer >= 5)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.name.Equals("Player"))
        {
            gameTimer.RemoveTimer(damage);
            Destroy(gameObject);
        }
        else if (other.tag != "Enemy")
        {
            Instantiate(hitMarker, other.ClosestPoint(transform.position), Quaternion.identity, bulletStorage.transform);
            Destroy(gameObject);
        }
    }

    public void SetDamage(float value)
    {
        damage = value;
    }
}
