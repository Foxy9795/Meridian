using System;
using UnityEngine;
using System.IO;
using static UnityEngine.Vector3;
public partial class Flight {
 [Serializable] class State {
  public int version=3,logs,stage,repairs,hp,points,jobs,synced,hits;
  public Vector3 position,waypoint,relay,lastGround;
  public float heading,remaining,signal,scout;
  public bool hasCase,outcome,started,dark;
 }
 string AutoFile=>Path.Combine(Application.persistentDataPath,auto?"test-auto.json":"blackout-auto.json");
 string LatestFile=>File.GetLastWriteTimeUtc(AutoFile)>File.GetLastWriteTimeUtc(SaveFile)?AutoFile:SaveFile;
 bool HasRoute=>File.Exists(SaveFile)||File.Exists(AutoFile)||File.Exists(SaveFile+".bak")||File.Exists(AutoFile+".bak");
 void Save()=>WriteState(SaveFile,false);
 void Checkpoint(){if(!lab)WriteState(AutoFile,true);}
 void WriteState(string path,bool automatic){
  try{
   var data=new State{logs=archives,position=p,heading=yaw,waypoint=pin,stage=chapter,repairs=restored,hp=health,
    points=rankPoints,jobs=contracts,synced=syncCount,hits=droneHits,remaining=deliveryTimer,signal=trace,scout=traceZ,
    lastGround=safe,relay=repair,hasCase=carrying,outcome=choice,started=traceStarted,dark=night};
   File.WriteAllText(path+".new",JsonUtility.ToJson(data));
   if(File.Exists(path))File.Replace(path+".new",path,path+".bak");else File.Move(path+".new",path);
   if(!automatic)Notify("Patrol saved");
  }catch(Exception ex){Debug.LogWarning(ex.Message);Notify("Save failed. Check available disk space.");}
 }
 bool Restore(){
  var primary=page=="title"?LatestFile:SaveFile;
  var secondary=primary==AutoFile?SaveFile:AutoFile;
  foreach(var path in new[]{primary,primary+".bak",secondary,secondary+".bak"}){
   if(!File.Exists(path))continue;
   try{
    State s=JsonUtility.FromJson<State>(File.ReadAllText(path));
    if(s==null||s.version<2||s.version>3||s.stage<0||s.stage>Patrol||!float.IsFinite(s.position.sqrMagnitude)||s.position.y<0||s.position.y>2000)continue;
    CleanRun();p=s.position;pin=s.waypoint;yaw=s.heading;repair=s.relay;restored=s.repairs;
    archives=s.logs;ArchiveReset();contracts=s.jobs;choice=s.outcome;rankPoints=s.version==2?s.stage*100:s.points;
    SetChapter(s.stage);health=Mathf.Clamp(s.hp,1,100);
    if(s.lastGround.y>.6f)safe=s.lastGround;
    if(s.dark!=night)Lighting();
    if(chapter==0)droneHits=Mathf.Clamp(s.hits,0,2);
    if(chapter==2){traceZ=Mathf.Clamp(s.scout,88,385);traceStarted=s.started;trace=Mathf.Clamp(s.signal,0,4);}
    if(chapter==3){syncCount=Mathf.Clamp(s.synced,0,2);goal=beacon.transform.position=stations[syncCount];}
    if((chapter==4||chapter==Patrol)&&s.hasCase&&s.remaining>0){
     carrying=true;deliveryTimer=s.remaining;parcel.SetActive(false);goal=chapter==4?clinic:contractEnd;
    }
    Page("play");Notify(path.EndsWith(".bak")?"Recovered previous checkpoint":"Patrol restored");return true;
   }catch(Exception e){Debug.LogWarning(e.Message);}
  }
  Notify("No saved patrol available");return false;
 }
 void CleanRun(){
  raceActive=false;if(raceRing)raceRing.SetActive(false);raceMessageTime=0;
  ResetPlayer();archives=0;ArchiveReset();restored=contracts=rankPoints=0;choice=false;pin=move=lastVelocity=zero;
  strike=flash=roll=radioTime=until=camTilt=bank=lensKick=x=z=lookUntil=dashCooldown=0;
  jump=zipKey=swing=fast=crawl=dive=glide=false;
  if(!lab)repair=Roof(new Vector3(-26,0,56));
 }
}
