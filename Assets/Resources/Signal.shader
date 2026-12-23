Shader "Starfall/Signal" {
 Properties { _Color ("Colour", Color) = (1,1,1,1) }
 SubShader { Pass {
 CGPROGRAM
 #include "UnityCG.cginc"
 #pragma vertex vert
 #pragma fragment frag
 float4 _Color;
 float4 vert(float4 p:POSITION):SV_POSITION {return UnityObjectToClipPos(p);}
 fixed4 frag():SV_Target {return _Color*(.84+.16*sin(_Time.y*5));}
 ENDCG
 } }
}
