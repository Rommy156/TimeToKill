using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private RectTransform optionsPanel;
    [SerializeField] private RectTransform creditsPanel;
    [SerializeField] private RectTransform levelSelectPanel;

    private void Start()
    {
        optionsPanel.GetComponent<OptionsMenu>().SetAllFonts();
    }

    public void OnClickPlay()
    {
        // Enable the level select
        levelSelectPanel.gameObject.SetActive(true);
    }

    public void OnClickOptions()
    {
        // Open the options panel
        optionsPanel.gameObject.SetActive(true);
    }

    public void OnClickCredits()
    {
        // Open the credits panel
        creditsPanel.gameObject.SetActive(true);
    }

    public void OnClickExit()
    {
        // Close the game
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
