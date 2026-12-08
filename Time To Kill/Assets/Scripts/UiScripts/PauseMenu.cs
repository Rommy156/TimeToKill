using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private RectTransform optionsMenu;

    [Header("Event System")]
    [SerializeField] private EventSystem eventSystem;
    [SerializeField] private Selectable firstItemToSelect;

    private void Awake()
    {
        gameObject.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
        optionsMenu.GetComponent<OptionsMenu>().SetAllFonts();
    }

    private void Start()
    {
        // Handling for the starter button in the pause menu.
        if (eventSystem == null) eventSystem = GameObject.Find("EventSystem").GetComponent<EventSystem>();
        if (eventSystem.firstSelectedGameObject == null) eventSystem.firstSelectedGameObject = firstItemToSelect.gameObject;

        //gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        Time.timeScale = 0;
        optionsMenu.gameObject.SetActive(false);
    }

    private void OnDisable()
    {
        optionsMenu.gameObject.SetActive(false);
        Time.timeScale = 1;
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
        SceneManager.LoadScene("MainMenu");
    }
    #endregion
}
