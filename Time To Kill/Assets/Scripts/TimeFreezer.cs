
using UnityEngine;
using System.Collections;
public class TimeFreezer : MonoBehaviour
{
    [SerializeField] private float duration = 5f;
    [Range(0.1f, 0.9f)]
    [SerializeField] private float slowMotionScale = 0.5f;
    private float originalTimeScale;
    private float originalFixedTimeDelta;

}

    

