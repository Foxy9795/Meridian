using UnityEngine;
using System;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;

public partial class Flight {
 const int Finale=6,Patrol=7;
 readonly string[] titles={"First responder","The street relay","Follow the signal","The roof exchange","Cold chain","The last block","Second current","Open patrol"};
 readonly Vector3[] stations=new Vector3[3];
 Vector3 arena,package,clinic;
 float trace,traceZ,syncPulse,stageAge,dashCooldown,deliveryTimer,radioTime,objectiveHold;
 int syncCount,rankPoints,contracts;
 bool traceStarted,carrying,testPulse,testDash,choice,clockStarted;
 string speaker="",message="";
 LineRenderer traceLine;
 TrailRenderer exhaust;
 GameObject parcel,terminal;
 Vector3 contractStart,contractEnd;
 string[] dispatchNames={"Battery Park","Lower Manhattan","Greenwich Village","Chelsea","Midtown","Columbus Circle","Central Park","Harlem","Washington Heights","Inwood"};
 Vector3[] dispatchLocations={new Vector3(600,0,-6500),new Vector3(356,0,-5559),new Vector3(40,0,-3430),new Vector3(-690,0,-1610),new Vector3(-26,0,56),new Vector3(-440,0,1020),new Vector3(114,0,3227),new Vector3(-320,0,7680),new Vector3(-930,0,10700),new Vector3(-1300,0,13740)};
 void Radio(string from,string words,float duration=5){
  speaker=from;message=words;radioTime=duration;
 }
 Vector3 Landing(Vector3 center){
  var original=Roof(center);
  for(int r=0;r<=24;r+=2)for(int a=0;a<(r==0?1:16);a++){
   float angle=a*PI/8;
   Vector3 q=Roof(center+new Vector3(r*Cos(angle),0,r*Sin(angle)));
   if(q.y<6||q.y>105)continue;
   bool clear=true;
   for(int j=0;j<8;j++){
    float t=j*PI/4;
    if(Abs(Roof(q+new Vector3(3*Cos(t),0,3*Sin(t))).y-q.y)>.1f){clear=false;break;}
   }
   if(clear)return q;
  }
  return original;
 }
 void BuildCampaign(){
  stations[0]=Landing(new Vector3(-55,0,401));
  stations[1]=Landing(new Vector3(-52,0,434));
  stations[2]=Landing(new Vector3(-54,0,482));
  package=Landing(new Vector3(-50,0,558));clinic=Landing(new Vector3(-51,0,357));
  arena=Roof(new Vector3(-28,0,140));
  parcel=new GameObject("Cold storage");
  Part("Housing",PrimitiveType.Cube,down*.56f,new Vector3(1.2f,.75f,.77f),droneShell,parcel.transform);
  for(int i=-1;i<=1;i+=2)Part("Latch",PrimitiveType.Cube,down*.54f+right*i*.42f,new Vector3(.065f,.8f,.8f),beaconPaint,parcel.transform);
  Part("Seal",PrimitiveType.Cube,down*.158f,new Vector3(.42f,.03f,.14f),beaconPaint,parcel.transform);
  terminal=new GameObject("Switchboard");
  Part("Base",PrimitiveType.Cube,down*.15f,new Vector3(1.9f,1.7f,.8f),droneShell,terminal.transform);
  for(int i=-1;i<=1;i++)Part("Bus",PrimitiveType.Cube,right*i*.51f,new Vector3(.31f,.98f,.83f),beaconPaint,terminal.transform);
  traceLine=new GameObject("Signal lock").AddComponent<LineRenderer>();
  traceLine.sharedMaterial=beaconPaint;traceLine.widthMultiplier=.055f;traceLine.positionCount=2;
  exhaust=drone.AddComponent<TrailRenderer>();exhaust.sharedMaterial=droneLight;exhaust.time=.38f;exhaust.startWidth=.19f;exhaust.endWidth=0;exhaust.minVertexDistance=.15f;
  Debug.Log($"Blackout exchange {stations[0]} {stations[1]} {stations[2]} pickup {package} clinic {clinic} arena {arena}");
 }
 void CampaignEnter(){
  stageAge=syncCount=0;traceZ=88;trace=syncPulse=deliveryTimer=objectiveHold=0;
  clockStarted=traceStarted=carrying=false;traceLine.enabled=false;
  exhaust.emitting=chapter==2;exhaust.Clear();
  drone.SetActive(chapter==0||chapter==2);drone.transform.position=chapter==0?encounter+up:new Vector3(-26,9,traceZ);
  beacon.SetActive(chapter==1||chapter==3||chapter==4||chapter==Patrol);
  parcel.SetActive(chapter==4||chapter==Patrol);terminal.SetActive(chapter==Finale);
  beaconPaint.SetColor("_EmissionColor",new Color(.65f,.31f,.04f));
  StopSwarm();
  switch(chapter){
   case 0: goal=encounter;objective="Reach the inspection drone";break;
   case 1: goal=repair;objective="Restart the relay   /   Hold E";break;
   case 2: goal=drone.transform.position;objective="Catch the scout and hold F to trace it";break;
   case 3: goal=stations[0];objective="Climb to the rooftop receivers";break;
   case 4: goal=package;parcel.transform.position=package;beacon.transform.position=clinic;objective="Pick up the medical case   /   E";break;
   case 5: goal=arena;objective="Secure the intersection";StartSwarm(arena);break;
   case Finale:goal=terminal.transform.position=arena+forward*5;objective="Choose where to send the reserve";break;
   default:NewContract();break;
  }
  if(chapter==1||chapter==3)beacon.transform.position=goal;
 }
 void Advance(int next,string who,string text){
  rankPoints+=100;SetChapter(next);sound.Cue("clear");Radio(who,text,6);
  Checkpoint();
 }
 void NewContract(){
  int index=(contracts*3+(choice?5:3))%dispatchLocations.Length;
  contractStart=Roof(dispatchLocations[index]);contractEnd=Roof(dispatchLocations[(index+1)%dispatchLocations.Length]);
  parcel.transform.position=contractStart;beacon.transform.position=contractEnd;
  carrying=false;goal=contractStart;objective="Courier pickup   /   "+dispatchNames[index];
 }
 bool Close(Vector3 at,float range=5){
  return Distance(p,at)<range&&!Physics.Linecast(p,at+up*.15f);
 }
 void CampaignTick(float dt,bool action){
  bool hold=auto?testRepair:Input.GetKey(KeyCode.F);
  bool press=auto?testPulse:Input.GetKeyDown(KeyCode.F);testPulse=false;
  if(chapter==2){
   if(Distance(p,goal)<36)traceStarted=true;
   if(traceStarted)traceZ=Min(385,traceZ+dt*(Distance(p,goal)>30?9:15));
   goal=drone.transform.position=new Vector3(-27+3*Sin(traceZ*.04f),8+Sin(traceZ*.06f)*2,traceZ);
   drone.transform.rotation=Quaternion.Euler(10,180,Sin(traceZ*.07f)*14);
   foreach(var motor in droneParts)motor.Rotate(0,1200*dt,0);
   bool visible=Close(goal,35);traceLine.enabled=visible&&hold;
   if(traceLine.enabled){
    traceLine.SetPosition(0,hero.Wrist);traceLine.SetPosition(1,goal);trace+=dt;
   }
   objective=visible?"Hold F to copy the scout's signal":"Close to within 35 m of the scout";
   if(trace>=4&&traceZ>=220&&visible)Advance(3,"KITE","The scout's copying our grid key. I'll change it from the roof.");
   else if(trace>=4)objective="Stay with the scout until the handoff";
   return;
  }
  if(chapter==3){
   syncPulse=Repeat(syncPulse+dt*(.52f+syncCount*.095f),1);
   bool near=Close(goal,6);
   objective=near?"Press E as the marker crosses the band":"Reach receiver "+(syncCount+1)+" of 3   /   Shift to climb";
   if(near&&action){
    if(Abs(syncPulse-.5f)<.155f){
     syncCount++;sound.Cue("attach");syncPulse=0;
     if(syncCount==3){Advance(4,"MARA","We have power. The clinic fridge is still warm. Bring the cold case.");return;}
     goal=stations[syncCount];beacon.transform.position=goal;Checkpoint();
    }else{sound.Cue("alert");Radio("KITE","Missed it. Wait for the center of the band.",2);}
   }
   return;
  }
  if(chapter==4||chapter==Patrol){
   bool side=chapter==Patrol;
   if(!carrying&&Close(goal)){
    objective="E   /   Collect the case";
    if(action){
     carrying=true;goal=side?contractEnd:clinic;parcel.SetActive(false);
     deliveryTimer=side?ContractTime:75;
     Radio("MARA","Keep the seal closed. I'll meet you at the drop.",4);sound.Cue("attach");
    }
   }else if(carrying){
    deliveryTimer-=dt;objective=Close(goal)?"E   /   Hand over the case":"Deliver before the coolant expires";
    if(deliveryTimer<=0){CampaignEnter();Radio("MARA","That seal went warm. A fresh case is waiting at pickup.");return;}
    if(Close(goal)&&action){
     if(!side)Advance(5,"MARA","The case is safe. More drones just cut across Broadway. They're headed for the switch.");
     else{contracts++;rankPoints+=75;restored++;CampaignEnter();Radio("DISPATCH","Delivery confirmed. Another district checked in.");Checkpoint();}
    }
   }else if(!side)objective="Collect the refrigerated case";
   return;
  }
  if(chapter==5){
   if(SwarmTick(dt))Advance(Finale,"MARA","One reserve left. Send it here for the overnight shift or reopen the subway.");
   return;
  }
  if(chapter==Finale){
   objective=Close(goal)?"E   Clinic backup      F   Subway power":"Reach the switchboard";
   if(Close(goal)&&(action||press)){
    choice=action;Advance(Patrol,"MARA",choice?"The night team is staying. Come home when you can.":"Trains are moving. We'll take turns on the generator.");
    if(!auto)StartEnding();
   }
  }
 }
 void DashTick(float dt){
  dashCooldown=Max(0,dashCooldown-dt);
  if(chapter>=3&&dashCooldown<=0&&(auto?testDash:Input.GetKeyDown(KeyCode.LeftAlt))&&!ground&&wall==zero&&zip<=0){
   Vector3 heading=cam.transform.forward;
   v=ClampMagnitude(v*.6f+heading*26+up*5,74);hooked=false;reattach=.21f;dashCooldown=DashInterval;lensKick=6;sound.Cue("zip");
  }
  testDash=false;
 }
}

