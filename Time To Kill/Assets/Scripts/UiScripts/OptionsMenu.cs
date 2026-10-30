using UnityEngine;
using UnityEngine.UI;

public class OptionsMenu : MonoBehaviour
{
    [Header("Category Buttons")]
    //[SerializeField] private Button gameplayCategory;
    [SerializeField] private Button videoCategory;
    [SerializeField] private Button audioCategory;
    [SerializeField] private Button controlsCategory;
    [SerializeField] private Button accessibilityCategory;
    [SerializeField] private Button resetToDefaultsButton;
    [SerializeField] private Button revertChangesButton;
    [SerializeField] private Button applyChangesButton;
    [SerializeField] private Sprite defaultButtonSprite;
    [SerializeField] private Sprite clickedButtonSprite;

    [Header("Category Panels")]
    [SerializeField] private RectTransform gameplayPanel;
    [SerializeField] private RectTransform videoPanel;
    [SerializeField] private RectTransform audioPanel;
    [SerializeField] private RectTransform controlsPanel;
    [SerializeField] private RectTransform accessibilityPanel;

    private ModifyPlayerPrefs playerPrefs;

    private void Start()
    {
        DisableAllPanels();
        videoPanel.gameObject.SetActive(true);
    }

    //public void OnGameplayClick()
    //{
    //    DisableAllPanels();
    //    ResetAllButtons();
    //    gameplayPanel.gameObject.SetActive(true);
    //}

    public void OnVideoClick()
    {
        DisableAllPanels();
        ResetAllButtons();
        videoPanel.gameObject.SetActive(true);
        videoCategory.GetComponent<Image>().sprite = clickedButtonSprite;
    }

    public void OnAudioClick()
    {
        DisableAllPanels();
        ResetAllButtons();
        audioPanel.gameObject.SetActive(true);
        audioCategory.GetComponent<Image>().sprite = clickedButtonSprite;
    }

    public void OnControlsClick()
    {
        DisableAllPanels();
        ResetAllButtons();
        controlsPanel.gameObject.SetActive(true);
        controlsCategory.GetComponent<Image>().sprite = clickedButtonSprite;
    }

    public void OnAccessibilityClick()
    {
        DisableAllPanels();
        ResetAllButtons();
        accessibilityPanel.gameObject.SetActive(true);
        accessibilityCategory.GetComponent<Image>().sprite = clickedButtonSprite;
    }

    public void OnResetChangesClick()
    {
        // Ask the user if they are sure they want to reset all settings
        //playerPrefs.ResetAllSettings();
    }

    public void OnRevertChangesClick()
    {
        playerPrefs.RevertAllSettings();
    }

    public void OnApplyChangesClick()
    {
        playerPrefs.ApplyAllSettings();
    }

    private void DisableAllPanels()
    {
        //gameplayPanel.gameObject.SetActive(false);
        videoPanel.gameObject.SetActive(false);
        audioPanel.gameObject.SetActive(false);
        controlsPanel.gameObject.SetActive(false);
        accessibilityPanel.gameObject.SetActive(false);
    }

    private void ResetAllButtons()
    {
        videoCategory.GetComponent<Image>().sprite = defaultButtonSprite;
        audioCategory.GetComponent<Image>().sprite = defaultButtonSprite;
        controlsCategory.GetComponent<Image>().sprite = defaultButtonSprite;
        accessibilityCategory.GetComponent<Image>().sprite = defaultButtonSprite;
    }
}
