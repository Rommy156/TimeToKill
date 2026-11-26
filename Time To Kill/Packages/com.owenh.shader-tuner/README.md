# Shader Tuner

Full-screen look shaders for URP, plus the parts that drive them: a knob stack, a Volume component, a renderer feature and a texture runner.

## What is inside

- `Runtime/ShaderTunerFilters.shader`: the filter shader, `Hidden/OwenH/Shader Tuner Filters`, 26 passes.
- `Runtime/ShaderTunerFilters.cs`: a Volume component, `Shader Tuner/Filters`, with one amount per filter and the size maths the shader needs.
- `Runtime/ShaderTunerFeature.cs`: a URP renderer feature. It runs the chain on the finished image of game cameras, after post processing.
- `Runtime/ShaderTunerRunner.cs`: a component that runs the same chain over any texture, with no camera and no renderer feature needed.
- `Runtime/ShaderTunerZone.cs`: a Volume component that paints a stack onto cameras as they enter its collider.
- `Runtime/ShaderTunerStack.cs` and `ShaderTunerKnobs.cs`: saved knob positions as an asset, with rotary knob amounts from 0 to 10.
- `Runtime/ShaderTunerChain.cs` and `ShaderTunerValues.cs`: the filter order and the uniforms, shared by the camera path and the texture path, so both give the same look. `ShaderTunerChain.SetProperties` owns the uniform layout, including the values each filter derives from its amount.
- `Runtime/ShaderTunerGenerated.g.cs` and `Editor/ShaderTunerEditor.g.cs`: generated. Pass indices, the running order, value fields, volume parameters, knobs, inspector sections and the zone's writes all come from the `@filter` lines in the shader.
- `Editor/ShaderTunerSync.cs`: reads those declarations and writes the generated files. It also runs by itself when the shader is reimported.
- `Runtime/ShaderTunerCustomFilters.cs` and `Editor/ShaderTunerFolder.cs`: the folder of your own filters, described below.
- `Samples~/Filters/ShaderTunerCustomExample.shader`: the example copied into `Assets/Shaders` the first time the package loads.
- `Runtime/ShaderTunerHistory.cs`: per-camera frame pairs for the filters that read their own last result.
- `Editor/`: the rotary knob control, the grouped inspector sections, the stack, runner and zone inspectors, and a setup button.

The filters are Pixelate, Smooth, Game Boy, VHS, CRT, Kaleidoscope, Acid, Thermal, Knit, Impasto, Newsprint, Ink, 1-Bit, Melt, Riso, ASCII, Moebius, Echo, Datamosh, Stutter, Scan, Prism, Motion Only and Afterimage.

## Adding a built-in filter

The shader is the source of truth. Write the pass, put one declaration line above it, then save:

```hlsl
// @filter order=25 id=posterize label="Posterize" section="Retro" pass="Shader Tuner Posterize" amount=_FilterWild.w curve=response tip="Color reduced to a few flat steps per channel."
Pass
{
    Name "Shader Tuner Posterize"
    ...
}
```

| Field | Meaning |
|---|---|
| `order` | Position in the running order, lowest first. Unique. |
| `id` | lowerCamelCase name. Becomes the value field, the volume parameter, the knob and the zone line. |
| `label`, `section`, `tip` | Inspector heading, its group, and the tooltip used on the knob and on the volume parameter. |
| `pass` | The `Name` of the pass, which is how the index is found. No index is written by hand. |
| `amount` | Optional uniform component to receive the amount, like `_FilterPrint.x`. Components of the same vector are checked for clashes. Leave it out when the pass reads only derived values. |
| `curve` | `response` for the usual gentle-then-committed knob, `linear` for amounts where the first half of travel should already show. |
| `kind` | `image`, `feedback` (reads its own last frame) or `compared` (keeps a running average). |
| `history` | For feedback and compared only: the uniform that holds the previous frame, like `_FilterEchoHistory`. |
| `historyType` | Optional class name for that history, when it does not follow `Shader<Id>History`. |
| `store` | For compared only: the pass that stores the running average. |
| `camera` | `depthNormals` or `motion` when the pass samples those camera buffers, which asks URP for them and keeps them alive for the pass. |

