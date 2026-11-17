/*
 * TIME TO KILL - PSX DITHER
 *
 * BY: CIARAN MCILVANEY
 * Disclosure: AI assisted with drafting the shader code
 * 
 * Uses the custom filter system from Shader Tuner by Owen H
 */

Shader "Time To Kill/Filters/PSX Dither"
{
    Properties
    {
        _Amount ("Amount", Range(0, 1)) = 0
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }

        ZWrite Off
        ZTest Always
        Cull Off

        Pass
        {
            Name "Filter"

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            float _Amount;
            float4 _FilterGrid;

            // Creates a repeating 4x4 dithering pattern
            float GetDither(int2 pixel)
            {
                int x = pixel.x & 3;
                int y = pixel.y & 3;

                float value = 0;

                if (y == 0) value = x == 0 ? 0 : x == 1 ? 8 : x == 2 ? 2 : 10;
                if (y == 1) value = x == 0 ? 12 : x == 1 ? 4 : x == 2 ? 14 : 6;
                if (y == 2) value = x == 0 ? 3 : x == 1 ? 11 : x == 2 ? 1 : 9;
                if (y == 3) value = x == 0 ? 15 : x == 1 ? 7 : x == 2 ? 13 : 5;

                return (value + 0.5) / 16.0 - 0.5;
            }

            float4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                // Gets the original screen colour
                float4 original = SAMPLE_TEXTURE2D_X_LOD(_BlitTexture, sampler_LinearClamp, input.texcoord, 0);
                float amount = saturate(_Amount);

                // Gets the dithering pattern for the current pixel
                float2 screenSize = max(_FilterGrid.yz, float2(1.0, 1.0));
                int2 pixel = (int2)floor(input.texcoord * screenSize / 2.0);
                float dither = GetDither(pixel);

                // Reduces the number of available colours
                float levels = lerp(32.0, 6.0, amount);
                float3 color = saturate(original.rgb);
                float3 reduced = floor(color * (levels - 1.0) + 0.5 + dither * amount) / (levels - 1.0);

                // Blends between the original and retro appearance
                float3 finalColor = lerp(original.rgb, saturate(reduced), amount);

                return float4(finalColor, original.a);
            }

            ENDHLSL
        }
    }
}