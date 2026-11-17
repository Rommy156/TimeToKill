using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace OwenH.ShaderTuning.EditorTools
{
    /// <summary>
    /// Reads the "@filter" declarations above each pass in ShaderTunerFilters.shader and regenerates the
    /// plumbing that would otherwise be hand-edited in six files: pass indices, chain steps, value fields,
    /// volume parameters, knobs, inspector sections and the zone's parameter writes.
    /// </summary>
    public static class ShaderTunerSync
    {
        const string ShaderFile="Packages/com.owenh.shader-tuner/Runtime/ShaderTunerFilters.shader";
        const string RuntimeOutput="Packages/com.owenh.shader-tuner/Runtime/ShaderTunerGenerated.g.cs";
        const string EditorOutput="Packages/com.owenh.shader-tuner/Editor/ShaderTunerEditor.g.cs";
        const string Marker="// @filter";

        sealed class Filter
        {
            public int order;
            public string id,label,section,pass,store,amount,curve="response",kind="image",history,historyType,camera,tip;
            public int passIndex,storeIndex=-1;
        }

        [MenuItem("Tools/Shader Tuner/Sync Filter Declarations")]
        static void SyncFromMenu()
        {
            // Logs rather than a dialog, so the menu item can also be run from a script or a command line.
            string error=Sync();
            if(error==null)Debug.Log("Shader Tuner: filter declarations synced.");
            else Debug.LogError("Shader Tuner sync failed: "+error);
        }

        /// <summary>Regenerates the plumbing from the shader, or returns the reason it could not.</summary>
        public static string Sync()
        {
            string projectRoot=Directory.GetParent(Application.dataPath)!.FullName;
            string shaderPath=Path.Combine(projectRoot,ShaderFile);
            if(!File.Exists(shaderPath))return "Shader not found at "+ShaderFile;

            string text=File.ReadAllText(shaderPath);
            var filters=new List<Filter>();
            string error=Parse(text,filters);
            if(error!=null)return error;

            string runtime=BuildRuntime(filters);
            string editor=BuildEditor(filters);
            WriteIfChanged(Path.Combine(projectRoot,RuntimeOutput),runtime);
            WriteIfChanged(Path.Combine(projectRoot,EditorOutput),editor);
            return null;
        }

        static void WriteIfChanged(string path,string content)
        {
            if(File.Exists(path)&&File.ReadAllText(path)==content)return;
            File.WriteAllText(path,content);
            AssetDatabase.ImportAsset(path);
        }

        /// <summary>Reads the declarations and pairs each with the index of its pass in the shader.</summary>
        static string Parse(string text,List<Filter> filters)
        {
            var passNames=new List<string>();
            foreach(Match pass in Regex.Matches(text,"(?m)^\\s*Name\\s+\"(?<name>[^\"]+)\""))passNames.Add(pass.Groups["name"].Value);

            foreach(Match line in Regex.Matches(text,"(?m)^\\s*"+Regex.Escape(Marker)+"\\s+(?<rest>.+)$"))
            {
                var filter=new Filter();
                foreach(Match field in Regex.Matches(line.Groups["rest"].Value,"(?<key>\\w+)=(?:\"(?<q>[^\"]*)\"|'(?<s>[^']*)'|(?<v>[^\\s]+))"))
                {
                    string key=field.Groups["key"].Value,value=field.Groups["q"].Success?field.Groups["q"].Value:field.Groups["s"].Success?field.Groups["s"].Value:field.Groups["v"].Value;
                    switch(key)
                    {
                        case "order": if(!int.TryParse(value,out filter.order))return "order= on "+filter.id+" is not a number"; break;
                        case "id": filter.id=value; break;
                        case "label": filter.label=value; break;
                        case "section": filter.section=value; break;
                        case "pass": filter.pass=value; break;
                        case "store": filter.store=value; break;
                        case "amount": filter.amount=value; break;
                        case "curve": filter.curve=value; break;
                        case "kind": filter.kind=value; break;
                        case "history": filter.history=value; break;
                        case "historyType": filter.historyType=value; break;
                        case "camera": filter.camera=value; break;
                        case "tip": filter.tip=value; break;
                        default: return "Unknown field '"+key+"' in a @filter declaration";
                    }
                }
                if(string.IsNullOrEmpty(filter.id))return "A @filter declaration has no id";
                if(!Regex.IsMatch(filter.id,"^[a-z][A-Za-z0-9]*$"))return "id '"+filter.id+"' must be lowerCamelCase";
                if(string.IsNullOrEmpty(filter.pass))return "id '"+filter.id+"' has no pass";
                if(!filter.kind.Equals("image")&&!filter.kind.Equals("feedback")&&!filter.kind.Equals("compared"))
                    return "id '"+filter.id+"' has kind '"+filter.kind+"', expected image, feedback or compared";
                if(filter.kind!="image"&&(string.IsNullOrEmpty(filter.history)||!filter.history.StartsWith("_Filter")))
                    return "id '"+filter.id+"' needs history=_Filter<Name>History for kind "+filter.kind;
                if(filter.label==null)filter.label=Pascal(filter.id);
                if(filter.section==null)filter.section="Filters";
                if(filter.tip==null)filter.tip=filter.label;
                if(filter.kind!="image"&&filter.historyType==null)filter.historyType="Shader"+Pascal(filter.id)+"History";
                filter.passIndex=passNames.IndexOf(filter.pass);
                if(filter.passIndex<0)return "id '"+filter.id+"' names pass '"+filter.pass+"', which the shader does not have";
                if(filter.store!=null)
                {
                    filter.storeIndex=passNames.IndexOf(filter.store);
                    if(filter.storeIndex<0)return "id '"+filter.id+"' names store pass '"+filter.store+"', which the shader does not have";
                }
                filters.Add(filter);
            }

            if(filters.Count==0)return "No "+Marker+" declarations found in "+ShaderFile;
            var duplicates=filters.GroupBy(f=>f.id).Where(g=>g.Count()>1).Select(g=>g.Key).ToArray();
            if(duplicates.Length>0)return "These ids are declared twice: "+string.Join(", ",duplicates);
            var orders=filters.GroupBy(f=>f.order).Where(g=>g.Count()>1).Select(g=>g.Key).ToArray();
            if(orders.Length>0)return "These order= values are used twice: "+string.Join(", ",orders);
            var slots=filters.Where(f=>f.amount!=null).GroupBy(f=>f.amount).Where(g=>g.Count()>1).Select(g=>g.Key).ToArray();
            if(slots.Length>0)return "These amount= slots are claimed twice: "+string.Join(", ",slots);
            var claimed=filters.SelectMany(f=>new[]{f.pass,f.store}).Where(p=>p!=null).Distinct().ToArray();
            var unclaimed=passNames.Where(p=>p.StartsWith("Shader Tuner ")&&!claimed.Contains(p)).ToArray();
            if(unclaimed.Length>0)return "These passes have no @filter declaration: "+string.Join(", ",unclaimed);
            return null;
        }

        static string Pascal(string id)=>id.Substring(0,1).ToUpperInvariant()+id.Substring(1);

        static string HistoryProperty(Filter f)
        {
            // _FilterStutterHistory names the uniform, and the C# property cache is called StutterHistory.
            string name=f.history.Substring("_Filter".Length);
            return name.EndsWith("History")?name:name+"History";
        }

        static string BuildRuntime(List<Filter> filters)
        {
            var byOrder=filters.OrderBy(f=>f.order).ToArray();
            var text=new StringBuilder();
            text.Append("// <auto-generated>\n// Written by Tools > Shader Tuner > Sync Filter Declarations from the @filter lines in\n// ShaderTunerFilters.shader. Edit the declarations, not this file.\n// </auto-generated>\n");
            text.Append("using UnityEngine;\nusing UnityEngine.Rendering;\n\n");
            text.Append("namespace OwenH.ShaderTuning\n{\n");

            // Pass indices and the running order.
            text.Append("    public static partial class ShaderTunerChain\n    {\n");
            text.Append("        public const int "+string.Join(", ",filters.OrderBy(f=>f.passIndex).Select(f=>Pascal(f.id)+"Pass="+f.passIndex))+";\n");
            var stores=filters.Where(f=>f.storeIndex>=0).OrderBy(f=>f.storeIndex).ToArray();
            if(stores.Length>0)text.Append("        public const int "+string.Join(", ",stores.Select(f=>Pascal(f.id)+"StorePass="+f.storeIndex))+";\n");
            text.Append("\n        public static readonly Step[] Steps=\n        {\n");
            foreach(var f in byOrder)
            {
                string camera=f.camera=="motion"?",true":f.camera=="depthNormals"?",true":"";
                switch(f.kind)
                {
                    case "image":
                        text.Append("            Image(\""+f.label+"\","+Pascal(f.id)+"Pass,v=>v."+f.id+camera+"),\n");
                        break;
                    case "feedback":
                        text.Append("            Feedback<"+f.historyType+">(\""+f.label+"\","+Pascal(f.id)+"Pass,"+HistoryProperty(f)+",v=>v."+f.id+camera+"),\n");
                        break;
                    default:
                        text.Append("            Compared<"+f.historyType+">(\""+f.label+"\","+Pascal(f.id)+"StorePass,"+Pascal(f.id)+"Pass,"+HistoryProperty(f)+",v=>v."+f.id+"),\n");
                        break;
                }
            }
            text.Append("        };\n    }\n\n");

            // One amount per filter.
            text.Append("    public partial struct ShaderTunerValues\n    {\n");
            text.Append("        public float "+string.Join(",",filters.Select(f=>f.id))+";\n\n");
            text.Append("        public static ShaderTunerValues From(ShaderTunerFilters f)=>new ShaderTunerValues\n        {\n");
            text.Append("            "+string.Join(",",filters.Select(f=>f.id+"=f."+f.id+".value"))+"\n        };\n");
            text.Append("        public static ShaderTunerValues From(ShaderTunerKnobs k)=>new ShaderTunerValues\n        {\n");
            text.Append("            "+string.Join(",",filters.Select(f=>f.id+"=k."+Pascal(f.id)))+"\n        };\n    }\n\n");

            // Volume parameters.
            text.Append("    public sealed partial class ShaderTunerFilters\n    {\n");
            foreach(var f in filters)
                text.Append("        [Tooltip(\""+Escape(f.tip)+"\")]\n        public ClampedFloatParameter "+f.id+"=new ClampedFloatParameter(0f,0f,1f);\n");
            text.Append("\n        public bool AnyActive=>"+string.Join("||",filters.Select(f=>f.id+".value>0f"))+";\n");
            text.Append("        public bool NeedsNormalsAndDepth=>"+Needs(filters,"depthNormals")+";\n");
            text.Append("        public bool NeedsMotion=>"+Needs(filters,"motion")+";\n    }\n\n");

            // Knobs.
            text.Append("    public sealed partial class ShaderTunerKnobs\n    {\n");
            foreach(var f in filters)
                text.Append("        [Range(0,10), Tooltip(\""+Escape(f.tip)+"\")] public float "+f.id+";\n");
            foreach(var f in filters)
                text.Append("\n        public float "+Pascal(f.id)+"=>"+(f.curve=="linear"?"Mathf.Clamp01("+f.id+"/Max)":"Response("+f.id+")")+";");
            text.Append("\n\n        public bool UsesFilters=>"+string.Join("||",filters.Select(f=>f.id+"!=0"))+";\n");
            text.Append("        public void CopyFrom(ShaderTunerKnobs other)\n        {\n            "+string.Join("",filters.Select(f=>f.id+"=other."+f.id+";"))+"\n        }\n");
            text.Append("        public bool Matches(ShaderTunerKnobs other)=>other!=null&&"+string.Join("&&",filters.Select(f=>f.id+"==other."+f.id))+";\n");
            text.Append("        public void Sanitize()\n        {\n            "+string.Join("",filters.Select(f=>f.id+"=Knob("+f.id+");"))+"\n        }\n    }\n\n");

            // Zone writes.
            text.Append("    public sealed partial class ShaderTunerZone\n    {\n");
            text.Append("        void Apply(ShaderTunerKnobs k)\n        {\n            filters.active=true;\n");
            text.Append("            "+string.Join("",filters.Select(f=>"Set(filters."+f.id+",k?."+Pascal(f.id)+"??0f);"))+"\n        }\n    }\n");
            text.Append("}\n");
            return text.ToString();
        }

        static string Needs(List<Filter> filters,string camera)
        {
            var ids=filters.Where(f=>f.camera==camera).Select(f=>f.id+".value>0f").ToArray();
            return ids.Length==0?"false":string.Join("||",ids);
        }

        static string BuildEditor(List<Filter> filters)
        {
            var text=new StringBuilder();
            text.Append("// <auto-generated>\n// Written by Tools > Shader Tuner > Sync Filter Declarations from the @filter lines in\n// ShaderTunerFilters.shader. Edit the declarations, not this file.\n// </auto-generated>\n");
            text.Append("using UnityEngine.UIElements;\n\nnamespace OwenH.ShaderTuning.EditorTools\n{\n");
            text.Append("    public sealed partial class ShaderKnobSections\n    {\n");
            text.Append("        /// <summary>Adds a section per group, with each filter's knob inside it.</summary>\n");
            text.Append("        public void AddFilterSections(VisualElement parent)\n        {\n");
            foreach(var group in filters.GroupBy(f=>f.section))
            {
                string field=Variable(group.Key);
                text.Append("            var "+field+"=Section(\""+group.Key+"\",parent,true);\n");
                text.Append("            "+string.Join("",group.OrderBy(f=>f.order).Select(f=>"Knob(\""+f.id+"\",\""+f.label+"\","+field+");"))+"\n");
            }
            text.Append("        }\n    }\n}\n");
            return text.ToString();
        }

        static string Variable(string section)
        {
            // "Print and Paint" becomes printAndPaint, so the generated locals read like ordinary code.
            var words=Regex.Matches(section,"[A-Za-z0-9]+").Select(m=>m.Value).ToArray();
            if(words.Length==0)return "section";
            var builder=new StringBuilder(words[0].ToLowerInvariant());
            foreach(string word in words.Skip(1))builder.Append(char.ToUpperInvariant(word[0])).Append(word.Substring(1));
            return builder.ToString();
        }

        static string Escape(string value)=>value.Replace("\\","\\\\").Replace("\"","\\\"");
    }

    /// <summary>Regenerates the plumbing whenever the shader is reimported with changed declarations.</summary>
    sealed class ShaderTunerSyncWatcher : AssetPostprocessor
    {
        static void OnPostprocessAllAssets(string[] imported,string[] deleted,string[] moved,string[] movedFrom)
        {
            if(!imported.Any(path=>path.EndsWith("ShaderTunerFilters.shader")))return;
            // Deferred: the generated files cannot be written and reimported while the asset pipeline is running.
            EditorApplication.delayCall+=()=>
            {
                string error=ShaderTunerSync.Sync();
                if(error!=null)Debug.LogError("Shader Tuner sync failed: "+error);
            };
        }
    }
}