Saving the shader runs the sync. It rewrites both generated files and reports problems in the console: a duplicated id or slot, a pass name the shader does not have, a pass with no declaration, or an unknown field. **Tools > Shader Tuner > Sync Filter Declarations** runs it by hand.

Two things stay hand-written. The HLSL itself, and the uniform write in `ShaderTunerChain.SetProperties` when the filter needs a slot the chain does not already write, which is one line next to the others.

## Adding your own shader

The package creates `Assets/Shaders` when it loads, with one example filter in it. Any shader dropped into that folder is picked up, and runs after the built-in chain as its own material.

The contract is small. A shader in the folder is a filter when it has an `_Amount` property and a pass named `Filter`:

```hlsl
Shader "Shader Tuner/Filters/Posterize"
{
    Properties { _Amount ("Amount", Range(0, 1)) = 0 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" }
        ZWrite Off ZTest Always Cull Off
        Pass
        {
            Name "Filter"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            float _Amount;
            float4 _FilterGrid;   // y: width in pixels, z: height in pixels.
            float _FilterClock;   // Unscaled seconds.

            float4 Frag(Varyings input):SV_Target
            {
                float3 color=SAMPLE_TEXTURE2D_X_LOD(_BlitTexture,sampler_LinearClamp,input.texcoord,0).rgb;
                float steps=lerp(64.,4.,saturate(_Amount));
                return float4(floor(color*steps+.5)/steps,1);
            }
            ENDHLSL
        }
    }
}
```

Each filter also takes one of twelve volume slots. The volume component shows a row named after the filter, and while that row is ticked its amount wins over the one in the list, so a scene can turn a custom filter up or down without baking it into the asset. The list amount stays the default everywhere else.

The renderer feature's inspector lists every filter in the folder with an amount slider, so the list is tuned from the renderer as well as from `Assets/Shaders/ShaderTunerCustomFilters.asset`.

Those four uniforms are what a custom filter receives: `_Amount`, `_FilterGrid`, `_FilterClock` and the incoming image as `_BlitTexture`. Shaders that do not follow the contract are skipped with a console message naming them.

**Tools > Shader Tuner > Rescan Custom Filter Folder** rescans by hand; adding, changing or removing a shader in the folder also rescans on its own. The scan writes `Assets/Shaders/ShaderTunerCustomFilters.asset`, which holds each filter's slider and which the renderer feature points at. Amounts live in that asset rather than in a volume profile, so custom filters do not blend with volumes the way the built-ins do. If the folder is deleted it comes back, with the example, on the next script reload.

## Setup

1. Install the package: Package Manager, **Install package from tarball**, or add it to `Packages/manifest.json` as a `file:` dependency.
2. Run **Tools > Shader Tuner > Set Up (URP)**. It does the whole job: adds **Shader Tuner Filters** to every URP renderer that lacks it, reuses the open scene's global Volume or creates one, puts the **Shader Tuner Filters** override on that volume's profile, and sets **Pixelate** to 0.6 so the first frame already shows the effect. It logs what it changed, leaves existing amounts alone, and the scene changes can be undone.
3. Adjust the amounts on the volume from there, and zero turns a filter off. For a texture instead of a camera, put **Shader Runner** on a GameObject, give it a source texture and a stack, and read the result from `Output` or from the Render Texture you assign.

The feature does nothing while every amount is zero, and it only asks for depth, normals or motion vectors while a filter that reads them is on.

## Filters that need a camera

Moebius needs depth and normals. Datamosh needs motion vectors. The texture runner skips both and lists them in its inspector. To use them on a texture, render a camera with them enabled to a Render Texture.

## Notes

- Shader name is namespaced under `Hidden/OwenH/`, so it cannot collide with another package's shader.
- Unity 6000.0 or newer, URP 17.0.0 or newer. No Cinemachine dependency.
- Tested on Unity 6000.0.85f2 with URP 17.0.4 and on Unity 6000.6.4f1 with URP 17.6.0, with matching output on both.
- The camera path builds its own raster pass instead of using the blit shortcut, because the shortcut only hands back a builder from URP 17.1. That pass declares the camera depth, normals and motion textures it reads.
- The package's C# lives in the `OwenH.ShaderTuning` namespace, and its editor tools in `OwenH.ShaderTuning.EditorTools`.
