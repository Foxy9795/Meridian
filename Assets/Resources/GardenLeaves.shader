Shader "Meridian/GardenLeaves" {
 SubShader { Tags { "RenderType"="Opaque" } Cull Off
 CGPROGRAM
 #pragma surface surf Standard fullforwardshadows
 #pragma target 3.0
 struct Input { fixed4 color : COLOR; };
 void surf(Input IN, inout SurfaceOutputStandard o) { o.Albedo=IN.color.rgb; o.Smoothness=.08; o.Alpha=1; }
 ENDCG
 } FallBack "Diffuse"
}
