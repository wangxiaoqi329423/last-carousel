Shader "Starfall/Sunday"
{
    Properties
    {
        _Line ("Ink width in metres", Range(0,0.003)) = 0.00125
        _Ink ("Contour",Color) = (0.105,0.062,0.133,1)
    }
    SubShader
    {
        Tags {"RenderType"="Opaque" "Queue"="Geometry"}
        Pass
        {
            Name "OUTLINE"
            Cull Front
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct input { float4 vertex:POSITION; float3 normal:NORMAL; float2 tag:TEXCOORD1; };
            struct payload { float4 pos:SV_POSITION; float valid:TEXCOORD0; };
            float _Line;
            fixed4 _Ink;
            payload vert(input i) {
                payload o;
                float4 p=mul(UNITY_MATRIX_MV,i.vertex);
                float3 n=mul((float3x3)UNITY_MATRIX_IT_MV,i.normal);
                p.xyz+=n*_Line;
                p.z-=_Line*1.48;
                o.pos=mul(UNITY_MATRIX_P,p);
                o.valid=i.tag.x;
                return o;
            }
            fixed4 frag(payload i):SV_Target {clip(i.valid-0.5);return _Ink;}
            ENDCG
        }
        Pass
        {
            Name "CEL"
            Tags {"LightMode"="ForwardBase"}
            Cull Off
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct app { float4 vertex:POSITION; float3 normal:NORMAL; float4 color:COLOR; };
            struct surface { float4 pos:SV_POSITION; float3 n:TEXCOORD0; float4 col:COLOR; };
            surface vert(app i) {
                surface o;
                o.pos=UnityObjectToClipPos(i.vertex);
                o.n=mul((float3x3)UNITY_MATRIX_IT_MV,i.normal);
                o.col=i.color;
                return o;
            }
            float4 frag(surface i, float facing:VFACE):SV_Target {
                float3 n=normalize(i.n)*sign(facing);
                float key=dot(n,float3(-.41,.74,.53));
                float3 tone=lerp(float3(.73,.57,.66),float3(.81,.67,.73),saturate(key*7.7));
                tone=lerp(tone,float3(.95,.88,.9),smoothstep(.12,.16,key));
                tone=lerp(tone,float3(1,.997,.986),smoothstep(.43,.51,key));
                // Use a softer transition over skin. Retain the two ink planes
                // of jackets, hair and the small painted features.
                float skin=smoothstep(.42,.54,i.col.a)*(1-smoothstep(.77,.82,i.col.a));
                float3 soft=lerp(float3(.72,.56,.61),float3(1,.994,.98),smoothstep(-.33,.59,key));
                tone=lerp(tone,soft,.78*skin);
                float3 c=lerp(i.col.rgb*tone,i.col.rgb,i.col.a);
                float edge=smoothstep(.87,.99,1-abs(n.z));
                c*=1-.35*edge*(1-i.col.a);
                #ifndef UNITY_COLORSPACE_GAMMA
                    c=GammaToLinearSpace(c);
                #endif
                return float4(c,1);
            }
            ENDCG
        }
        UsePass "Legacy Shaders/VertexLit/SHADOWCASTER"
    }
}
