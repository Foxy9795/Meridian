Shader "Meridian/Marquee" {
 Properties { _MainTex ("UV", 2D) = "white" {} }
 SubShader {
  Tags { "RenderType"="Opaque" }
  Cull Off
  CGPROGRAM
  #pragma surface surf Standard noforwardadd
  #pragma target 3.0
  struct Input { float2 uv_MainTex; fixed4 color : COLOR; };
  sampler2D _MainTex;
  float strokeBand(float x,float center,float width) { return 1-smoothstep(width,width+max(fwidth(x),.001),abs(x-center)); }
  void surf(Input IN,inout SurfaceOutputStandard o) {
   float2 p=IN.uv_MainTex; float id=floor(IN.color.r*6.99);
   float3 a=lerp(float3(.02,.07,.25),float3(.42,.015,.11),step(3,id));
   float3 b=lerp(float3(.03,.8,.95),float3(1,.35,.025),step(3,id));
   float wave=.5+.5*sin(p.x*8+p.y*5+id*2);
   float3 col=lerp(a,b,.22+.23*wave);
   float circle=length((p-float2(.5,.53))*float2(1.5,1));
   float ring=strokeBand(circle,.27,.025)+strokeBand(circle,.34,.006);
   float diagonals=step(.7,frac(p.x*4+p.y*2+id*.13));
   float bars=step(.5,frac(p.x*11))*step(.5,frac(p.y*5));
   float graphic=lerp(ring,saturate(diagonals*.4+bars*.35),step(3,id));
   float stripe=strokeBand(p.y,.19,.012)+strokeBand(p.y,.81,.012);
   float border=step(.025,p.x)*step(p.x,.975)*step(.04,p.y)*step(p.y,.96);
   col=lerp(float3(.9,.58,.16),col,border);
   col+=b*(graphic*.5+stripe*.55)*border;
   // Abstract luminous type-like marks form original signs without relying on textures.
   float2 glyph=frac(float2(p.x*9,p.y*4));
   float strokes=(strokeBand(glyph.x,.2,.045)+strokeBand(glyph.y,.25,.045)+strokeBand(glyph.y,.75,.045))*step(.31,p.y)*step(p.y,.69)*step(.14,p.x)*step(p.x,.86);
   col+=saturate(strokes)*float3(.5,.48,.38)*.5;
   o.Albedo=col*.32; o.Emission=col*1.15; o.Smoothness=.4; o.Alpha=1;
  }
  ENDCG
 }
 FallBack "Unlit/Color"
}

