/*
 * BY: CIARAN MCILVANEY
 * Time To Kill Visual Settings
 *
 * Lets players change shader settings through the options menu.
 * 
 * Uses Shader Tuner by Owen H.
 */

using System;
using UnityEngine;
using UnityEngine.Rendering;
using OwenH.ShaderTuning;

[DefaultExecutionOrder(1000)]
[RequireComponent(typeof(Volume))]
public class TimeToKillVisualSettings : MonoBehaviour
{
    [Header("Shader References")]

    // Our main shader settings
    public ShaderTunerStack shaderLook;

    // Holds all our custom shaders
    public ShaderTunerCustomFilters customFilters;

    // Gets the shaders from the Global Volume
    private ShaderTunerFilters filters;

    // Keeps track of where our custom shaders are
    private int ditherSlot, colourSlot, jitterSlot, interferenceSlot, surveillanceSlot;

    // These store the settings chosen by the player
    // -1 means the player has not changed the original setting
    private float pixelation = -1f;
    private float dithering = -1f;
    private float colourReduction = -1f;

    // These check if the player wants certain effects disabled
    private bool reduceVisualDistortion;
    private bool reduceFlashing;

    // These remember which custom shaders we are currently controlling
    private bool controllingDither, controllingColour, controllingJitter, controllingInterference, controllingSurveillance;

    // Remembers if distortion was turned off before
    private bool wasReducingDistortion;

    // Names used to save the player's settings
    private const string PixelKey = "TTK_Visual_Pixelation";
    private const string DitherKey = "TTK_Visual_Dithering";
    private const string ColourKey = "TTK_Visual_ColourReduction";
    private const string DistortionKey = "TTK_Visual_ReduceDistortion";
    private const string FlashingKey = "TTK_Visual_ReduceFlashing";

    // If the player has not changed a setting it uses our original shader value
    public float Pixelation => pixelation >= 0f ? pixelation : (shaderLook != null ? shaderLook.knobs.Pixelate : 0f);
    public float Dithering => dithering >= 0f ? dithering : CustomDefault("PSX Dither");
    public float ColourReduction => colourReduction >= 0f ? colourReduction : CustomDefault("PSX Colour Quantization");
    public bool ReduceVisualDistortion => reduceVisualDistortion;
    public bool ReduceFlashing => reduceFlashing;

    void Awake()
    {
        // Finds the Global Volume
        Volume volume = GetComponent<Volume>();

        // Makes sure our shader settings actually exist
        if (volume.profile == null || !volume.profile.TryGet(out filters))
        {
            Debug.LogError("TimeToKillVisualSettings needs Shader Tuner Filters on its Volume.");
            enabled = false;
            return;
        }

        // Finds our custom shaders
        // We use their names because their positions might change
        ditherSlot = FindSlot("PSX Dither");
        colourSlot = FindSlot("PSX Colour Quantization");
        jitterSlot = FindSlot("PSX Screen Jitter");
        interferenceSlot = FindSlot("An-X1 Interference");
        surveillanceSlot = FindSlot("Surveillance Feed");

        // Loads any settings the player previously saved
        LoadSettings();
    }

    void LateUpdate()
    {
        // Updates the shaders every frame
        // This makes sure the player's settings take priority
        ApplySettings();
    }

    // All three sliders should go from 0 to 1

    public void SetPixelation(float value)
    {
        // Changes how pixelated the game looks
        pixelation = Mathf.Clamp01(value);
        ApplySettings();
    }

    public void SetDithering(float value)
    {
        // Changes the strength of our dithering shader
        dithering = Mathf.Clamp01(value);
        ApplySettings();
    }

    public void SetColourReduction(float value)
    {
        // Changes how many colours the game uses
        colourReduction = Mathf.Clamp01(value);
        ApplySettings();
    }

    // These are the functions Isaac can connect to his UI toggles

    public void SetReduceVisualDistortion(bool enabled)
    {
        // Turns certain screen distortion effects on or off
        reduceVisualDistortion = enabled;
        ApplySettings();
    }

    public void SetReduceFlashing(bool enabled)
    {
        // Turns off our interference and surveillance effects
        reduceFlashing = enabled;
        ApplySettings();
    }

    // Isaac can call this when the player presses Apply
    public void SaveSettings()
    {
        // Saves the three slider values
        SaveFloat(PixelKey, pixelation);
        SaveFloat(DitherKey, dithering);
        SaveFloat(ColourKey, colourReduction);

        // Saves whether the accessibility options are enabled
        // 1 means enabled and 0 means disabled
        PlayerPrefs.SetInt(DistortionKey, reduceVisualDistortion ? 1 : 0);
        PlayerPrefs.SetInt(FlashingKey, reduceFlashing ? 1 : 0);

        // Saves everything so it is remembered next time
        PlayerPrefs.Save();
    }

    public void LoadSettings()
    {
        // Loads the players saved slider settings
        pixelation = PlayerPrefs.GetFloat(PixelKey, -1f);
        dithering = PlayerPrefs.GetFloat(DitherKey, -1f);
        colourReduction = PlayerPrefs.GetFloat(ColourKey, -1f);

        // Loads the player's saved accessibility settings
        reduceVisualDistortion = PlayerPrefs.GetInt(DistortionKey, 0) == 1;
        reduceFlashing = PlayerPrefs.GetInt(FlashingKey, 0) == 1;

        // Applies the loaded settings to the game
        ApplySettings();
    }

