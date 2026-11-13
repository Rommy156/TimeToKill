using UnityEngine;

public class TemporaryRespawn : MonoBehaviour
{
    [SerializeField] private Transform player;

    [SerializeField] private CharacterController playerController;

    private float playerLastPosition;

    private float playerLastRotation;



    private bool isRespawning = false;

    public void RespawnPlayer()
    {
        if (isRespawning)
        {
            return;
        }

        isRespawning = true;

        playerController.enabled = false;

        player.position = transform.position;

        player.rotation = transform.rotation;

        playerController.enabled = true;

        isRespawning = false; 
    }
}
