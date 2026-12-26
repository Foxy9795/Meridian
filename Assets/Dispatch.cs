using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Vector3;

public partial class Flight {
 float strike, storyClock, droneAttack, droneCooldown, repairTime, flash;
 int chapter, health=100, droneHits,restored;
 string objective="";
 Vector3 goal,encounter,repair;
 GameObject drone,beacon;
 Material droneShell,droneLight,beaconPaint;
 readonly List<Transform> droneParts=new List<Transform>();
 bool testStrike,testRepair;
 GameObject Part(string name,PrimitiveType shape,Vector3 pos,Vector3 scale,Material mat,Transform parent){
  var o=GameObject.CreatePrimitive(shape);o.name=name;o.transform.SetParent(parent,false);o.transform.localPosition=pos;o.transform.localScale=scale;
  o.GetComponent<Collider>().enabled=false;o.GetComponent<Renderer>().sharedMaterial=mat;return o;
 }
 void InitStory(){
  if(lab)return;
  droneShell=Borough.Paint(new Color(.07f,.15f,.19f));droneLight=Borough.Paint(new Color(1,.32f,.08f));beaconPaint=Borough.Paint(new Color(.96f,.68f,.19f));
  droneLight.EnableKeyword("_EMISSION");beaconPaint.EnableKeyword("_EMISSION");
  encounter=Roof(new Vector3(0,0,-21));repair=Roof(new Vector3(-26,0,56));
  drone=new GameObject("Relay drone");
  Part("Ceramic housing",PrimitiveType.Sphere,zero,new Vector3(1.5f,.55f,1.15f),droneShell,drone.transform);
  Part("Sensor",PrimitiveType.Sphere,new Vector3(0,-.02f,-.56f),new Vector3(.6f,.17f,.14f),droneLight,drone.transform);
  for(int i=0;i<4;i++){
   float sx=i%2==0?-1:1,sz=i<2?-1:1;
   Part("Strut",PrimitiveType.Cube,new Vector3(sx*.65f,0,sz*.44f),new Vector3(.65f,.10f,.12f),droneShell,drone.transform);
   var rotor=Part("Motor",PrimitiveType.Cylinder,new Vector3(sx*.97f,.07f,sz*.44f),new Vector3(.33f,.085f,.33f),droneLight,drone.transform);
   droneParts.Add(Part("Rotor",PrimitiveType.Cube,rotor.transform.localPosition+up*.11f,new Vector3(.81f,.04f,.13f),droneShell,drone.transform).transform);
  }
  beacon=new GameObject("Grid relay");
  Part("Base",PrimitiveType.Cylinder,down*.6f,new Vector3(1.25f,.42f,1.25f),droneShell,beacon.transform);
  Part("Column",PrimitiveType.Cylinder,up*.52f,new Vector3(.35f,.85f,.35f),beaconPaint,beacon.transform);
  for(int j=0;j<4;j++)Part("Insulator",PrimitiveType.Cylinder,up*(.25f+j*.32f),new Vector3(.58f,.042f,.58f),droneShell,beacon.transform);
  Part("Relay crown",PrimitiveType.Cube,up*1.8f,one*.54f,beaconPaint,beacon.transform).transform.localRotation=Quaternion.Euler(45,0,45);
  BuildCampaign();ArchiveInit();SetChapter(0);
 }
 void SetChapter(int value){
  chapter=Mathf.Clamp(value,0,Patrol);droneHits=0;droneAttack=0;droneCooldown=2;health=100;repairTime=0;
  if(lab)return;
  CampaignEnter();
 }
 void Story(float dt){
  if(lab)return;
  stageAge+=dt;radioTime-=dt;storyClock+=dt;strike-=dt;droneCooldown-=dt;flash-=dt;
  bool action=auto?testStrike:Input.GetKeyDown(KeyCode.E);if(chapter!=5)testStrike=false;
  if(chapter==0){
   Vector3 hover=encounter+up*(.78f+.2f*Mathf.Sin(storyClock*2))+right*(1.35f*Mathf.Sin(storyClock*1.5f));
   float proximity=Distance(p,hover);
   if(proximity<9&&droneCooldown<=0&&droneAttack<=0){droneAttack=1.25f;sound.Cue("alert");}
   if(droneAttack>0){
    droneAttack-=dt;
    if(droneAttack<=0){
     droneCooldown=2.4f;
     if(proximity<6&&roll<=0){
      health-=20;flash=.25f;v+=(p-hover).normalized*8+up*5;ground=false;
      if(health<=0){health=100;p=safe+up*2;v=zero;}
     }
    }
   }
   float lunge=droneAttack>0?Mathf.Clamp01(1-droneAttack*3):0;
   drone.transform.position=Lerp(hover,p+up*.25f,lunge*.72f)+forward*(Mathf.Max(0,strike)*2);
   drone.transform.rotation=Quaternion.Euler(0,Mathf.Sin(storyClock)*28,strike>0?strike*85:0);
   droneLight.SetColor("_EmissionColor",droneAttack>0?Color.red*(1+Mathf.Sin(storyClock*25)):new Color(.6f,.14f,0));
   foreach(var rotor in droneParts)rotor.Rotate(0,1100*dt,0);
   objective=droneAttack>0?"Q    /    Evade the surge":"Relay drone    "+(3-droneHits)+"    /    E strike    Q dodge";
   if(action&&Distance(p,drone.transform.position)<4.2f&&strike<=0){
    strike=.38f;droneHits++;sound.Cue("hit");droneCooldown=1.2f;droneAttack=0;
    if(droneHits>=3){Advance(1,"MARA","The clinic is on backup. Restart the street relay before the batteries run out.");}
   }
   return;
  }
  if(chapter>=2){CampaignTick(dt,action);return;}
  beacon.transform.Rotate(0,32*dt,0);
  if(Close(repair)&&(auto?testRepair:Input.GetKey(KeyCode.E))){
   repairTime+=dt;
   if(repairTime>=2){restored++;Advance(2,"MARA","Power is back. A second drone just took the grid key. Follow it up Broadway.");}
  }else repairTime=0;
 }
}
