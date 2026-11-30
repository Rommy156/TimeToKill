using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelSelect : MonoBehaviour
{
    private void Start()
    {
        gameObject.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
        gameObject.SetActive(false);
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
