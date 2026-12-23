Shader "Starfall/LanternGlass" {
SubShader {Tags{"Queue"="Transparent" "RenderType"="Transparent"}
Pass {
    Blend SrcAlpha One
    Cull Off ZWrite Off
    CGPROGRAM
    #pragma vertex vert
    #pragma fragment frag
    #include "UnityCG.cginc"
    struct Data {float4 vertex:POSITION;float2 uv:TEXCOORD0;float2 props:TEXCOORD1;fixed4 color:COLOR;};
    struct Out {float4 pos:SV_POSITION;float2 delta:TEXCOORD0;fixed4 color:COLOR;};
    Out vert(Data i){
        Out o;
        float3 p=mul(unity_ObjectToWorld,i.vertex).xyz;
        float t=_Time.y,seed=i.props.y;
        bool mote=i.props.x<0;
        float opacity=.91+.09*sin(t*2+seed);
        if(mote){
            p.x+=.82*sin(t*.58+seed)+.46*cos(t*.27+seed*8);
            p.z+=.65*cos(t*.38+seed*4);
            p.y=frac((p.y-t*(.12+.036*seed))*.125)*8;
            opacity*=smoothstep(0,.96,p.y)*(1-smoothstep(6,8,p.y))*(.57+.43*cos(seed+t*1.6));
        }
        float4 view=mul(UNITY_MATRIX_V,float4(p,1));
        o.color=i.color;
        o.color.a*=opacity*smoothstep(.45,1.9,-view.z)*(1-smoothstep(mote?7:15,mote?18:43,-view.z));
        view.xy+=i.uv*abs(i.props.x);
        o.pos=mul(UNITY_MATRIX_P,view);
        o.delta=i.uv;
        return o;
    }
    fixed4 frag(Out i):SV_Target{
        float r=dot(i.delta,i.delta);
        return fixed4(i.color.rgb,i.color.a*(.38*exp2(-6*r)+.62*exp2(-30*r))*(1-saturate(r)));
    }
    ENDCG
}
}}
