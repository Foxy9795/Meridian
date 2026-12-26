Shader "Meridian/GardenWater" {
 SubShader { Tags { "RenderType"="Opaque" }
 CGPROGRAM
 #pragma surface surf Standard fullforwardshadows
 #pragma target 3.0
 struct Input { float3 worldPos; };
 void surf(Input IN, inout SurfaceOutputStandard o) {
  float2 p=IN.worldPos.xz;
  float a=sin(p.x*.16+p.y*.21+_Time.y*.8); float b=sin(p.x*.41-p.y*.26-_Time.y*.55);
  o.Normal=normalize(float3(a*.09,b*.07,1));
  float glint=pow(saturate(.5+.25*a+.25*b),12);
  o.Albedo=lerp(fixed3(.12,.22,.25),fixed3(.26,.34,.32),glint); o.Smoothness=.83; o.Metallic=.12;
  o.Emission=glint*fixed3(.11,.075,.04); o.Alpha=1;
 }
 ENDCG
 } FallBack "Diffuse"
}
