using UnityEngine;
using System.Collections;
using System.IO;
using System.Collections.Generic;
using static UnityEngine.Vector3;
public partial class Flight {
 bool travelTest;
 IEnumerator Verify(){
  string folder=Path.GetFullPath(Path.Combine(Application.dataPath,"../../Evidence",Flag("-story")?"blackout":lab?"range":Flag("-clip")?"clip":Flag("-journey")?"journey":"city"));Directory.CreateDirectory(folder);
  void Shot(string name){ScreenCapture.CaptureScreenshot(Path.Combine(folder,name+".png"));Debug.Log($"{name} {p} {mode} speed {v.magnitude} line {hooked} anchor {anchor}");}
  yield return new WaitForSecondsRealtime(.55f);Shot("title");yield return null;
  if(Flag("-story")){yield return StoryTest(folder);yield break;}
  Begin();yield return null;until=0;
  if(Flag("-clip")){
   var dir=Path.Combine(folder,"movie");Directory.CreateDirectory(dir);
   Time.captureFramerate=24;hud=false;elapsed=14;z=1;pitch=10;
   p=new Vector3(-25,66,-192);v=forward*27;ground=false;
   for(int i=0;i<168;i++){
    swing=i%49<39;
    if(i==99){p=new Vector3(-27,43,-94);v=forward*29;wall=zero;ground=false;hooked=false;yaw=-3;}
    yield return new WaitForEndOfFrame();
    var frame=ScreenCapture.CaptureScreenshotAsTexture();
    File.WriteAllBytes(Path.Combine(dir,i.ToString("D4")+".jpg"),frame.EncodeToJPG(92));Destroy(frame);
   }
   Debug.Log("Captured 168 rendered frames");Time.captureFramerate=0;Application.Quit();yield break;
  }
  var output=new StreamWriter(Path.Combine(folder,"frames.csv"));output.WriteLine("time,ms,x,y,z,speed,state,hook,loads,evictions,pending,cacheMB,allocatedMB");
  void Log(){output.WriteLine($"{Time.realtimeSinceStartup:F3},{Time.unscaledDeltaTime*1000:F2},{p.x:F2},{p.y:F2},{p.z:F2},{v.magnitude:F2},{mode},{hooked},{city.loads},{city.evictions},{city.pending},{city.cache/1048576},{UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong()/1048576}");}
  if(Flag("-journey")){
   travelTest=true;pitch=24;
   Vector3[] path={new Vector3(604,420,-6616),new Vector3(0,420,0),new Vector3(114,420,3227),new Vector3(-1300,420,13740),new Vector3(-1700,420,13500)};
   p=path[0];mode="glide";
   for(int j=1;j<path.Length;j++){
    v=(path[j]-p).normalized*90;
    while(Distance(p,path[j])>.1f){p=Vector3.MoveTowards(p,path[j],Mathf.Min(.1f,Time.unscaledDeltaTime)*v.magnitude);Log();yield return null;}
    Shot("leg"+j);
   }
  }else{
   if(!lab){Page("map");yield return null;Shot("map");yield return null;Page("play");}
   if(!lab){
    Page("settings");yield return null;Shot("settings");yield return null;
    Screen.SetResolution(1600,900,FullScreenMode.Windowed);yield return new WaitForSecondsRealtime(.65f);
    Debug.Log($"Resolution test {Screen.width}x{Screen.height} {Screen.fullScreenMode}");
    Screen.fullScreenMode=FullScreenMode.FullScreenWindow;yield return new WaitForSecondsRealtime(.75f);
    Debug.Log($"Borderless test {Screen.width}x{Screen.height} {Screen.fullScreenMode}");
    Screen.SetResolution(1280,720,FullScreenMode.Windowed);yield return new WaitForSecondsRealtime(.75f);
    Debug.Log($"Window test {Screen.width}x{Screen.height} {Screen.fullScreenMode}");
    Page("play");p=encounter-forward*2.3f;v=zero;pitch=5;
    yield return new WaitForSeconds(.4f);
    for(int i=0;i<3;i++){testStrike=true;yield return new WaitForSeconds(.21f);if(i==0)Shot("encounter");yield return new WaitForSeconds(.28f);}
    Debug.Log("Encounter stage="+chapter+" expected 1");
    p=repair;v=zero;testRepair=true;yield return new WaitForSeconds(2.2f);testRepair=false;Shot("relay");
    Debug.Log("Repair stage="+chapter+" expected 2");
    Save();SetChapter(0);Restore();Debug.Log("Restore stage="+chapter+" expected 2");
    yield return null;Begin();until=0;
    Lighting();p=Roof(new Vector3(-26,0,-95));pitch=-9;yield return new WaitForSeconds(.5f);Shot("night");yield return null;Lighting();
    p=Roof(new Vector3(114,0,3227))+up*25;pitch=18;yield return new WaitForSeconds(.4f);Shot("park");yield return null;
    p=Roof(new Vector3(0,0,-30));pitch=7;yield return new WaitForSeconds(.4f);Shot("rooftop");yield return null;
   }
   p=Roof(new Vector3(lab?0:-26,0,-110));v=zero;pitch=2;
   for(float t=0;t<1;t+=Time.deltaTime){Log();yield return null;}Shot("street");yield return null;
   if(!lab){
    RaceStart();for(int i=0;i<8;i++){p=raceRoute[i];v=zero;yield return null;yield return null;}
    raceMessageTime=0;Debug.Log($"Trial gates={raceGate} completed={!raceActive}");
    p=Roof(new Vector3(-26,0,-92));ground=true;v=zero;charging=true;charge=1;yield return new WaitForSeconds(.18f);Shot("charge");
    charging=false;jump=true;yield return new WaitForSeconds(.36f);Shot("leap");Debug.Log($"Charged takeoff height {p.y} speed {v.y}");
    yield return null;p=Roof(new Vector3(-26,0,-110));v=zero;
   }
   Save();var mark=p;p+=up*100;Restore();Debug.Log("Save error "+Distance(mark,p));until=0;
   p=lab?new Vector3(0,55,-225):Roof(new Vector3(0,0,-125))+up*32;v=forward*31;ground=false;z=1;pitch=12;
   for(int j=0;j<5;j++){
    swing=true;
    if(j==2){p=lab?new Vector3(0,43,-120):Roof(new Vector3(-26,0,28))+up*38;v=forward*19;wall=zero;ground=false;}
    if(j==3){x=-.7f;}if(j==4)x=.45f;
    bool taken=false;
    for(float t=0;t<1.48f;t+=Time.deltaTime){if(hooked&&t>.4f&&!taken){Shot("swing"+j);taken=true;}Log();yield return null;}
    Shot("arc"+j);swing=false;
    for(float t=0;t<.55f;t+=Time.deltaTime){Log();yield return null;}
   }
   x=0;wall=zero;v=zero;ground=false;
   p=lab?new Vector3(0,15,22):Roof(new Vector3(0,0,-30))+up*8;
   yaw=lab?70:20;zipKey=true;fast=true;
   for(float t=0;t<1.5f;t+=Time.deltaTime){if(zip>0&&t>.1f&&t-Time.deltaTime<=.1f)Shot("zip");Log();yield return null;}Shot("zipEnd");yield return null;
   if(lab){
    wall=zero;hooked=false;zip=0;ground=false;p=new Vector3(0,10,20);v=right*85;yaw=90;
    for(float t=0;t<.8f;t+=Time.deltaTime){Log();yield return null;}Shot("wall");Debug.Log("Wall sweep x="+p.x+" expected <=10");
    crawl=true;for(float t=0;t<.7f;t+=Time.deltaTime){Log();yield return null;}Shot("crawl");
    jump=true;yield return new WaitForSeconds(.4f);Shot("leap");crawl=false;
   }
   travelTest=true;pitch=21;yaw=0;mode="glide";wall=zero;hooked=false;zip=0;
   for(int i=0;i<4;i++){
    p=new Vector3(0,lab?166:295,i%2==0?-245:245);v=forward*(i%2==0?85:-85);
    for(float t=0;t<5.76f;t+=Time.deltaTime){p+=v*Time.deltaTime;Log();yield return null;}
    Shot("run"+i);
   }
  }
  output.Close();cam.GetComponent<MixAudit>().Export(Path.Combine(folder,"game-mix.wav"));Debug.Log($"QA complete peak activation {city.peak} ms swaps {city.loads} evictions {city.evictions}");yield return new WaitForSecondsRealtime(.4f);Application.Quit();
 }
}


