using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.RenderGraphModule.Util;
using UnityEngine.Rendering.Universal;

namespace OwenH.ShaderTuning
{
    /// <summary>Runs the filter shader on the finished image of game cameras, so bloom and grading are filtered too.</summary>
    [DisallowMultipleRendererFeature("Shader Tuner Filters")]
    public sealed class ShaderTunerFeature : ScriptableRendererFeature
    {
        public const string ShaderName="Hidden/OwenH/Shader Tuner Filters";
        // A serialized reference keeps the shader in player builds, where Shader.Find alone would not.
        [SerializeField, HideInInspector] private Shader shader;
        [Tooltip("Optional. Filters added by dropping shaders into the scanned folder. They run after the built-in chain.")]
        public ShaderTunerCustomFilters customFilters;
        readonly float[] slotAmounts=new float[ShaderTunerCustomFilters.Slots+1];
        Material material;
        FiltersPass pass;

        /// <summary>The amount a custom filter runs at: its volume slot when one is overridden, else the amount in the list.</summary>
        internal float CustomAmount(ShaderTunerCustomFilters.Entry entry)
        {
            if(entry==null||!entry.shader)return 0f;
            int slot=entry.slot;
            if(slot>=1&&slot<=ShaderTunerCustomFilters.Slots&&slotAmounts[slot]>=0f)return slotAmounts[slot];
            return Mathf.Clamp01(entry.amount);
        }

        bool AnyCustomOn()
        {
            if(!customFilters)return false;
            foreach(var entry in customFilters.filters??System.Array.Empty<ShaderTunerCustomFilters.Entry>())
                if(CustomAmount(entry)>0f)return true;
            return false;
        }
        readonly Dictionary<Shader,Material> customMaterials=new Dictionary<Shader,Material>();

        public override void Create()
        {
            #if UNITY_EDITOR
            if(!shader)shader=Shader.Find(ShaderName);
            #endif
            pass=new FiltersPass{renderPassEvent=RenderPassEvent.AfterRenderingPostProcessing,requiresIntermediateTexture=true};
        }
        public override void AddRenderPasses(ScriptableRenderer renderer,ref RenderingData renderingData)
        {
            // Only the last camera of a stack, or an overlay camera would filter the image a second time.
            if(renderingData.cameraData.cameraType!=CameraType.Game||!renderingData.cameraData.resolveFinalTarget||!shader)return;
            var filters=VolumeManager.instance.stack.GetComponent<ShaderTunerFilters>();
            bool builtIn=filters!=null&&filters.AnyActive;
            // A volume slot overrides the amount stored in the list; -1 means the slot is not overridden.
            for(int i=1;i<=ShaderTunerCustomFilters.Slots;i++)
            {
                var slot=filters!=null?filters.CustomSlot(i):null;
                slotAmounts[i]=slot!=null&&slot.overrideState?slot.value:-1f;
            }
            bool custom=AnyCustomOn();
            if(!builtIn&&!custom)return;
            if(!material)material=CoreUtils.CreateEngineMaterial(shader);
            pass.Setup(this,material,filters!=null?ShaderTunerValues.From(filters):default,slotAmounts);
            // Only asked for while a filter uses them, because each adds render work.
            pass.ConfigureInput((filters!=null&&filters.NeedsNormalsAndDepth?ScriptableRenderPassInput.Depth|ScriptableRenderPassInput.Normal:ScriptableRenderPassInput.None)
                |(filters!=null&&filters.NeedsMotion?ScriptableRenderPassInput.Motion:ScriptableRenderPassInput.None));
            renderer.EnqueuePass(pass);
        }
        protected override void Dispose(bool disposing)
        {
            CoreUtils.Destroy(material);material=null;
            foreach(var entry in customMaterials.Values)CoreUtils.Destroy(entry);
            customMaterials.Clear();
        }

        /// <summary>One material per custom shader, kept while the feature lives.</summary>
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

        sealed class BlitPassData
        {
            public Material material;
            public TextureHandle source,depth,normals,motion;
            public int pass;
        }

        sealed class FiltersPass : ScriptableRenderPass
        {
            static readonly int DepthId=Shader.PropertyToID("_CameraDepthTexture"),
                NormalsId=Shader.PropertyToID("_CameraNormalsTexture"),
                MotionId=Shader.PropertyToID("_MotionVectorTexture");

            ShaderTunerFeature owner;
            float[] slotAmounts;
            Material material;
            ShaderTunerValues values;

