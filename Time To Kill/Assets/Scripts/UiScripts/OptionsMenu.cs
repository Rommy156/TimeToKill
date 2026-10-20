using UnityEngine;
using UnityEngine.UI;

public class OptionsMenu : MonoBehaviour
{
    [Header("Category Buttons")]
    [SerializeField] private Button gameplayCategory;
    [SerializeField] private Button videoCategory;
    [SerializeField] private Button audioCategory;
    [SerializeField] private Button controlsCategory;
    [SerializeField] private Button accessibilityCategory;

    [Header("Category Panels")]
    [SerializeField] private RectTransform gameplayPanel;
    [SerializeField] private RectTransform videoPanel;
    [SerializeField] private RectTransform audioPanel;
    [SerializeField] private RectTransform controlsPanel;
    [SerializeField] private RectTransform accessibilityPanel;

    private void Start()
    {
        gameplayPanel.gameObject.SetActive(true);
    }

    public void OnGameplayClick()
    {
        disableAllPanels();
        gameplayPanel.gameObject.SetActive(true);
    }

    public void OnVideoClick()
    {
        disableAllPanels();
        videoPanel.gameObject.SetActive(true);
    }

    public void OnAudioClick()
    {
        disableAllPanels();
        audioPanel.gameObject.SetActive(true);
    }

    public void OnControlsClick()
    {
        disableAllPanels();
        controlsPanel.gameObject.SetActive(true);
    }

    public void OnAccessibilityClick()
    {
        disableAllPanels();
        accessibilityPanel.gameObject.SetActive(true);
    }

    private void disableAllPanels()
    {
        gameplayPanel.gameObject.SetActive(false);
        videoPanel.gameObject.SetActive(false);
        audioPanel.gameObject.SetActive(false);
        controlsPanel.gameObject.SetActive(false);
        accessibilityPanel.gameObject.SetActive(false);
    }
}
