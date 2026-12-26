using System;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;
using System.Collections;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;

public partial class Flight:MonoBehaviour {
 Borough city=new Borough();StreetLife life;Runner hero;Soundscape sound; Camera cam;Light sun;LineRenderer line;
 Vector3 p,v,anchor,wall,forwardDir,move,safe;float yaw,pitch=12,rope,zip,air,landing,roll,elapsed,reattach,attached,wallLock;
 bool hooked,ground,jump,zipKey,swing,fast,dive,glide,crawl,debug,assist=true,hud=true;string mode="idle",page="loading";
 float x,z,volume=.55f,sensitivity=2;int frames;
 static bool Flag(string arg)=>Array.IndexOf(Environment.GetCommandLineArgs(),arg)>=0;
 bool auto,lab;
 IEnumerator Start(){
  auto=Flag("-verify")||Flag("-journey");lab=Flag("-lab")||!File.Exists(Path.Combine(Application.streamingAssetsPath,"city.bin"));
  QualitySettings.vSyncCount=0;Application.targetFrameRate=auto?-1:60;QualitySettings.shadowDistance=115;QualitySettings.shadows=ShadowQuality.HardOnly;QualitySettings.antiAliasing=2;
  Time.fixedDeltaTime=.01f;Time.maximumDeltaTime=.1f;
  cam=new GameObject("Eye").AddComponent<Camera>();cam.gameObject.AddComponent<AudioListener>();if(auto)cam.gameObject.AddComponent<MixAudit>();cam.gameObject.AddComponent<Optics>();cam.nearClipPlane=.12f;cam.farClipPlane=1500;
  cam.backgroundColor=new Color(.73f,.83f,.89f);cam.clearFlags=CameraClearFlags.Skybox;RenderSettings.skybox=new Material(Resources.Load<Shader>("Horizon"));RenderSettings.skybox.SetTexture("_Sky",Resources.Load<Texture2D>("Sky"));
  sun=new GameObject("Evening").AddComponent<Light>();sun.type=LightType.Directional;sun.shadows=LightShadows.Hard;sun.shadowStrength=.88f;sun.shadowBias=.12f;sun.shadowNormalBias=.24f;QualitySettings.shadowCascades=2;
  sun.transform.rotation=Quaternion.Euler(34,37,0);sun.color=new Color(1,.83f,.64f);sun.intensity=1.16f;
  RenderSettings.ambientMode=AmbientMode.Trilight;RenderSettings.ambientSkyColor=new Color(.69f,.77f,.88f);
  RenderSettings.ambientEquatorColor=new Color(.44f,.48f,.54f);RenderSettings.ambientGroundColor=new Color(.28f,.26f,.27f);
  RenderSettings.fog=true;RenderSettings.fogMode=FogMode.Linear;RenderSettings.fogStartDistance=175;RenderSettings.fogEndDistance=1380;RenderSettings.fogColor=cam.backgroundColor;
  life=gameObject.AddComponent<StreetLife>();
  yield return city.Load(lab,life);
  hero=new GameObject("Kite").AddComponent<Runner>();sound=gameObject.AddComponent<Soundscape>();
  line=new GameObject("Filament").AddComponent<LineRenderer>();line.material=Borough.Paint(new Color(1,.89f,.52f));line.material.EnableKeyword("_EMISSION");line.material.SetColor("_EmissionColor",new Color(.7f,.52f,.17f));line.widthMultiplier=.059f;line.positionCount=10;line.enabled=false;
  LoadOptions();ResetPlayer();InitStory();Page("title");View(1);
  Debug.Log($"Meridian {SystemInfo.graphicsDeviceName} {Screen.width}x{Screen.height} {SystemInfo.graphicsDeviceType} lab={lab} hand={hero.Wrist}");
  if(!lab){cam.transform.position=new Vector3(-76,248,-165);cam.transform.rotation=Quaternion.Euler(19,18,0);}
  if(auto)StartCoroutine(Verify());
 }
 void ResetPlayer(){
  p=safe=new Vector3(0,69,-30);if(!lab){safe=Roof(new Vector3(0,0,-30));p=safe+up*2;}
  charging=false;charge=grace=jumpBuffer=armLength=0;v=wall=zero;elapsed=roll=zip=air=landing=reattach=wallLock=0;hooked=ground=false;yaw=0;pitch=10;forwardDir=forward;
 }
 Vector3 Roof(Vector3 point){
  point.y=700;return Physics.Raycast(point,down,out var h,800)?h.point+up*1.01f:new Vector3(point.x,1,point.z);
 }
 void Page(string name){
  page=name;bool play=name=="play";
  Cursor.lockState=play&&!auto?CursorLockMode.Locked:CursorLockMode.None;Cursor.visible=!play&&!auto;
  if(!play){jump=zipKey=swing=false;if(sound)sound.Silence();}
 }
 void Update(){
  if(page=="loading")return;
  if(!auto&&page!="intro"&&page!="outro")Keys();
  if(PresentationTick(Time.unscaledDeltaTime))return;
  if(page!="play"){if(page=="photo")Photo();return;}
  float dt=Time.deltaTime;elapsed+=dt;
  if(!auto){
   if(Abs(Input.GetAxisRaw("Mouse X"))+Abs(Input.GetAxisRaw("Mouse Y"))>.025f)lookUntil=Time.unscaledTime+1.1f;
   yaw+=Input.GetAxisRaw("Mouse X")*sensitivity;pitch=Clamp(pitch-Input.GetAxisRaw("Mouse Y")*sensitivity,-68,82);
   x=Input.GetAxisRaw("Horizontal");z=Input.GetAxisRaw("Vertical");
   zipKey|=Input.GetMouseButtonDown(1);swing=Input.GetMouseButton(0);
   fast=Input.GetKey(KeyCode.LeftShift);crawl=Input.GetKey(KeyCode.C);dive=Input.GetKey(KeyCode.LeftControl);glide=Input.GetKey(KeyCode.G);
   TakeoffInput();
   if(Input.GetKeyDown(KeyCode.Q)&&roll<=0){roll=.6f;if(ground)v+=(move==zero?Cross(up,forwardDir):move)*12;}
  }
  forwardDir=Quaternion.Euler(0,yaw,0)*forward;
  move=ClampMagnitude(z*forwardDir+x*Cross(up,forwardDir),1);
  city.Stream(p,v);life.Tick(p,dt);DashTick(dt);Story(dt);if(!lab){RaceTick(dt);ArchiveTick(dt);}
  sound.Mix(v.magnitude,p.y,mode,volume);View(dt);frames++;
 }
 void View(float dt){
  float speed=v.magnitude;var body=hero.transform;Vector3 normal=wall!=zero?wall:up;
  var dir=ProjectOnPlane(v,normal);if(dir.sqrMagnitude<1)dir=ProjectOnPlane(forwardDir,normal);
  if(dir.sqrMagnitude<.01f)dir=up;
  body.position=p-up*.98f;
  if(wall!=zero){body.position-=wall*.12f;dir=-wall;normal=up;}
  body.rotation=SlerpRotation(body.rotation,Quaternion.LookRotation(dir,normal),dt);

  if(hooked)body.rotation*=Quaternion.Euler(0,0,Clamp(-Dot((anchor-p).normalized,body.right)*8,-7,7)*Min(1,dt*16));
  hero.Pose(mode,speed,roll>0?.6f-roll:elapsed,anchor);
  line.enabled=hooked||zip>0;
  if(line.enabled){
   var wrist=hero.Wrist;
   for(int i=0;i<10;i++){float f=i/9f*Min(1,attached*18);line.SetPosition(i,Vector3.Lerp(wrist,anchor,f)-up*(Sin(f*PI)*Clamp(rope-Distance(p,anchor),0,3)*.5f));}
  }
  CameraRig(dt,speed);
 }
 static Quaternion SlerpRotation(Quaternion a,Quaternion b,float dt)=>Quaternion.Slerp(a,b,1-Exp(-16*dt));
 bool Acquire(bool quick){
  float best=-10000;Vector3 chosen=zero;
  var intent=(forwardDir+move*.45f+v.normalized*.35f).normalized;
  for(int i=0;i<63;i++){
   float angle=(i%9-4)*14;
   var dir=Quaternion.Euler(quick?Clamp(pitch-10-i/9*10,-78,25):-22-i/9*10,yaw+angle,0)*forward;
   if(!Physics.Raycast(p,dir,out var h,128)||h.distance<5||h.normal.y<-.3f)continue;
   if(!quick&&(h.point.y<p.y+6||h.distance<12))continue;
   float rise=h.point.y-p.y;
   float score=Dot(intent,dir)*(quick?39:17)-Abs(angle)*.09f-Abs(h.distance-(quick?46:58))*.23f+rise*(quick?.08f:.32f);
   if(!quick)score-=Max(0,h.distance-rise-p.y+7)*1.35f;
   if(score>best){best=score;chosen=h.point;}
  }
  if(best<-9000)return false;
  anchor=chosen;rope=Distance(anchor,p);attached=0;wall=zero;ground=false;
  if(quick){zip=Min(1.8f,rope/52+.2f);hooked=false;}
  else {hooked=true;if(assist&&p.y<6&&v.y<4){v.y=12;v+=forwardDir*6;}}
  sound.Cue(quick?"zip":"attach");return true;
 }
 void FixedUpdate(){
  if(page!="play"||travelTest)return;
  const float dt=.01f;landing-=dt;roll-=dt;wallLock-=dt;reattach-=dt;attached+=dt;
  if(!swing&&hooked){hooked=false;sound.Cue("release");}
  if(zipKey){Acquire(true);zipKey=false;}
  if(wall==zero&&swing&&!hooked&&zip<=0&&reattach<=0){if(!Acquire(false))reattach=.1f;}
  if(ground)grace=.095f;else grace-=dt;
  if(jump){jumpBuffer=.13f;jump=false;}
  jumpBuffer-=dt;windup-=dt;
  if(jumpBuffer>0&&(ground||wall!=zero||zip>0||hooked||grace>0))Leap();
  if(wall!=zero&&(!Physics.Raycast(p,-wall,1.1f)||(!fast&&!crawl&&!(assist&&swing)))){
   if(fast&&v.y>0)v=up*8-wall*8;
   wall=zero;wallLock=.18f;
  }
  Vector3 start=p,next=p;
  if(zip>0||hooked){
   var d=anchor-p;
   if(Physics.Raycast(p,d.normalized,Max(0,d.magnitude-.18f))){zip=0;hooked=false;reattach=.12f;}
  }
  if(zip>0){
   zip-=dt;v=Vector3.MoveTowards(v,(anchor-p).normalized*61,185*dt);next+=v*dt;mode="zip";
   if(Distance(anchor,p)<2)zip=0;
  }else if(hooked){
   Vector3 force=down*19.62f+ProjectOnPlane(move,anchor-p)*(assist?14:6)-v*.018f;
   if(assist&&v.magnitude<22)force+=ProjectOnPlane(forwardDir,anchor-p)*6;
   if(assist){
    // Powered ratchet takes up slack, then reels in near the street.
    rope=Max(3,Min(rope,Distance(p,anchor)+.015f));
    if(p.y<8)rope=Max(3,rope-dt*Min(8,8-p.y));
    if(attached>1.05f&&Dot(anchor-p,forwardDir)<-6){hooked=false;reattach=.08f;}
   }
   Cable.Step(ref next,ref v,anchor,rope,force,dt);mode="swing";
  }else if(wall!=zero){
   var along=Cross(up,wall);
   v=(up*(swing&&assist&&z==0?1:z)+along*x).normalized*(crawl?3:16);next+=v*dt;mode=crawl?"climb":"wall";
  }else if(ground){
   v=Vector3.MoveTowards(ProjectOnPlane(v,up),move*(fast?16:6),dt*42);next+=v*dt;
   mode=charging?"charge":landing>0?"land":v.sqrMagnitude>1?"run":"idle";
  }else{
   mode=dive?"dive":glide?"glide":v.y>0?"jump":"fall";
   v+=(down*(dive?41:19.62f)+move*9-v*.024f)*dt;
   if(glide&&v.y<0){float lift=Min(25,ProjectOnPlane(v,up).magnitude*1.24f);v+=ProjectOnPlane(up,v).normalized*lift*dt;}
   v=ClampMagnitude(v,88);next+=v*dt;
  }
  bool wasGround=ground;ground=false;
  var delta=next-start;
  for(int i=0;i<3&&delta.sqrMagnitude>.0000001f;i++){
   if(!Physics.CapsuleCast(p-down*.54f,p+down*.54f,.43f,delta.normalized,out var hit,delta.magnitude+.015f)){p+=delta;break;}
   float advance=Clamp(hit.distance-.014f,0,delta.magnitude);p+=delta.normalized*advance;
   delta=ProjectOnPlane(delta-delta.normalized*advance,hit.normal);v=ProjectOnPlane(v,hit.normal);
   if(Abs(hit.normal.y)<.22f&&(fast||crawl||(assist&&swing))&&wallLock<=0){wall=hit.normal;hooked=false;zip=0;}
   if(hit.normal.y>.65f)ground=true;
  }
  if(wall==zero&&v.y<=.1f&&Physics.Raycast(p,down,out var floor,1.08f)&&floor.normal.y>.64f){
   ground=true;p.y=floor.point.y+.98f;v.y=0;
  }
  if(ground){
   if(!wasGround&&air>.16f){landing=.17f;landPulse=.26f;sound.Cue("land");}
   air=0;safe=p;wall=zero;
  }else air+=dt;
  if(p.y<-2||!float.IsFinite(p.sqrMagnitude)){p=safe+up*3;v=wall=zero;zip=0;hooked=false;}
  if(roll>0)mode="roll";
  if(strike>0)mode="attack";
 }
}

