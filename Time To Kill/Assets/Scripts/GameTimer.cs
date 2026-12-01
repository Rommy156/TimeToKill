using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.Events;
using System;
public class GameTimer : MonoBehaviour
{
    // Tells other scripts whenever the player gains time
    public event Action<float> TimeAdded;

    // Tells other scripts whenever the player loses time
    public event Action<float> TimeRemoved;

    //for game timer
    [SerializeField] private float startingTime = 60f;
    //for ui
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private Image timerImage;
    [SerializeField] private int aFound = 0;
    [SerializeField] private TMP_Text artifactText;

    //timer sprites
    [SerializeField] private Sprite normalSprite;
    [SerializeField] private Sprite warningSprite;
    [SerializeField] private Sprite criticalSprite;

    //for timer state thresholds
    [SerializeField] private float warningTime = 30f;
    [SerializeField] private float criticalTime = 10f;
    private float currentTime;
    [SerializeField] private GameOverManager gameOverManager;
    private bool gameOverTriggered;
    private bool isTimerFrozen;
    private float timerFreezeUntil;

    private void Start()
    {
        currentTime = startingTime;

        UpdateTimerDisplay();
        UpdateTimerState();

    }

    private void Update()
    {
        //stop the timer when it reaches zero
        if (currentTime <= 0f)
        {
            currentTime = 0f;

            UpdateTimerDisplay();
            UpdateTimerState();

            if (!gameOverTriggered)
            {
                gameOverTriggered = true;

                if (gameOverManager != null)
                {
                    gameOverManager.TriggerGameOver();
                }
                else
                {
                    Debug.LogError("GameOverManager is not assigned!");
                }

            }



            return;
        }

        //unfreeze the timer when the freeze duration ends
        if (isTimerFrozen && Time.time >= timerFreezeUntil)
        {
            isTimerFrozen = false;
            Debug.Log("Timer resumed!");

        }

        //decrease time only when the timer is not frozen
        if (!isTimerFrozen)
        {
            currentTime -= Time.deltaTime;
            currentTime = Mathf.Max(currentTime, 0f);
        }

        UpdateTimerDisplay();
        UpdateTimerState();

    }

    private void UpdateTimerDisplay()
    {
        int minutes = Mathf.FloorToInt(currentTime / 60f);
        int seconds = Mathf.FloorToInt(currentTime % 60f);
        int milliseconds = Mathf.FloorToInt(
            (currentTime - Mathf.Floor(currentTime)) * 1000f
        );

        string gameTimeString = string.Format(
            "{0:00}:{1:00}.{2:000}",
            minutes,
            seconds,
            milliseconds
        );

        if (timerText != null)
        {
            timerText.text = gameTimeString;
        }


    }

    private void UpdateTimerState()
    {
        if (timerImage == null)
        {
            return;
        }

        if (currentTime <= criticalTime)
        {
            timerImage.sprite = criticalSprite;
        }
        else if (currentTime <= warningTime)
        {
            timerImage.sprite = warningSprite;
        }
        else
        {
            timerImage.sprite = normalSprite;
        }
    }

    public void UpdateArtifactText()
    {
        aFound++;
        artifactText.text = $"Artifacts: {aFound}/2";
    }

    public void AddTime(float timeToAdd)
    {
        // Do nothing if the game is already over or the amount is invalid
        if (gameOverTriggered || timeToAdd <= 0f)
        {
            return;
        }

        // Add the rewarded time onto the timer
        currentTime += timeToAdd;

        // Update the timer numbers and its current colour
        UpdateTimerDisplay();
        UpdateTimerState();

        // Tells the UI effects script how much time was added
        TimeAdded?.Invoke(timeToAdd);
    }

    public void RewardEnemyKill()
    {
        // TODO: determine which weapon was used to kill the
        //       enemy and add the proper time.
        AddTime(20f);
    }

    public void RemoveTimer(float timeToRemove)
    {
        // Do nothing if the game over or the penalty is invalid
        if (gameOverTriggered || timeToRemove <= 0f)
        {
            return;
        }

        // Remember how much time we had before getting hit
        float timeBeforeHit = currentTime;

        // Take the penalty away from our remaiing time
        currentTime -= timeToRemove;

        // Stop the timer from going below zero
        currentTime = Mathf.Max(currentTime, 0f);

        // Update the numbers and timer colour
        UpdateTimerDisplay();
        UpdateTimerState();

        // Work out how much time was actually removed
        float actualTimeLost = timeBeforeHit - currentTime;

        // The the UI to show the damage effect
        if (actualTimeLost > 0f)
        {
            TimeRemoved?.Invoke(actualTimeLost);
        }    
    }

    public float GetCurrentTime()
    {
        return currentTime;
    }
    
    // Lets the UI script know when the timer should turn yellow
    public float GetWarningTime()
    {
        return warningTime;
    }

    public float GetCriticalTime()
    {
        return criticalTime;
    }

    public void FreezeTimer(float duration)
    {
        if (gameOverTriggered || duration <= 0f)
        {
            return;
        }

        isTimerFrozen = true;

        //reactivating the freezer extends the freeze duration
        timerFreezeUntil = Mathf.Max(
            timerFreezeUntil,
            Time.time + duration
        );

        Debug.Log("Timer frozen!");
    }

}


