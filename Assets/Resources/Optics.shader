Shader "Hidden/Meridian/Optics" {
 Properties { _MainTex("Source",2D)="white"{} }
 SubShader { Cull Off ZWrite Off ZTest Always Pass {
 CGPROGRAM
 #pragma vertex vert_img
 #pragma fragment frag
 #pragma target 3.0
 #include "UnityCG.cginc"
 sampler2D _MainTex;float4 _MainTex_TexelSize;
 UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);
 float depth(float2 uv){return LinearEyeDepth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture,uv));}
 float obscure(float2 uv,float z,float2 o){
  float dz=z-depth(uv+o);
  return smoothstep(.03,.4,dz)*(1-smoothstep(.55,2.7,dz));
 }
 float4 frag(v2f_img i):SV_Target{
  float2 uv=i.uv;
  float3 c=tex2D(_MainTex,uv).rgb;
  float2 duv=uv;
  #if UNITY_UV_STARTS_AT_TOP
  if(_MainTex_TexelSize.y<0)duv.y=1-duv.y;
  #endif
  float z=depth(duv);float2 r=abs(_MainTex_TexelSize.xy)*clamp(80/max(z,1),1.2,10);
  float occ=obscure(duv,z,float2(r.x,0))+obscure(duv,z,float2(-r.x,0))+obscure(duv,z,float2(0,r.y))+obscure(duv,z,float2(0,-r.y));
  occ+=obscure(duv,z,r*.45)+obscure(duv,z,-r*.45)+obscure(duv,z,float2(-r.x,r.y)*.45)+obscure(duv,z,float2(r.x,-r.y)*.45);
  c*=1-occ*.052;
  c=lerp(dot(c,float3(.2126,.7152,.0722)).xxx,c,.92);
  c=saturate((c-.45)*1.09+.445);
  c=lerp(c,c*c*(3-2*c),.2);
  c*=1-.24*dot(uv-.5,uv-.5);
  return float4(c,1);
 }
 ENDCG
 } }
}
