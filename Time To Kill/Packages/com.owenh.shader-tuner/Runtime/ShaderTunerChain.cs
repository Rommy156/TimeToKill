using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace OwenH.ShaderTuning
{
    /// <summary>The filters and the order they run in, shared by everything that runs them, so a camera and a texture get the same look.</summary>
    public static partial class ShaderTunerChain
    {
        public enum StepKind{Image,Feedback,Compared}

        /// <summary>One filter. Image reads the picture; Feedback also reads its own last result; Compared keeps a running average and shows the picture compared to it.</summary>
        public sealed class Step
        {
            public string name;
            public StepKind kind;
            public int pass,storePass,historyProperty;
            /// <summary>Reads depth, normals or motion vectors, which only a camera has.</summary>
            public bool needsCamera;
            public Func<ShaderTunerValues,float> amount;
            public Func<UniversalCameraHistory,ShaderTunerHistory> cameraHistory;
            public bool IsOn(in ShaderTunerValues values,int height)=>pass==PixelatePass?ShaderTunerFilters.BlockSize(values.pixelate,height)>1:amount(values)>0f;
        }

        // Shader pass order. The chain runs time, then shape, then false color, then paint, then resolution and fabric, then color depth and print, then tape, then the screen showing it.
        // Long enough that the repeat is never noticed, short enough that noise keeps its precision.
        const float ClockRepeat=600f;
        static readonly int Grid=Shader.PropertyToID("_FilterGrid"),Amounts=Shader.PropertyToID("_FilterAmounts"),Clock=Shader.PropertyToID("_FilterClock"),Wild=Shader.PropertyToID("_FilterWild"),Tactile=Shader.PropertyToID("_FilterTactile"),
            Print=Shader.PropertyToID("_FilterPrint"),Sizes=Shader.PropertyToID("_FilterSizes"),Turn=Shader.PropertyToID("_FilterTurn"),
            Extra=Shader.PropertyToID("_FilterExtra"),AsciiPixel=Shader.PropertyToID("_FilterAsciiPixel"),
            EchoHistory=Shader.PropertyToID("_FilterEchoHistory"),MoshHistory=Shader.PropertyToID("_FilterMoshHistory"),
            StutterHistory=Shader.PropertyToID("_FilterStutterHistory"),ScanHistory=Shader.PropertyToID("_FilterScanHistory"),PrismHistory=Shader.PropertyToID("_FilterPrismHistory"),
            MotionHistory=Shader.PropertyToID("_FilterMotionHistory"),AfterimageHistory=Shader.PropertyToID("_FilterAfterimageHistory"),
            TimeValues=Shader.PropertyToID("_FilterTime"),Keeps=Shader.PropertyToID("_FilterKeeps"),AfterimageStrength=Shader.PropertyToID("_FilterAfterimage");

        static Step Image(string name,int pass,Func<ShaderTunerValues,float> amount,bool needsCamera=false)
            =>new Step{name=name,kind=StepKind.Image,pass=pass,amount=amount,needsCamera=needsCamera};
        static Func<UniversalCameraHistory,ShaderTunerHistory> History<T>() where T:ShaderTunerHistory,new()
            // The history types must be requested every frame they are used.
            =>manager=>{manager.RequestAccess<T>();return manager.GetHistoryForWrite<T>();};
        static Step Feedback<T>(string name,int pass,int property,Func<ShaderTunerValues,float> amount,bool needsCamera=false) where T:ShaderTunerHistory,new()
            =>new Step{name=name,kind=StepKind.Feedback,pass=pass,historyProperty=property,amount=amount,needsCamera=needsCamera,cameraHistory=History<T>()};
        static Step Compared<T>(string name,int storePass,int pass,int property,Func<ShaderTunerValues,float> amount) where T:ShaderTunerHistory,new()
            =>new Step{name=name,kind=StepKind.Compared,pass=pass,storePass=storePass,historyProperty=property,amount=amount,cameraHistory=History<T>()};

        /// <summary>Sets everything the filter shader reads except the picture and its history. <paramref name="turn"/> is the camera's yaw and pitch in pixels, or zero without a camera.</summary>
        public static void SetProperties(Material material,in ShaderTunerValues v,int width,int height,float now,float delta,Vector2 turn)
        {
            material.SetVector(Grid,new Vector4(ShaderTunerFilters.BlockSize(v.pixelate,height),width,height,ShaderTunerFilters.GameBoyPixel(v.gameBoy,height)));
            material.SetVector(Amounts,new Vector4(ShaderTunerFilters.SmoothRadius(v.smooth,height),v.gameBoy,v.vhs,v.crt));
            material.SetFloat(Clock,Mathf.Repeat(now,ClockRepeat));
            material.SetVector(Wild,new Vector4(ShaderTunerFilters.KaleidoscopeSegments(v.kaleidoscope),v.acid,v.thermal,0f));
            material.SetVector(Tactile,new Vector4(ShaderTunerFilters.KnitStitch(v.knit,height),v.impasto,v.newsprint,ShaderTunerFilters.NewsprintSpacing(v.newsprint,height)));
            material.SetVector(Print,new Vector4(v.ink,v.oneBit,v.melt,v.riso));
            material.SetVector(Sizes,new Vector4(ShaderTunerFilters.OneBitDot(v.oneBit,height),ShaderTunerFilters.MeltColumn(height),ShaderTunerFilters.NewsprintSpacing(v.riso,height),0f));
            material.SetVector(Turn,turn);
            material.SetFloat(AsciiPixel,ShaderTunerFilters.AsciiPixel(v.ascii,height));
            float stutterRate=ShaderTunerFilters.StutterRate(v.stutter),scanPeriod=ShaderTunerFilters.ScanPeriod(v.scan);
            material.SetVector(TimeValues,new Vector4(Mathf.Floor(now*stutterRate)!=Mathf.Floor((now-delta)*stutterRate)?1f:0f,
                1f-Mathf.Repeat(now/scanPeriod,1f),1f-Mathf.Repeat((now-delta)/scanPeriod,1f),v.motionOnly));
            material.SetVector(Keeps,new Vector4(ShaderTunerFilters.KeepPerFrame(.7f,delta),ShaderTunerFilters.KeepPerFrame(Mathf.Lerp(.9f,.985f,v.afterimage),delta),
                ShaderTunerFilters.KeepPerFrame(Mathf.Lerp(.2f,.7f,v.prism),delta),ShaderTunerFilters.KeepPerFrame(Mathf.Lerp(.4f,.9f,v.prism),delta)));
            material.SetFloat(AfterimageStrength,Mathf.Lerp(.4f,1.6f,v.afterimage));
            material.SetVector(Extra,new Vector4(v.ascii,v.moebius,ShaderTunerFilters.EchoKeep(v.echo,delta),ShaderTunerFilters.DatamoshRefresh(v.datamosh)));
        }
    }
}
