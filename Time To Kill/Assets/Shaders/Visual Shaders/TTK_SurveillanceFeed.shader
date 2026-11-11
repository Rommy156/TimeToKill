 /*
 * TIME TO KILL - PSX SURVEILLANCE FEED
 *
 * BY: CIARAN MCILVANEY
 * Disclosure: AI assisted with drafting the shader code
 * 
 * Uses the custom filter system from Shader Tuner by Owen H
 */

Shader "Time To Kill/Filters/Surveillance Feed"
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
                float2 size = max(_FilterGrid.yz, float2(1.0, 1.0));

                // A subtle curve toward the edges of the image
                float2 centered = uv * 2.0 - 1.0;
                float radius = dot(centered, centered);
                float2 curvedUV = 0.5 + centered * (1.0 + 0.07 * radius * amount) * 0.5;
                float2 safeUV = saturate(curvedUV);
                float3 scene = SAMPLE_TEXTURE2D_X_LOD(_BlitTexture, sampler_LinearClamp, safeUV, 0).rgb;

                // Darken alternating rows to resemble an older monitor
                float scanlines = 0.94 + 0.06 * sin(uv.y * size.y * 3.14159265);
                scene *= lerp(1.0, scanlines, amount);

                // Dark corners, blue tint, and a small amount of signal noise
                float vignette = 1.0 - 0.48 * amount * smoothstep(0.35, 1.7, radius);
                float noise = (Hash(floor(uv * size * 0.6) + floor(_FilterClock * 24.0)) - 0.5) * 0.05 * amount;
                scene = scene * vignette * lerp(float3(1.0, 1.0, 1.0), float3(0.82, 0.94, 1.0), amount) + noise;

                // Keep pixels outside the curved monitor frame dark
                float inside = step(0.0, curvedUV.x) * step(curvedUV.x, 1.0) * step(0.0, curvedUV.y) * step(curvedUV.y, 1.0);
                scene *= inside;

                float3 result = lerp(original.rgb, saturate(scene), amount);
                return float4(result, original.a);
            }
            ENDHLSL
        }
    }
}
