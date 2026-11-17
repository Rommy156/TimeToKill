 /*
 * TIME TO KILL - PSX SCREEN JITTER
 *
 * BY: CIARAN MCILVANEY
 * Disclosure: AI assisted with drafting the shader code
 * 
 * Uses the custom filter system from Shader Tuner by Owen H
 */

Shader "Time To Kill/Filters/PSX Screen Jitter"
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
            float4 _FilterGrid;
            float _FilterClock;

            float Hash(float2 p)
            {
                return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453);
            }

            float4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float2 uv = input.texcoord;
                float4 original = SAMPLE_TEXTURE2D_X_LOD(_BlitTexture, sampler_LinearClamp, uv, 0);
                float amount = saturate(_Amount);

                // Hold the small offset for several frames before changing it
                float tick = floor(_FilterClock * 12.0);
                float2 direction = float2(Hash(float2(tick, 1.0)), Hash(float2(tick, 7.0))) * 2.0 - 1.0;
                float2 size = max(_FilterGrid.yz, float2(1.0, 1.0));
                float2 shiftedUV = saturate(uv + direction * (2.0 * amount) / size);
                float4 shifted = SAMPLE_TEXTURE2D_X_LOD(_BlitTexture, sampler_LinearClamp, shiftedUV, 0);

                return lerp(original, shifted, amount);
            }
            ENDHLSL
        }
    }
}
