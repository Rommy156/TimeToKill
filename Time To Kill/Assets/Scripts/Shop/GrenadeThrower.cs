using UnityEngine;
using UnityEngine.InputSystem;

public class GrenadeThrower : MonoBehaviour
{
    //references
    private GameObject grenadePrefab;
    [SerializeField] private Transform grenadeSpawnPoint;
    [SerializeField] private Camera playerCamera;

    //throw settings
    [SerializeField] private InputActionReference throwAction;
    [SerializeField] private float throwForce = 12f;
    [SerializeField] private float upwardForce = 3f;

    private bool canThrowGrenade;

    private void Start()
    {
        grenadePrefab = Resources.Load<GameObject>("Grenade");

        if (grenadePrefab == null)
        {
            Debug.LogError("grenade prefab could not be loaded Check Assets/Resources/Grenade.prefab", this);
        }
        else
        {
            Debug.Log("grenade prefab loaded successfully", this);
        }
    }

    private void OnEnable()
    {
        if (throwAction != null)
        {
            throwAction.action.Enable();
        }
    }

    private void OnDisable()
    {
        if (throwAction != null)
        {
            throwAction.action.Disable();
        }
    }

    private void Update()
    {
        if (throwAction == null || throwAction.action == null)
            return;

        //wait until the throw button has been released once
        if (!canThrowGrenade)
        {
            if (!throwAction.action.IsPressed())
            {
                canThrowGrenade = true;
            }

            return;
        }

        if (throwAction.action.WasPressedThisFrame())
        {
            Debug.Log("GRENADE INPUT PRESSED");
            ThrowGrenade();
        }
    }
    public void UseGrenade()
    {
        ThrowGrenade();
    }
    private void ThrowGrenade()
    {
        if (grenadePrefab == null)
        {
            Debug.LogError("grenade prefab is missing", this);
            return;
        }

        if (grenadeSpawnPoint == null)
        {
            Debug.LogError("grenade spawn point is missing", this);
            return;
        }

        if (playerCamera == null)
        {
            Debug.LogError("player camera is missing", this);
            return;
        }

        GameObject grenade = Instantiate(
            grenadePrefab,
            grenadeSpawnPoint.position,
            grenadeSpawnPoint.rotation
        );

        Rigidbody rb = grenade.GetComponent<Rigidbody>();

        if (rb != null)
        {
            Vector3 throwDirection =
                playerCamera.transform.forward * throwForce +
                Vector3.up * upwardForce;

            rb.AddForce(throwDirection, ForceMode.Impulse);
        }
        else
        {
            Debug.LogError("grenade prefab has no rigidbody", this);
        }
    }
}
