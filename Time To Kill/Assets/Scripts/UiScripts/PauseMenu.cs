using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private RectTransform optionsMenu;

    private void OnDisable()
    {
        optionsMenu.gameObject.SetActive(false);
    }

    #region Buttons
    public void OnResumeClick()
    {
        // Close this menu.
        gameObject.SetActive(false);
    }

    public void OnOptionsClick()
    {
        optionsMenu.gameObject.SetActive(true);
    }

    public void OnMainMenuClick()
    {
        // Load the menu scene.
        //SceneManager.LoadScene("MainMenu");
    }
    #endregion
}
