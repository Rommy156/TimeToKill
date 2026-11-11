using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.Events;
public class GameTimer : MonoBehaviour
{
    //this is for timer settings
    [SerializeField] private float startingTime = 60f;
    //for UI
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private Image timerImage;
    [SerializeField] private int aFound = 0;
    [SerializeField] private TMP_Text artifactText;
    //for timer sprites
    [SerializeField] private Sprite normalSprite;
    [SerializeField] private Sprite warningSprite;
    [SerializeField] private Sprite criticalSprite;
    //for timer state thresholds
    [SerializeField] private float warningTime = 30f;
    [SerializeField] private float criticalTime = 10f;
    private float currentTime;

    private void Start()
    {
        currentTime = startingTime;
        UpdateTimerDisplay();
        UpdateTimerState();
    }
    private void Update()
    {
        if (currentTime <= 0f)
        {
            currentTime = 0f;
            UpdateTimerDisplay();
            UpdateTimerState();
            return;
        }
        currentTime -= Time.deltaTime;
        UpdateTimerDisplay();
        UpdateTimerState();

    }
    private void UpdateTimerDisplay()
    {
        int minutes = Mathf.FloorToInt(currentTime / 60);
        int seconds = Mathf.FloorToInt(currentTime - minutes * 60);
        int milliseconds = (int)((currentTime - (int)currentTime) * 1000);
        string gameTimeString = string.Format(
            "{0:00}:{1:00}.{2:000}",
            minutes,
            seconds,
            milliseconds
        );
        timerText.text = gameTimeString;
    }
    private void UpdateTimerState()
    {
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
        currentTime += timeToAdd;
        UpdateTimerDisplay();
        UpdateTimerState();
    }

    public void RewardEnemyKill()
    {
        // TODO: determine which weapon was used to kill the
        //       enemy and add the proper time.
        AddTime(20f);
    }

    public float GetCurrentTime()
    {
        return currentTime;
    }
}