    public void ResetSettings()
    {
        // Returns the sliders to our original shader settings
        pixelation = -1f;
        dithering = -1f;
        colourReduction = -1f;

        // Turns the accessibility options back off
        reduceVisualDistortion = false;
        reduceFlashing = false;

        // Applies the original settings
        ApplySettings();
    }

    private void ApplySettings()
    {
        // Stops if we cannot find the shaders
        if (filters == null) return;

        // Changes pixelation if the player selected a value
        if (pixelation >= 0f)
        {
            filters.pixelate.Override(pixelation);
        }
        else if (shaderLook != null)
        {
            // Otherwise we use our original pixelation setting
            filters.pixelate.Override(shaderLook.knobs.Pixelate);
        }

        // Updates dithering and colour reduction
        SetCustom(ditherSlot, dithering >= 0f, dithering, ref controllingDither);
        SetCustom(colourSlot, colourReduction >= 0f, colourReduction, ref controllingColour);

        // Checks if the player wants less visual distortion
        if (reduceVisualDistortion)
        {
            // Disables effects that can distort or interfere with the screen
            filters.vhs.Override(0f);
            filters.crt.Override(0f);
            filters.prism.Override(0f);
            filters.datamosh.Override(0f);
            filters.afterimage.Override(0f);
            filters.echo.Override(0f);
            filters.stutter.Override(0f);
            filters.scan.Override(0f);
        }
        else if (wasReducingDistortion && shaderLook != null)
        {
            // Restores our original effects when the player turns the option off
            filters.vhs.Override(shaderLook.knobs.Vhs);
            filters.crt.Override(shaderLook.knobs.Crt);
            filters.prism.Override(shaderLook.knobs.Prism);
            filters.datamosh.Override(shaderLook.knobs.Datamosh);
            filters.afterimage.Override(shaderLook.knobs.Afterimage);
            filters.echo.Override(shaderLook.knobs.Echo);
            filters.stutter.Override(shaderLook.knobs.Stutter);
            filters.scan.Override(shaderLook.knobs.Scan);
        }

        // Disables screen jitter if reduced distortion is enabled
        SetCustom(jitterSlot, reduceVisualDistortion, 0f, ref controllingJitter);

        // Disables interference if either accessibility option is enabled
        SetCustom(interferenceSlot, reduceVisualDistortion || reduceFlashing, 0f, ref controllingInterference);

        // Disables surveillance effects if either option is enabled
        SetCustom(surveillanceSlot, reduceFlashing || reduceVisualDistortion, 0f, ref controllingSurveillance);

        // Remembers whether reduced distortion is currently enabled
        wasReducingDistortion = reduceVisualDistortion;
    }

    private void SaveFloat(string key, float value)
    {
        // Removes the saved value if the player is using our default settings
        if (value < 0f)
        {
            PlayerPrefs.DeleteKey(key);
        }
        else
        {
            // Otherwise saves the player's chosen value
            PlayerPrefs.SetFloat(key, Mathf.Clamp01(value));
        }
    }

    private float CustomDefault(string label)
    {
        // Stops if the custom shaders are missing
        if (customFilters == null || customFilters.filters == null) return 0f;

        // Looks through all our custom shaders
        foreach (var entry in customFilters.filters)
        {
            // Finds the shader with the matching name
            if (entry != null && entry.shader != null && string.Equals(entry.label, label, StringComparison.OrdinalIgnoreCase))
            {
                // Returns the shader's original strength
                return Mathf.Clamp01(entry.amount);
            }
        }

        // Returns 0 if we cannot find the shader
        return 0f;
    }

    private int FindSlot(string label)
    {
        // Stops if the custom shaders are missing
        if (customFilters == null || customFilters.filters == null) return 0;

        // Looks through all our custom shaders
        foreach (var entry in customFilters.filters)
        {
            // Finds the shader with the matching name
            if (entry != null && entry.shader != null && string.Equals(entry.label, label, StringComparison.OrdinalIgnoreCase))
            {
                // Returns the shader's position in the Global Volume
                return entry.slot;
            }
        }

        // Lets us know if a shader could not be found
        Debug.LogWarning("Could not find custom shader: " + label);
        return 0;
    }

    private void SetCustom(int slot, bool active, float value, ref bool controlled)
    {
        // Makes sure the shader's slot number is valid
        if (slot < 1 || slot > ShaderTunerCustomFilters.Slots) return;

        // Gets the shader setting from the Global Volume
        var setting = filters.CustomSlot(slot);

        // Stops if that setting does not exist
        if (setting == null) return;

        if (active)
        {
            // Applies the player's chosen shader strength
            setting.Override(Mathf.Clamp01(value));

            // Remembers that we are controlling this shader
            controlled = true;
        }
        else if (controlled)
        {
            // Gives control back to the original shader settings
            setting.overrideState = false;
            controlled = false;
        }
    }
}
