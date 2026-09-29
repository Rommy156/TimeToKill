using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class EnemyBehaivour : MonoBehaviour
{
    public int health = 2;
    Timer timer;
    public UnityEvent deathEvent = new UnityEvent();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        deathEvent.AddListener(timer.AddTime);
    }

    // Update is called once per frame
    void Update()
    {
        if (health == 0) StateDying();

        if (Keyboard.current.spaceKey.wasPressedThisFrame) 
        { 
            health -= 1;
            Debug.Log($"Current Health:{health}");
        }
    }

    void StateDying()
    {
        GetComponent<Rigidbody>().useGravity = true;
        deathEvent.Invoke();
        health -= 1;
    }
}
