using UnityEngine;

public class KillPlane : MonoBehaviour
{
    [SerializeField] private TemporaryRespawn respawnPoint;

    private void OnTriggerEnter(Collider other)
    {
        CharacterController player = other.GetComponentInParent<CharacterController>();

        respawnPoint.RespawnPlayer();
    }
}
