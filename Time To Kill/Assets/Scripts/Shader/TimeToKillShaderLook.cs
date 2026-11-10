/*
 * BY: CIARAN MCILVANEY
 * Time To Kill Shader Look
 *
 * Applies the shader stack settings to the games global volume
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
        // Gets the filters from the volume
        Volume volume = GetComponent<Volume>();
        if (volume.profile != null) volume.profile.TryGet(out filters);
    }

    void Update()
    {
        if (!useShaderStack || shaderLook == null || filters == null) return;

        // Main visual effects
        filters.pixelate.Override(shaderLook.knobs.Pixelate);
        filters.vhs.Override(shaderLook.knobs.Vhs);
        filters.crt.Override(shaderLook.knobs.Crt);

        // Special effects
        filters.prism.Override(shaderLook.knobs.Prism);
        filters.afterimage.Override(shaderLook.knobs.Afterimage);
        filters.datamosh.Override(shaderLook.knobs.Datamosh);
        filters.echo.Override(shaderLook.knobs.Echo);
    }
}