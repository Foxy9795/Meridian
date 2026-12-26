using UnityEngine;
using System;

public partial class Flight {
 int archives;bool testArchive;
 readonly GameObject[] archiveObjects = new GameObject[10];
 readonly Vector3[] archivePoints = new Vector3[10];
 int archiveNear = -1;
 readonly string[] archiveNames = {"BATTERY", "LOWER MANHATTAN", "VILLAGE", "CHELSEA", "MIDTOWN", "COLUMBUS CIRCLE", "CENTRAL PARK", "HARLEM", "WASHINGTON HEIGHTS", "INWOOD"};
 readonly string[] archiveVoices = {"FERRY LOG", "ENGINEER", "NURSE", "LINEMAN", "DISPATCH", "TECHNICIAN", "VOLUNTEER", "OPERATOR", "MARA", "KITE"};
 readonly string[] archiveText = {
  "The harbor went dark first. The ferries kept moving by hand signals.",
  "The relay did not fail. Someone opened it from the control room.",
  "We carried insulin upstairs while the emergency lights faded.",
  "The grid was separated on purpose, to keep a surge from spreading.",
  "We lost the central channel. Couriers became our network that night.",
  "The backup batteries were real. Their maintenance reports were not.",
  "In the park, strangers shared blankets and counted every ambulance.",
  "A second surge came from the north. We had minutes to isolate it.",
  "I signed the isolation order. I did not know who would be left in the dark.",
  "The city remembers the silence. It should remember who kept it alive."
 };
 void ArchiveInit(){
  Vector3[] sites={new Vector3(600,0,-6500),new Vector3(356,0,-5559),new Vector3(40,0,-3430),new Vector3(-690,0,-1610),new Vector3(-26,0,56),new Vector3(-440,0,1020),new Vector3(114,0,3227),new Vector3(-320,0,7680),new Vector3(-930,0,10700),new Vector3(-1300,0,13740)};
  var shell=new Material(Shader.Find("Standard")); shell.color=new Color(.12f,.19f,.21f); shell.SetFloat("_Metallic",.55f); shell.SetFloat("_Glossiness",.48f);
  var accent=new Material(Shader.Find("Standard")); accent.color=new Color(.32f,.72f,.64f); accent.EnableKeyword("_EMISSION"); accent.SetColor("_EmissionColor",new Color(.08f,.35f,.27f));
  for(int i=0;i<sites.Length;i++){
   Vector3 roof=Roof(sites[i]+new Vector3(7,0,5)); var root=new GameObject("Archive " + archiveNames[i]); root.transform.position=roof-Vector3.up*1.01f; archiveObjects[i]=root;
   ArchivePart(root,PrimitiveType.Cube,new Vector3(0,.16f,0),new Vector3(.65f,.32f,.44f),shell);
   ArchivePart(root,PrimitiveType.Cube,new Vector3(0,.34f,0),new Vector3(.56f,.06f,.38f),accent);
   ArchivePart(root,PrimitiveType.Cube,new Vector3(0,.39f,0),new Vector3(.32f,.05f,.23f),shell);
   ArchivePart(root,PrimitiveType.Cylinder,new Vector3(.22f,.47f,0),new Vector3(.025f,.13f,.025f),accent);
   ArchivePart(root,PrimitiveType.Sphere,new Vector3(.22f,.62f,0),new Vector3(.09f,.09f,.09f),accent);
   archivePoints[i]=root.transform.position+Vector3.up*.4f;
  }
  ArchiveReset();
 }
 void ArchivePart(GameObject root,PrimitiveType type,Vector3 pos,Vector3 scale,Material material){
  var part=GameObject.CreatePrimitive(type); part.transform.SetParent(root.transform,false); part.transform.localPosition=pos; part.transform.localScale=scale; part.GetComponent<Renderer>().sharedMaterial=material; Destroy(part.GetComponent<Collider>());
 }
 void ArchiveReset(){ archiveNear=-1; for(int i=0;i<10;i++) if(archiveObjects[i]) archiveObjects[i].SetActive((archives&(1<<i))==0); }
 void ArchiveTick(float dt){
  archiveNear=-1; float nearest=3.5f;
  for(int i=0;i<10;i++){
   if(!archiveObjects[i])continue;
   bool available=(archives&(1<<i))==0; if(archiveObjects[i].activeSelf!=available)archiveObjects[i].SetActive(available);
   if(!available)continue;
   float d=Vector3.Distance(p,archivePoints[i]); if(d>=nearest)continue;
   Vector3 origin=p+Vector3.up*.25f, delta=archivePoints[i]-origin;
   if(Physics.Raycast(origin,delta.normalized,delta.magnitude))continue;
   nearest=d; archiveNear=i;
  }
  if(archiveNear>=0 && (auto?testArchive:Input.GetKeyDown(KeyCode.X))){
   int i=archiveNear;if(pin==archivePoints[i])pin=Vector3.zero; archives|=1<<i; archiveObjects[i].SetActive(false); archiveNear=-1;
   testArchive=false;rankPoints+=25;Radio(archiveVoices[i],archiveText[i],7);Checkpoint();
  }
 }
 void ArchiveHUD(){
  if(archiveNear>=0){Box(889,280,300,48,ink); TextAt(903,285,"X   READ FIELD LOG",14,mint,280); TextAt(903,305,archiveNames[archiveNear],12,Color.white,280);}
  for(int i=0;i<10;i++) if(archiveObjects[i] && archiveObjects[i].activeSelf && Vector3.Distance(p,archivePoints[i])<45){
   Vector3 q=cam.WorldToViewportPoint(archivePoints[i]+Vector3.up*.9f); if(q.z>0 && q.x>0 && q.x<1 && q.y>0 && q.y<1){float x=q.x*1280,y=(1-q.y)*720; Diamond(x,y,10,mint);}
  }
 }
 void ArchiveMap(Func<Vector3,Vector2> toMap){
  for(int i=0;i<10;i++) if((archives&(1<<i))==0 && archiveObjects[i]){Vector2 q=toMap(archivePoints[i]); if(q.x>=0&&q.x<=1280&&q.y>=0&&q.y<=720){Box(q.x-4,q.y-4,8,8,ink);Box(q.x-2,q.y-2,4,4,mint);}}
 }
}
