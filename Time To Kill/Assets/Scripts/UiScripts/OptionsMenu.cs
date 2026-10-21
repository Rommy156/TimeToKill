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
        DisableAllPanels();
        gameplayPanel.gameObject.SetActive(true);
    }

    public void OnGameplayClick()
    {
        DisableAllPanels();
        gameplayPanel.gameObject.SetActive(true);
    }

    public void OnVideoClick()
    {
        DisableAllPanels();
        videoPanel.gameObject.SetActive(true);
    }

    public void OnAudioClick()
    {
        DisableAllPanels();
        audioPanel.gameObject.SetActive(true);
    }

    public void OnControlsClick()
    {
        DisableAllPanels();
        controlsPanel.gameObject.SetActive(true);
    }

    public void OnAccessibilityClick()
    {
        DisableAllPanels();
        accessibilityPanel.gameObject.SetActive(true);
    }

    private void DisableAllPanels()
    {
        gameplayPanel.gameObject.SetActive(false);
        videoPanel.gameObject.SetActive(false);
        audioPanel.gameObject.SetActive(false);
        controlsPanel.gameObject.SetActive(false);
        accessibilityPanel.gameObject.SetActive(false);
    }
}
