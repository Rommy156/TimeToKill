using UnityEngine;
using System.Collections;

public class Grenade : MonoBehaviour
{
    //grenade settings
    [SerializeField] private float explosionDelay = 3f;
    [SerializeField] private float explosionRadius = 5f;
    //effects
    [SerializeField] private GameObject explosionEffect;

    private bool hasExploded;

    private void Start()
    {
        StartCoroutine(ExplosionCountdown());

    }

    private IEnumerator ExplosionCountdown()
    {
        yield return new WaitForSeconds(explosionDelay);

        Explode();
    }

    private void Explode()
    {
        if (hasExploded)
            return;

        hasExploded = true;

        Debug.Log("grenade exploded");

        if (explosionEffect != null)
        {
            Instantiate(
                explosionEffect,
                transform.position,
                Quaternion.identity
            );
        }

        //DAMAGE AND ENEMY REACTIONS WILL BE ADDED LATER

        Destroy(gameObject);
    }
}
