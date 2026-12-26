Shader "Meridian/FlightSuit" {
 Properties { _Color ("Color", Color) = (0.03,0.04,0.04,1) _Glossiness ("Smoothness", Range(0,1)) = 0.2 _Metallic ("Metallic", Range(0,1)) = 0.05 }
 SubShader { Tags { "RenderType"="Opaque" } LOD 200
 CGPROGRAM
 #pragma surface surf Standard fullforwardshadows vertex:vert
 #pragma target 3.0
 fixed4 _Color; half _Glossiness, _Metallic;
 struct Input { float3 localPos; float3 viewDir; };
 void vert(inout appdata_full v, out Input o) { UNITY_INITIALIZE_OUTPUT(Input,o); o.localPos=v.vertex.xyz; }
 void surf(Input IN, inout SurfaceOutputStandard o) {
  float3 p=IN.localPos*240.0;
  float grain=frac(sin(dot(floor(p),float3(12.9898,78.233,37.719)))*43758.5453);
  float weave=sin(p.x*1.4)*sin(p.y*1.4)*sin(p.z*1.4);
  float rim=pow(1-saturate(dot(normalize(IN.viewDir),float3(0,0,1))),4);
  o.Albedo=_Color.rgb*(.94+.10*grain+.025*weave)+_Color.rgb*rim*.09; o.Metallic=_Metallic; o.Smoothness=_Glossiness; o.Alpha=1;
 }
 ENDCG
 }
 FallBack "Standard"
}
