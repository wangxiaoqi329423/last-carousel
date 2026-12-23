Shader "Hidden/Starfall/Ink"
{
 Properties { _MainTex("Scene",2D)="white"{} }
 SubShader
 {
    Cull Off ZWrite Off ZTest Always
    Pass
    {
        CGPROGRAM
        #pragma vertex vert
        #pragma fragment frag
        #pragma target 3.0
        #pragma multi_compile_local __ COLOR_EDGES
        #include "UnityCG.cginc"
        sampler2D _MainTex;
        float4 _MainTex_TexelSize;
        UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);
        struct Input { float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float2 depth:TEXCOORD1; };
        Input vert(appdata_img v)
        {
            Input o;
            o.pos=UnityObjectToClipPos(v.vertex);
            o.uv=v.texcoord;o.depth=v.texcoord;
            #if UNITY_UV_STARTS_AT_TOP
                if(_MainTex_TexelSize.y<0)o.depth.y=1-o.depth.y;
            #endif
            return o;
        }
        float Z(float2 p) {return LinearEyeDepth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture,p));}
        half luma(half3 c) {return dot(c,half3(.26,.61,.13));}
        half4 frag(Input i):SV_Target
        {
            float2 pitch=abs(_MainTex_TexelSize.xy);
            float2 d=pitch*clamp(_MainTex_TexelSize.w/750,1,1.8);
            #ifndef COLOR_EDGES
            float z=Z(i.depth);
            float4 n=float4(Z(i.depth+d.xy),Z(i.depth-d.xy),Z(i.depth+float2(d.x,-d.y)),Z(i.depth+float2(-d.x,d.y)));
            float4 dz=max(0,n-z);
            half edge=dot(smoothstep(.016*z+.008,.052*z+.029,dz),.30);
            edge=saturate(edge)*(1-.67*smoothstep(9,49,z));
            #endif
            half3 center=tex2D(_MainTex,i.uv).rgb;
            half3 a=tex2D(_MainTex,i.uv+d.xy).rgb;
            half3 b=tex2D(_MainTex,i.uv-d.xy).rgb;
            half3 c=tex2D(_MainTex,i.uv+float2(d.x,-d.y)).rgb;
            half3 e=tex2D(_MainTex,i.uv+float2(-d.x,d.y)).rgb;
            half3 local=(a+b+c+e)*.25;
            half stripeEdge=smoothstep(.077,.265,luma(local)-luma(center));
            #ifdef COLOR_EDGES
            // Reuse the four colour taps for fine lines. The characters keep
            // their separate mesh outline even against a similar background.
            half edge=.44*smoothstep(.052,.23,luma(local)-luma(center));
            #endif
            half day=step(110,_WorldSpaceCameraPos.x);
            half lum=luma(center);
            half3 rgb=lerp(lum.xxx,center,1.045);
            rgb+=(rgb-local)*.082;
            rgb=rgb*(1.094-.026*day)-lerp(.026,.025,day);
            rgb+=lerp(half3(.014,.013,.053),half3(.031,.018,.049),day)*(1-smoothstep(.04,.43,lum));
            rgb*=lerp(half3(.975,1,.994),half3(1,.986,.951),day);
            half3 ink=lerp(half3(.039,.039,.104),half3(.074,.039,.085),day);
            rgb=max(rgb,ink*.81);
            rgb+=lerp(half3(-.019,.002,.038),half3(.026,.003,-.012),day)*smoothstep(.23,.78,lum);
            // Keep the face legible even against bright lamps.
            half stroke=saturate(edge*.834+.26*stripeEdge);
            rgb=lerp(rgb,ink*.62,stroke);
            float2 uv=i.uv*2-1;
            rgb*=1-.125*smoothstep(.68,2,dot(uv,uv));
            return half4(rgb,1);
        }
        ENDCG
    }
 }
}
