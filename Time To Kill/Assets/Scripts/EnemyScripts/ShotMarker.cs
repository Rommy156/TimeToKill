using UnityEngine;

public class ShotMarker : MonoBehaviour
{
    [SerializeField][Range(0, 10)] private int maxLifeTime;
    [ReadOnly][SerializeField] private float lifeTimer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lifeTimer = maxLifeTime;
    }

    // Update is called once per frame
    void Update()
    {
        if (lifeTimer <= 0) Destroy(gameObject);
        else lifeTimer -= Time.deltaTime;
    }
}
