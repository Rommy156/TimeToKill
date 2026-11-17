using UnityEngine;

namespace OwenH.ShaderTuning
{
    /// <summary>A saved set of filter knob positions. Usable by a Shader Runner, a Shader Zone or any component that reads knob amounts.</summary>
    [CreateAssetMenu(menuName="Shader Tuner/Shader Stack",fileName="Shader Stack")]
    public sealed class ShaderTunerStack : ScriptableObject
    {
        public ShaderTunerKnobs knobs=new ShaderTunerKnobs();
        void OnValidate()=>knobs?.Sanitize();
    }
}
