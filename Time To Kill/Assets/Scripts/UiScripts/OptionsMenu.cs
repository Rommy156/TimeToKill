using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.DualShock;
using UnityEngine.InputSystem.XInput;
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
    [SerializeField] private Button closeOptionsButton;
    [SerializeField] private Sprite defaultButtonSprite;
    [SerializeField] private Sprite clickedButtonSprite;
    private Button[] categoryButtons;
    private int currentCategoryButton;

    [Header("Category Panels")]
    [SerializeField] private RectTransform gameplayPanel;
    [SerializeField] private RectTransform videoPanel;
    [SerializeField] private RectTransform audioPanel;
    [SerializeField] private RectTransform controlsPanel;
    [SerializeField] private RectTransform accessibilityPanel;
    [SerializeField] private RectTransform unsavedChangesPanel;

    [Header("Controls Pages")]
    [SerializeField] private ScrollRect controlsRect;
    [SerializeField] private RectTransform keyboardMousePanel;
    [SerializeField] private RectTransform gamepadPanel;
    [SerializeField] private PlayerInput playerInput;
    private InputAction categoryLeft;
    private InputAction categoryRight;
    private InputAction backOut;

    [Header("Category Navigation")]
    [SerializeField] private Image navigateLeft;
    [SerializeField] private Image navigateRight;
    [SerializeField] private Sprite[] leftIndicators;
    [SerializeField] private Sprite[] rightIndicators;

    [Header("Font Handling")]
    [SerializeField] private TMP_FontAsset[] fonts;
    private bool hasFontBeenSet;

    [Header("Debug")]
    [SerializeField] private Color disabledColour = new Color(215f / 255f, 215f / 255f, 215f / 255f, 0.5f);
    [SerializeField] private Color enabledColour = new Color(215f / 255f, 215f / 255f, 215f / 255f, 1f);
    [ReadOnly][SerializeField] private bool hasUnsavedChanges;

    private ModifyPlayerPrefs playerPrefs;
    [SerializeField] private PauseMenu pauseMenu;

    private void Start()
    {
        hasUnsavedChanges = false;

        DisableAllPanels();
        DisableSaveButtons();

        if (playerPrefs == null) playerPrefs = GetComponent<ModifyPlayerPrefs>();
        if (playerInput == null) playerInput = Object.FindFirstObjectByType<PlayerInput>();

        categoryButtons = new Button[] { videoCategory, audioCategory, controlsCategory, accessibilityCategory };
        currentCategoryButton = 0;

        categoryLeft = playerInput.actions["CategoryLeft"];
        categoryRight = playerInput.actions["CategoryRight"];
        backOut = playerInput.actions["Cancel"];

        UpdateNavigationIndicators();

        hasFontBeenSet = false;
        SetAllFonts();
        SetVideoSettings();

        OnVideoClick();
    }

    private void OnEnable()
    {
        DisableAllPanels();
        OnVideoClick();
    }

    private void Update()
    {
        if (categoryLeft.WasPressedThisFrame())
        {
            ChangeCategory(false);
        }
        else if (categoryRight.WasPressedThisFrame())
        {
            ChangeCategory(true);
        }

        if (backOut.WasPressedThisFrame())
        {
            closeOptionsButton.onClick.Invoke();
        }
    }

    #region Top Bar Buttons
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
        // Enable one control scheme page based on input.
        if (playerInput.currentControlScheme.Equals("Keyboard&Mouse"))
        {
            keyboardMousePanel.gameObject.SetActive(true);
            gamepadPanel.gameObject.SetActive(false);
        }
        else if (playerInput.currentControlScheme.Equals("Gamepad"))
        {
            keyboardMousePanel.gameObject.SetActive(false);
            gamepadPanel.gameObject.SetActive(true);
        }

        controlsCategory.GetComponent<Image>().sprite = clickedButtonSprite;
    }

    public void OnAccessibilityClick()
    {
        DisableAllPanels();
        ResetAllButtons();
        accessibilityPanel.gameObject.SetActive(true);
        accessibilityCategory.GetComponent<Image>().sprite = clickedButtonSprite;
    }
    #endregion

    #region Bottom Bar Buttons
    public void OnResetChangesClick()
    {
        // Ask the user if they are sure they want to reset all settings
        playerPrefs.ResetAllSettings();
        DisableSaveButtons();
    }

    public void OnRevertChangesClick()
    {
        playerPrefs.ReadAllSettings();
        DisableSaveButtons();
        unsavedChangesPanel.gameObject.SetActive(false);
    }

    public void OnApplyChangesClick()
    {
        playerPrefs.SaveAllSettings();
        DisableSaveButtons();
        unsavedChangesPanel.gameObject.SetActive(false);
        SetVideoSettings();
    }

    public void OnSettingChanged()
    {
        EnableSaveButtons();
    }
    #endregion

    #region Unsaved Changes Buttons
    public void OnCancelClick()
    {
        unsavedChangesPanel.gameObject.SetActive(false);
    }
    #endregion

    #region Enablers/Disablers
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

    private void DisableSaveButtons()
    {
        // Set opacity of text to half
        revertChangesButton.GetComponentInChildren<TextMeshProUGUI>().color = disabledColour;
        applyChangesButton.GetComponentInChildren<TextMeshProUGUI>().color = disabledColour;

        // Disable interactivity of buttons
        revertChangesButton.interactable = false;
        applyChangesButton.interactable = false;
        hasUnsavedChanges = false;
    }

    private void EnableSaveButtons()
    {
        // Set opacity of text to full
        revertChangesButton.GetComponentInChildren<TextMeshProUGUI>().color = enabledColour;
        applyChangesButton.GetComponentInChildren<TextMeshProUGUI>().color = enabledColour;

        // Enable interactivity of buttons
        revertChangesButton.interactable = true;
        applyChangesButton.interactable = true;
        hasUnsavedChanges = true;
    }

    public void HideOptionsMenu()
    {
        // Check if there are unsaved changes before closing.
        // If there are, prompt user to save or revert changes.
        if (hasUnsavedChanges)
        {
            unsavedChangesPanel.gameObject.SetActive(true);
        }
        else gameObject.SetActive(false);
    }
    #endregion

    #region Font Changer
    public void OnFontChange()
    {
        // Error handling for the first time fonts are loaded.
        if (!hasFontBeenSet) return;

        var objectsWithText = GameObject.FindObjectsByType(typeof(TextMeshProUGUI), FindObjectsInactive.Include, FindObjectsSortMode.None);

        foreach (TextMeshProUGUI text in objectsWithText)
        {
            text.font = fonts[playerPrefs.GetFont()];
        }
    }

    public void SetAllFonts()
    {
        var objectsWithText = GameObject.FindObjectsByType(typeof(TextMeshProUGUI), FindObjectsInactive.Include, FindObjectsSortMode.None);

        foreach (TextMeshProUGUI text in objectsWithText)
        {
            text.font = fonts[PlayerPrefs.GetInt("font")];
        }
        hasFontBeenSet = true;
    }
    #endregion

    #region Input Handling
    public void OnInputChange()
    {
        // If the options menu is open and on the controls page,
        // switch active panel to current input.
        if (gameObject.activeSelf && controlsPanel.gameObject.activeSelf && playerInput != null)
        {
            if (playerInput.currentControlScheme.Equals("Keyboard&Mouse"))
            {
                keyboardMousePanel.gameObject.SetActive(true);
                gamepadPanel.gameObject.SetActive(false);
                controlsRect.content = keyboardMousePanel;
            }
            else if (playerInput.currentControlScheme.Equals("Gamepad"))
            {
                keyboardMousePanel.gameObject.SetActive(false);
                gamepadPanel.gameObject.SetActive(true);
                controlsRect.content = gamepadPanel;
            }
        }
        if (playerInput != null) UpdateNavigationIndicators();
    }

    private void UpdateNavigationIndicators()
    {
        // Set the correct visual indicators
        if (playerInput.currentControlScheme.Equals("Keyboard&Mouse"))
        {
            navigateLeft.sprite = leftIndicators[3];
            navigateRight.sprite = rightIndicators[3];
        }
        else if (playerInput.currentControlScheme.Equals("Gamepad"))
        {
            navigateLeft.sprite = leftIndicators[2];
            navigateRight.sprite = rightIndicators[2];
        }
    }

    private void ChangeCategory(bool isRight)
    {
        if (isRight)
        {
            currentCategoryButton += 1;
            if (currentCategoryButton >= categoryButtons.Length) currentCategoryButton = 0;
        }
        else if (!isRight)
        {
            currentCategoryButton -= 1;
            if (currentCategoryButton < 0) currentCategoryButton = categoryButtons.Length - 1;
        }

        categoryButtons[currentCategoryButton].onClick.Invoke();
    }
    #endregion

    #region Video Settings
    private void SetVideoSettings()
    {
        // Set all the video settings based on user's saved settings.
        // Fullscreen
        switch (PlayerPrefs.GetInt("fullscreen", 0))
        {
            case 0:
                Screen.fullScreenMode = FullScreenMode.ExclusiveFullScreen;
                break;
            case 1:
                Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
                break;
            case 2:
                Screen.fullScreenMode = FullScreenMode.Windowed;
                break;
        }

        // Aspect Ratio

        // Resolution

        // V-Sync and FPS
        QualitySettings.vSyncCount = PlayerPrefs.GetInt("vSync", 1);
        if (QualitySettings.vSyncCount == 0) Application.targetFrameRate = PlayerPrefs.GetInt("maxFramerate", 60);

        // Auto adjust the option UI elements based on video settings.
    }
    #endregion
}
