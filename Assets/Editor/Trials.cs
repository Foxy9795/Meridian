using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;
using System.Collections.Generic;
using static UnityEngine.Mathf;
public class Trials {
 public static void Run(){
 var scene=UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene);
 Physics.simulationMode=SimulationMode.Script;var sim=scene.GetPhysicsScene();
 var obj=new GameObject("test"); SceneManager.MoveGameObjectToScene(obj,scene);
 obj.AddComponent<SphereCollider>().radius=.35f;
 var b=obj.AddComponent<Rigidbody>(); b.useGravity=false;b.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;
 var j=obj.AddComponent<ConfigurableJoint>(); j.autoConfigureConnectedAnchor=false;
 j.xMotion=j.yMotion=j.zMotion=ConfigurableJointMotion.Limited;
 var wall=GameObject.CreatePrimitive(PrimitiveType.Cube);SceneManager.MoveGameObjectToScene(wall,scene);
 wall.transform.position=new Vector3(9,0,0);wall.transform.localScale=new Vector3(.1f,500,500);
 Physics.SyncTransforms();
 using var f=new StreamWriter("Evidence/physics.csv");
 f.WriteLine("method,hz,fps,speed,length,height,release,wall,maxStretch,peakEnergyGainPct,firstArcLossPct,releaseDelta,tunnels,invalid,inputDelayMs,finalSpeed");
 foreach(string kind in new[]{"joint","project","arc"})
 foreach(int hz in new[]{50,100,150})
 foreach(int fps in new[]{24,60,120})
 foreach(float speed in new[]{8,32,90})
 foreach(float len in new[]{14,58})
 foreach(float h in new[]{22,112})
 foreach(float release in new[]{.31f,1.23f})
 foreach(bool solid in new[]{false,true}){
 wall.SetActive(solid);Physics.SyncTransforms();
 var p=new Vector3(0,h-len,0);var v=Vector3.right*speed;
 b.position=p;b.linearVelocity=v;
 var a=p+Vector3.up*len; float error=0,gain=0,loss=0,delta=0,delay=0,dt=1f/hz;
 int tunnels=0,bad=0;bool held=false;
 float energy=0,y=0;
 for(int i=0;i<4*hz;i++){
 float time=i*dt,frame=Floor(time*fps+.00001f)/fps,local=frame%2;
 bool next=local<release;
 if(next&&!held){a=p+Vector3.up*len;y=p.y;energy=v.sqrMagnitude;
 j.connectedAnchor=a;j.linearLimit=new SoftJointLimit{limit=len};}
 var before=v;
 if(kind=="joint"){
 j.xMotion=j.yMotion=j.zMotion=next?ConfigurableJointMotion.Limited:ConfigurableJointMotion.Free;
 if(!next&&held)delta=Max(delta,(b.linearVelocity-before).magnitude);
 b.AddForce(Physics.gravity,ForceMode.Acceleration);sim.Simulate(dt);p=b.position;v=b.linearVelocity;
 }else{
 var prev=p;
 if(!next&&held)delta=Max(delta,(v-before).magnitude);
 if(next)Cable.Step(ref p,ref v,a,len,Physics.gravity,dt,kind=="arc");
 else{v+=Physics.gravity*dt;p+=v*dt;}
 if(solid&&prev.x<=8.6f&&p.x>8.6f){p.x=8.6f;v.x=0;}
 }
 if(!next&&held)delay=Max(delay,(time-Floor(frame/2)*2-release)*1000);
 held=next;
 if(held&&time<2&&!solid)loss=Max(loss,100*(energy-v.sqrMagnitude-19.62f*(p.y-y))/energy);
 if(held){error=Max(error,(p-a).magnitude-len);gain=Max(gain,100*(v.sqrMagnitude+19.62f*(p.y-y)-energy)/Max(1,energy));}
 if(solid&&p.x>9)tunnels=1;if(!float.IsFinite(p.magnitude+v.magnitude))bad=1;
 }
 f.WriteLine($"{kind},{hz},{fps},{speed},{len},{h},{release},{solid},{error},{gain},{loss},{delta},{tunnels},{bad},{delay},{v.magnitude}");
 }
 }
}

