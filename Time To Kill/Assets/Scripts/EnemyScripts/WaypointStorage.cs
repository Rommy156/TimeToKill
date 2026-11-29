using UnityEditor;
using UnityEngine;

public class WaypointStorage : MonoBehaviour
{
    private enum GizmoColour { White, Red, Blue, Yellow, Green }
    private Color[] color = { Color.white, Color.red, Color.blue, Color.yellow, Color.green};
    [SerializeField] private GizmoColour waypointColour;

    private void Update()
    {
        transform.position = Vector3.zero;
        transform.rotation = Quaternion.identity;
    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        Gizmos.color = color[(int)waypointColour];
        foreach (Transform waypoint in transform)
        {
            Gizmos.DrawWireSphere(waypoint.position, 1);
        }
    }
#endif
}
