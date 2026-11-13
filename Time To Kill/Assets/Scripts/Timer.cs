using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    public float currentTime; // in seconds
    float msTime;
    public TextMeshProUGUI timerTextBox;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentTime = 30f;
    }

    // Update is called once per frame
    void Update()
    {
        currentTime -= Time.deltaTime;
        int minutes = Mathf.FloorToInt(currentTime / 60);
        int seconds = Mathf.FloorToInt(currentTime - minutes * 60);
        float milliseconds = (int)((currentTime - (int)currentTime) * 1000);
        string gameTimeString = string.Format("{0:00}:{1:00}.{2:000}", minutes, seconds, milliseconds);

        timerTextBox.text = gameTimeString;

        //Connect Time Wallet to level timer
        TimeWallet.Instance.Drain(Time.deltaTime);
    }

    public void AddTime()
    {
        currentTime += 5f;
        Debug.Log("Time added");
    }
}
