using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace OwenH.ShaderTuning
{
    /// <summary>
    /// Filters added by dropping shaders into the scanned folder. Each entry runs after the built-in chain as its
    /// own material, with an amount stored here rather than in a volume profile.
    /// </summary>
    [CreateAssetMenu(menuName="Shader Tuner/Custom Filters",fileName="Shader Tuner Custom Filters")]
    public sealed class ShaderTunerCustomFilters : ScriptableObject
    {
        [Serializable]
        public sealed class Entry
        {
            public string label;
            public Shader shader;
            [Range(0f,1f)] public float amount;
            /// <summary>Volume slot 1 to 12 that can override the amount. Zero when the list is full.</summary>
            public int slot;
        }

        /// <summary>How many filters can take a volume slot.</summary>
        public const int Slots=12;

        public Entry[] filters=new Entry[0];

        /// <summary>Entries that name a shader and have a visible amount.</summary>
        public IEnumerable<Entry> Active
        {
            get
            {
                foreach(var entry in filters??Array.Empty<Entry>())
                    if(entry!=null&&entry.shader&&entry.amount>0f)yield return entry;
            }
        }

        static readonly int AmountId=Shader.PropertyToID("_Amount"),GridId=Shader.PropertyToID("_FilterGrid"),ClockId=Shader.PropertyToID("_FilterClock");

        /// <summary>The uniforms a custom filter can read: its amount, the screen size and unscaled time.</summary>
        public static void SetProperties(Material material,Entry entry,float amount,int width,int height,float time)
        {
            material.SetFloat(AmountId,amount);
            material.SetVector(GridId,new Vector4(0f,width,height,0f));
            material.SetFloat(ClockId,time);
        }
    }
}
