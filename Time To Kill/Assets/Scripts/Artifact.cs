using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using System.Runtime.CompilerServices;

public class Artifact : MonoBehaviour
{
    [SerializeField] private GameTimer g;
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            g.UpdateArtifactText();
            Destroy(gameObject);
        }
        
    }
}
