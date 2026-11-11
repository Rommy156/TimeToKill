using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using OwenH.ShaderTuning;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace OwenH.ShaderTuning.EditorTools
{
    /// <summary>Builds collapsible knob sections bound to a ShaderTunerKnobs field, so every inspector that shows knobs lays them out the same way.</summary>
    public sealed partial class ShaderKnobSections
    {
        readonly SerializedObject serializedObject;
        readonly string field;
        readonly List<(Foldout section,string label)> sections=new List<(Foldout,string)>();

        public ShaderKnobSections(SerializedObject serializedObject,string field,VisualElement root)
        {
            this.serializedObject=serializedObject;this.field=field;
            // A closed section would otherwise hide that its knobs are still changing the picture.
            root.schedule.Execute(()=>
            {
                foreach(var(section,label)in sections)
                {
                    int on=section.Query<ShaderKnob>().ToList().Count(k=>k.value!=0f);
                    section.text=on>0?label+"  ("+on+" on)":label;
                }
            }).Every(500);
        }
        public Foldout Section(string label,VisualElement parent,bool open,bool holdsKnobs=true,string tip=null)
        {
            var section=new Foldout{text=label,value=open,viewDataKey="ShaderTuner."+field+"."+label,tooltip=tip};
            if(holdsKnobs){section.contentContainer.style.flexDirection=FlexDirection.Row;section.contentContainer.style.flexWrap=Wrap.Wrap;}
            parent.Add(section);sections.Add((section,label));return section;
        }
        public void Knob(string property,string label,VisualElement parent,float low=0f)
        {
            var knob=new ShaderKnob(label,low,ShaderTunerKnobs.Max){tooltip=typeof(ShaderTunerKnobs).GetField(property).GetCustomAttribute<UnityEngine.TooltipAttribute>()?.tooltip};
            knob.BindProperty(serializedObject.FindProperty(field+"."+property));parent.Add(knob);
        }
    }
}
