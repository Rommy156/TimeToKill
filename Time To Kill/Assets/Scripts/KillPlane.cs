using UnityEngine;

public class KillPlane : MonoBehaviour
{
    [SerializeField] private PlayerRespawnManager respawnPoint;

    private void OnTriggerEnter(Collider other)
    {
        CharacterController player = other.GetComponentInParent<CharacterController>();

        respawnPoint.RespawnPlayer();
    }
}
