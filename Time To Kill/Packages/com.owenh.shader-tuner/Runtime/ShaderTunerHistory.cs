using UnityEngine;
using UnityEngine.Rendering;

namespace OwenH.ShaderTuning
{
    /// <summary>Two frames of filter output kept per camera, for filters that read their own last result.</summary>
    public abstract class ShaderTunerHistory : CameraHistoryItem
    {
        int id;
        Hash128 key;
        int lastFrame=-1;

        public override void OnCreate(BufferedRTHandleSystem owner,uint typeId){base.OnCreate(owner,typeId);id=MakeId(0);}
        public override void Reset(){ReleaseHistoryFrameRT(id);}
        public RTHandle Current=>GetCurrentFrameRT(id);
        public RTHandle Previous=>GetPreviousFrameRT(id);

        /// <summary>Returns true when the previous frame holds nothing usable: the frames were just allocated, or the filter was off and they are out of date.</summary>
        public bool Update(RenderTextureDescriptor descriptor)
        {
            var next=Hash128.Compute(ref descriptor);
            if(key!=next)ReleaseHistoryFrameRT(id);
            bool stale=Time.frameCount-lastFrame>2;lastFrame=Time.frameCount;
            if(Current!=null)return stale;
            AllocHistoryFrameRT(id,2,ref descriptor,GetType().Name);key=next;return true;
        }
    }
    public sealed class ShaderEchoHistory : ShaderTunerHistory {}
    public sealed class ShaderDatamoshHistory : ShaderTunerHistory {}
    public sealed class ShaderStutterHistory : ShaderTunerHistory {}
    public sealed class ShaderScanHistory : ShaderTunerHistory {}
    public sealed class ShaderPrismHistory : ShaderTunerHistory {}
    public sealed class ShaderMotionHistory : ShaderTunerHistory {}
    public sealed class ShaderAfterimageHistory : ShaderTunerHistory {}
}
