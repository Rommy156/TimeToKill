using UnityEngine;


public class GhostTrigger : MonoBehaviour
{
  
    public GameObject ghost;                  
    public string animationName = "WallRun";  
    public GameObject prompt;                 

    private void Start()
    {
        ghost.SetActive(false);
        prompt.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        prompt.SetActive(true);
        ghost.SetActive(true);

        Animator animator = ghost.GetComponentInChildren<Animator>();

        if (animator == null)
        {
            
            return;
        }

        
        animator.Play(animationName, 0, 0f);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        prompt.SetActive(false);
        ghost.SetActive(false);
    }
}
