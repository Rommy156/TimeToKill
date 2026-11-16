using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace OwenH.ShaderTuning
{
    /// <summary>Runs a Shader Stack over any texture and writes the result to a texture that materials, UI and in-world screens can use. Needs no camera and no renderer feature.</summary>
    [ExecuteAlways, AddComponentMenu("Shader Tuner/Shader Runner")]
    public sealed class ShaderTunerRunner : MonoBehaviour
    {
        public enum UpdateMode{EveryFrame,AtRate,OnRequest}

        [Tooltip("The picture to filter: a texture, a Render Texture from a camera, or a video's texture set from script.")] public Texture source;
        [Tooltip("The knob positions to apply.")] public ShaderTunerStack stack;
        [Tooltip("Optional. Filters added by dropping shaders into the scanned folder. They run after the built-in chain.")] public ShaderTunerCustomFilters customFilters;
        [Tooltip("Optional. Use a Render Texture asset to assign the result to materials and Raw Images in the editor. Empty uses a private texture, available from Output.")] public RenderTexture output;
        [Range(.1f,1f), Tooltip("Works at this share of the source size, which makes every filter cheaper. The look scales with it, so chunky filters look chunkier.")] public float resolutionScale=1f;
        [Tooltip("Every Frame suits video and camera feeds; On Request suits a texture that never changes.")] public UpdateMode updateMode=UpdateMode.EveryFrame;
        [Min(1f), Tooltip("Updates per second for At Rate. Several screens can share a low rate to save time. Time filters follow real time at any rate.")] public float updatesPerSecond=15f;
        [Tooltip("Optional. Shows the result on this renderer without changing its material asset.")] public Renderer targetRenderer;
        [Tooltip("The texture slot to fill on the Target Renderer. URP's Lit and Unlit materials use _BaseMap.")] public string targetProperty="_BaseMap";
        // A serialized reference keeps the shader in player builds, where Shader.Find alone would not.
        [SerializeField, HideInInspector] private Shader shader;

        sealed class Frames{public RenderTexture current,previous;public int lastRun;}

        Material material;
        readonly Dictionary<Shader,Material> customMaterials=new Dictionary<Shader,Material>();
        RenderTexture ownOutput;
        readonly Dictionary<int,Frames> histories=new Dictionary<int,Frames>();
        readonly List<RenderTexture> temporaries=new List<RenderTexture>();
        MaterialPropertyBlock block;
        float lastTime=-1f;
        int run;
        bool needsFirstRun;

        /// <summary>The filtered picture, or null before the first run.</summary>
        public Texture Output=>output?output:ownOutput;
        /// <summary>Filters in the stack that need a camera's depth, normals or motion vectors, which a plain texture does not have. They are skipped here.</summary>
        public IEnumerable<string> SkippedFilters
        {
            get
            {
                if(!stack)return Enumerable.Empty<string>();
                var values=ShaderTunerValues.From(stack.knobs);
                return ShaderTunerChain.Steps.Where(s=>s.needsCamera&&s.amount(values)>0f).Select(s=>s.name);
            }
        }

        #if UNITY_EDITOR
        void Reset()=>FindShader();
        void OnValidate()=>FindShader();
        void FindShader(){if(!shader)shader=Shader.Find(ShaderTunerFeature.ShaderName);}
        #endif
        // Waits for the next update: OnEnable also fires during a domain reload, before the render pipeline is ready to draw.
        void OnEnable(){lastTime=-1f;needsFirstRun=true;}
        void OnDisable()
        {
            foreach(var frames in histories.Values){Release(frames.current);Release(frames.previous);}
            histories.Clear();
            Release(ownOutput);ownOutput=null;
            CoreUtils.Destroy(material);material=null;
            foreach(var custom in customMaterials.Values)CoreUtils.Destroy(custom);
            customMaterials.Clear();
        }
        void LateUpdate()
        {
            if(needsFirstRun||updateMode==UpdateMode.EveryFrame||updateMode==UpdateMode.AtRate&&Now-lastTime>=1f/Mathf.Max(1f,updatesPerSecond))RunNow();
        }
        static float Now=>Application.isPlaying?Time.unscaledTime:Time.realtimeSinceStartup;
        static void Release(RenderTexture texture)
        {
            if(!texture)return;
            texture.Release();CoreUtils.Destroy(texture);
        }

        /// <summary>Filters the source now, whatever the update mode. Returns false when there is nothing to do it with.</summary>
        public bool RunNow()
        {
            // Covers a runner added from script, where the editor never got to store the reference.
            if(!shader)shader=Shader.Find(ShaderTunerFeature.ShaderName);
            // The blit helper belongs to the render pipeline, so it only exists while URP is active.
            if(!source||source==output||!shader||!(GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset))return false;
            needsFirstRun=false;
            int width=Mathf.Max(1,Mathf.RoundToInt(source.width*resolutionScale)),height=Mathf.Max(1,Mathf.RoundToInt(source.height*resolutionScale));
            if(!output&&(!ownOutput||ownOutput.width!=width||ownOutput.height!=height))
            {
                Release(ownOutput);
                ownOutput=new RenderTexture(width,height,0,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default){name=name+" Filtered",hideFlags=HideFlags.HideAndDontSave};
                ownOutput.Create();
            }
            var target=output?output:ownOutput;
            float now=Now,delta=lastTime<0f?1f/60f:Mathf.Max(0f,now-lastTime);
            lastTime=now;run++;
            var values=stack?ShaderTunerValues.From(stack.knobs):default;
            if(!material)material=CoreUtils.CreateEngineMaterial(shader);
            ShaderTunerChain.SetProperties(material,values,width,height,now,delta,Vector2.zero);

            var description=new RenderTextureDescriptor(width,height,target.graphicsFormat,0){msaaSamples=1,useMipMap=false};
            RenderTexture Temporary(){var t=RenderTexture.GetTemporary(description);temporaries.Add(t);return t;}
            var cmd=CommandBufferPool.Get("Shader Runner");
            RenderTargetIdentifier current=source;
            // Filters size their detail from the working height, so they should read a picture of that size.
            if(source.width!=width||source.height!=height){var scaled=Temporary();cmd.Blit(source,scaled);current=scaled;}
            void Blit(RenderTexture destination,int shaderPass)=>BlitWith(material,destination,shaderPass);
            void BlitWith(Material blitMaterial,RenderTexture destination,int shaderPass)
            {
                cmd.SetRenderTarget(destination);
                Blitter.BlitTexture(cmd,current,new Vector4(1f,1f,0f,0f),blitMaterial,shaderPass);
            }
            foreach(var step in ShaderTunerChain.Steps)
            {
                if(step.needsCamera||!step.IsOn(values,height))continue;
                if(step.kind==ShaderTunerChain.StepKind.Image)
                {
                    var destination=Temporary();
                    Blit(destination,step.pass);
                    current=destination;
                    continue;
                }
                bool unusable=Advance(step.pass,description,out var frames);
                // With nothing to read yet, store the live picture, so the filter starts from the source and not from an empty texture.
                if(unusable)
                {
                    cmd.Blit(current,frames.current);
                    if(step.kind==ShaderTunerChain.StepKind.Feedback)current=frames.current;
                    continue;
                }
                material.SetTexture(step.historyProperty,frames.previous);
                if(step.kind==ShaderTunerChain.StepKind.Feedback)
                {
                    Blit(frames.current,step.pass);
                    current=frames.current;
                }
                else
                {
                    Blit(frames.current,step.storePass);
                    var destination=Temporary();
                    Blit(destination,step.pass);
                    current=destination;
                }
            }
            if(customFilters)
                foreach(var entry in customFilters.Active)
                {
                    var custom=CustomMaterial(entry.shader);
                    if(!custom)continue;
                    ShaderTunerCustomFilters.SetProperties(custom,entry,entry.amount,width,height,now);
                    var destination=Temporary();
                    BlitWith(custom,destination,0);
                    current=destination;
                }
            cmd.Blit(current,target);
            Graphics.ExecuteCommandBuffer(cmd);
            CommandBufferPool.Release(cmd);
            foreach(var t in temporaries)RenderTexture.ReleaseTemporary(t);
            temporaries.Clear();
            if(targetRenderer&&!string.IsNullOrEmpty(targetProperty))
            {
                block??=new MaterialPropertyBlock();
                targetRenderer.GetPropertyBlock(block);block.SetTexture(targetProperty,target);targetRenderer.SetPropertyBlock(block);
            }
            return true;
        }
        /// <summary>One material per custom shader, kept while the runner lives.</summary>
        Material CustomMaterial(Shader custom)
        {
            if(!custom)return null;
            if(!customMaterials.TryGetValue(custom,out var mat)||!mat)
            {
                mat=CoreUtils.CreateEngineMaterial(custom);
                customMaterials[custom]=mat;
            }
            return mat;
        }
        /// <summary>Swaps a filter's two frames. Returns true when the previous frame holds nothing usable: they were just made, or the filter skipped the last run.</summary>
        bool Advance(int filter,in RenderTextureDescriptor description,out Frames frames)
        {
            histories.TryGetValue(filter,out frames);
            if(frames!=null&&(frames.current.width!=description.width||frames.current.height!=description.height||frames.current.graphicsFormat!=description.graphicsFormat))
            {
                Release(frames.current);Release(frames.previous);frames=null;
            }
            if(frames==null)
            {
                frames=new Frames{current=Frame(description),previous=Frame(description)};
                histories[filter]=frames;frames.lastRun=run;
                return true;
            }
            (frames.current,frames.previous)=(frames.previous,frames.current);
            bool stale=run-frames.lastRun>1;frames.lastRun=run;
            return stale;
        }
        RenderTexture Frame(in RenderTextureDescriptor description)
        {
            var frame=new RenderTexture(description){name=name+" Filter History",hideFlags=HideFlags.HideAndDontSave};
            frame.Create();return frame;
        }
    }
}
