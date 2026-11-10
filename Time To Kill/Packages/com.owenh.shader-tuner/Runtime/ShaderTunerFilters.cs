using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.Serialization;

namespace OwenH.ShaderTuning
{
    /// <summary>Amounts for the Shader Tuner renderer feature. A filter at zero is skipped entirely.</summary>
    [Serializable, VolumeComponentMenu("Shader Tuner/Filters"), SupportedOnRenderPipeline(typeof(UniversalRenderPipelineAsset))]
    public sealed partial class ShaderTunerFilters : VolumeComponent
    {
        const float CoarsestLines=72f,SmoothRadiusLines=120f;

        /// <summary>
        /// Volume amounts for the shaders in Assets/Shaders. The folder scan gives each filter one slot, and the
        /// filter's name is shown instead of the slot number. Unused slots stay hidden in the inspector.
        /// </summary>
        [AdditionalProperty] public ClampedFloatParameter custom1=new ClampedFloatParameter(0f,0f,1f,false);
        [AdditionalProperty] public ClampedFloatParameter custom2=new ClampedFloatParameter(0f,0f,1f,false);
        [AdditionalProperty] public ClampedFloatParameter custom3=new ClampedFloatParameter(0f,0f,1f,false);
        [AdditionalProperty] public ClampedFloatParameter custom4=new ClampedFloatParameter(0f,0f,1f,false);
        [AdditionalProperty] public ClampedFloatParameter custom5=new ClampedFloatParameter(0f,0f,1f,false);
        [AdditionalProperty] public ClampedFloatParameter custom6=new ClampedFloatParameter(0f,0f,1f,false);
        [AdditionalProperty] public ClampedFloatParameter custom7=new ClampedFloatParameter(0f,0f,1f,false);
        [AdditionalProperty] public ClampedFloatParameter custom8=new ClampedFloatParameter(0f,0f,1f,false);
        [AdditionalProperty] public ClampedFloatParameter custom9=new ClampedFloatParameter(0f,0f,1f,false);
        [AdditionalProperty] public ClampedFloatParameter custom10=new ClampedFloatParameter(0f,0f,1f,false);
        [AdditionalProperty] public ClampedFloatParameter custom11=new ClampedFloatParameter(0f,0f,1f,false);
        [AdditionalProperty] public ClampedFloatParameter custom12=new ClampedFloatParameter(0f,0f,1f,false);

        /// <summary>The volume amount for a custom filter slot, 1 to 12. Null outside that range.</summary>
        public ClampedFloatParameter CustomSlot(int slot)
        {
            switch(slot)
            {
                case 1:return custom1;case 2:return custom2;case 3:return custom3;case 4:return custom4;
                case 5:return custom5;case 6:return custom6;case 7:return custom7;case 8:return custom8;
                case 9:return custom9;case 10:return custom10;case 11:return custom11;case 12:return custom12;
                default:return null;
            }
        }

        /// <summary>Block size in whole pixels. Lines shrink geometrically, so each step of the knob looks equally coarser at any resolution.</summary>
        public static int BlockSize(float amount,int height)
        {
            if(height<=0)return 1;
            float lines=Mathf.Pow(height,1f-Mathf.Clamp01(amount))*Mathf.Pow(Mathf.Min(CoarsestLines,height),Mathf.Clamp01(amount));
            return Mathf.Max(1,Mathf.RoundToInt(height/lines));
        }
        /// <summary>Smoothing reach in pixels, in proportion to the height so the look holds at any resolution.</summary>
        public static float SmoothRadius(float amount,int height)=>Mathf.Clamp01(amount)*Mathf.Max(0,height)/SmoothRadiusLines;
        /// <summary>LCD pixel size in whole screen pixels. Full travel matches the Game Boy's 144 lines.</summary>
        public static int GameBoyPixel(float amount,int height)=>Mathf.Max(1,Mathf.RoundToInt(height/Mathf.Lerp(288f,144f,Mathf.Clamp01(amount))));
        /// <summary>Melt column width in whole pixels, in proportion to the height.</summary>
        public static int MeltColumn(int height)=>Mathf.Max(1,Mathf.RoundToInt(height/270f));
        /// <summary>Wedge count, always even so the mirrored edges meet without a seam.</summary>
        public static int KaleidoscopeSegments(float amount)=>2*Mathf.RoundToInt(Mathf.Lerp(1f,8f,Mathf.Clamp01(amount)));
        /// <summary>Stitch size in whole pixels, in proportion to the height. Below about 8 pixels at 1080p the stitch shape stops reading.</summary>
        public static int KnitStitch(float amount,int height)=>Mathf.Max(4,Mathf.RoundToInt(Mathf.Lerp(8f,24f,Mathf.Clamp01(amount))*height/1080f));
        /// <summary>Size of one glyph pixel in whole screen pixels. A character cell is six of these, so 12 to 24 pixels at 1080p.</summary>
        public static int AsciiPixel(float amount,int height)=>Mathf.Max(1,Mathf.RoundToInt(Mathf.Lerp(2f,4f,Mathf.Clamp01(amount))*height/1080f));
        /// <summary>Corrects a share kept per frame at 60 frames a second for the real frame time, so a fade lasts the same time at any speed.</summary>
        public static float KeepPerFrame(float keepAt60,float deltaTime)=>Mathf.Pow(keepAt60,Mathf.Clamp(deltaTime*60f,.1f,4f));
        /// <summary>Share of the last frame Echo keeps. Full amount fades over about a second and a half.</summary>
        public static float EchoKeep(float amount,float deltaTime)=>KeepPerFrame(Mathf.Lerp(.6f,.97f,Mathf.Clamp01(amount)),deltaTime);
        /// <summary>Pictures per second for Stutter, falling geometrically so each knob step looks equally choppier.</summary>
        public static float StutterRate(float amount)=>24f*Mathf.Pow(3f/24f,Mathf.Clamp01(amount));
        /// <summary>Seconds for one Scan sweep, rising geometrically from a quick rolling shutter to a slow time-warp.</summary>
        public static float ScanPeriod(float amount)=>.4f*Mathf.Pow(8f/.4f,Mathf.Clamp01(amount));
        /// <summary>Chance per frame that a Datamosh block takes the live picture. Low amounts heal quickly; the full amount takes several seconds.</summary>
        public static float DatamoshRefresh(float amount)=>Mathf.Lerp(.35f,.006f,Mathf.Sqrt(Mathf.Clamp01(amount)));
        /// <summary>1-bit dot size in whole pixels, in proportion to the height.</summary>
        public static int OneBitDot(float amount,int height)=>Mathf.Max(1,Mathf.RoundToInt(Mathf.Lerp(2f,5f,Mathf.Clamp01(amount))*height/1080f));
        /// <summary>Halftone dot spacing in whole pixels, in proportion to the height.</summary>
        public static int NewsprintSpacing(float amount,int height)=>Mathf.Max(3,Mathf.RoundToInt(Mathf.Lerp(4f,11f,Mathf.Clamp01(amount))*height/1080f));
    }
}
