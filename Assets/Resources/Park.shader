Shader "Starfall/Painted" {
Properties { _Tint("Tint", Color)=(1,1,1,1) _Clean("Unweathered",Float)=0 }
SubShader { Pass { Cull Off
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
struct V {float4 pos:POSITION;float3 n:NORMAL;float4 col:COLOR;};
struct O {float4 pos:SV_POSITION;float3 n:TEXCOORD0;float3 w:TEXCOORD1;float4 c:COLOR;};
float4 _Tint;float _Clean;
O vert(V i){O o;o.pos=UnityObjectToClipPos(i.pos);o.n=UnityObjectToWorldNormal(i.n);o.w=mul(unity_ObjectToWorld,i.pos).xyz;o.c=i.col*_Tint;return o;}
float hash(float2 a){return frac(52.982*frac(dot(a,float2(.06711,.005837))));}
float noise(float2 a){float2 b=floor(a),s=smoothstep(0,1,frac(a));return lerp(lerp(hash(b),hash(b+float2(1,0)),s.x),lerp(hash(b+float2(0,1)),hash(b+1),s.x),s.y);}
float4 frag(O i):SV_Target{
 float3 n=normalize(i.n);float3 col=i.c.rgb;
 float past=step(100,i.w.x);
 float3 sun=normalize(float3(-.5,.8,-.6));
 float3 v=normalize(_WorldSpaceCameraPos-i.w);
 float bright=step(.96,col.r)*step(.943,col.g)*(1-step(.68,col.b));
 float rim=pow(saturate(1-abs(dot(n,v))),3);
 float3 light=.72+.31*max(0,dot(n,sun))+.085*n.y+rim*.093;
 float3 result=col*light;
 if(_Clean<.5){
   float2 uv=i.w.xz+float2(i.w.y*.29,i.w.y*.64);
   float rough=noise(uv*1.42)+.43*noise(uv*5)+.22*noise(uv*21);
   float burn=smoothstep(.87,1.28,rough+.17*sin(uv.x*.7));
   float3 ruin=lerp(dot(col,float3(.25,.53,.22)).xxx,col,.47)*float3(.64,.74,.86)*light;
   ruin=lerp(ruin,float3(.065,.053,.075)+.075*col,burn*.8);
   ruin+=float3(.09,.024,.011)*smoothstep(.8,.92,rough)*(1-smoothstep(.925,1.02,rough));
   result=lerp(ruin,result,past);
   if(i.w.y<.055){
    float2 p=i.w.xz-float2(past*380,0);
    float shade=1-smoothstep(3.6,4.8,length(p));
    shade=max(shade,1-smoothstep(1.1,2.35,length(abs(p-float2(0,-7))-float2(6,0))));
    result*=1-.31*shade;
    result*=.91+.1*noise(uv*.65);
   }
 }else{
   result+=float3(.09,.059,.04)*pow(max(0,dot(normalize(sun+v),n)),16);
   result*=.91+.11*saturate(i.w.y*1.65);
 }
 result=lerp(result,lerp(float3(1,.55,.21),float3(1,1,.66),past),bright);
 float d=length(_WorldSpaceCameraPos-i.w);
 float fog=saturate((d*lerp(1,.21,smoothstep(36,100,_WorldSpaceCameraPos.y))-7)/lerp(53,83,past));
 return float4(lerp(result,lerp(float3(.235,.29,.405),float3(1,.76,.62),past),fog*.9),1);
}
ENDCG
} } }
