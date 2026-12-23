Shader "Starfall/Twilight" {
SubShader {Tags {"Queue"="Background"} Pass {ZWrite Off Cull Off
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
struct O{float4 pos:SV_POSITION;float3 d:TEXCOORD0;};
O vert(float4 p:POSITION){O o;o.pos=UnityObjectToClipPos(p);o.d=mul((float3x3)unity_ObjectToWorld,p.xyz);return o;}
float hash(float2 p) {return frac(52.982*frac(dot(p,float2(.06711,.005837))));}
float vapor(float2 x){
 float2 cell=floor(x),f=smoothstep(0,1,frac(x));
 return lerp(lerp(hash(cell),hash(cell+float2(1,0)),f.x),lerp(hash(cell+float2(0,1)),hash(cell+1),f.x),f.y);
}
float4 frag(O i):SV_Target{
 float3 v=normalize(i.d);
 float t=pow(saturate(v.y*1.35),.62);
 float day=step(110,_WorldSpaceCameraPos.x);
 float3 horizon=lerp(float3(.588,.33,.506),float3(1,.717,.537),day);
 float3 zenith=lerp(float3(.038,.059,.142),float3(.064,.314,.577),day);
 float3 color=lerp(horizon,zenith,t);
 float3 lightDir=normalize(float3(-.58,.41,1));
 float m=length(v-lightDir);
 color+=exp(-m*3.6)*lerp(float3(.245,.38,.59),float3(.624,.411,.203),day);
 // Horizontal strata, with a thin warm underside facing the low sun.
 float2 p=v.xz/max(.115,v.y+.15)*float2(1.14,1.88)+float2(.008*_Time.y,0);
 float density=vapor(p)*.57+vapor(2.17*p+7)*.24+vapor(5.3*p)*.13+vapor(11.4*p)*.06;
 float cloud=smoothstep(.521,.55,density)*smoothstep(.015,.146,v.y);
 float3 silver=lerp(float3(.321,.359,.55),float3(1,.856,.721),day);
 float3 deep=lerp(float3(.116,.13,.258),float3(.668,.641,.723),day);
 float3 mist=lerp(silver,deep,smoothstep(.536,.668,density))+.085*exp(-m*3);
 color=lerp(color,mist,cloud*.79);
 float2 grid=v.xz/max(.12,v.y+.43)*190;
 float2 rnd=floor(grid);
 float spark=step(.986,hash(rnd+5))*(1-smoothstep(0,.18,length(frac(grid)-.5)));
 color+=spark*(1-day)*t*(.57+.25*sin(_Time.y*1.45+rnd.x));
 color+=float3(.91,.85,.76)*(1-smoothstep(.041,.043,m));
 color+=lerp(float3(.22,.31,.49),float3(.36,.184,.085),day)*exp(-m*10);
 // Two distant wooded ridges. Project on the unit circle so there is no sky seam.
 float2 h=normalize(v.xz+.00001);
 float ridge=.032+.064*vapor(h*8)+.024*vapor(h*24)+.008*vapor(h*125);
 color=lerp(color,lerp(float3(.208,.211,.37),float3(.704,.565,.596),day),.58*(1-smoothstep(ridge,ridge+.003,v.y)));
 float trees=.014+.047*vapor(h*14+55)+.013*vapor(h*200);
 color=lerp(color,lerp(float3(.116,.135,.231),float3(.465,.482,.553),day),.64*(1-smoothstep(trees,trees+.003,v.y)));
 return float4(color,1);
}
ENDCG
} } }
