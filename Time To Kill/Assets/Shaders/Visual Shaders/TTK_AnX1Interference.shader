/*
 * TIME TO KILL - AN-X1 INTERFERENCE
 *
 * BY: CIARAN MCILVANEY
 * Disclosure: AI assisted with drafting the shader code
 * 
 * Uses the custom filter system from Shader Tuner by Owen H
 */

Shader "Time To Kill/Filters/An-X1 Interference"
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
                float frame = floor(_FilterClock * 18.0);

                // A few horizontal bands briefly shift to one side
                float band = floor(uv.y * 34.0);
                float tear = step(0.88, Hash(float2(band, frame)));
                float offsetPixels = (Hash(float2(band + 2.0, frame + 4.0)) * 2.0 - 1.0) * 11.0 * amount * tear;
                float2 shiftedUV = saturate(uv + float2(offsetPixels / size.x, 0.0));

                // Separate the red and blue channels slightly
                float colourShift = 3.0 * amount * (0.35 + 0.65 * tear) / size.x;
                float red = SAMPLE_TEXTURE2D_X_LOD(_BlitTexture, sampler_LinearClamp, saturate(shiftedUV + float2(colourShift, 0.0)), 0).r;
                float green = SAMPLE_TEXTURE2D_X_LOD(_BlitTexture, sampler_LinearClamp, shiftedUV, 0).g;
                float blue = SAMPLE_TEXTURE2D_X_LOD(_BlitTexture, sampler_LinearClamp, saturate(shiftedUV - float2(colourShift, 0.0)), 0).b;

                // Add faint moving interference over the image
                float noise = Hash(floor(uv * size * 0.5) + frame) - 0.5;
                float scan = sin(uv.y * size.y * 1.5707963);
                float3 glitch = float3(red, green, blue) * (1.0 - 0.07 * amount * scan);
                glitch += noise * 0.07 * amount;

                float3 result = lerp(original.rgb, saturate(glitch), amount);
                return float4(result, original.a);
            }
            ENDHLSL
        }
    }
}
