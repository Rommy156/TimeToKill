using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ModifyPlayerPrefs : MonoBehaviour
{
    [Header("Video")]
    [SerializeField] private TMP_Dropdown fullscreen;
    [SerializeField] private TMP_Dropdown aspectRatio;
    [SerializeField] private TMP_Dropdown resolution;
    [SerializeField] private Slider maxFramerate;
    [SerializeField] private TMP_InputField maxFramerateInput;
    [SerializeField] private Toggle vSync;

    [Header("Audio")]
    [SerializeField] private Slider mainVolume;
    [SerializeField] private TMP_InputField mainVolumeInput;
    [SerializeField] private Slider musicVolume;
    [SerializeField] private TMP_InputField musicVolumeInput;
    [SerializeField] private Slider soundVolume;
    [SerializeField] private TMP_InputField soundVolumeInput;
    [SerializeField] private Slider ambienceVolume;
    [SerializeField] private TMP_InputField ambienceVolumeInput;
    [SerializeField] private TMP_Dropdown audioChannel;
    [SerializeField] private Toggle subtitles;

    [Header("Controls-Mouse")]
    [SerializeField] private Slider mouseSensitivity;
    [SerializeField] private TMP_InputField mouseSensitivityInput;
    [SerializeField] private Toggle invertMouseX;
    [SerializeField] private Toggle invertMouseY;

    [Header("Keyboard")]
    [SerializeField] private InputActionReference moveForward;
    [SerializeField] private InputActionReference moveLeft;
    [SerializeField] private InputActionReference moveBackward;
    [SerializeField] private InputActionReference moveRight;
    [SerializeField] private InputActionReference jump;
    [SerializeField] private InputActionReference crouch;
    [SerializeField] private InputActionReference interact;
    [SerializeField] private InputActionReference shoot;

    [Header("Controls-Sticks")]
    [SerializeField] private Slider controllerSensitivityX;
    [SerializeField] private TMP_InputField controllerSensitivityXInput;
    [SerializeField] private Slider controllerSensitivityY;
    [SerializeField] private TMP_InputField controllerSensitivityYInput;
    [SerializeField] private Slider controllerLeftStickDeadzone;
    [SerializeField] private TMP_InputField controllerLeftStickDeadzoneInput;
    [SerializeField] private Slider controllerRightStickDeadzone;
    [SerializeField] private TMP_InputField controllerRightStickDeadzoneInput;
    [SerializeField] private Toggle invertStickAimX;
    [SerializeField] private Toggle invertStickAimY;
    [SerializeField] private Toggle invertStickMoveX;
    [SerializeField] private Toggle invertStickMoveY;

    [Header("Controls-Gamepad")]
    [SerializeField] private InputActionReference gamepadJump;
    [SerializeField] private InputActionReference gamepadCrouch;
    [SerializeField] private InputActionReference gamepadInteract;
    [SerializeField] private InputActionReference gamepadShoot;

    [Header("Accessibility")]
    [SerializeField] private Toggle headbob;
    [SerializeField] private Toggle cameraShake;
    [SerializeField] private Toggle timerColours;
    [SerializeField] private Toggle movingMenus;
    [SerializeField] private Slider fieldOfView;
    [SerializeField] private TMP_InputField fieldOfViewInput;
    [SerializeField] private TMP_Dropdown font;
    [SerializeField] private TMP_Dropdown colourblindMode;

    [Header("Canvas")]
    [SerializeField] private CanvasScaler canvasScaler;

    private void Awake()
    {
        if (canvasScaler == null) canvasScaler = GameObject.Find("Canvas").GetComponent<CanvasScaler>();
        // Get all values of PlayerPrefs.
        ReadAllSettings();
        SaveAllSettings();
        gameObject.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
        gameObject.SetActive(false);
    }

    #region Settings Reading, Resetting, and Saving
    public void ReadAllSettings()
    {
        // Reads all the saved settings.
        // If a setting does not exist, create it with a default value.

        // Video
        fullscreen.value = PlayerPrefs.GetInt("fullscreen", 0);
        aspectRatio.value = PlayerPrefs.GetInt("aspectRatio", 0);
        resolution.value = PlayerPrefs.GetInt("resolution", 1);
        maxFramerate.value = PlayerPrefs.GetInt("maxFramerate", 60);
        vSync.isOn = PlayerPrefs.GetInt("vSync", 1) == 1 ? true : false;

        // Audio
        mainVolume.value = PlayerPrefs.GetInt("mainVolume", 50);
        musicVolume.value = PlayerPrefs.GetInt("musicVolume", 50);
        soundVolume.value = PlayerPrefs.GetInt("soundVolume", 50);
        ambienceVolume.value = PlayerPrefs.GetInt("ambienceVolume", 50);
        audioChannel.value = PlayerPrefs.GetInt("audioChannel", 0);
        subtitles.isOn = PlayerPrefs.GetInt("subtitles", 1) == 1 ? true : false;

        // Controls - Mouse
        mouseSensitivity.value = PlayerPrefs.GetInt("mouseSensitivity", 20);
        invertMouseX.isOn = PlayerPrefs.GetInt("invertMouseX", 0) == 1 ? true : false;
        invertMouseY.isOn = PlayerPrefs.GetInt("invertMouseY", 0) == 1 ? true : false;

        // Controls - Keyboard

        // Controls - Controller Sticks
        controllerSensitivityX.value = PlayerPrefs.GetInt("controllerSensitivityX", 20);
        controllerSensitivityY.value = PlayerPrefs.GetInt("controllerSensitivityY", 20);
        controllerLeftStickDeadzone.value = PlayerPrefs.GetInt("controllerLeftStickDeadzone", 20);
        controllerRightStickDeadzone.value = PlayerPrefs.GetInt("controllerRightStickDeadzone", 20);
        invertStickAimX.isOn = PlayerPrefs.GetInt("invertStickAimX", 0) == 1 ? true : false;
        invertStickAimY.isOn = PlayerPrefs.GetInt("invertStickAimY", 0) == 1 ? true : false;
        invertStickMoveX.isOn = PlayerPrefs.GetInt("invertStickMoveX", 0) == 1 ? true : false;
        invertStickMoveY.isOn = PlayerPrefs.GetInt("invertStickMoveY", 0) == 1 ? true : false;

        // Controls - Controller Buttons

        // Accessibility
        headbob.isOn = PlayerPrefs.GetInt("headbob", 1) == 1 ? true : false;
        cameraShake.isOn = PlayerPrefs.GetInt("cameraShake", 1) == 1 ? true : false;
        timerColours.isOn = PlayerPrefs.GetInt("timerColours", 1) == 1 ? true : false;
        movingMenus.isOn = PlayerPrefs.GetInt("movingMenus", 1) == 1 ? true : false;
        fieldOfView.value = PlayerPrefs.GetInt("fieldOfView", 69);
        font.value = PlayerPrefs.GetInt("font", 0);
        colourblindMode.value = PlayerPrefs.GetInt("colourblindMode", 0);

        // Update the input boxes so they display the correct number
        UpdateAllInputBoxes();
        // Fix the resolution of the canvas and the menus.
        UpdateResolution();
    }

    public void ResetAllSettings()
    {
        // Set all settings to their default value.
        PlayerPrefs.DeleteAll();
        ReadAllSettings();
        SaveAllSettings();
    }

    public void SaveAllSettings()
    {
        // Get all the new values and save them to the appropriate setting.

        // Video
        PlayerPrefs.SetInt("fullscreen", fullscreen.value);
        PlayerPrefs.SetInt("aspectRatio", aspectRatio.value);
        PlayerPrefs.SetInt("resolution", resolution.value);
        PlayerPrefs.SetInt("maxFramerate", (int)maxFramerate.value);
        PlayerPrefs.SetInt("vSync", vSync.isOn ? 1 : 0);

        // Audio
        PlayerPrefs.SetInt("mainVolume", (int)mainVolume.value);
        PlayerPrefs.SetInt("musicVolume", (int)musicVolume.value);
        PlayerPrefs.SetInt("audioVolume", (int)soundVolume.value);
        PlayerPrefs.SetInt("ambienceVolume", (int)ambienceVolume.value);
        PlayerPrefs.SetInt("audioChannel", audioChannel.value);
        PlayerPrefs.SetInt("subtitles", subtitles.isOn ? 1 : 0);

        // Controls - Mouse
        PlayerPrefs.SetInt("mouseSensitivity", (int)mouseSensitivity.value);
        PlayerPrefs.SetInt("invertMouseX", invertMouseX.isOn ? 1 : 0);
        PlayerPrefs.SetInt("invertMouseY", invertMouseY.isOn ? 1 : 0);

        // Controls - Keyboard

        // Controls - Controller Sticks
        PlayerPrefs.SetInt("controllerSensitivityX", (int)controllerSensitivityX.value);
        PlayerPrefs.SetInt("controllerSensitivityY", (int)controllerSensitivityY.value);
        PlayerPrefs.SetInt("controllerLeftStickDeadzone", (int)controllerLeftStickDeadzone.value);
        PlayerPrefs.SetInt("controllerRightStickDeadzone", (int)controllerRightStickDeadzone.value);
        PlayerPrefs.SetInt("invertStickAimX", invertStickAimX.isOn ? 1 : 0);
        PlayerPrefs.SetInt("invertStickAimY", invertStickAimY.isOn ? 1 : 0);
        PlayerPrefs.SetInt("invertStickMoveX", invertStickMoveX.isOn ? 1 : 0);
        PlayerPrefs.SetInt("invertStickMoveY", invertStickMoveY.isOn ? 1 : 0);

        // Controls - Controller Buttons

        // Accessibility
        PlayerPrefs.SetInt("headbob", headbob.isOn ? 1 : 0);
        PlayerPrefs.SetInt("cameraShake", cameraShake.isOn ? 1 : 0);
        PlayerPrefs.SetInt("timerColours", timerColours.isOn ? 1 : 0);
        PlayerPrefs.SetInt("movingMenus", movingMenus.isOn ? 1 : 0);
        PlayerPrefs.SetInt("fieldOfView", (int)fieldOfView.value);
        PlayerPrefs.SetInt("font", font.value);
        PlayerPrefs.SetInt("colourblindMode", colourblindMode.value);

        PlayerPrefs.Save();
    }
    #endregion

    #region Update Slider and InputField Values
    private void UpdateAllInputBoxes()
    {
        // Update the input boxes so they display the correct number
        UpdateAmbienceVolumeInput();
        UpdateControllerLeftStickDeadzoneInput();
        UpdateControllerRightStickDeadzoneInput();
        UpdateControllerSensitivityXInput();
        UpdateControllerSensitivityYInput();
        UpdateFieldOfViewInput();
        UpdateMainVolumeInput();
        UpdateMaxFramerateInput();
        UpdateMouseSensitivityInput();
        UpdateMusicVolumeInput();
        UpdateSoundVolumeInput();
    }

    public void UpdateMaxFramerateSlider()
    {
        if (int.Parse(maxFramerateInput.text) < 30) maxFramerate.value = 30;
        else if (int.Parse(maxFramerateInput.text) > 240) maxFramerate.value = 240;
        else maxFramerate.value = int.Parse(maxFramerateInput.text);
    }
    public void UpdateMaxFramerateInput()
    {
        if (!maxFramerateInput.isFocused) maxFramerateInput.text = maxFramerate.value.ToString();
    }

    public void UpdateMainVolumeSlider()
    {
        if (int.Parse(mainVolumeInput.text) < 0) mainVolume.value = 0;
        else if (int.Parse(mainVolumeInput.text) > 100) mainVolume.value = 100;
        else mainVolume.value = int.Parse(mainVolumeInput.text);
    }
    public void UpdateMainVolumeInput()
    {
        if (!mainVolumeInput.isFocused) mainVolumeInput.text = mainVolume.value.ToString();
    }

    public void UpdateMusicVolumeSlider()
    {
        if (int.Parse(musicVolumeInput.text) < 0) musicVolume.value = 0;
        else if (int.Parse(musicVolumeInput.text) > 100) musicVolume.value = 100;
        else musicVolume.value = int.Parse(musicVolumeInput.text);
    }
    public void UpdateMusicVolumeInput()
    {
        if (!musicVolumeInput.isFocused) musicVolumeInput.text = musicVolume.value.ToString();
    }

    public void UpdateSoundVolumeSlider()
    {
        if (int.Parse(soundVolumeInput.text) < 0) soundVolume.value = 0;
        else if (int.Parse(soundVolumeInput.text) > 100) soundVolume.value = 100;
        else soundVolume.value = int.Parse(soundVolumeInput.text);
    }
    public void UpdateSoundVolumeInput()
    {
        if (!soundVolumeInput.isFocused) soundVolumeInput.text = soundVolume.value.ToString();
    }

    public void UpdateAmbienceVolumeSlider()
    {
        if (int.Parse(ambienceVolumeInput.text) < 0) ambienceVolume.value = 0;
        else if (int.Parse(ambienceVolumeInput.text) > 100) ambienceVolume.value = 100;
        else ambienceVolume.value = int.Parse(ambienceVolumeInput.text);
    }
    public void UpdateAmbienceVolumeInput()
    {
        if (!ambienceVolumeInput.isFocused) ambienceVolumeInput.text = ambienceVolume.value.ToString();
    }

    public void UpdateMouseSensitivitySlider()
    {
        if (int.Parse(mouseSensitivityInput.text) < 1) mouseSensitivity.value = 1;
        else if (int.Parse(mouseSensitivityInput.text) > 100) mouseSensitivity.value = 100;
        else mouseSensitivity.value = int.Parse(mouseSensitivityInput.text);
    }
    public void UpdateMouseSensitivityInput()
    {
        if (!mouseSensitivityInput.isFocused) mouseSensitivityInput.text = mouseSensitivity.value.ToString();
    }

    public void UpdateControllerSensitivityXSlider()
    {
        if (int.Parse(controllerSensitivityXInput.text) < 1) controllerSensitivityX.value = 1;
        else if (int.Parse(controllerSensitivityXInput.text) > 100) controllerSensitivityX.value = 100;
        else controllerSensitivityX.value = int.Parse(controllerSensitivityXInput.text);
    }
    public void UpdateControllerSensitivityXInput()
    {
        if (!controllerSensitivityXInput.isFocused) controllerSensitivityXInput.text = controllerSensitivityX.value.ToString();
    }

    public void UpdateControllerSensitivityYSlider()
    {
        if (int.Parse(controllerSensitivityYInput.text) < 1) controllerSensitivityY.value = 1;
        else if (int.Parse(controllerSensitivityYInput.text) > 100) controllerSensitivityY.value = 100;
        else controllerSensitivityY.value = int.Parse(controllerSensitivityYInput.text);
    }
    public void UpdateControllerSensitivityYInput()
    {
        if (!controllerSensitivityYInput.isFocused) controllerSensitivityYInput.text = controllerSensitivityY.value.ToString();
    }

    public void UpdateControllerLeftStickDeadzoneSlider()
    {
        if (int.Parse(controllerLeftStickDeadzoneInput.text) < 1) controllerLeftStickDeadzone.value = 1;
        else if (int.Parse(controllerLeftStickDeadzoneInput.text) > 100) controllerLeftStickDeadzone.value = 100;
        else controllerLeftStickDeadzone.value = int.Parse(controllerLeftStickDeadzoneInput.text);
    }
    public void UpdateControllerLeftStickDeadzoneInput()
    {
        if (!controllerLeftStickDeadzoneInput.isFocused) controllerLeftStickDeadzoneInput.text = controllerLeftStickDeadzone.value.ToString();
    }

    public void UpdateControllerRightStickDeadzoneSlider()
    {
        if (int.Parse(controllerRightStickDeadzoneInput.text) < 1) controllerRightStickDeadzone.value = 1;
        else if (int.Parse(controllerRightStickDeadzoneInput.text) > 100) controllerRightStickDeadzone.value = 100;
        else controllerRightStickDeadzone.value = int.Parse(controllerRightStickDeadzoneInput.text);
    }
    public void UpdateControllerRightStickDeadzoneInput()
    {
        if (!controllerRightStickDeadzoneInput.isFocused) controllerRightStickDeadzoneInput.text = controllerRightStickDeadzone.value.ToString();
    }

    public void UpdateFieldOfViewSlider()
    {
        if (int.Parse(fieldOfViewInput.text) < 40) fieldOfView.value = 40;
        else if (int.Parse(fieldOfViewInput.text) > 100) fieldOfView.value = 100;
        else fieldOfView.value = int.Parse(fieldOfViewInput.text);
    }
    public void UpdateFieldOfViewInput()
    {
        if (!fieldOfViewInput.isFocused) fieldOfViewInput.text = fieldOfView.value.ToString();
    }
    #endregion

    #region Getters
    public int GetFont()
    {
        return font.value;
    }
    #endregion

    #region Resolution Handling
    private void UpdateResolution()
    {
        // Get the resolution from player prefs.
        // Then update the Canvas to the appropriate size and aspect ratio.
        canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasScaler.referenceResolution = new Vector2(1920, 1080);
    }
    #endregion
}
