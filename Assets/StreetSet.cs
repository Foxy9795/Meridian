using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// One mesh per material keeps the street furniture inexpensive to render.
public static class StreetSet {
 class Batch {
  public readonly List<Vector3> v=new List<Vector3>(); public readonly List<int> t=new List<int>();
  public void Box(Vector3 p,Vector3 size,Vector3 f){
   Vector3 r=Vector3.Cross(Vector3.up,f).normalized; f.y=0;f.Normalize();int n=v.Count;
   for(int i=0;i<8;i++)v.Add(p+r*((i&1)==0?-size.x/2:size.x/2)+Vector3.up*((i&2)==0?0:size.y)+f*((i&4)==0?-size.z/2:size.z/2));
   int[] q={0,2,3,0,3,1,4,5,7,4,7,6,0,4,6,0,6,2,1,3,7,1,7,5,2,6,7,2,7,3,0,1,5,0,5,4};
   foreach(int x in q)t.Add(n+x);
  }
  public void Bake(string name,Material material){if(v.Count==0)return;var mesh=new Mesh{indexFormat=IndexFormat.UInt32,name=name};mesh.SetVertices(v);mesh.SetTriangles(t,0);mesh.RecalculateNormals();mesh.RecalculateBounds();mesh.UploadMeshData(true);var o=new GameObject(name);o.AddComponent<MeshFilter>().sharedMesh=mesh;var renderer=o.AddComponent<MeshRenderer>();renderer.sharedMaterial=material;renderer.shadowCastingMode=ShadowCastingMode.Off;v.Clear();t.Clear();}
 }
 static Batch metal=new Batch(),stone=new Batch(),wood=new Batch(),red=new Batch(),glass=new Batch(),bulbs=new Batch();
 static Material lamp; static readonly HashSet<long> seen=new HashSet<long>(); static int segments;
 static long Key(Vector3 p){long x=Mathf.RoundToInt(p.x/8),z=Mathf.RoundToInt(p.z/8);return (x<<32)^(uint)z;}
 public static void Register(Vector3 a,Vector3 b,float width){
  Vector3 delta=b-a;delta.y=0;float len=delta.magnitude;if(len<30||segments>1400)return;
  Vector3 mid=(a+b)*.5f;if(mid.x*mid.x+mid.z*mid.z>650*650)return;
  if(!seen.Add(Key(mid)))return;segments++;Vector3 f=delta/len,r=Vector3.Cross(Vector3.up,f);width=Mathf.Clamp(width,5,28);
  for(int side=-1;side<=1;side+=2){
   Vector3 curb=mid+r*side*(width*.5f+.32f);curb.y=.045f;
   stone.Box(curb,new Vector3(.28f,.13f,Mathf.Max(0,len-20)),f);
   for(float d=14;d<len-12;d+=35){
    Vector3 p=a+f*d+r*side*(width*.5f+1.1f);p.y=.13f;
    metal.Box(p,new Vector3(.17f,4.8f,.17f),f);
    metal.Box(p+Vector3.up*4.65f-r*side*.55f,new Vector3(1.25f,.12f,.12f),f);
    bulbs.Box(p+Vector3.up*4.55f-r*side*1.05f,new Vector3(.35f,.12f,.48f),f);
   }
   if(len>48){
    Vector3 p=mid+r*side*(width*.5f+1.5f);p.y=.13f;
    wood.Box(p+Vector3.up*.43f,new Vector3(.55f,.10f,1.75f),f);
    wood.Box(p+r*side*.24f+Vector3.up*.86f,new Vector3(.09f,.65f,1.75f),f);
    metal.Box(p+f*.65f,new Vector3(.46f,.43f,.08f),f);metal.Box(p-f*.65f,new Vector3(.46f,.43f,.08f),f);
    Vector3 h=a+f*18+r*side*(width*.5f+1.0f);h.y=.13f;red.Box(h,new Vector3(.32f,.75f,.32f),f);red.Box(h+Vector3.up*.6f,new Vector3(.55f,.14f,.27f),f);
    Vector3 k=mid+f*10+r*side*(width*.5f+2.3f);k.y=.13f;metal.Box(k,new Vector3(.8f,2.3f,1.15f),f);glass.Box(k-r*side*.42f+Vector3.up*.55f,new Vector3(.035f,1.35f,.9f),f);
   }
   Vector3 signal=a+f*11+r*side*(width*.5f+1.0f);signal.y=.13f;
   metal.Box(signal,new Vector3(.14f,3.3f,.14f),f);metal.Box(signal+Vector3.up*2.6f,new Vector3(.42f,.85f,.36f),f);
   red.Box(signal+Vector3.up*3.18f-f*.19f,new Vector3(.22f,.19f,.025f),f);
   for(int j=0;j<3;j++){Vector3 bollard=a+f*(13+j*2.5f)+r*side*(width*.5f+.8f);bollard.y=.13f;metal.Box(bollard,new Vector3(.15f,.75f,.15f),f);}
  }
 }
 public static void Bake(){
  metal.Bake("Street furniture / metal",Borough.Paint(new Color(.17f,.20f,.20f)));stone.Bake("Street curbs",Borough.Paint(new Color(.48f,.47f,.44f)));wood.Bake("Street benches",Borough.Paint(new Color(.32f,.22f,.14f)));red.Bake("Street signals and hydrants",Borough.Paint(new Color(.65f,.12f,.07f)));glass.Bake("Street kiosk panels",Borough.Paint(new Color(.16f,.27f,.30f)));lamp=Borough.Paint(new Color(.85f,.78f,.57f));lamp.EnableKeyword("_EMISSION");bulbs.Bake("Street lamps",lamp);Lights(false);seen.Clear();
 }
 public static void Lights(bool night){if(lamp)lamp.SetColor("_EmissionColor",night?new Color(2.2f,1.55f,.7f):Color.black);}
}
