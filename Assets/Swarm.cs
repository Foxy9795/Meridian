using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Vector3;

public partial class Flight {
 class SwarmUnit { public GameObject obj; public Material light; public int hp, role; public float timer, wind, stun, phase; public Vector3 target; }
 readonly List<SwarmUnit> swarm=new List<SwarmUnit>();
 Vector3 swarmCenter; float swarmClock, swarmCombo, swarmTether; int swarmWave, swarmChain; bool swarmActive;
 void StartSwarm(Vector3 center){
  StopSwarm(); swarmCenter=center; swarmClock=swarmTether=swarmCombo=0; swarmChain=swarmWave=0; swarmActive=true; health=100; SpawnSwarmWave();
 }
 void SpawnSwarmWave(){
  int count=swarmWave==0?3:4;
  for(int i=0;i<count;i++){
   var u=new SwarmUnit(); u.role=i%3; u.hp=swarmWave==0?3:4; u.phase=i*6.28318f/count; u.timer=1.5f+i*.8f;
   u.obj=new GameObject("Rogue relay "+i); var shell=droneShell; u.light=Borough.Paint(u.role==0?new Color(1,.3f,.1f):u.role==1?new Color(.25f,.85f,1):new Color(1,.7f,.18f));
   u.light.EnableKeyword("_EMISSION");u.light.SetColor("_EmissionColor",u.light.color*.8f);
   Part("Housing",PrimitiveType.Sphere,zero,new Vector3(1.4f,.5f,1.1f),shell,u.obj.transform);
   Part("Core",PrimitiveType.Sphere,down*.15f,new Vector3(.65f,.3f,.65f),u.light,u.obj.transform);
   for(int j=0;j<4;j++){float a=j*Mathf.PI*.5f; Vector3 d=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a)); Part("Arm",PrimitiveType.Cube,d*.75f,new Vector3(.6f,.08f,.6f),shell,u.obj.transform);Part("Rotor",PrimitiveType.Cylinder,d*1.1f,new Vector3(.34f,.05f,.34f),u.light,u.obj.transform);}
   u.obj.transform.position=swarmCenter+new Vector3(Mathf.Cos(u.phase)*5,2,Mathf.Sin(u.phase)*5);swarm.Add(u);
  }
 }
 void StopSwarm(){foreach(var u in swarm){if(u.obj)Destroy(u.obj);if(u.light)Destroy(u.light);}swarm.Clear();swarmActive=false;}
 bool SwarmTick(float dt){
  if(!swarmActive)return false; swarmClock+=dt; swarmCombo-=dt; swarmTether-=dt;
  if(health<=0){p=swarmCenter+up*2;v=zero;health=100;flash=.5f;foreach(var u in swarm){u.hp=swarmWave==0?3:4;u.wind=0;u.timer=2;} Notify("KITE    Back on my feet. Let's try that again.");}
  bool hit=auto?testStrike:Input.GetKeyDown(KeyCode.E); bool pull=auto?testRepair:Input.GetKeyDown(KeyCode.F); testStrike=false;testRepair=false;
  SwarmUnit nearest=null;float best=1000;
  foreach(var u in swarm){if(!u.obj)continue;float d=Distance(p,u.obj.transform.position);if(d<best&&!Physics.Linecast(p,u.obj.transform.position)){best=d;nearest=u;}}
  if(hit&&strike<=0){strike=.38f; if(nearest!=null&&best<4.8f){swarmChain=swarmCombo>0?Mathf.Min(3,swarmChain+1):1;swarmCombo=1.3f;nearest.hp-=swarmChain==3?2:1;nearest.stun=.7f;nearest.wind=0;nearest.timer=1.5f;sound.Cue("hit");flash=.08f; if(nearest.hp<=0){Destroy(nearest.obj);Destroy(nearest.light);nearest.obj=null;sound.Cue("clear");}}}
  if(pull&&nearest!=null&&nearest.obj&&best<18&&swarmTether<=0){swarmTether=2;nearest.stun=1;nearest.wind=0;Vector3 dest=p+(nearest.obj.transform.position-p).normalized*2+up; if(!Physics.Linecast(nearest.obj.transform.position,dest))nearest.obj.transform.position=dest;sound.Cue("zip");}
  int alive=0;
  foreach(var u in swarm){if(!u.obj)continue;alive++;u.timer-=dt;u.stun-=dt;u.phase+=dt*(u.role==1?.8f:.45f);
   Vector3 pos=u.obj.transform.position;float radius=u.role==1?7:u.role==2?5:3.5f;Vector3 desired=p+new Vector3(Mathf.Cos(u.phase)*radius,1.5f+Mathf.Sin(swarmClock*2+u.phase)*.3f,Mathf.Sin(u.phase)*radius);
   if(Distance(desired,swarmCenter)>18)desired=swarmCenter+(desired-swarmCenter).normalized*18;
   if(u.stun<=0&&u.wind<=0){Vector3 step=Vector3.ClampMagnitude(desired-pos,dt*(u.role==1?5:3));if(!Physics.Linecast(pos,pos+step))pos+=step;}
   if(u.timer<=0&&u.wind<=0&&u.stun<=0&&Distance(p,pos)<11){u.wind=u.role==2?1.5f:1.1f;u.target=p;sound.Cue("alert");}
   if(u.wind>0){u.wind-=dt;if(u.wind<=0){float range=u.role==2?5:3.3f;if(Distance(p,u.target)<range&&Distance(pos,p)<12&&roll<=0&&!Physics.Linecast(p,pos)){health-=u.role==2?25:15;flash=.25f;v+=(p-pos).normalized*7+up*4;ground=false;}u.timer=2.4f+u.role*.6f;}}
   u.obj.transform.position=pos;u.obj.transform.rotation=Quaternion.Euler(0,swarmClock*90+u.phase*40,u.stun>0?25:0);u.light.SetColor("_EmissionColor",u.wind>0?Color.red*(1.5f+Mathf.Sin(swarmClock*25)):u.light.color*.8f);
  }
  if(alive==0){if(swarmWave==0){swarmWave=1;swarm.Clear();SpawnSwarmWave();Notify("MARA    More incoming. Stay moving!");}else{StopSwarm();return true;}}
  return false;
 }
 void SwarmHUD(){
  if(!swarmActive)return;
  int count=0;float threat=0;
  foreach(var u in swarm){
   if(!u.obj)continue;count++;var q=cam.WorldToViewportPoint(u.obj.transform.position+up*.9f);
   if(u.wind>0)threat=Mathf.Max(threat,1-u.wind/(u.role==2?1.5f:1.1f));
   if(q.z<0||q.x<.03f||q.x>.97f||q.y<.1f||q.y>.85f)continue;
   float a=q.x*1280-24,b=(1-q.y)*720;
   Box(a-2,b-2,52,8,ink);Box(a,b,48f*u.hp/(swarmWave==0?3:4),4,u.wind>0?alertRed:mint);
  }
  if(threat>0)Meter(threat,"Q    Incoming surge",alertRed);
  Box(40,559,402,66,ink);
  TextAt(56,568,"WAVE  "+(swarmWave+1)+" / 2      DRONES  "+count+"      COMBO  "+(swarmCombo>0?swarmChain:0),15,amber);
  TextAt(56,595,"E   Strike      F   Pull      Q   Evade",15,Color.white);
 }
}
