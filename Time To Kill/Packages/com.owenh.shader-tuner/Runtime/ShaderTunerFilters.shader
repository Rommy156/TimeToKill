Shader "Hidden/OwenH/Shader Tuner Filters"
{
    SubShader
    {
        // Skipped without URP, so the package still imports cleanly in projects that do not use it.
        PackageRequirements{"com.unity.render-pipelines.universal":"17.0.0"}
        Tags{"RenderPipeline"="UniversalPipeline"}
        ZWrite Off ZTest Always Cull Off Blend Off

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
        #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

        float4 _FilterGrid;    // x: pixelate block in pixels; yz: target size in pixels; w: Game Boy pixel in screen pixels.
        float4 _FilterAmounts; // x: smooth radius in pixels; y: Game Boy amount; z: VHS amount; w: CRT amount.
        float _FilterClock;    // Unscaled seconds.
        float4 _FilterWild;    // x: kaleidoscope segments; y: acid amount; z: thermal amount.
        float4 _FilterTactile; // x: knit stitch in pixels; y: impasto amount; z: newsprint amount; w: newsprint dot spacing in pixels.
        float4 _FilterPrint;   // x: ink amount; y: 1-bit amount; z: melt amount; w: riso amount.
        float4 _FilterSizes;   // x: 1-bit dot in pixels; y: melt column in pixels; z: riso dot spacing in pixels.
        float2 _FilterTurn;    // Camera yaw and pitch in pixels, so a dither pattern can turn with the view.
        float4 _FilterExtra;   // x: ascii amount; y: moebius amount; z: echo keep per frame; w: datamosh chance a block refreshes per frame.
        float _FilterAsciiPixel; // Size in screen pixels of one pixel of an ASCII glyph.
        float4 _FilterTime;    // x: 1 when Stutter takes a new picture this frame; y: scan row now; z: scan row last frame; w: motion amount.
        float4 _FilterKeeps;   // Share of the past kept per frame. x: motion; y: afterimage; z: prism green; w: prism blue.
        float _FilterAfterimage; // Afterimage strength.

        #define READ_POINT(uv) SAMPLE_TEXTURE2D_X_LOD(_BlitTexture,sampler_PointClamp,(uv),0)
        #define READ_LINEAR(uv) SAMPLE_TEXTURE2D_X_LOD(_BlitTexture,sampler_LinearClamp,(uv),0)

        // Color steps and video signals are defined on display values, not linear light.
        float3 ToDisplay(float3 color)
        {
            color=saturate(color);
            #ifdef UNITY_COLORSPACE_GAMMA
            return color;
            #else
            return LinearToSRGB(color);
            #endif
        }
        float3 FromDisplay(float3 color)
        {
            color=saturate(color);
            #ifdef UNITY_COLORSPACE_GAMMA
            return color;
            #else
            return SRGBToLinear(color);
            #endif
        }
        // Hoskins' sine-free hash stays even across GPUs.
        float Hash(float2 p)
        {
            float3 h=frac(p.xyx*.1031);
            h+=dot(h,h.yzx+33.33);
            return frac((h.x+h.y)*h.z);
        }
        float Smooth2D(float2 p)
        {
            float2 cell=floor(p),fade=p-cell;fade=fade*fade*(3.-2.*fade);
            return lerp(lerp(Hash(cell),Hash(cell+float2(1.,0.)),fade.x),lerp(Hash(cell+float2(0.,1.)),Hash(cell+float2(1.,1.)),fade.x),fade.y);
        }
        static const float Bayer[16]={0,8,2,10,12,4,14,6,3,11,1,9,15,7,13,5};
        // One halftone screen: ink dots on a grid at the printer's angle, growing with how much of that ink the area needs.
        float Screen(float2 pixel,float angle,float spacing,float ink)
        {
            float s=sin(angle),c=cos(angle);
            float2 cell=frac(float2(c*pixel.x-s*pixel.y,s*pixel.x+c*pixel.y)/spacing)-.5;
            float edge=1.5/spacing;
            return 1.-smoothstep(-edge,edge,length(cell)-sqrt(saturate(ink))*.62);
        }
        ENDHLSL

        // @filter order=16 id=pixelate label="Pixelate" section="Retro" pass="Shader Tuner Pixelate" curve=linear tip="Chunky low-resolution pixels over the finished image."
        Pass
        {
            Name "Shader Tuner Pixelate"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            float4 Frag(Varyings input):SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float block=_FilterGrid.x;float2 size=_FilterGrid.yz;
                // Cells spread out from the screen center, so the grid stays symmetric at any resolution.
                float2 cell=floor((input.texcoord-.5)*size/block);
                float2 low=(cell+.25)*block/size+.5,high=(cell+.75)*block/size+.5;
                // Four samples per cell shimmer far less than one as the camera moves.
                return .25*(READ_POINT(low)+READ_POINT(float2(high.x,low.y))+READ_POINT(float2(low.x,high.y))+READ_POINT(high));
            }
            ENDHLSL
        }
        // @filter order=12 id=smooth label="Smooth" section="Print and Paint" pass="Shader Tuner Smooth" curve=linear tip="Edge-preserving smoothing that flattens surfaces into painted patches."
        Pass
        {
            Name "Shader Tuner Smooth"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            // Kuwahara filter: the average of whichever corner around the pixel varies least, so regions crossing an edge lose and edges stay sharp.
            float4 Frag(Varyings input):SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float2 spacing=_FilterAmounts.x/3./_FilterGrid.yz;
                float best=1e10;float3 result=0;
                for(int corner=0;corner<4;corner++)
                {
                    float2 direction=float2((corner&1)!=0?1.:-1.,(corner&2)!=0?1.:-1.)*spacing;
                    float3 total=0,squares=0;
                    for(int y=0;y<4;y++)for(int x=0;x<4;x++)
                    {
                        float3 color=READ_LINEAR(input.texcoord+direction*float2(x,y)).rgb;
                        total+=color;squares+=color*color;
                    }
                    total/=16.;squares/=16.;
                    float3 variance=squares-total*total;
                    float spread=variance.r+variance.g+variance.b;
                    if(spread<best){best=spread;result=total;}
                }
                return float4(result,1);
            }
            ENDHLSL
        }
        // @filter order=18 id=gameBoy label="Game Boy" section="Retro" pass="Shader Tuner Game Boy" amount=_FilterAmounts.y curve=linear tip="A handheld LCD: big pixels in four shades of olive green. The pixels grow up the knob."
        Pass
        {
            Name "Shader Tuner Game Boy"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            // A handheld LCD: big whole pixels in four shades of olive green, each with a faint gap around it.
            float4 Frag(Varyings input):SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float amount=_FilterAmounts.y,block=_FilterGrid.w;float2 size=_FilterGrid.yz;
                float2 p=(input.texcoord-.5)*size/block,cell=floor(p),q=frac(p)-.5;
                float2 center=(cell+.5)*block/size+.5,spread=.25*block/size;
                float3 color=ToDisplay(.25*(READ_LINEAR(center-spread).rgb+READ_LINEAR(center+spread).rgb+READ_LINEAR(center+spread*float2(1.,-1.)).rgb+READ_LINEAR(center+spread*float2(-1.,1.)).rgb));
                // Stretched, so a dim room still reaches all four shades.
                float tone=smoothstep(.12,.62,sqrt(dot(color,float3(.299,.587,.114))));
                float shade=min(3.,floor(tone*4.));
                float3 lcd=shade<1.?float3(.06,.22,.06):shade<2.?float3(.19,.38,.19):shade<3.?float3(.55,.67,.06):float3(.76,.85,.36);
                // The gap shows only when pixels are large enough to have one.
                float gap=block>=3.?smoothstep(.5-1./block,.5,max(abs(q.x),abs(q.y))):0.;
                return float4(FromDisplay(lerp(color,lcd*(1.-.14*gap),saturate(amount*4.))),1);
            }
            ENDHLSL
        }
        // @filter order=23 id=vhs label="VHS" section="Retro" pass="Shader Tuner VHS" amount=_FilterAmounts.z curve=response tip="Worn videotape: soft detail, smeared color and streaky hiss, with tracking damage higher up the knob."
        Pass
        {
            Name "Shader Tuner VHS"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            float Luma(float3 color){return dot(color,float3(.299,.587,.114));}

            // Noise that runs along the scanline: tape noise smears sideways, so it reads as streaks, never as square grain.
            float Streak(float2 p,float frame)
            {
                float left=floor(p.x),fade=p.x-left;fade=fade*fade*(3.-2.*fade);
                return lerp(Hash(float2(left,p.y+frame*17.)),Hash(float2(left+1.,p.y+frame*17.)),fade)-.5;
            }

            // Tape loses detail first and gets damaged second. Brightness (Y) keeps about 240 lines, color (IQ) about 40, measured per picture height.
            float4 Frag(Varyings input):SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float amount=_FilterAmounts.z,time=_FilterClock;
                float2 uv=input.texcoord;
                float aspect=_FilterGrid.z/_FilterGrid.y,tapeLine=1./240.;
                float scanLine=floor(uv.y/tapeLine),frame=floor(time*30.);
                // Damage stays out of the lower half of the knob, which only softens the picture.
                float damage=saturate((amount-.25)/.75);

                // Time-base error: lines drift sideways together, with a slow wander rather than per-line jitter.
                float drift=(sin(uv.y*7.+time*.9)*.0007+sin(uv.y*23.-time*1.7)*.0004+Streak(float2(uv.y*40.,0.),frame)*.0006)*amount;
                // Mistracking comes and goes: a band of snow passes through for a few seconds, then the picture settles.
                float visit=frac(time/23.);
                float bandStrength=smoothstep(0.,.02,visit)*(1.-smoothstep(.1,.13,visit))*damage;
                float bandDistance=abs(uv.y-frac(.15+visit*7.));bandDistance=min(bandDistance,1.-bandDistance);
                float band=(1.-smoothstep(.005,.035,bandDistance))*bandStrength;
                // The heads switch just above the bottom edge, bending the last few lines sideways.
                float head=(1.-smoothstep(0.,6.*tapeLine,uv.y))*damage;
                uv.x+=drift+band*Streak(float2(scanLine*.5,0.),frame)*.03+head*head*(.012+.006*sin(uv.y*190.+time*11.));

                float2 lumaStep=float2(.5*tapeLine*aspect,0)*amount;
                float lineBlend=.5*tapeLine*amount,luma=0;
                for(int tap=-2;tap<=2;tap++)
                {
                    float2 at=uv+lumaStep*tap;at.y+=(tap&1)!=0?lineBlend:-lineBlend;
                    luma+=Luma(ToDisplay(READ_LINEAR(at).rgb))*(tap==0?.375:(tap==-1||tap==1)?.25:.0625);
                }
                // Color is laid down on half as many lines, and arrives slightly late.
                float2 chromaAt=float2(uv.x-.0025*amount,lerp(uv.y,(floor(uv.y*120.)+.5)/120.,amount));
                float2 chromaStep=float2(aspect/120.,0)*amount,chroma=0;
                float wideLuma=0;
                for(int colorTap=-3;colorTap<=3;colorTap++)
                {
                    float3 color=ToDisplay(READ_LINEAR(chromaAt+chromaStep*colorTap).rgb);
                    float weight=(colorTap==0?20.:(colorTap==-1||colorTap==1)?15.:(colorTap==-2||colorTap==2)?6.:1.)/64.;
                    chroma+=weight*float2(dot(color,float3(.596,-.274,-.322)),dot(color,float3(.211,-.523,.312)));
                    wideLuma+=weight*Luma(color);
                }
                // The deck's sharpening rings around edges, the bright outline that marks old tape.
                luma+=clamp(luma-wideLuma,-.12,.12)*.45*amount;

                // Lifted blacks, rolled-off whites and tired color.
                luma=lerp(luma,.03+.9*luma,amount);
                chroma*=1.-.18*amount;
                // Darker areas show more tape hiss.
                float hiss=lerp(1.,.45,saturate(luma*2.));
                luma+=(Streak(float2(uv.x*170.,scanLine),frame)*.75+Streak(float2(uv.x*45.,scanLine),frame)*.5)*.055*amount*hiss;
                chroma+=float2(Streak(float2(uv.x*30.,floor(scanLine*.5)),frame),Streak(float2(uv.x*30.+9.,floor(scanLine*.5)),frame))*.018*amount;
                luma+=head*Streak(float2(uv.x*120.,scanLine),frame)*.16;
                // Snow in the band, and a rare dropout elsewhere.
                luma+=band*(smoothstep(.22,.42,Streak(float2(uv.x*130.,scanLine),frame))*.4-.04);
                if(Hash(float2(scanLine,frame))>1.-.0035*damage)
                    luma+=(1.-smoothstep(0.,.035,abs(uv.x-Hash(float2(scanLine,frame+7.)))))*.28;

                return float4(FromDisplay(float3(luma+.956*chroma.x+.621*chroma.y,luma-.272*chroma.x-.647*chroma.y,luma-1.106*chroma.x+1.703*chroma.y)),1);
            }
            ENDHLSL
        }
        // @filter order=24 id=crt label="CRT" section="Retro" pass="Shader Tuner CRT" amount=_FilterAmounts.w curve=response tip="Tube monitor: curved glass, scanlines and a phosphor mask."
        Pass
        {
            Name "Shader Tuner CRT"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            float4 Frag(Varyings input):SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float amount=_FilterAmounts.w;float2 size=_FilterGrid.yz;
                // Curved glass: push coordinates out by the square of the other axis, so edges bow and the image rounds off.
                float2 centered=input.texcoord*2.-1.;
                centered*=1.+centered.yx*centered.yx*float2(.09,.125)*amount;
                float2 uv=centered*.5+.5;
                float2 inside=.5-abs(uv-.5);
                float border=smoothstep(0.,.006,inside.x)*smoothstep(0.,.006,inside.y);
                float3 color=READ_LINEAR(uv).rgb;
                // Whole-pixel periods keep the scanlines and mask even, which limits moire.
                float scanPeriod=max(2.,round(size.y/270.));
                float scan=.5+.5*cos(uv.y*size.y*6.2831853/scanPeriod);
                // Bright beams bloom wider, so they fill more of the gap between lines.
                float depth=.65*amount*(1.-.6*sqrt(saturate(dot(color,float3(.299,.587,.114)))));
                color*=1.-depth*(1.-scan);
                // Aperture grille: vertical stripes of red, green and blue phosphor.
                float stripe=frac(input.texcoord.x*size.x/(3.*max(1.,round(size.y/1080.))));
                float low=1.-.3*amount,high=1.+.3*amount;
                color*=stripe<1./3.?float3(high,low,low):stripe<2./3.?float3(low,high,low):float3(low,low,high);
                // Scanlines and the mask absorb light, so a real set was driven harder.
                color*=1.+.35*amount;
                float2 tube=max(uv*(1.-uv),0.);
                color*=pow(max(16.*tube.x*tube.y,.0001),.12*amount);
                return float4(color*border,1);
            }
            ENDHLSL
        }
        // @filter order=9 id=kaleidoscope label="Kaleido" section="Wild" pass="Shader Tuner Kaleidoscope" curve=linear tip="Mirrored wedges spinning around the screen center, from one mirror up to 16 wedges."
        Pass
        {
            Name "Shader Tuner Kaleidoscope"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            // Folds the screen's angle around its center into one mirrored wedge, so every wedge shows the same slice of the scene.
            float4 Frag(Varyings input):SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float2 aspect=float2(_FilterGrid.y/_FilterGrid.z,1.);
                float2 centered=(input.texcoord-.5)*aspect;
                float wedge=6.2831853/_FilterWild.x;
                float angle=atan2(centered.y,centered.x);
                angle=abs(angle-wedge*floor(angle/wedge)-wedge*.5);
                // The slice turns and its origin wanders off-center, so a wedge crosses many surfaces instead of following one, and the pattern moves even when the camera holds still.
                angle+=_FilterClock*.12;
                float2 origin=float2(sin(_FilterClock*.31),cos(_FilterClock*.23))*.2;
                float2 folded=(float2(cos(angle),sin(angle))*length(centered)*1.25+origin)/aspect+.5;
                // Mirror past the screen edges, since clamping would streak the corners.
                folded=1.-abs(frac(folded*.5)*2.-1.);
                return float4(READ_LINEAR(folded).rgb,1);
            }
            ENDHLSL
        }
        // @filter order=10 id=acid label="Acid" section="Wild" pass="Shader Tuner Acid" amount=_FilterWild.y curve=response tip="Liquid warping, rainbow fringes and a turning color wheel."
        Pass
        {
            Name "Shader Tuner Acid"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            float4 Frag(Varyings input):SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float amount=_FilterWild.y,time=_FilterClock;
                float2 uv=input.texcoord,p=uv*float2(_FilterGrid.y/_FilterGrid.z,1.);
                // Layered sines bend the picture like liquid. Each color channel bends by a different amount, so edges split into rainbows.
                float2 flow=float2(sin(p.y*7.+time*1.1)+.5*sin(p.y*13.-p.x*5.+time*.7),cos(p.x*6.-time*.9)+.5*sin(p.x*11.+p.y*9.+time*1.3))*.022*amount;
                float3 color=ToDisplay(float3(READ_LINEAR(uv+flow*1.35).r,READ_LINEAR(uv+flow).g,READ_LINEAR(uv+flow*.65).b));
                // Brightness picks the place on a color wheel that keeps turning, so even a gray room gets contour bands of color.
                float luma=dot(color,float3(.299,.587,.114));
                float3 wheel=.5+.5*cos(6.2831853*(luma*2.5+(uv.x+uv.y)*.6+time*.17+float3(0.,.33,.67)));
                return float4(FromDisplay(lerp(color,(.25+1.5*luma)*wheel*1.6,saturate(amount*1.1))),1);
            }
            ENDHLSL
        }
        // @filter order=11 id=thermal label="Thermal" section="Wild" pass="Shader Tuner Thermal" amount=_FilterWild.z curve=response tip="Thermal camera false color. It follows brightness, because the scene holds no heat data."
        Pass
        {
            Name "Shader Tuner Thermal"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            // False color: the ironbow ramp of thermal cameras, indexed by brightness because the scene holds no heat data.
            float3 Ironbow(float heat)
            {
                heat=saturate(heat)*4.;
                if(heat<1.)return lerp(float3(.02,.01,.12),float3(.33,.02,.55),heat);
                if(heat<2.)return lerp(float3(.33,.02,.55),float3(.85,.14,.3),heat-1.);
                if(heat<3.)return lerp(float3(.85,.14,.3),float3(1.,.62,.05),heat-2.);
                return lerp(float3(1.,.62,.05),float3(1.,.98,.8),heat-3.);
            }
            float4 Frag(Varyings input):SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float amount=_FilterWild.z;float2 uv=input.texcoord,texel=1./_FilterGrid.yz;
                // Thermal sensors are coarse, so soften first, then lift the darks so dim rooms still span the ramp.
                float3 color=ToDisplay(.25*(READ_LINEAR(uv-texel*1.5).rgb+READ_LINEAR(uv+texel*1.5).rgb+READ_LINEAR(uv+texel*float2(1.5,-1.5)).rgb+READ_LINEAR(uv+texel*float2(-1.5,1.5)).rgb));
                float heat=sqrt(dot(color,float3(.299,.587,.114)));
                heat+=(Hash(floor(uv*_FilterGrid.yz/2.)+frac(_FilterClock)*37.)-.5)*.03;
                return float4(FromDisplay(lerp(color,Ironbow(heat),amount)),1);
            }
            ENDHLSL
        }
        // @filter order=17 id=knit label="Knit" section="Print and Paint" pass="Shader Tuner Knit" curve=linear tip="Knitted fabric: the picture rebuilt from yarn stitches, which grow up the knob."
        Pass
        {
            Name "Shader Tuner Knit"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            // Stockinette: each cell is one V in a single color, stacked in straight columns so every V tucks into the one above.
            float4 Frag(Varyings input):SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float stitch=_FilterTactile.x;float2 size=_FilterGrid.yz;
                float2 stitchSize=stitch*float2(1.,.8);
                float2 p=(input.texcoord-.5)*size/stitchSize;
                float2 cell=floor(p),q=frac(p)-.5;
                float2 center=(cell+.5)*stitchSize/size+.5,spread=.25*stitchSize/size;
                float3 yarn=ToDisplay(.25*(READ_LINEAR(center-spread).rgb+READ_LINEAR(center+spread).rgb+READ_LINEAR(center+spread*float2(1.,-1.)).rgb+READ_LINEAR(center+spread*float2(-1.,1.)).rgb));
                // No two stitches take the dye quite alike.
                yarn*=.95+.1*Hash(cell);
                // The strand is round: lit along its middle and shaded where columns meet, without going fully dark.
                float along=q.y-abs(q.x)*1.1;
                float across=frac(along+.5)-.5;
                float strand=sqrt(saturate(1.-3.6*across*across))*sqrt(cos(q.x*3.1415927));
                float fibers=.95+.05*sin((q.y+abs(q.x)*.9)*55.);
                // Dark scenes keep some light on the yarn, or the weave would vanish into black.
                float3 knit=(yarn+.035)*(.62+.55*strand)*fibers;
                return float4(FromDisplay(knit),1);
            }
            ENDHLSL
        }
        // @filter order=15 id=impasto label="Impasto" section="Print and Paint" pass="Shader Tuner Impasto" amount=_FilterTactile.y curve=response tip="Thick oil paint on canvas: brush strokes, raised ridges and weave."
        Pass
        {
            Name "Shader Tuner Impasto"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            // Thick paint on canvas, built from dabs: each pixel belongs to its nearest elongated dab, takes that dab's one color, and is lit as a raised dome.
            float4 Frag(Varyings input):SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float amount=_FilterTactile.y;float2 size=_FilterGrid.yz,aspect=float2(size.x/size.y,1.);
                float dabs=lerp(170.,75.,amount);
                float2 at=input.texcoord*aspect*dabs,home=floor(at);
                float nearest=1e5;float2 dabCenter=0,dabOffset=0,dabAlong=float2(1.,0.);float dabSeed=0;
                for(int y=-1;y<=1;y++)for(int x=-1;x<=1;x++)
                {
                    float2 cell=home+float2(x,y);
                    float seed=Hash(cell);
                    float2 center=cell+float2(seed,Hash(cell+17.));
                    // Strokes follow a slow field, so neighboring dabs lean the same way, like a painter's wrist.
                    float direction=Smooth2D(center/dabs*4.)*6.2831853;
                    float2 along=float2(cos(direction),sin(direction)),offset=at-center;
                    float2 shaped=float2(dot(offset,along)*.6,dot(offset,float2(-along.y,along.x))*1.35);
                    float distanceToDab=dot(shaped,shaped);
                    if(distanceToDab<nearest){nearest=distanceToDab;dabCenter=center;dabOffset=offset;dabAlong=along;dabSeed=seed;}
                }
                float3 scene=ToDisplay(READ_LINEAR(input.texcoord).rgb);
                float3 paint=ToDisplay(READ_LINEAR(dabCenter/dabs/aspect).rgb)*(.96+.08*dabSeed);
                // Raking light from the upper left falls across each dome, and bristles score grooves along the stroke.
                float dome=dot(dabOffset,float2(-.7,.7))*.3;
                float bristles=sin(dot(dabOffset,float2(-dabAlong.y,dabAlong.x))*24.+dabSeed*40.)*.07;
                float gap=-.3*smoothstep(.45,1.,nearest);
                // Canvas weave shows through at the thin edges of each dab.
                float2 thread=input.texcoord*size/max(3.,round(size.y/270.))*3.1415927;
                float weave=(abs(sin(thread.x))*abs(cos(thread.y))-.4)*.1;
                float relief=clamp(dome+bristles+gap+weave,-.45,.4);
                return float4(FromDisplay(lerp(scene,(paint+.025)*(1.+relief),saturate(amount*4.))),1);
            }
            ENDHLSL
        }
        // @filter order=20 id=newsprint label="Newsprint" section="Print and Paint" pass="Shader Tuner Newsprint" amount=_FilterTactile.z curve=linear tip="Four-color halftone on cheap paper. The dots grow up the knob."
        Pass
        {
            Name "Shader Tuner Newsprint"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            // Four-color printing on cheap paper. The screens sit at separate angles so their dots form rosettes, not moire.
            float4 Frag(Varyings input):SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float amount=_FilterTactile.z,spacing=_FilterTactile.w;
                float2 pixel=input.texcoord*_FilterGrid.yz;
                float3 color=ToDisplay(READ_LINEAR(input.texcoord).rgb);
                // Lift the darks and push the color, since a dim room would otherwise print as a flat field of black dots.
                float3 tone=pow(color,.6);
                tone=saturate(lerp(dot(tone,float3(.299,.587,.114)),tone,1.8));
                float value=max(tone.r,max(tone.g,tone.b));
                float black=pow(1.-value,1.6);
                float3 inks=(value-tone)/max(value,.001)+(1.-value)*.25;
                float cyan=Screen(pixel,.2618,spacing,inks.r),magenta=Screen(pixel,1.309,spacing,inks.g),yellow=Screen(pixel,0.,spacing,inks.b);
                float key=Screen(pixel,.7854,spacing,black);
                float fibers=Hash(floor(pixel/2.));
                float3 paper=float3(.92,.89,.81)*(.96+.05*fibers);
                float3 print=paper*lerp(1.,float3(.1,.62,.82),cyan)*lerp(1.,float3(.86,.16,.5),magenta)*lerp(1.,float3(.98,.9,.2),yellow)*lerp(1.,.13,key);
                return float4(FromDisplay(lerp(color,print,saturate(amount*4.))),1);
            }
            ENDHLSL
        }
        // @filter order=13 id=ink label="Ink" section="Print and Paint" pass="Shader Tuner Ink" amount=_FilterPrint.x curve=response tip="Black line art, drawn over the picture low on the knob and on bare paper high up."
        Pass
        {
            Name "Shader Tuner Ink"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            float Tone(float2 uv){return sqrt(dot(ToDisplay(READ_LINEAR(uv).rgb),float3(.299,.587,.114)));}
            // Difference of Gaussians, approximated with two rings of samples: a line falls wherever the tight blur is darker than the wide one.
            float4 Frag(Varyings input):SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float amount=_FilterPrint.x;float2 uv=input.texcoord;
                float2 texel=max(1.,_FilterGrid.z/540.)*(.75+.75*amount)/_FilterGrid.yz;
                float center=Tone(uv),tight=center*.28,wide=0;
                for(int tap=0;tap<8;tap++)
                {
                    float angle=tap*.7853982;
                    float2 direction=float2(cos(angle),sin(angle))*texel;
                    tight+=Tone(uv+direction)*.09;
                    wide+=Tone(uv+direction*2.6+direction.yx*.8)*.125;
                }
                // Dividing by the local tone keeps lines even between bright and dim areas.
                float difference=(tight-wide)/(wide+.08);
                float stroke=1.+tanh(min(0.,difference+.012)*55.);
                // XDoG's second threshold: the darkest areas fill in solid, the way a brush would.
                float fill=smoothstep(.2,.3,center+(Hash(floor(uv*_FilterGrid.yz/2.))-.5)*.03);
                float3 scene=ToDisplay(READ_LINEAR(uv).rgb);
                float3 paper=float3(.9,.87,.78)*(.97+.03*Hash(floor(uv*_FilterGrid.yz/3.)));
                // Low on the knob the lines draw over the picture; higher up the picture gives way to bare paper.
                float3 ground=lerp(scene,paper*lerp(.12,1.,fill),smoothstep(.3,.85,amount));
                return float4(FromDisplay(ground*lerp(1.,stroke,saturate(amount*3.))),1);
            }
            ENDHLSL
        }
        // @filter order=19 id=oneBit label="1-Bit" section="Retro" pass="Shader Tuner OneBit" amount=_FilterPrint.y curve=linear tip="Two colors only, shaded with an ordered dither. The dots grow up the knob."
        Pass
        {
            Name "Shader Tuner OneBit"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            static const float Bayer2[4]={0,2,3,1};

            // Each pixel is one of two colors. An 8x8 ordered threshold gives the pair enough in-between tones to hold a room's shading.
            float4 Frag(Varyings input):SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float amount=_FilterPrint.y,dot_=_FilterSizes.x;
                // The pattern turns with the camera, since a screen-fixed pattern crawls over everything when the view swings.
                int2 cell=(int2)floor((input.texcoord*_FilterGrid.yz+_FilterTurn)/dot_);
                int2 fine=cell&3,coarse=(cell>>2)&1;
                float threshold=(4.*Bayer[fine.y*4+fine.x]+Bayer2[coarse.y*2+coarse.x]+.5)/64.;
                float3 color=ToDisplay(READ_LINEAR(input.texcoord).rgb);
                // Stretch the tones, so dim rooms spread across the pattern instead of landing all on one side of it.
                float tone=smoothstep(.02,.72,sqrt(dot(color,float3(.299,.587,.114))));
                float3 bit=tone>threshold?float3(.87,.85,.74):float3(.08,.09,.11);
                return float4(FromDisplay(lerp(color,bit,saturate(amount*4.))),1);
            }
            ENDHLSL
        }
        // @filter order=8 id=melt label="Melt" section="Wild" pass="Shader Tuner Melt" amount=_FilterPrint.z curve=response tip="Thin columns of the picture slide down by different amounts and slowly sag and recover, like wet paint."
        Pass
        {
            Name "Shader Tuner Melt"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            // Thin columns of the picture slide down by different amounts, like the Doom screen wipe stopped partway, and sag and recover over time.
            float4 Frag(Varyings input):SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float amount=_FilterPrint.z,column=_FilterSizes.y,time=_FilterClock;
                float2 size=_FilterGrid.yz,uv=input.texcoord;
                float index=floor(uv.x*size.x/column);
                // Neighbors move together in slow runs, and a few columns break away as long drips.
                float run=Smooth2D(float2(index*.045,time*.13));
                float drip=Hash(float2(index,3.));drip*=drip*drip;
                float sag=saturate(run*run*1.3+drip*.55)*.3*amount;
                // Sample higher up, which pushes the picture down. The clamped top edge stretches into streaks, like wet paint running.
                float2 at=float2((index+.5)*column/size.x,uv.y+sag);
                // Faster-moving columns blur along their fall.
                float reach=sag*.07;
                float3 color=.4*READ_LINEAR(at).rgb+.3*READ_LINEAR(at+float2(0.,reach)).rgb+.3*READ_LINEAR(at+float2(0.,reach*2.)).rgb;
                return float4(color,1);
            }
            ENDHLSL
        }
        // @filter order=21 id=riso label="Riso" section="Print and Paint" pass="Shader Tuner Riso" amount=_FilterPrint.w curve=linear tip="Two-ink print with layers that do not quite line up. The slip and dots grow up the knob."
        Pass
        {
            Name "Shader Tuner Riso"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            // Two spot inks on two passes through the printer: each samples the picture from a slightly different place, so the layers never quite line up.
            float4 Frag(Varyings input):SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float amount=_FilterPrint.w,spacing=_FilterSizes.z;
                float2 uv=input.texcoord,pixel=uv*_FilterGrid.yz;
                float2 slip=float2(.0035,-.0025)*(.4+amount);
                float3 first=ToDisplay(READ_LINEAR(uv+slip).rgb),second=ToDisplay(READ_LINEAR(uv-slip).rgb);
                // Stretched, so a dim room still spans bare paper to solid ink. Pink lays down the midtones, and blue only the shadows, so the two plates stay distinct.
                float pinkTone=smoothstep(.2,.68,sqrt(dot(first,float3(.6,.3,.1))));
                float blueTone=smoothstep(.2,.68,sqrt(dot(second,float3(.05,.35,.6))));
                float pinkInk=(1.-pinkTone)*.75+.05;
                float blueInk=(1.-blueTone)*(1.-blueTone)*.9;
                // The drum's ink goes on unevenly, leaving small flecks of bare paper.
                float grain=Hash(floor(pixel/2.));
                float pink=Screen(pixel,.2618,spacing,pinkInk)*step(.06,grain);
                float blue=Screen(pixel,1.0472,spacing,blueInk)*step(.06,frac(grain*7.));
                float3 paper=float3(.95,.93,.86);
                // Multiplied, because riso ink is translucent: where plates overlap they make a third color.
                float3 print=paper*lerp(1.,float3(1.,.3,.47),pink)*lerp(1.,float3(.12,.36,.78),blue);
                float3 scene=ToDisplay(READ_LINEAR(uv).rgb);
                return float4(FromDisplay(lerp(scene,print,saturate(amount*4.))),1);
            }
            ENDHLSL
        }
        // @filter order=22 id=ascii label="ASCII" section="Retro" pass="Shader Tuner ASCII" amount=_FilterExtra.x curve=linear tip="The picture drawn in text characters, with edges drawn as lines. Characters grow up the knob."
        Pass
        {
            Name "Shader Tuner ASCII"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            // 5x5 glyph bitmaps, one row per five bits with the top row highest. The ramp runs from empty to dense: space . : - = + * # % @
            static const int Ramp[10]={0,4,131200,14336,459200,145536,22483413,11512810,27070835,15261358};
            // Line glyphs for edges: horizontal, vertical and the two diagonals.
            static const int Strokes[4]={14336,4329604,1118480,17043521};

            float Tone(float2 uv){return sqrt(dot(ToDisplay(READ_LINEAR(uv).rgb),float3(.299,.587,.114)));}
            // One glyph per 6x6 cell: brightness picks from the ramp, and a strong edge through the cell picks a line drawn along it.
            float4 Frag(Varyings input):SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float amount=_FilterExtra.x,glyphPixel=_FilterAsciiPixel,cellSize=6.*glyphPixel;
                float2 size=_FilterGrid.yz,pixel=input.texcoord*size;
                float2 cell=floor(pixel/cellSize),center=(cell+.5)*cellSize/size,reach=.5*cellSize/size;
                float3 color=ToDisplay(READ_LINEAR(center).rgb);
                float tone=smoothstep(.15,.72,Tone(center));
                float2 slope=float2(Tone(center+float2(reach.x,0.))-Tone(center-float2(reach.x,0.)),Tone(center+float2(0.,reach.y))-Tone(center-float2(0.,reach.y)));
                int glyph=Ramp[(int)min(9.,tone*10.)];
                if(length(slope)>.09)
                {
                    // A line runs across the slope, so swap the slope's axes to get its direction.
                    float along=abs(slope.y)/max(abs(slope.x)+abs(slope.y),.001);
                    if(along>.75)glyph=Strokes[0];
                    else if(along<.25)glyph=Strokes[1];
                    else glyph=slope.x*slope.y<0.?Strokes[2]:Strokes[3];
                }
                int2 dot_=(int2)floor(frac(pixel/cellSize)*6.);
                // The sixth row and column stay empty, which spaces the characters apart.
                float lit=0.;
                if(dot_.x<5&&dot_.y<5)lit=(float)((glyph>>(dot_.y*5+4-dot_.x))&1);
                // Terminal ink: the cell's color, pushed bright enough to read, on near black.
                float3 ink=color/max(max(color.r,max(color.g,color.b)),.05)*(.45+.75*tone);
                float3 text=lerp(float3(.01,.012,.015),ink,lit);
                return float4(FromDisplay(lerp(color,text,saturate(amount*4.))),1);
            }
            ENDHLSL
        }
        // @filter order=14 id=moebius label="Moebius" section="Print and Paint" pass="Shader Tuner Moebius" amount=_FilterExtra.y curve=response camera=depthNormals tip="Comic outlines from scene geometry, with pen hatching in the shadows. Adds a depth and normals pass while on."
        Pass
        {
            Name "Shader Tuner Moebius"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareNormalsTexture.hlsl"

            float Hatch(float2 pixel,float angle,float spacing,float wobble)
            {
                float s=sin(angle),c=cos(angle);
                float across=abs(frac((c*pixel.x+s*pixel.y)/spacing+wobble)-.5)*spacing;
                return 1.-smoothstep(.45,1.25,across);
            }
            // Comic line art from the scene's geometry: outlines where depth or surface direction jumps, and pen hatching layered into the shadows.
            float4 Frag(Varyings input):SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float amount=_FilterExtra.y;float2 size=_FilterGrid.yz,uv=input.texcoord,pixel=uv*size;
                float scale=max(1.,size.y/1080.);
                // A pen is never perfectly straight, so outlines read through slightly wandering coordinates.
                float2 wander=(float2(Smooth2D(pixel/(45.*scale)),Smooth2D(pixel/(45.*scale)+19.))-.5)*2.2*scale/size;
                float2 texel=(1.+amount)*scale/size,at=uv+wander;
                float2 corners[4]={at+texel*float2(-1.,1.),at+texel*float2(1.,-1.),at+texel*float2(1.,1.),at+texel*float2(-1.,-1.)};
                float depths[4];float3 normals[4];
                for(int i=0;i<4;i++){depths[i]=LinearEyeDepth(SampleSceneDepth(corners[i]),_ZBufferParams);normals[i]=SampleSceneNormals(corners[i]);}
                // Roberts cross: compare opposite corners. Depth is relative, so a far wall needs the same jump in proportion as a near one.
                float depthEdge=(abs(depths[0]-depths[1])+abs(depths[2]-depths[3]))/max(min(depths[0],min(depths[1],min(depths[2],depths[3]))),.01);
                float normalEdge=length(normals[0]-normals[1])+length(normals[2]-normals[3]);
                float outline=saturate(smoothstep(.06,.14,depthEdge)+smoothstep(.45,.8,normalEdge));

                float3 scene=ToDisplay(READ_LINEAR(uv).rgb);
                float tone=smoothstep(.15,.68,sqrt(dot(scene,float3(.299,.587,.114))));
                float wobble=Smooth2D(pixel/(90.*scale))*.35;
                float spacing=5.*scale;
                float pen=max(Hatch(pixel,.7854,spacing,wobble)*(1.-smoothstep(.42,.5,tone)),Hatch(pixel,-.7854,spacing,wobble)*(1.-smoothstep(.22,.3,tone)));
                pen=max(pen,Hatch(pixel,0.,spacing,wobble)*(1.-smoothstep(.08,.14,tone)));
                // Flat, pale, sun-bleached color under the pen, as a comic's color plate would be.
                float3 plate=lerp(float3(.93,.89,.78),scene/max(max(scene.r,max(scene.g,scene.b)),.05),.3)*lerp(.82,1.,tone);
                float3 drawn=plate*(1.-.85*pen);
                float3 ground=lerp(scene,drawn,smoothstep(.25,.75,amount));
                return float4(FromDisplay(ground*(1.-outline*saturate(amount*3.)*.92)),1);
            }
            ENDHLSL
        }
        // @filter order=4 id=echo label="Echo" section="Time" pass="Shader Tuner Echo" curve=linear kind=feedback history=_FilterEchoHistory tip="Ghost trails behind anything that moves, drifting slowly outward."
        Pass
        {
            Name "Shader Tuner Echo"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            TEXTURE2D_X(_FilterEchoHistory);

            // Each frame keeps part of the last result, slightly zoomed so trails drift outward instead of sitting still.
            float4 Frag(Varyings input):SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float keep=_FilterExtra.z;float2 uv=input.texcoord;
                float3 color=READ_LINEAR(uv).rgb;
                float2 drifted=.5+(uv-.5)*(1.-.006*keep);
                float3 past=SAMPLE_TEXTURE2D_X_LOD(_FilterEchoHistory,sampler_LinearClamp,drifted,0).rgb;
                // The brighter of the two wins, so bright trails stay visible over dark rooms.
                return float4(lerp(color,max(color,past),keep),1);
            }
            ENDHLSL
        }
        // @filter order=3 id=datamosh label="Datamosh" section="Time" pass="Shader Tuner Datamosh" curve=linear kind=feedback history=_FilterMoshHistory camera=motion tip="Old pixels smear along motion and refuse to refresh. Adds a motion vector pass while on."
        Pass
        {
            Name "Shader Tuner Datamosh"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            TEXTURE2D_X(_FilterMoshHistory);
            TEXTURE2D_X(_MotionVectorTexture);

            // Video compression without its keyframes: old pixels keep getting pushed along the new motion instead of being replaced. Blocks only refresh by chance.
            float4 Frag(Varyings input):SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float refresh=_FilterExtra.w;float2 size=_FilterGrid.yz,uv=input.texcoord;
                float block=max(8.,round(16.*size.y/1080.));
                float2 cell=floor(uv*size/block);
                // Compression moves whole macroblocks, so each block shares the motion at its center.
                float2 motion=SAMPLE_TEXTURE2D_X_LOD(_MotionVectorTexture,sampler_PointClamp,(cell+.5)*block/size,0).rg;
                float3 past=SAMPLE_TEXTURE2D_X_LOD(_FilterMoshHistory,sampler_LinearClamp,uv-motion,0).rgb;
                float3 color=READ_LINEAR(uv).rgb;
                bool fresh=Hash(cell+floor(_FilterClock*30.)*.37)<refresh;
                return float4(fresh?color:past,1);
            }
            ENDHLSL
        }
        // @filter order=1 id=stutter label="Stutter" section="Time" pass="Shader Tuner Stutter" curve=linear kind=feedback history=_FilterStutterHistory tip="The picture updates at a low frame rate while the game runs at full speed, from 24 steps a second down to 3."
        Pass
        {
            Name "Shader Tuner Stutter"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            TEXTURE2D_X(_FilterStutterHistory);

            // Holds one picture until the next step comes round, like animation shot on a low frame rate.
            float4 Frag(Varyings input):SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float2 uv=input.texcoord;
                return float4(_FilterTime.x>.5?READ_LINEAR(uv).rgb:SAMPLE_TEXTURE2D_X_LOD(_FilterStutterHistory,sampler_LinearClamp,uv,0).rgb,1);
            }
            ENDHLSL
        }
        // @filter order=2 id=scan label="Scan" section="Time" pass="Shader Tuner Scan" curve=linear kind=feedback history=_FilterScanHistory tip="A line sweeps down the screen and only the rows it crosses update. Low on the knob it wobbles like a rolling shutter; high up it stretches anything moving."
        Pass
        {
            Name "Shader Tuner Scan"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            TEXTURE2D_X(_FilterScanHistory);

            // A line sweeps down the screen, and only the rows it has just crossed take a new picture. Everything else stays as it was on its last pass.
            float4 Frag(Varyings input):SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float2 uv=input.texcoord;
                float now=_FilterTime.y,before=_FilterTime.z;
                // The line moves toward zero, so a higher row now than before means it wrapped back to the top this frame.
                bool crossed=now<=before?(uv.y>now&&uv.y<=before):(uv.y>now||uv.y<=before);
                return float4(crossed?READ_LINEAR(uv).rgb:SAMPLE_TEXTURE2D_X_LOD(_FilterScanHistory,sampler_LinearClamp,uv,0).rgb,1);
            }
            ENDHLSL
        }
        // @filter order=5 id=prism label="Prism" section="Time" pass="Shader Tuner Prism" curve=linear kind=feedback history=_FilterPrismHistory tip="Each color channel lags by a different amount, so movement splits into color and stillness looks normal."
        Pass
        {
            Name "Shader Tuner Prism"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            TEXTURE2D_X(_FilterPrismHistory);

            // Each color channel lives at a different moment: red is now, green is a little behind, blue further. Stillness looks normal; movement splits into color.
            float4 Frag(Varyings input):SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float2 uv=input.texcoord;
                float3 past=SAMPLE_TEXTURE2D_X_LOD(_FilterPrismHistory,sampler_LinearClamp,uv,0).rgb;
                return float4(lerp(READ_LINEAR(uv).rgb,past,float3(0.,_FilterKeeps.z,_FilterKeeps.w)),1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "Shader Tuner Motion Store"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            TEXTURE2D_X(_FilterMotionHistory);

            float4 Frag(Varyings input):SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float2 uv=input.texcoord;
                return float4(lerp(READ_LINEAR(uv).rgb,SAMPLE_TEXTURE2D_X_LOD(_FilterMotionHistory,sampler_LinearClamp,uv,0).rgb,_FilterKeeps.x),1);
            }
            ENDHLSL
        }
        // @filter order=6 id=motionOnly label="Motion" section="Time" pass="Shader Tuner Motion" curve=linear kind=compared history=_FilterMotionHistory historyType=ShaderMotionHistory store='Shader Tuner Motion Store' tip="Anything holding still fades to black, so only what moves can be seen. Moving the camera lights up the whole scene."
        Pass
        {
            Name "Shader Tuner Motion"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            TEXTURE2D_X(_FilterMotionHistory);

            // Motion extraction: subtract the recent past from the present. Anything holding still cancels to black, so only what moves can be seen.
            float4 Frag(Varyings input):SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float amount=_FilterTime.w;float2 uv=input.texcoord;
                float3 color=READ_LINEAR(uv).rgb;
                float3 past=SAMPLE_TEXTURE2D_X_LOD(_FilterMotionHistory,sampler_LinearClamp,uv,0).rgb;
                float3 moving=saturate(abs(color-past)*lerp(3.,10.,amount));
                return float4(lerp(color,moving,saturate(amount*3.)),1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "Shader Tuner Afterimage Store"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            TEXTURE2D_X(_FilterAfterimageHistory);

            float4 Frag(Varyings input):SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float2 uv=input.texcoord;
                return float4(lerp(READ_LINEAR(uv).rgb,SAMPLE_TEXTURE2D_X_LOD(_FilterAfterimageHistory,sampler_LinearClamp,uv,0).rgb,_FilterKeeps.y),1);
            }
            ENDHLSL
        }
        // @filter order=7 id=afterimage label="Afterimage" section="Time" pass="Shader Tuner Afterimage" curve=linear kind=compared history=_FilterAfterimageHistory store='Shader Tuner Afterimage Store' tip="Like staring at something bright: looking away leaves a dark, opposite-colored ghost that slowly fades."
        Pass
        {
            Name "Shader Tuner Afterimage"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            TEXTURE2D_X(_FilterAfterimageHistory);

            // Eyes adapt to what they have been staring at. The stored average is that adaptation: a steady view is unchanged, and looking away leaves a dark, opposite-colored ghost.
            float4 Frag(Varyings input):SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float2 uv=input.texcoord;
                float3 color=READ_LINEAR(uv).rgb;
                float3 adapted=SAMPLE_TEXTURE2D_X_LOD(_FilterAfterimageHistory,sampler_LinearClamp,uv,0).rgb;
                return float4(max(0.,color+(color-adapted)*_FilterAfterimage),1);
            }
            ENDHLSL
        }
    }
}
