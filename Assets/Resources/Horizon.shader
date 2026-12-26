Shader "Meridian/Horizon" {
 Properties { _Sky ("Clouds",2D)="white" {}  _Night ("Night", Float) = 0 }
 SubShader {
 Tags {"Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox"}
 Cull Off ZWrite Off
 Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 float _Night;sampler2D _Sky;
 struct v2f { float4 pos:SV_POSITION;float3 ray:TEXCOORD0; };
 v2f vert(float4 v:POSITION){v2f o;o.pos=UnityObjectToClipPos(v);o.ray=v.xyz;return o;}
 fixed4 frag(v2f i):SV_Target{
 float3 d=normalize(i.ray);float a=saturate(d.y);
 float2 uv=float2(atan2(d.z,d.x)*.15915494+.5,asin(clamp(d.y,-1,1))*.31830989+.5);
 float3 c=lerp(float3(.73,.83,.89),tex2D(_Sky,uv).rgb,smoothstep(0,.16,a));
 return fixed4(lerp(c,lerp(float3(.072,.10,.18),float3(.01,.025,.07),a),_Night),1);
 }
 ENDCG
 }
 }
}
