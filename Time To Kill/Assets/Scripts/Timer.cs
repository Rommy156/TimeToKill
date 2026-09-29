using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    public float currentTime; // in seconds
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
        timerTextBox.text = currentTime.ToString();
    }

    public void AddTime()
    {
        currentTime += 5f;
        Debug.Log("Time added");
    }
}
