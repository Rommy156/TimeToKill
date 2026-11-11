using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [SerializeField] private GameObject respawn;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            respawn.gameObject.transform.position = gameObject.transform.position;
        }
    }


}
