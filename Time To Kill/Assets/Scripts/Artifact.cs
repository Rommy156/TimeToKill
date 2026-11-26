using UnityEngine;

public class Artifact : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        // duygu's changes
        CharacterController player = other.GetComponentInParent<CharacterController>();

        if (player == null || !player.CompareTag("Player"))
        {
            return;
        }

        if (ArtifactCounter.Instance != null)
        {
            ArtifactCounter.Instance.AddArtifact();
            Destroy(gameObject);
        }
        else
        {
            Debug.LogError("artifact counter is not assigned in the scene");
        }
        //end
    }
}
