using System;
using UnityEngine;

namespace OwenH.ShaderTuning
{
    /// <summary>A saved set of filter amounts, 0 to 10. Every knob at zero leaves the picture untouched.</summary>
    [Serializable]
    public sealed partial class ShaderTunerKnobs
    {
        public const float Max=10f;
        /// <summary>Maps a 0-10 knob to a 0-1 amount. The first half of travel is gentle; the top end commits.</summary>
        public static float Response(float knob){float t=Mathf.Clamp01(knob/Max);return t*t*(1.6f-.6f*t);}

        public ShaderTunerKnobs Copy()=>(ShaderTunerKnobs)MemberwiseClone();
        /// <summary>Sets every knob back to zero.</summary>
        public void Clear()=>CopyFrom(new ShaderTunerKnobs());
        static float Knob(float value)=>Mathf.Clamp(float.IsNaN(value)||float.IsInfinity(value)?0f:value,0f,Max);
    }
}
