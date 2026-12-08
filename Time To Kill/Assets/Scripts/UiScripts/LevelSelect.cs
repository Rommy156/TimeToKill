using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelSelect : MonoBehaviour
{
    private void Start()
    {
        // Make sure the level selection panel is centered
        gameObject.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;

        // Check is the player returned here after finishing a level
        if (GameOverManager.openLevelSelectOnLoad)
        {
            // Clear the request so it only happens once
            GameOverManager.openLevelSelectOnLoad = false;
        }
        else
        {
            // Normally keep level selection hidden until the player opens it
            gameObject.SetActive(false);
        }
        
    }

    public void OnClickBack()
    {
        gameObject.SetActive(false);
    }

    public void OnClickTutorial()
    {
        // Load tutorial
        SceneManager.LoadScene("ShortTutorial");
    }

    public void OnClickLevel1()
    {
        SceneManager.LoadScene("TutorialLevelV2");
    }

    public void OnClickLevel2()
    {
        SceneManager.LoadScene("IndustrialRevelation");
    }

    public void OnClickLevel3()
    {

    }
}
