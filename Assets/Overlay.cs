using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;
public partial class Flight {
 Color mint=new Color(.39f,.93f,.83f),alertRed=new Color(1,.32f,.21f);
 void Diamond(float x,float y,float size,Color c){
  var m=GUI.matrix;GUIUtility.RotateAroundPivot(45,new Vector2(x,y));
  Box(x-size/2,y-size/2,size,size,c);Box(x-size/2+2,y-size/2+2,size-4,size-4,ink);GUI.matrix=m;
 }
 void Direct(Vector3 target,Color c){
  if(target==zero)return;
  var rel=cam.transform.InverseTransformPoint(target);
  Vector3 u=cam.WorldToViewportPoint(target);float d=Distance(p,target);
  if(d<4)return;
  float a=Clamp(u.x*1280,54,1226),b=Clamp((1-u.y)*720-26,152,552);
  bool behind=rel.z<0;
  if(behind){a=rel.x<0?54:1226;b=340;}
  if(a<416&&b<185)b=185;
  Diamond(a,b,18,c);
  if(behind||a==54||a==1226)TextAt(a+(a<640?-30:17),b-15,a<640?"‹":"›",21,c,28);
  string distance=d>=1000?(d*.001f).ToString("0.0")+" km":RoundToInt(d)+" m";
  Box(a-35,b+18,70,21,ink);TextAt(a-29,b+18,distance,14,Color.white,68);
 }
 void Meter(float amount,string label,Color color){
  Box(466,496,348,53,ink);TextAt(484,502,label,15,Color.white,326);
  Box(484,533,312,4,new Color(.28f,.35f,.37f));Box(484,533,312*Clamp01(amount),4,color);
 }
 void CampaignHUD(){
  if(raceActive){Direct(raceRoute[raceGate],amber);return;}
  Color accent=droneAttack>0?alertRed:amber;
  Box(34,32,384,94,new Color(.018f,.045f,.066f,.86f));
  Box(34,32,3,94,accent);TextAt(52,42,chapter==Patrol?"AFTER HOURS   /   "+contracts+" DELIVERIES":"BLACKOUT     /     "+(chapter+1).ToString("00")+"     "+titles[chapter].ToUpperInvariant(),13,accent,360);
  TextAt(52,68,objective,16,Color.white,356);
  for(int i=0;i<10;i++){Box(52+21*i,108,18,4,new Color(.29f,.35f,.4f));Box(52+21*i,108,18*Clamp01((health-10*i)*.1f),4,health<=30?alertRed:mint);}
  TextAt(275,98,rankPoints+"  REP",13,Color.white,130);
  if(chapter>=3){
   Box(1071,37,171,40,ink);TextAt(1084,43,dashCooldown>0?"DASH   "+dashCooldown.ToString("0.0")+" s":"ALT    AIR DASH",14,mint,156);
   Box(1085,68,142*(1-Clamp01(dashCooldown/DashInterval)),2,mint);
  }
  TextAt(51,130,"TAB    Journal       M    Map",13,Color.white,300);
  Direct(pin==zero?goal:pin,pin==zero?amber:mint);
  if(chapter==0&&droneAttack>0)Meter(1-droneAttack/1.25f,"Q     Evade",alertRed);
  if(chapter==1&&Close(goal))Meter(repairTime/2,"Hold E     Restart the relay",mint);
  if(chapter==2)Meter(trace/4,"SIGNAL     "+RoundToInt(100*Clamp01(trace/4))+"%",mint);
  if(chapter==3&&Close(goal,6)){
   Meter(0,"E     Synchronize     "+(syncCount+1)+" / 3",mint);
   Box(484+312*.345f,529,312*.31f,10,mint);Box(482+312*syncPulse,524,4,20,Color.white);
  }
  if(chapter==5)SwarmHUD();
  if(carrying)Meter(deliveryTimer/(chapter==4?75:ContractTime),"COOLANT     "+RaceClock(Max(0,deliveryTimer)),deliveryTimer<15?alertRed:mint);
  if(radioTime>0){
   Box(455,570,586,67,ink);TextAt(470,574,speaker,12,mint,360);TextAt(470,592,message,15,Color.white,554);
  }else if(chapter==0&&elapsed<14&&Distance(p,goal)>6){
   Box(329,604,622,40,ink);TextAt(350,613,"WASD   Move       SPACE   Jump       Hold left mouse to swing       Right mouse to zip",14,Color.white,607);
  }
 }
}
