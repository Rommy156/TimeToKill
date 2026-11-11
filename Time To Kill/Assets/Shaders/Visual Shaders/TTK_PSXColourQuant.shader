/*
 * TIME TO KILL - PSX COLOUR QUANTIZATION
 *
 * BY: CIARAN MCILVANEY
 * Disclosure: AI assisted with drafting the shader code
 * 
 * Uses the custom filter system from Shader Tuner by Owen H
 */

Shader "Time To Kill/Filters/PSX Colour Quantization"
{
    Properties { _Amount ("Amount", Range(0, 1)) = 0 }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        ZWrite Off ZTest Always Cull Off

        Pass
        {
            Name "Filter"
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            float _Amount;

            float4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float4 original = SAMPLE_TEXTURE2D_X_LOD(_BlitTexture, sampler_LinearClamp, input.texcoord, 0);
                float amount = saturate(_Amount);

                // Fewer levels make the colours feel more retro
                float steps = lerp(32.0, 6.0, amount);
                float3 quantized = floor(saturate(original.rgb) * steps + 0.5) / steps;

                // Zero keeps the original picture unchanged
                float3 result = lerp(original.rgb, quantized, amount);
                return float4(result, original.a);
            }
            ENDHLSL
        }
    }
}
