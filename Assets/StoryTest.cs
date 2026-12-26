using System.Collections;
using System.IO;
using UnityEngine;
using static UnityEngine.Vector3;
public partial class Flight {
 IEnumerator StoryTest(string folder){
  bool good=true;
  void Check(bool pass,string label){
   Debug.Log($"Blackout {(pass?"PASS":"FAIL")} {label} stage {chapter} position {p}");good&=pass;
  }
  void Capture(string name){ScreenCapture.CaptureScreenshot(Path.Combine(folder,name+".png"));}
  void Place(Vector3 point){
   p=point;v=wall=move=zero;ground=hooked=false;fast=swing=false;x=z=roll=zip=0;pitch=7;yaw=0;armLength=0;
  }
  Begin();StartOpening();
  yield return new WaitForSecondsRealtime(2);Capture("opening");
  filmTime=7;yield return new WaitForSecondsRealtime(1.7f);Capture("intro");
  filmTime=14;yield return null;yield return null;
  Check(page=="play"&&chapter==0,"opening to patrol");
  Place(archivePoints[4]+up*.6f);testArchive=true;yield return null;yield return null;
  Check(archives==16,"field log pickup");
  entry=4;Page("journal");yield return null;Capture("journal");yield return new WaitForSecondsRealtime(.3f);
  entry=3;TrackLog();Check(pin==archivePoints[3]&&page=="play","track archive");pin=zero;testArchive=false;
  Place(encounter-forward*2);
  for(int i=0;i<3;i++){testStrike=true;yield return new WaitForSeconds(.53f);}
  Check(chapter==1,"first contact");
  Place(repair);testRepair=true;yield return new WaitForSeconds(2.3f);testRepair=false;
  Check(chapter==2,"relay");
  Place(new Vector3(-27,1,65));z=1;fast=true;testRepair=true;
  float timer=0;
  while(chapter==2&&timer<14){
   if(timer<2&&timer+Time.deltaTime>=2)Capture("trace");
   timer+=Time.deltaTime;yield return null;
  }
  testRepair=false;fast=false;z=0;
  Check(chapter==3,"chase using sprint and trace");
  if(chapter!=3)SetChapter(3);
  Place(stations[0]-forward*1.8f);syncPulse=0;testStrike=true;yield return null;yield return null;
  Check(syncCount==0,"miss rejected");
  for(int i=0;i<3;i++){
   Place(stations[i]-forward*1.8f);yield return new WaitForSeconds(.16f);
   for(int frame=0;frame<400&&(syncPulse<.41f||syncPulse>.53f);frame++)yield return null;
   if(i==1)Capture("receiver");
   testStrike=true;yield return null;yield return null;
   if(i==0){Save();SetChapter(0);bool ok=Restore();Check(ok&&chapter==3&&syncCount==1,"receiver resume");}
  }
  Check(chapter==4,"rooftop synchronization");
  if(chapter!=4)SetChapter(4);
  Place(package);testStrike=true;yield return null;yield return null;
  Check(carrying,"pickup");
  deliveryTimer=.05f;yield return new WaitForSeconds(.2f);
  Check(!carrying&&goal==package,"delivery retry");
  testStrike=true;yield return new WaitForSeconds(.12f);
  Save();SetChapter(0);Restore();Check(carrying&&deliveryTimer>60,"cargo resume");
  Capture("cargo");yield return null;Place(clinic);testStrike=true;yield return new WaitForSeconds(.2f);
  Check(chapter==5&&swarm.Count==3,"arena unlock");
  if(chapter!=5)SetChapter(5);
  Place(arena);yield return new WaitForSeconds(2);Capture("arena");yield return new WaitForSeconds(1.3f);
  Check(health<100,"surge damage");
  health=0;yield return null;yield return null;Check(health==100,"retry");
  bool shot=false;
  for(int i=0;i<40&&chapter==5;i++){
   foreach(var unit in swarm)if(unit.obj){
    var pos=unit.obj.transform.position;
    Place(new Vector3(pos.x,arena.y,pos.z-2));break;
   }
   if(!shot&&swarmWave==1){Capture("second-wave");shot=true;}
   testRepair=true;testStrike=true;yield return new WaitForSeconds(.45f);
  }
  Check(chapter==Finale&&shot,"two waves");
  if(chapter!=Finale)SetChapter(Finale);
  Place(goal-forward*2.6f);yield return new WaitForSeconds(.25f);Capture("switch");yield return null;
  testPulse=true;yield return null;yield return null;
  Check(chapter==Patrol&&!choice&&DashInterval==3,"subway ending");
  SetChapter(Finale);Place(goal-forward*2);testStrike=true;yield return null;yield return null;
  Check(chapter==Patrol&&choice&&ContractTime>=110,"clinic ending");
  StartEnding();yield return new WaitForSeconds(1.6f);Capture("ending");filmTime=10;yield return null;yield return null;
  Place(contractStart);testStrike=true;yield return null;yield return null;
  Place(contractEnd);testStrike=true;yield return null;yield return null;
  Check(contracts==1,"post-story delivery");
  Save();SetChapter(0);Restore();Check(chapter==Patrol&&choice&&contracts==1,"epilogue persisted");
  Debug.Log("Blackout result "+good);yield return new WaitForSecondsRealtime(.45f);Application.Quit();
 }
}
