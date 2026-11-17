using UnityEngine;
using UnityEngine.Rendering;

namespace OwenH.ShaderTuning
{
    /// <summary>Applies a Shader Stack to a Volume, so cameras pick the look up as they enter its collider. The Volume's profile belongs to this component while it is enabled.</summary>
    [ExecuteAlways, RequireComponent(typeof(Volume)), AddComponentMenu("Shader Tuner/Shader Zone")]
    public sealed partial class ShaderTunerZone : MonoBehaviour
    {
        [Tooltip("The knob positions cameras get inside this zone. Blend Distance on the Volume fades them in.")] public ShaderTunerStack stack;
        Volume volume;
        VolumeProfile profile;
        ShaderTunerFilters filters;
        ShaderTunerKnobs applied;
        bool appliedSet;

        void Reset()
        {
            var zone=GetComponent<Volume>();
            zone.isGlobal=false;zone.blendDistance=2f;
            if(!GetComponent<Collider>())gameObject.AddComponent<BoxCollider>().isTrigger=true;
        }
        void OnEnable()
        {
            volume=GetComponent<Volume>();
            profile=ScriptableObject.CreateInstance<VolumeProfile>();
            profile.name=name+" Filters";profile.hideFlags=HideFlags.HideAndDontSave;
            volume.sharedProfile=profile;
            filters=profile.Add<ShaderTunerFilters>();
            filters.hideFlags=HideFlags.HideAndDontSave;
            applied=null;appliedSet=false;Refresh();
        }
        void OnDisable()
        {
            if(volume&&volume.sharedProfile==profile)volume.sharedProfile=null;
            CoreUtils.Destroy(profile);profile=null;filters=null;
        }
        void Update()=>Refresh();
        void Refresh()
        {
            if(!profile||!filters)return;
            var knobs=stack?stack.knobs:null;
            if(appliedSet&&(knobs==null?applied==null:applied!=null&&applied.Matches(knobs)))return;
            applied=knobs!=null?knobs.Copy():null;appliedSet=true;
            Apply(knobs);
        }
        static void Set(ClampedFloatParameter amount,float value)
        {
            amount.value=value;amount.overrideState=true;
        }
    }
}
