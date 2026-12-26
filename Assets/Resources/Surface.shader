Shader "Meridian/Street" {
 Properties {
 _MainTex("Albedo",2D)="white"{}
 _Detail("Normal",2D)="bump"{}
 _Span("Meters",Float)=4
 _Tint("Tint",Color)=(1,1,1,1)
 }
 SubShader {
 Tags{"RenderType"="Opaque"}
 CGPROGRAM
 #pragma surface surf Standard fullforwardshadows
 #pragma target 3.0
 sampler2D _MainTex, _Detail; float _Span;fixed4 _Tint;
 struct Input{float3 worldPos;};
 void surf(Input i,inout SurfaceOutputStandard o){
  float2 uv=i.worldPos.xz/_Span;
  fixed3 c=tex2D(_MainTex,uv).rgb;
  fixed3 macro=tex2D(_MainTex,uv.yx*.135).rgb;
  float2 n=tex2D(_Detail,uv).xy*2-1;
  o.Normal=normalize(float3(n*.55,1));
  o.Albedo=c*_Tint.rgb*(.84+macro*.38);
  o.Smoothness=.13+.12*macro.r;o.Alpha=1;
 }
 ENDCG
 }
 FallBack "Diffuse"
}