            public void Setup(ShaderTunerFeature owner,Material material,in ShaderTunerValues values,float[] slots){this.owner=owner;this.material=material;this.values=values;slotAmounts=slots;}
            public override void RecordRenderGraph(RenderGraph renderGraph,ContextContainer frameData)
            {
                var resources=frameData.Get<UniversalResourceData>();
                if(resources.isActiveTargetBackBuffer)return;
                var description=renderGraph.GetTextureDesc(resources.cameraColor);
                // A world point stays put on screen plus this offset while the camera only turns, which keeps the 1-bit pattern from crawling over the scene.
                var cameraData=frameData.Get<UniversalCameraData>();
                var view=cameraData.camera;
                float pixelsPerDegree=description.height/Mathf.Max(1f,view.fieldOfView);
                var angles=view.transform.eulerAngles;
                var turn=new Vector2(Mathf.Round(Mathf.DeltaAngle(0f,angles.y)*pixelsPerDegree),Mathf.Round(-Mathf.DeltaAngle(0f,angles.x)*pixelsPerDegree));
                // Each camera records and executes in turn, so setting the shared material here is safe. Unscaled, so a paused game's tape keeps running.
                ShaderTunerChain.SetProperties(material,values,description.width,description.height,Time.unscaledTime,Time.unscaledDeltaTime,turn);
                description.clearBuffer=false;
                var historyDescription=cameraData.cameraTargetDescriptor;
                historyDescription.depthBufferBits=0;historyDescription.msaaSamples=1;

                void Blit(TextureHandle destination,int shaderPass,string name,bool usesGlobals)=>BlitWith(material,destination,shaderPass,name,usesGlobals);

                void BlitWith(Material blitMaterial,TextureHandle destination,int shaderPass,string name,bool usesGlobals)
                {
                    // A raster pass rather than the blit shortcut, because the shortcut's builder only exists from URP 17.1.
                    using var builder=renderGraph.AddRasterRenderPass<BlitPassData>(name,out var data);
                    data.material=blitMaterial;data.source=resources.cameraColor;data.pass=shaderPass;
                    builder.UseTexture(resources.cameraColor,AccessFlags.Read);
                    builder.SetRenderAttachment(destination,0,AccessFlags.Write);
                    if(usesGlobals)
                    {
                        // Taken from the frame's own resources rather than looked up by name, so the graph knows the exact textures.
                        data.depth=resources.cameraDepthTexture;data.normals=resources.cameraNormalsTexture;data.motion=resources.motionVectorColor;
                        if(data.depth.IsValid())builder.UseTexture(data.depth,AccessFlags.Read);
                        if(data.normals.IsValid())builder.UseTexture(data.normals,AccessFlags.Read);
                        if(data.motion.IsValid())builder.UseTexture(data.motion,AccessFlags.Read);
                        builder.AllowGlobalStateModification(true);
                    }
                    builder.SetRenderFunc((BlitPassData d,RasterGraphContext ctx)=>
                    {
                        // The shader reads these by their URP global names.
                        if(d.depth.IsValid())ctx.cmd.SetGlobalTexture(DepthId,d.depth);
                        if(d.normals.IsValid())ctx.cmd.SetGlobalTexture(NormalsId,d.normals);
                        if(d.motion.IsValid())ctx.cmd.SetGlobalTexture(MotionId,d.motion);
                        Blitter.BlitTexture(ctx.cmd,d.source,new Vector4(1f,1f,0f,0f),d.material,d.pass);
                    });
                }
                TextureHandle Next(string name)
                {
                    description.name="_"+name.Replace(" ","");
                    return renderGraph.CreateTexture(description);
                }
                foreach(var step in ShaderTunerChain.Steps)
                {
                    if(!step.IsOn(values,description.height))continue;
                    if(step.kind==ShaderTunerChain.StepKind.Image)
                    {
                        var destination=Next(step.name);
                        Blit(destination,step.pass,step.name,step.needsCamera);
                        resources.cameraColor=destination;
                        continue;
                    }
                    var history=step.cameraHistory(cameraData.historyManager);
                    if(history==null)continue;
                    bool unusable=history.Update(historyDescription);
                    var stored=renderGraph.ImportTexture(history.Current);
                    // With nothing to read yet, store the live picture, so the filter starts from the scene and not from an empty texture.
                    if(unusable||history.Previous==null)
                    {
                        renderGraph.AddBlitPass(resources.cameraColor,stored,Vector2.one,Vector2.zero,passName:step.name+" Seed");
                        if(step.kind==ShaderTunerChain.StepKind.Feedback)resources.cameraColor=stored;
                        continue;
                    }
                    material.SetTexture(step.historyProperty,history.Previous.rt);
                    if(step.kind==ShaderTunerChain.StepKind.Feedback)
                    {
                        // Writes into this camera's history and carries on from there, so the next frame can read this frame's result.
                        Blit(stored,step.pass,step.name,step.needsCamera);
                        resources.cameraColor=stored;
                    }
                    else
                    {
                        // Shows something other than what it remembers, so the store and the picture go to separate textures.
                        Blit(stored,step.storePass,step.name+" Store",false);
                        var destination=Next(step.name);
                        Blit(destination,step.pass,step.name,false);
                        resources.cameraColor=destination;
                    }
                }
                if(owner&&owner.customFilters)
                    foreach(var entry in owner.customFilters.filters??System.Array.Empty<ShaderTunerCustomFilters.Entry>())
                    {
                        float amount=owner.CustomAmount(entry);
                        if(amount<=0f)continue;
                        var custom=owner.CustomMaterial(entry.shader);
                        if(!custom)continue;
                        ShaderTunerCustomFilters.SetProperties(custom,entry,amount,description.width,description.height,Time.unscaledTime);
                        var destination=Next(entry.label);
                        BlitWith(custom,destination,0,entry.label,false);
                        resources.cameraColor=destination;
                    }
            }
        }
    }
}
