
using UnityEngine;
using System.Collections;
public class TimeFreezer : MonoBehaviour
{
    [SerializeField] private float duration = 5f;
    [Range(0.1f, 0.9f)]
    [SerializeField] private float slowMotionScale = 0.5f;
    private float originalTimeScale;
    private float originalFixedDeltaTime;
    private bool isActive;
    private Coroutine freezerCoroutine;
    private void Update()
    {
        if (UnityEngine.InputSystem.Keyboard.current !=null &&
            UnityEngine.InputSystem.Keyboard.current.tKey.wasPressedThisFrame)
        {
            Debug.Log("T key pressed!");
            ActiveTimeFreezer();
            Debug.Log("Time scale: " + Time.timeScale);
        }
    }
    public void ActiveTimeFreezer()
    {
        //restart duration if activated is while already active 
        if (freezerCoroutine != null)
        {
            StopCoroutine(freezerCoroutine);
        }

        else

        {
            originalTimeScale = Time.timeScale;
            originalFixedDeltaTime = Time.fixedDeltaTime;

        }
        isActive = true;
        Time.timeScale = slowMotionScale;
        Time.fixedDeltaTime =
            originalFixedDeltaTime * slowMotionScale;
        freezerCoroutine = StartCoroutine(freezeTime());

        

    }
    //this is for - real time keeps passing even the game slowed 
    private IEnumerator freezeTime()
    {
        yield return new WaitForSecondsRealtime(duration);
        RestoreTime();


    }
    private void RestoreTime()
    {
        Time.timeScale = originalTimeScale;
        Time.fixedDeltaTime = originalFixedDeltaTime;
        isActive = false;
        freezerCoroutine = null;

    }
    private void OnDisable()
    {
        if (isActive)
        {
            if(freezerCoroutine != null)
            {
                StopCoroutine(freezerCoroutine);
                freezerCoroutine = null;

            }
            RestoreTime();

        }
    }

}

    

