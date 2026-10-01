using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class EnemyBehaivour : MonoBehaviour
{
    enum State { Idling, Dying, Moving }

    public int health = 2;
    State currentState;
    public TextMeshProUGUI stateText;
    Timer timer;
    public UnityEvent deathEvent = new UnityEvent();
    public Transform wapointParents;
    private Transform[] waypoints;
    int currentWaypoint;
    float moveDistanceThreshold = 2f;

    float idleTimer = 1f;

    public NavMeshAgent agent;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //deathEvent.AddListener(timer.AddTime);
        currentState = State.Idling;
        agent = GetComponent<NavMeshAgent>();
        agent.speed = 3f;

        int waypointIndex = 0;
        waypoints = new Transform[wapointParents.childCount];
        foreach (Transform wp in wapointParents)
        {
            waypoints[waypointIndex] = wp;
            waypointIndex++;
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        if (health <= 0)
        {
            currentState = State.Dying;
        }

        if (Keyboard.current.spaceKey.wasPressedThisFrame) 
        { 
            health -= 1;
            Debug.Log($"Current Health:{health}");
        }

        stateText.text = currentState.ToString();

        switch (currentState)
        {
            case State.Dying:
                StateDying();
                break;
            case State.Moving:
                StateMoving();
                break;
            case State.Idling:
                StateIdle(); 
                break;
            default:
                Debug.Log("what. how?");
                break;
        }
    }

    void StateDying()
    {
        deathEvent.Invoke();
        Destroy(gameObject);
    }

    void StateMoving()
    {
        // Check how close the agent is to the chosen waypoint
        bool isCloseToWaypoint = Vector3.Distance(transform.position, waypoints[currentWaypoint].position) < moveDistanceThreshold;

        if (isCloseToWaypoint)
        {
            currentState = State.Idling;
            idleTimer = 3f;
        }
    }

    void StateIdle()
    {
        idleTimer -= Time.deltaTime;

        if (idleTimer <= 0)
        {
            currentState = State.Moving;
            if (currentWaypoint >= 2) currentWaypoint = 0;
            else currentWaypoint += 1;
            agent.SetDestination(waypoints[currentWaypoint].transform.position);
        }
    }
}
