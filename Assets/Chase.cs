using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;
public partial class Flight {
 float lookUntil,bank,camTilt,armLength,landPulse,lensKick,charge,windup,grace,jumpBuffer;
 bool charging,cinematic=true;Vector3 lastVelocity;
 void TakeoffInput(){
  if(Input.GetKeyDown(KeyCode.Space)){
   if(fast&&ground){charging=true;charge=0;}else jumpBuffer=.13f;
  }
  if(charging){
   charge=Min(1,charge+Time.deltaTime/.72f);
   if(!Input.GetKey(KeyCode.Space)||!ground){jumpBuffer=.13f;charging=false;}
  }
 }
 void Leap(){
  bool launch=zip>0;
  if(launch){
   float accuracy=1-Clamp01(Distance(p,anchor)/25);
   v=forwardDir*(25+accuracy*15)+up*(13+accuracy*9);
  }else if(wall!=zero){
   v=up*16+wall*14+ProjectOnPlane(v,up)*.55f;
  }else if(hooked){
   // A kick converts some horizontal momentum into height. Plain release is untouched.
   v=Quaternion.AngleAxis(-13,Cross(up,ProjectOnPlane(v,up).normalized))*v;
   reattach=.27f;
  }else{
   v=ProjectOnPlane(v,up)+up*(13+charge*21)+forwardDir*(3+charge*10);
  }
  lensKick=launch?7:3+charge*5;windup=.23f;
  charge=grace=jumpBuffer=zip=0;ground=hooked=charging=false;wall=zero;wallLock=.28f;sound.Cue("jump");
 }
 void CameraRig(float dt,float speed){
  Vector3 flat=ProjectOnPlane(v,up);
  bool handsOff=Time.unscaledTime>lookUntil;
  float effort=cinematic?1:0;
  if(!auto&&cinematic&&handsOff&&wall==zero){
   if(flat.sqrMagnitude>64&&z>.1f&&Abs(x)<.4f){
    float desired=Atan2(flat.x,flat.z)*Rad2Deg;
    yaw+=Clamp(DeltaAngle(yaw,desired),-40,40)*(1-Exp(-2.6f*dt));
   }
   pitch=Mathf.Lerp(pitch,ground?8:12,1-Exp(-1.45f*dt));
   if(chapter==0&&!lab&&Distance(p,encounter)<7&&strike>0){
    var to=encounter-p;
    yaw=LerpAngle(yaw,Atan2(to.x,to.z)*Rad2Deg,1-Exp(-4*dt));
   }
  }
  var side=Cross(up,forwardDir);
  float lateral=Dot((v-lastVelocity)/Max(dt,.001f),side);lastVelocity=v;
  bank=Mathf.Lerp(bank,effort*Clamp(-lateral*.1f-Dot(v,side)*.085f,-5,5),1-Exp(-3.5f*dt));
  float bias=ground?0:Clamp(-v.y*(dive?.64f:.44f),-18,38);
  camTilt=Mathf.Lerp(camTilt,effort*bias*(handsOff?1:.35f),1-Exp(-4.5f*dt));
  float impact=Sin(PI*Clamp01(landPulse/.26f));landPulse=Max(0,landPulse-dt);
  lensKick=Mathf.MoveTowards(lensKick,0,dt*15);
  Quaternion rot=Quaternion.Euler(Clamp(pitch+camTilt,-72,81),yaw,bank);
  float ratio=SmoothStep(0,1,InverseLerp(3,65,speed));
  float targetLength=4.3f+3.3f*ratio+(glide?.6f:0)-charge*.62f;
  var aim=p+up*(.69f-.16f*impact-.23f*charge);
  var back=rot*Vector3.back*targetLength+rot*right*Mathf.Lerp(.66f,.18f,ratio);
  if(wall!=zero)back=wall*4.6f+ProjectOnPlane(back,wall)*.27f-up*1.7f;
  float limit=back.magnitude;
  if(Physics.SphereCast(aim,.2f,back.normalized,out var h,limit))limit=Max(.12f,h.distance-.12f);
  armLength=armLength==0?limit:Min(limit,Mathf.Lerp(armLength,limit,1-Exp(-7*dt)));
  cam.transform.position=aim+back.normalized*armLength;
  cam.transform.rotation=wall==zero?rot:Quaternion.LookRotation(aim-cam.transform.position,up);
  cam.fieldOfView=Mathf.Lerp(cam.fieldOfView,57+ratio*16+effort*(lensKick-charge*6-impact*2),1-Exp(-6*dt));
 }
}
