Shader "Shader Tuner/Filters/Posterize"
{
    // A custom filter: drop this file, or any shader written the same way, into Assets/Shaders.
    // It receives _Amount, _FilterGrid (y and z are width and height in pixels) and _FilterClock (seconds),
    // and returns the filtered image.
    Properties
    {
        _Amount ("Amount", Range(0, 1)) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" }
        ZWrite Off ZTest Always Cull Off

        Pass
        {
            Name "Filter"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            float _Amount;        // 0 to 1, from the filter list.
            float4 _FilterGrid;   // y: width in pixels, z: height in pixels.
            float _FilterClock;   // Unscaled seconds.

            float4 Frag(Varyings input):SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float3 color=SAMPLE_TEXTURE2D_X_LOD(_BlitTexture,sampler_LinearClamp,input.texcoord,0).rgb;
                // Full amount leaves four steps per channel, so flat areas band like a poster.
                float steps=lerp(64.,4.,saturate(_Amount));
                return float4(floor(color*steps+.5)/steps,1);
            }
            ENDHLSL
        }
    }
    Fallback Off
}
