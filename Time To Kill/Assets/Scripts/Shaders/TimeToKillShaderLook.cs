
/*
 * BY: CIARAN MCILVANEY
 * Time To Kill Shader Look
 *
 * Applies the shader stack settings to the games global volume.
 * Uses Shader Tuner by Owen H.
 */

using UnityEngine;
using UnityEngine.Rendering;
using OwenH.ShaderTuning;

[RequireComponent(typeof(Volume))]
public class TimeToKillShaderLook : MonoBehaviour
{
    [Header("Shader Settings")]
    public ShaderTunerStack shaderLook;
    public bool useShaderStack = true;

    private ShaderTunerFilters filters;

    void Start()
    {
        // Gets the shader filters from the global volume
        Volume volume = GetComponent<Volume>();

        if (!volume.profile.TryGet(out filters))
        {
            Debug.LogWarning("Shader Tuner Filters could not be found in the Global Volume!");
        }
    }

    void Update()
    {
        // Stops updating if we want to use the global volume manually
        if (!useShaderStack || shaderLook == null || filters == null)
        {
            return;
        }

        // Main visual effects
        filters.pixelate.Override(shaderLook.knobs.Pixelate);
        filters.vhs.Override(shaderLook.knobs.Vhs);
        filters.crt.Override(shaderLook.knobs.Crt);

        // Special visual effects
        filters.prism.Override(shaderLook.knobs.Prism);
        filters.afterimage.Override(shaderLook.knobs.Afterimage);
        filters.datamosh.Override(shaderLook.knobs.Datamosh);
        filters.echo.Override(shaderLook.knobs.Echo);
    }
}
