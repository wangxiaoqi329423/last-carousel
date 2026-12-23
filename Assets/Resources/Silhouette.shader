Shader "Starfall/Promenade"
{
    Properties { _MainTex("Paint",2D)="white" {} _Relief("Paving relief",2D)="bump" {} }
    SubShader {
        Tags { "RenderType"="Opaque" }
        Pass {
            Tags { "LightMode"="ForwardBase" }
            Cull Off
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fwdbase nolightmap nodirlightmap nodynlightmap novertexlight
            #pragma multi_compile_local __ STUDENT PAVING BOTANIC
            #include "UnityCG.cginc"
            #include "AutoLight.cginc"
            sampler2D _MainTex, _Relief;
            float3 _StepA, _StepB;
            half contact(float3 p,float3 origin) {
                float2 d=(p.xz-origin.xz)*float2(1.75,2.15);
                return exp2(-dot(d,d)*2.8)*saturate(1-abs(p.y-origin.y)*1.6);
            }
            struct InputData {float4 vertex:POSITION;float3 normal:NORMAL;float4 col:COLOR;float2 uv:TEXCOORD0;float2 style:TEXCOORD1;};
            struct Pixel {
                float4 pos:SV_POSITION;
                float3 n:TEXCOORD0;
                float3 world:TEXCOORD1;
                float4 tint:COLOR;
                float4 textureData:TEXCOORD2;
                half4 regions:TEXCOORD4;
                SHADOW_COORDS(3)
            };
            Pixel vert(InputData v) {
                Pixel o;
                #ifdef BOTANIC
                    float wave=sin(dot(v.vertex.xz,float2(1.4,1.1))+_Time.y*1.75);
                    v.vertex.xz+=v.col.a*float2(.017,.009)*wave;
                #endif
                o.pos=UnityObjectToClipPos(v.vertex);
                o.n=UnityObjectToWorldNormal(v.normal);
                o.world=mul(unity_ObjectToWorld,v.vertex).xyz;
                o.tint=v.col;
                #ifdef STUDENT
                    // Interpolate the painted contribution separately across the UV border.
                    o.tint.rgb*=1-v.col.a;
                #endif
                float r=v.style.x;
                o.regions=half4(step(9.5,r)-step(13.5,r),step(13.5,r)-step(14.5,r),step(14.5,r),step(15.5,r));
                o.textureData=float4(v.uv,v.style);
                TRANSFER_SHADOW(o);
                return o;
            }
            float hash(float2 v) { float3 p=frac(v.xyx*float3(.1031,.103,.0973));p+=dot(p,p.yzx+33.33);return frac((p.x+p.y)*p.z); }
            float grain(float2 p) {
                float2 a=floor(p),d=smoothstep(0,1,frac(p));
                return lerp(lerp(hash(a),hash(a+float2(1,0)),d.x),lerp(hash(a+float2(0,1)),hash(a+1),d.x),d.y);
            }
            float court(float2 p,float2 centre,float2 halfSize,float radius){
                float2 q=abs(p-centre)-halfSize+radius;
                return length(max(q,0))+min(max(q.x,q.y),0)-radius;
            }
            float route(float2 p){
                float2 m=float2(abs(p.x),p.y);
                float d=abs(court(p,float2(0,29),float2(66,58),18))-4.1;
                d=min(d,court(p,float2(0,-43),float2(24,11),6));
                d=min(d,court(p,float2(0,-12),float2(24,25),6));
                d=min(d,court(p,float2(0,12),float2(7,26),6));
                d=min(d,length(m-float2(34,-23.5))-12.5);
                d=min(d,court(m,float2(28,21),float2(4.1,47),4));
                d=min(d,court(p,float2(14,17),float2(48,4),4));
                d=min(d,court(p,float2(23,37),float2(54,3.4),3.4));
                d=min(d,court(p,float2(0,58),float2(78,4.1),4));
                d=min(d,court(p,float2(-76,14),float2(15,15),7));
                d=min(d,court(p,float2(-47,53),float2(9,7),3));
                d=min(d,court(p,float2(-32,69),float2(6,12),5));
                d=min(d,court(p,float2(0,46),float2(9,17),7));
                d=min(d,court(p,float2(43,27),float2(8,12),5));
                d=min(d,court(p,float2(52,-15),float2(12,17),5));
                d=min(d,court(p,float2(76,8),float2(12,29),7));
                d=min(d,court(p,float2(5,73),float2(5,18),4));
                d=min(d,court(p,float2(-22,21),float2(8,7),4));
                d=min(d,court(p,float2(66,42),float2(8,7),4));
                d=min(d,court(p,float2(-68,-22),float2(9,9),5));
                d=min(d,court(p,float2(0,85),float2(12,5),4));
                d=min(d,court(p,float2(44,60),float2(17,6),5));
                d=min(d,court(p,float2(-71,44),float2(8,18),6));
                d=min(d,court(p,float2(64,-28),float2(10,10),7));
                d=min(d,court(p,float2(-60,74),float2(7,11),6));
                d=min(d,court(p,float2(70,70),float2(12,7),6));
                d=min(d,court(p,float2(-15,40),float2(13,7),6));
                return d;
            }
            half4 frag(Pixel i):SV_Target {
                float3 p=i.world;
                float fogDist=distance(p,_WorldSpaceCameraPos)*lerp(1,.21,smoothstep(36,100,_WorldSpaceCameraPos.y));
                half day=step(110,p.x);
                half3 n=normalize(i.n);
                #ifdef PAVING
                    half3 slope=tex2D(_Relief,i.textureData.xy).xyz*2-1;
                    n=normalize(half3(slope.x*.24,max(.55,slope.z),slope.y*.24));
                #endif
                half3 v=normalize(_WorldSpaceCameraPos-p);
                half3 l=normalize(_WorldSpaceLightPos0.xyz);
                half key=dot(n,l);
                half rim=pow(1-saturate(abs(dot(n,v))),3);
                half spec=pow(saturate(dot(n,normalize(l+v))),33);
                half3 texel=tex2D(_MainTex,i.textureData.xy).rgb;
                #ifdef STUDENT
                    half3 albedo=i.tint.rgb+texel*i.tint.a;
                #else
                    half3 albedo=lerp(i.tint.rgb,texel,i.tint.a);
                #endif
                half shadow=SHADOW_ATTENUATION(i);
                half3 result;
                #ifdef BOTANIC
                    half fleck=grain(p.xz*5.1+p.y*.8);
                    half diffuse=(.658+.236*abs(key)+.165*smoothstep(.08,.19,key))*(.65+.35*shadow);
                    diffuse*=.913+.166*smoothstep(.38,.56,fleck);
                    diffuse*=.86+.14*saturate(p.y*.85);
                    result=i.tint.rgb*diffuse*lerp(half3(.54,.58,.68),half3(1.12,1,.89),day);
                    result+=half3(.106,.089,.038)*rim*day*saturate(n.y+.4);
                    result=lerp(result,lerp(half3(.372,.379,.625),half3(.858,.692,.662),day),smoothstep(15,118,fogDist)*.86);
                #elif defined(STUDENT)
                    half lit=smoothstep(-.145,-.072,key)*(.54+.46*shadow);
                    half3 shade=lerp(half3(.433,.474,.673),half3(1.16,1.11,1.056),lit);
                    result=albedo*(shade+.05*n.y)+rim*half3(.117,.143,.195)+.032*spec;
                    result*=lerp(half3(.94,.94,1),1,day);
                    half fresnel=pow(saturate(1-abs(dot(n,v))),2);
                    result+=smoothstep(.43,.87,fresnel)*saturate(n.y+.35)*half3(.096,.118,.173);
                    result+=half3(.123,.085,.047)*smoothstep(.88,.96,dot(n,normalize(l+v)))*saturate(n.y)*.49;
                    result=lerp(result,half3(.053,.04,.092),.69*smoothstep(.79,.99,fresnel));
                    result=lerp(result,result*half3(.50,.49,.62),.53*smoothstep(.69,1,rim));
                    half pleat=1-step(.5,abs(i.textureData.w-4));
                    result+=half3(.047,.049,.066)*pleat*smoothstep(.32,.82,key)*shadow;
                    float region=i.textureData.z;
                    half polish=smoothstep(.47,.75,region)*(1-step(1.1,region));
                    result+=polish*half3(.51,.38,.21)*spec;
                    if(i.regions.x>.5)
                    {
                        result=albedo*lerp(half3(.98,.94,.99),half3(1.04,1,1),day);
                    }
                    if(i.regions.y>.001)
                    {
                        half wrap=.49*smoothstep(-.65,.34,key)+.51*smoothstep(-.22,-.12,key);
                        half3 flesh=albedo*lerp(half3(.886,.779,.823),half3(1.025,1.012,.993),.38+wrap*.62);
                        half3 skin=flesh*lerp(half3(.967,.955,1),1,day)+half3(.023,.018,.014)*spec;
                        skin*=lerp(half3(.88,.74,.774),1,smoothstep(-.51,-.39,key));
                        skin*=.968+.032*shadow;
                        result=lerp(result,skin,saturate(i.regions.y));
                    }
                    if(i.regions.z>.001)
                    {
                        half warm=i.regions.w;
                        half3 reflection=lerp(half3(.28,.365,.541),half3(.57,.295,.225),warm);
                        half sweep=abs(n.y-.24+.083*n.x);
                        half sheen=(1-smoothstep(.02,.133,sweep))*.19+(1-smoothstep(.014,.04,sweep))*.081;
                        half sky=smoothstep(-.145,.68,n.y);
                        half band=smoothstep(-.04,.12,key);
                        half3 hair=albedo*(.669+.336*band+.092*sky);
                        hair+=reflection*(.080*sky+.21*rim+sheen*(.54+.44*band)+.05*spec);
                        hair=lerp(hair,half3(.045,.035,.081),smoothstep(.55,.92,rim)*.88);
                        result=lerp(result,hair*(.88+.12*shadow),saturate(i.regions.z));
                    }
                #else
                    float3 relative=p-float3(day*380,0,0);
                    float2 u=relative.xz+float2(.57,-.74)*p.y;
                    float2 sideUV=float2(abs(n.x)>.65?p.z:relative.x,p.y);
                    u=lerp(u,sideUV,1-smoothstep(.32,.68,abs(n.y)));
                    u+=.13*float2(grain(u*2.42),grain(u*2.18+13));
                    half worn=grain(u*.76)*.68+grain(u*3.22)*.23+grain(u*14)*.09;
                    half soot=smoothstep(.375,.75,worn);
                    half metal=saturate(i.textureData.z);
                    half glow=max(0,-i.textureData.z);
                    half3 blue=half3(.54,.70,.962);
                    half3 gold=half3(1.14,.965,.735);
                    half lit=(.15*saturate(key)+.32*smoothstep(-.04,.05,key)+.135)*shadow;
                    half3 light=lerp(blue,half3(.538,.557,.736),day)*(.81+.135*n.y)+lit*lerp(blue,gold,day);
                    float3 base=lerp(lerp(dot(albedo,half3(.25,.58,.17)).xxx,albedo,.72),albedo,day);
                    #ifdef PAVING
                        // Tie the stone to the enamel and brass palette. Preserve the scanned grain
                        // and relief under the wide-cut slabs, keeping fine contrast off the horizon.
                        float3 stone=lerp(half3(.289,.301,.358),half3(.698,.624,.578),day);
                        base=stone*(.84+.225*worn)+.23*(base-.48);
                        
                        float2 w=relative.xz;
                        float2 address=float2(abs(w.x),w.y+7);
                        float circus=length(address);
                        float walkRadius=min(circus-8.11,max(abs(w.x)-4.62,-35.8-w.y));
                        float curb=abs(walkRadius);
                        float stripeEdge=1-smoothstep(.022,.036,min(curb,abs(curb-.245)));
                        float station=lerp(w.y,atan2(address.x,address.y)*8,step(circus-8.11,abs(w.x)-4.62));
                        float2 tile=float2(curb-.119,frac(station*1.63)-.5);
                        float diamond=1-smoothstep(.074,.088,abs(tile.x)+abs(tile.y)*.42);
                        float paintMask=lerp(.38+.26*soot,.86,day)*(1-smoothstep(1.3,1.5,w.y));
                        base=lerp(base,float3(.083,.125,.184),paintMask*step(curb,.253));
                        base=lerp(base,float3(.994,.652,.216),paintMask*max(stripeEdge,diamond));
                        base*=.78+.22*smoothstep(6,10,length(float2(p.x-day*380,p.z+7)));
                        float fine=grain(w*14.8);
                        float2 slab=w*float2(1.132,1.86)+.008*(fine-.5);
                        slab.x+=.5*floor(slab.y);
                        float2 cut=abs(frac(slab)-.5);
                        float seam=max(cut.x,cut.y);
                        float footprint=length(fwidth(w));
                        float pavingFade=(1-smoothstep(12,36,fogDist))*(1-smoothstep(.031,.16,footprint));
                        half value=hash(floor(slab));
                        float2 joint=frac(slab)-.5;
                        float gap=min((.5-cut.x)*.883,(.5-cut.y)*.538);
                        float chip=abs(.5-fine)*.013;
                        float relief=gap-chip;
                        half3 clay=lerp(half3(.89,.901,.986),half3(1.112,1.065,.961),value);
                        base*=clay*(.957+.072*fine);
                        base*=1-pavingFade*.43*(1-smoothstep(.002,.013,relief));
                        float bevel=(1-smoothstep(.014,.025,relief))*smoothstep(.003,.012,relief);
                        base+=half3(.114,.092,.068)*bevel*pavingFade*sign(joint.y+.6*joint.x);
                        // Staggered brick shoulder along the promenade and around the carousel.
                        
                        float2 block=float2(station*2.81,curb*4.26);
                        block.x+=floor(block.y)*.5;
                        float2 brick=abs(frac(block)-.5);
                        half3 paver=lerp(half3(.389,.202,.188),half3(.76,.458,.332),hash(floor(block)));
                        paver=lerp(half3(.25,.218,.251),paver,.37+.63*day);
                        paver*=.81+.23*worn+.09*fine;
                        paver=lerp(paver,half3(.274,.25,.282),pavingFade*smoothstep(.44,.495,max(brick.x,brick.y)));
                        float shoulderMask=step(.249,curb)*(1-smoothstep(.92,.96,curb))*(1-smoothstep(1.31,1.57,w.y));
                        base=lerp(base,paver,shoulderMask);
                        // Compass rose inlaid at the head of the walk.
                        float2 dial=w-float2(0,-25);
                        float r=length(dial);
                        float2 f=abs(dial);
                        float ray=min(max(f.x,f.y)*.19+min(f.x,f.y),
                              abs(f.x-f.y)*.707+(f.x+f.y)*.189);
                        float aa=clamp(fwidth(r),.009,.095);
                        float band=min(abs(r-2.95),abs(r-2.456));
                        half3 enamel=half3(.102,.193,.254);
                        half3 gilt=half3(.968,.709,.334);
                        half3 disk=lerp(half3(.783,.674,.532),enamel,smoothstep(2.33,2.33+aa,r));
                        float angle=atan2(f.y,f.x+.0001);
                        float mark=abs(frac(angle*7.63944+.5)-.5);
                        float tick=1-smoothstep(.065,.14,mark+abs(r-2.696)*.61);
                        disk=lerp(disk,gilt,max(tick,1-smoothstep(.048,.05+aa,band)));
                        disk=lerp(disk,enamel,1-smoothstep(.467,.467+aa,ray));
                        disk=lerp(disk,lerp(gilt,half3(.98,.865,.642),step(0,sin(angle*8)*dial.x*dial.y)),
                              1-smoothstep(.391,.391+aa,ray));
                        disk=lerp(disk,enamel,1-smoothstep(.33,.33+aa,r));
                        disk=lerp(disk,gilt,1-smoothstep(.235,.235+aa,r));
                        float sectors=abs(frac(angle*10.1859+.5)-.5);
                        float seams=min(abs(frac(r*3.44+.5)-.5),sectors*max(.1,r));
                        disk*=1-.205*(1-smoothstep(.006,.039,seams))*pavingFade*step(.41,r);
                        disk+=.058*(fine-.5);
                        base=lerp(base,disk*(.812+.26*worn), (1-smoothstep(3.06,3.06+aa,r))*lerp(.33+.36*soot,.97,day));
                        float row=2*clamp(floor((relative.z+32)/11.3+.5),0,3);
                        float lampZ=row*5.65-32;
                        float bend=(lampZ+7)/7;
                        float2 delta=float2(abs(relative.x)-6.3-3*exp(-bend*bend),p.z-lampZ);
                        float d2=dot(delta,delta);
                        half spill=exp2(-.32*d2)*day;
                        float path=route(w);
                        half3 turf=lerp(half3(.086,.108,.107),half3(.211,.399,.292),day)*(.79+.37*worn);
                        half moss=smoothstep(.361,.559,grain(w*3.3)+.23*(fine-.5));
                        turf*=lerp(half3(.852,.841,.871),half3(1.181,1.088,.928),moss);
                        turf*=.713+.287*smoothstep(.17,.95,path);
                        turf+=.072*(fine-.5)*pavingFade;
                        base=lerp(base,turf,smoothstep(.08,.21,path));
                        float edging=abs(path+.34);
                        base=lerp(base,half3(.186,.248,.285),.84*(1-smoothstep(.185,.208,edging)));
                        base=lerp(base,gilt,(.38+.47*day)*(1-smoothstep(.019,.043,abs(edging-.10))));
                        // Cast-iron slot drain with frame and crossbars at the path edge.
                        float along=w.x+w.y;
                        float grille=1-smoothstep(.077,.096,abs(path+.641));
                        half3 drain=lerp(half3(.323,.331,.365),half3(.076,.093,.135),
                            (1-smoothstep(.054,.063,abs(path+.641)))*(.52+.48*pavingFade*smoothstep(.16,.233,abs(frac(along*12)-.5))));
                        drain+=.163*(1-smoothstep(.009,.025,abs(frac(along*1.2)-.5)));
                        base=lerp(base,drain,grille*pavingFade);
                        base=lerp(base,lerp(half3(.14,.14,.16),half3(.83,.68,.49),day),1-smoothstep(.13,.18,abs(path)));
                        float asphalt=max(step(48,-w.y),step(29,abs(w.x))*step(abs(w.x),79)*step(41.85,-w.y));
                        base=lerp(base,half3(.092,.118,.145)*(.74+.4*worn)*(.67+.33*day),asphalt);
                        base=lerp(base,half3(.47,.42,.35)*(.62+.38*day),step(36.1,-w.y)*step(-w.y,41.84)*step(22,abs(w.x))*step(abs(w.x),79));
                        base=lerp(base,half3(.049,.121,.071),smoothstep(0,.78,max(abs(w.x)-93,max(w.y-98,-w.y-54))));
                        // Water collects in low mortar lines. Charred, chipped edges remain dry.
                        half pool=smoothstep(.576,.627,worn+.029*(fine-.5)+.04*(1-smoothstep(.001,.032,relief)));
                        half wet=(1-day)*(.33*smoothstep(.38,.61,worn)+.67*pool)*(1-smoothstep(0,.32,path));
                        float crack=abs(grain(w*1.33+.18*grain(w*6.18))-.49);
                        float fracture=(1-smoothstep(.001,.014,crack))*smoothstep(.39,.57,worn);
                        base*=1-(1-day)*.673*fracture*pavingFade;
                        base*=1-.215*(1-day)*smoothstep(.48,.68,fine)*smoothstep(.47,.63,worn);
                        half sky=pow(saturate(1-dot(v,n)),4);
                        base*=1-.41*wet-.47*exp2(-d2*3);
                        result=base*(light+half3(.63,.335,.14)*spill);
                        result+=spec*lerp(.075+.24*wet,.052,day)*shadow;
                        result+=half3(.177,.232,.327)*sky*wet;
                        result+=half3(.085,.118,.174)*wet*(.33+.67*shadow);
                        result+=half3(.078,.1,.136)*(1-day)*pool*(1-pool)*pavingFade;
                        half3 toLamp=normalize(half3(-delta.x*sign(relative.x),2.8,-delta.y));
                        result+=half3(.38,.23,.104)*pow(saturate(dot(n,normalize(toLamp+v))),19)*spill;
                        result*=1-.54*max(contact(p,_StepA),contact(p,_StepB));
                    #else
                        // Printed enamel has cooler darks, warm enamel reds and a brass reflection.
                        half crimson=saturate((base.r-max(base.g,base.b))*2.1);
                        half ocean=saturate((min(base.g,base.b)-base.r)*3);
                        base=lerp(base,base*half3(.925,.843,.946)+half3(.026,.017,.042),crimson);
                        base=lerp(base,base*half3(.644,.749,.803)+half3(.043,.029,.053),ocean);
                        half alloy=max(metal,saturate((base.r-base.b)*2.65)*smoothstep(.36,.66,base.g));
                        half glint=smoothstep(.78,.92,dot(reflect(-v,n),normalize(half3(-.5,.66,.44))));
                        base*=.925+.107*worn;
                        base=lerp(base,half3(.07,.049,.067)+.1*base,soot*(1-day)*.84);
                        base+=half3(.138,.044,.019)*(1-day)*smoothstep(.42,.54,worn)*(1-smoothstep(.54,.63,worn));
                        result=base*light+(.032+.15*alloy)*rim+spec*(.053+.29*alloy)*shadow;
                        result+=alloy*glint*half3(.246,.185,.133)*(.48+.52*day);
                        result*=.72+.28*smoothstep(0,.47,relative.y);
                        result+=half3(.143,.095,.05)*smoothstep(.83,1,rim)*saturate(n.y+.25)*day;
                        result=lerp(result,albedo*(1+.44*glow),saturate(glow));
                        if(relative.y>.339 && relative.y<.384 && abs(relative.x-53)<9.37 && abs(relative.z+6)<7.9){
                            float2 panel=relative.xz-float2(53,-6);
                            float2 grid=abs(frac(panel*1.2)-.5);
                            float tile=frac(.5*(floor(panel.x*1.2)+floor(panel.y*1.2)))*2;
                            half3 enamel=lerp(half3(.15,.235,.31),half3(.22,.365,.402),tile);
                            enamel*=.65+.35*(1-smoothstep(.46,.49,max(grid.x,grid.y)));
                            float track=abs(length(panel)-4.74);
                            float stripe=1-smoothstep(.024,.052,min(track,abs(track-.18)));
                            result=lerp(enamel,half3(.93,.635,.26),stripe)*(.46+.54*day+.23*worn);
                        }
                    #endif
                    // Pendant light pools in the four independent souvenir counters.
                    #ifndef PAVING
                    if(day>.5 && p.y<3.25)
                    {
                        float2 d0=relative.xz-float2(-25,24);
                        float2 d1=relative.xz-float2(63,43);
                        float2 d2=relative.xz-float2(1,85);
                        float2 d3=relative.xz-float2(-71,-21);
                        float2 local=dot(d0,d0)<dot(d1,d1)?d0:d1;
                        local=dot(d2,d2)<dot(local,local)?d2:local;
                        local=dot(d3,d3)<dot(local,local)?d3:local;
                        float interior=(1-smoothstep(2.8,3.05,abs(local.x)))*(1-smoothstep(3.28,3.47,abs(local.y)));
                        float2 shelf=float2(local.x,local.y-2.35);
                        float lampOffset=local.x-1.756*clamp(round(local.x/1.756),-1,1);
                        float3 lightDelta=float3(lampOffset,relative.y-2.52,local.y+2.283);
                        float shine=exp2(-.89*dot(lightDelta,lightDelta));
                        float backlight=exp2(-.34*shelf.y*shelf.y-.67*abs(relative.y-2.02));
                        result+=interior*(.042+.31*shine+.19*backlight)*half3(1,.704,.409)*(.33+.82*base);
                    }
                    #endif
                    float radius=length(relative.xz-float2(0,-7));
                    half horses=exp2(-.21*abs(radius-5.2)-.62*abs(p.y-4.3));
                    half lamp=exp2(-.44*length(float3(abs(relative.x)-7,p.y-2.72,frac((p.z+32)/5.65+.5)*5.65-2.825)));
                    result+=lerp(half3(.196,.078,.031),half3(.273,.131,.043),day)*(lamp+.8*horses);
                    half haze=smoothstep(13,110,fogDist);
                    result=lerp(result,lerp(half3(.272,.322,.496),half3(.858,.692,.662),day),haze*.86);
                #endif
                return half4(result,1);
            }
            ENDCG
        }
        // Depth and colour must agree at the double-sided seams of the face,
        // cuffs and hair. Otherwise the ink pass traces the back of the head.
        Pass {
            Tags { "LightMode"="ShadowCaster" }
            ZWrite On
            Cull Off
            CGPROGRAM
            #pragma vertex cast
            #pragma fragment depth
            #pragma multi_compile_shadowcaster
            #include "UnityCG.cginc"
            struct DepthVertex { V2F_SHADOW_CASTER; };
            DepthVertex cast(appdata_base v) {
                DepthVertex o;
                TRANSFER_SHADOW_CASTER_NORMALOFFSET(o)
                return o;
            }
            float4 depth(DepthVertex i):SV_Target { SHADOW_CASTER_FRAGMENT(i) }
            ENDCG
        }
    }
}
