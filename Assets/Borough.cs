using UnityEngine;
using UnityEngine.Rendering;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using static UnityEngine.Mathf;
using Watch=System.Diagnostics.Stopwatch;
public class Borough {
 public class Cell {
  public List<Lot> lots=new List<Lot>(); public Vector3 center;
  public MeshFilter filter; public Mesh baseMesh; public int level; public long bytes;
 }
 readonly Dictionary<Vector2Int,Cell> cells=new Dictionary<Vector2Int,Cell>();
 readonly List<Cell> active=new List<Cell>();
 public int count,loads,evictions,pending,verts; public float latency=2,peak,progress,seconds,colliderMs,uploadMs;
 public long cache; public Texture2D map; public bool lab;
 public const int size=128;
 public static Vector2Int Key(Vector3 p)=>new Vector2Int(FloorToInt(p.x/size),FloorToInt(p.z/size));
 public static Material Paint(Color color){
  var m=new Material(Shader.Find("Standard")); m.color=color;m.SetFloat("_Glossiness",.12f);return m;
 }
 static Material Street(string asset,float span,Color tint){
  var material=new Material(Resources.Load<Shader>("Surface"));
  material.SetTexture("_MainTex",Resources.Load<Texture2D>(asset));
  material.SetTexture("_Detail",Resources.Load<Texture2D>(asset+"Normal"));
  material.SetFloat("_Span",span);material.SetColor("_Tint",tint);return material;
 }
 static void PavingFrame(Mesh mesh){
  var tan=new Vector4[mesh.vertexCount];for(int i=0;i<tan.Length;i++)tan[i]=new Vector4(1,0,0,-1);mesh.tangents=tan;
 }
 public static MeshFilter Show(string name,Mesh mesh,Material mat,bool solid=false){
  var go=new GameObject(name);if(solid)go.AddComponent<MeshCollider>().sharedMesh=CollisionMesh.Prepare(mesh); var f=go.AddComponent<MeshFilter>();f.sharedMesh=mesh;
  go.AddComponent<MeshRenderer>().sharedMaterial=mat;
  return f;
 }
 void Add(Lot l){
  foreach(var v in l.points)l.center+=v;l.center/=l.points.Length;
  var k=Key(l.center);
  if(!cells.TryGetValue(k,out var c))cells[k]=c=new Cell{center=new Vector3(k.x+.5f,0,k.y+.5f)*size};
  c.lots.Add(l);count++;
 }
 static Vector3 Read(BinaryReader b)=>new Vector3(b.ReadSingle(),0,b.ReadSingle());
 static Mesh Ground(BinaryReader b,float y){
  var v=new Vector3[b.ReadInt32()];for(int i=0;i<v.Length;i++){v[i]=Read(b);v[i].y=y;}
  var t=new int[b.ReadInt32()];for(int i=0;i<t.Length;i++)t[i]=b.ReadInt32();
  Mesh m=new Mesh{indexFormat=IndexFormat.UInt32,vertices=v,triangles=t};m.RecalculateNormals();return m;
 }
 class Ribbon{
  List<Vector3> v=new List<Vector3>();List<int> t=new List<int>();
  public void Strip(Vector3 a,Vector3 b,float width,float y){
   Vector3 side=Vector3.Cross(Vector3.up,(b-a).normalized)*width*.5f;a.y=b.y=y;
   int i=v.Count;v.Add(a-side);v.Add(b-side);v.Add(b+side);v.Add(a+side);
   t.Add(i);t.Add(i+1);t.Add(i+2);t.Add(i);t.Add(i+2);t.Add(i+3);
  }
  public void Bake(string name,Material paint){
   if(v.Count==0)return;
   Mesh mesh=new Mesh{indexFormat=IndexFormat.UInt32};mesh.SetVertices(v);mesh.SetTriangles(t,0);mesh.RecalculateNormals();
   if(name=="Pavement")PavingFrame(mesh);
   mesh.UploadMeshData(true);
   Show(name,mesh,paint).GetComponent<Renderer>().shadowCastingMode=ShadowCastingMode.Off;
   v.Clear();t.Clear();
  }
 }
 public IEnumerator Load(bool test,StreetLife life){
  var clock=Watch.StartNew();lab=test;
  var roads=new Dictionary<Vector2Int,Ribbon[]>();
  void Road(Vector3 a,Vector3 b,float w){
   if((a-b).sqrMagnitude<.25f)return;
   var key=Key((a+b)/10f); // Five base cells per road tile.
   if(!roads.TryGetValue(key,out var group))roads[key]=group=new[]{new Ribbon(),new Ribbon(),new Ribbon()};
   var asphalt=group[0];var lines=group[1];var paint=group[2];
   w=Clamp(w,5,28);Vector3 f=(b-a).normalized,r=Vector3.Cross(Vector3.up,f);
   asphalt.Strip(a-f*w*.42f,b+f*w*.42f,w,.041f);
   float length=(b-a).magnitude;
   if(length>19){
    for(int j=-1;j<=1;j+=2)paint.Strip(a+f*5+j*r*(w*.5f-.42f),b-f*5+j*r*(w*.5f-.42f),.115f,.061f);
    for(float d=7;d<length-9;d+=8)lines.Strip(a+f*d,a+f*(d+3),.15f,.063f);
    if(length>35)for(float x=-w*.42f;x<w*.42f;x+=1.15f)paint.Strip(a+f*6+r*x,a+f*9+r*x,.55f,.066f);
   }
   if(life)life.Register(a,b,w);if(!test)StreetSet.Register(a,b,w);
  }
  if(test){
   var rng=new System.Random(41);
   for(int i=-7;i<7;i++)for(int j=-10;j<10;j++){
    float x=i*64+10,z=j*63+10,w=rng.Next(32,45),d=rng.Next(34,44);
    Add(new Lot{id=count,height=rng.Next(25,150),points=new[]{new Vector3(x,0,z),new Vector3(x,0,z+d),new Vector3(x+w,0,z+d),new Vector3(x+w,0,z)}});
    Road(new Vector3(i*64,0,j*63),new Vector3(i*64,0,j*63+63),14);
    Road(new Vector3(i*64,0,j*63),new Vector3(i*64+64,0,j*63),14);
   }
   var ground=GameObject.CreatePrimitive(PrimitiveType.Cube);ground.transform.localScale=new Vector3(1400,2,1500);ground.transform.position=Vector3.down;ground.GetComponent<Renderer>().sharedMaterial=Paint(new Color(.52f,.48f,.43f));
  }else{
   using var b=new BinaryReader(File.OpenRead(Path.Combine(Application.streamingAssetsPath,"city.bin")));
   int n=b.ReadInt32();
   for(int i=0;i<n;i++){
    var l=new Lot{id=b.ReadInt32(),height=b.ReadSingle(),points=new Vector3[b.ReadInt32()]};
    for(int j=0;j<l.points.Length;j++)l.points[j]=Read(b);Add(l);
   }
   var district=new List<Lot>();
   foreach(var c in cells.Values)foreach(var lot in c.lots)if(lot.center.sqrMagnitude<180*180)district.Add(lot);
   Marquee.Install(district);
   int k=0;
   foreach(var p in new[]{new Vector3(475,0,-956),new Vector3(1055,0,-228),new Vector3(356,0,-5559)}){
    Lot best=null;float cost=400*400;
    foreach(var c in cells.Values)foreach(var l in c.lots){
     float score=(p-l.center).sqrMagnitude-Max(0,l.height-100)*130;
     if(score<cost){best=l;cost=score;}
    }
    k++;if(best!=null){best.landmark=k;best.height=k==1?378:k==2?264:417;Debug.Log("Tower "+k+" "+best.center);}
   }
   yield return null;
   n=b.ReadInt32();for(int i=0;i<n;i++){
    float w=b.ReadSingle();int m=b.ReadInt32();Vector3 a=default;
    for(int j=0;j<m;j++){Vector3 p=Read(b);if(j>0)Road(a,p,w);a=p;}
   }
   var baseLand=Ground(b,0);PavingFrame(baseLand);Show("Quays",baseLand,Street("Pavement",4,Color.white),true);
   var parks=Ground(b,.025f);Gardens.Create(parks);PavingFrame(parks);Show("Parks",parks,Street("Park",7,new Color(.76f,.92f,.67f)));
   map=new Texture2D(2,2);map.LoadImage(File.ReadAllBytes(Path.Combine(Application.streamingAssetsPath,"map.png")));
   Debug.Log("Read "+count+" lots and "+n+" streets in "+clock.ElapsedMilliseconds+" ms");
  }
  if(!test)StreetSet.Bake();var streetMat=Street("Road",5,Color.white);var yellow=Paint(new Color(.95f,.7f,.18f));var white=Paint(new Color(.89f,.85f,.72f));
  var roadTime=Watch.StartNew();
  foreach(var group in roads.Values){
   group[0].Bake("Pavement",streetMat);group[1].Bake("Lanes",yellow);group[2].Bake("Crossings",white);
   if(roadTime.ElapsedMilliseconds>22){yield return null;roadTime.Restart();}
  }
  Debug.Log("Street tiles "+roads.Count);roads.Clear();
  var tick=Watch.StartNew();int done=0;
  foreach(var c in cells.Values){
   c.baseMesh=CityArt.Build(c.lots,0);verts+=c.baseMesh.vertexCount;
   long t=clock.ElapsedTicks;
   c.filter=Show("Block",c.baseMesh,CityArt.Surface,true);

   colliderMs+=(clock.ElapsedTicks-t)*1000f/Watch.Frequency;
   t=clock.ElapsedTicks;c.baseMesh.UploadMeshData(true);uploadMs+=(clock.ElapsedTicks-t)*1000f/Watch.Frequency;
   progress=(float)++done/cells.Count;
   if(tick.ElapsedMilliseconds>30){yield return null;tick.Restart();}
  }
  Physics.SyncTransforms();seconds=clock.ElapsedMilliseconds*.001f;
  Debug.Log($"Ready {cells.Count} cells {count} lots {verts} verts in {seconds}s collision {colliderMs}ms upload submission {uploadMs}ms");
 }
 public int Active=>active.Count;
 Vector3 last;
 public void Stream(Vector3 p,Vector3 v){
  p.y=v.y=0;
  float lead=Clamp(.35f+latency*.001f*Min(18,pending+2),.35f,1.5f);
  var accel=Vector3.ClampMagnitude((v-last)/Max(.001f,Time.deltaTime),30);last=v;
  var future=p+v*lead+accel*(.5f*lead*lead);
  var key=Key(p);Cell next=null;float best=float.MaxValue;int level=0;
  bool pressure=cache>64*1024*1024||latency>9||pending>28;
  pending=0;
  for(int i=active.Count-1;i>=0;i--){
   var c=active[i];if((p-c.center).sqrMagnitude<(pressure?280*280:365*365)&&cache<96*1024*1024)continue;
   Object.Destroy(c.filter.sharedMesh);c.filter.sharedMesh=c.baseMesh;cache-=c.bytes;c.bytes=0;c.level=0;active.RemoveAt(i);evictions++;
  }
  for(int x=-3;x<=3;x++)for(int z=-3;z<=3;z++){
   if(!cells.TryGetValue(key+new Vector2Int(x,z),out var c))continue;
   float d=Min((c.center-p).magnitude,(c.center-future).magnitude+12);
   int target=d<115&&!pressure?2:d<(pressure?165:240)?1:0;
   if(target<=c.level)continue;pending++;
   if(d<best){best=d;next=c;level=target;}
  }
  if(next==null||cache>90*1024*1024)return;
  var timer=Watch.StartNew();
  Mesh mesh=CityArt.Build(next.lots,level);long bytes=mesh.vertexCount*48L+mesh.GetIndexCount(0)*4L;
  mesh.UploadMeshData(true);
  Mesh old=next.filter.sharedMesh;next.filter.sharedMesh=mesh;
  if(next.level>0)Object.Destroy(old);else active.Add(next);
  cache+=bytes-next.bytes;next.bytes=bytes;next.level=level;loads++;
  float ms=(float)timer.Elapsed.TotalMilliseconds;latency=Lerp(latency,ms,.12f);peak=Max(peak,ms);
 }
}

