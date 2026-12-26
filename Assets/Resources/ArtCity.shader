Shader "Meridian/CityArt" {
 Properties {
  _MainTex ("UV", 2D) = "white" {} _Color ("Tint", Color) = (1,1,1,1)
  _Brick ("Brick", 2D) = "gray" {} _Stone ("Stone", 2D) = "gray" {} _Sky ("Reflected sky", 2D) = "gray" {}
 }
 SubShader {
  Tags { "RenderType"="Opaque" } LOD 200
  CGPROGRAM
  #pragma surface surf Standard fullforwardshadows
  #pragma target 3.0
  fixed4 _Color;
  sampler2D _Brick, _Stone, _Sky;
  struct Input { float2 uv_MainTex; fixed4 color : COLOR; float3 worldPos; float3 worldNormal; };
  float hash21(float2 p) { return frac(sin(dot(p,float2(127.1,311.7)))*43758.5453); }
  float band(float x,float lo,float hi) { float aa=max(fwidth(x),.002);return smoothstep(lo-aa,lo+aa,x)*(1-smoothstep(hi-aa,hi+aa,x)); }
  void surf(Input IN,inout SurfaceOutputStandard o) {
   float2 p=IN.uv_MainTex; fixed3 tint=IN.color.rgb*_Color.rgb; fixed3 result=tint;
   o.Smoothness=.12;
   float viewRange=distance(IN.worldPos,_WorldSpaceCameraPos);
   // Beyond the near zone, fade fine detail into an area-averaged window pattern.
   if(viewRange>440 && p.y>=0){
    float2 pitch=lerp(float2(3.25,3.5),float2(2.1,3.8),step(.62,IN.color.a));
    float2 f=frac(p/pitch);
    float2 aperture=lerp(float2(.19,.21),float2(.035,.045),step(.62,IN.color.a));
    float pane=band(f.x,aperture.x,1-aperture.x)*band(f.y,aperture.y,1-aperture.y);
    pane=lerp(pane,(1-2*aperture.x)*(1-2*aperture.y),smoothstep(500,930,viewRange));
    result=lerp(tint*.8,float3(.24,.29,.34),pane);
   }else if(p.y>=0) {
    float glassTower=step(.62,IN.color.a); float masonry=1-step(.38,IN.color.a);
    float2 pitch=lerp(float2(3.25,3.5),float2(2.1,3.8),glassTower);
    float2 cell=floor(p/pitch),f=frac(p/pitch);
    float variation=hash21(cell+floor(IN.worldPos.xz*.012));
    float left=lerp(.19,.035,glassTower), bottom=lerp(.21,.045,glassTower);
    float aperture=band(f.x,left,1-left)*band(f.y,bottom,1-bottom);
    float outer=band(f.x,left-.025,1-left+.025)*band(f.y,bottom-.025,1-bottom+.025);
    float frame=saturate(outer-aperture);
    float storefront=1-smoothstep(3.6,4.3,p.y);
    float shop=band(frac(p.x/4.5),.09,.91)*band(p.y,.35,3.35);
    aperture=lerp(aperture,shop,storefront);
    float3 brick=tex2D(_Brick,p/2.4).rgb;
    float3 stone=tex2D(_Stone,p/4.0).rgb;
    float3 wall=lerp(stone,brick,masonry);
    result=tint*lerp(1,wall*1.35,.68);
    result*=1-frame*.25;
    result+=tint*band(f.y,1-bottom-.025,1-bottom+.025)*frame*.15;
    float3 normal=normalize(IN.worldNormal);
    float3 view=normalize(_WorldSpaceCameraPos-IN.worldPos);
    float3 reflected=reflect(-view,normal);
    float2 skyUV=float2(atan2(reflected.z,reflected.x)*.15915494+.5,asin(clamp(reflected.y,-1,1))*.31830989+.5);
    float3 sky=tex2D(_Sky,skyUV).rgb;
    float fresnel=pow(1-saturate(dot(view,normal)),3);
    float3 glass=lerp(float3(.11,.16,.18),sky*.75+.06,.4+fresnel*.35);
    glass*=lerp(.8,1.1,variation);
    float blind=step(.77,variation)*band(f.y,.46,.78)*(1-band(frac(p.y*2.8),.1,.3));
    glass=lerp(glass,float3(.36,.36,.33),blind*.4);
    float lit=step(.94,variation)*(1-glassTower*.4);
    glass=lerp(glass,float3(.45,.31,.19),lit*.55);
    result=lerp(result,glass,aperture);
    result=lerp(result,lerp(tint*.8,float3(.24,.29,.34),aperture),smoothstep(310,440,viewRange));
    o.Smoothness=lerp(.15,.78,aperture);
    o.Emission=aperture*lit*float3(.08,.045,.016);
   }
   if(p.y<0 && IN.worldNormal.y>.85){
     float2 roof=IN.worldPos.xz;
     float3 concrete=tex2D(_Stone,roof/5.5).rgb;
     float2 tile=abs(frac(roof/3.2)-.5);
     result=lerp(result,concrete*.83,.77)*lerp(1,.72,smoothstep(.48,.5,max(tile.x,tile.y)));
   }
   o.Albedo=result; o.Alpha=1;
  }
  ENDCG
 }
 FallBack "Diffuse"
}
