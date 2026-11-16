using UnityEngine;
using UnityEngine.UIElements;

namespace OwenH.ShaderTuning.EditorTools
{
    /// <summary>Rotary knob. Drag up or down (Shift for fine control); double-click to reset.</summary>
    public sealed class ShaderKnob : BindableElement,INotifyValueChanged<float>
    {
        const float Start=135f,Sweep=270f;
        static readonly Color Accent = new Color(93f / 255f, 226f / 255f, 231f / 255f), Track = new Color(0f, 0f, 0f, .35f);
        readonly float min,max,reset;
        readonly VisualElement dial;
        readonly Label readout;
        float current,dragStart,dragValue;
        bool dragging;

        public float value
        {
            get=>current;
            set
            {
                if(current==value)return;
                if(panel==null){SetValueWithoutNotify(value);return;}
                using var change=ChangeEvent<float>.GetPooled(current,value);
                change.target=this;SetValueWithoutNotify(value);SendEvent(change);
            }
        }

        public ShaderKnob(string label,float min,float max,float reset=0f)
        {
            this.min=min;this.max=max;this.reset=reset;
            style.flexDirection=FlexDirection.Column;style.alignItems=Align.Center;style.width=72;style.flexShrink=0;style.marginRight=6;
            dial=new VisualElement{style={width=48,height=48,flexShrink=0}};
            Add(dial);
            dial.generateVisualContent+=Draw;
            readout=new Label{pickingMode=PickingMode.Ignore,style={position=Position.Absolute,left=0,right=0,top=16,
                unityTextAlign=TextAnchor.MiddleCenter,fontSize=10}};
            dial.Add(readout);
            Add(new Label(label){pickingMode=PickingMode.Ignore,style={unityTextAlign=TextAnchor.MiddleCenter}});
            dial.RegisterCallback<PointerDownEvent>(e=>
            {
                if(e.button!=0)return;
                if(e.clickCount==2)value=reset;
                else{dragging=true;dragStart=e.position.y;dragValue=value;dial.CapturePointer(e.pointerId);}
                e.StopPropagation();
            });
            dial.RegisterCallback<PointerMoveEvent>(e=>
            {
                if(!dragging||!dial.HasPointerCapture(e.pointerId))return;
                float travel=(dragStart-e.position.y)/(e.shiftKey?600f:150f)*(max-min);
                value=Mathf.Clamp(Mathf.Round((dragValue+travel)*10f)/10f,min,max);
            });
            dial.RegisterCallback<PointerUpEvent>(e=>{if(!dragging)return;dragging=false;dial.ReleasePointer(e.pointerId);});
            dial.RegisterCallback<PointerCaptureOutEvent>(_=>dragging=false);
            SetValueWithoutNotify(reset);
        }

        public void SetValueWithoutNotify(float newValue)
        {
            current=newValue;
            readout.text=min<0&&newValue>0?"+"+newValue.ToString("0.#"):newValue.ToString("0.#");
            dial.MarkDirtyRepaint();
        }

        float AngleOf(float v)=>Start+Sweep*Mathf.InverseLerp(min,max,v);

        void Draw(MeshGenerationContext context)
        {
            var rect=dial.contentRect;var center=rect.center;float radius=Mathf.Min(rect.width,rect.height)*.5f-4f;
            var painter=context.painter2D;painter.lineCap=LineCap.Round;painter.lineWidth=5f;
            painter.strokeColor=Track;painter.BeginPath();painter.Arc(center,radius,Angle.Degrees(Start),Angle.Degrees(Start+Sweep));painter.Stroke();
            // Bipolar knobs fill from the top center; unipolar knobs fill from the left stop.
            float from=AngleOf(min<0?0f:min),to=AngleOf(value);
            var accent=enabledInHierarchy?Accent:Color.gray;
            if(Mathf.Abs(to-from)>.5f)
            {
                painter.strokeColor=accent;painter.BeginPath();
                painter.Arc(center,radius,Angle.Degrees(Mathf.Min(from,to)),Angle.Degrees(Mathf.Max(from,to)));painter.Stroke();
            }
            float a=to*Mathf.Deg2Rad;var direction=new Vector2(Mathf.Cos(a),Mathf.Sin(a));
            painter.lineWidth=2.5f;painter.strokeColor=accent;
            painter.BeginPath();painter.MoveTo(center+direction*(radius*.55f));painter.LineTo(center+direction*(radius-1f));painter.Stroke();
        }
    }
}
