using System.IO;
using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;

public partial class Flight {
 float filmTime; int menuIndex; string menuPage="";
 void StartOpening(){if(lab)return;p=safe;View(1);filmTime=0;Page("intro");}
 void StartEnding(){if(lab)return;filmTime=0;Page("outro");}
 bool PresentationTick(float dt){
  if(page=="intro"||page=="outro"){
   filmTime+=dt;
   if((!auto&&filmTime>.25f&&(Input.GetKeyDown(KeyCode.Escape)||Input.GetKeyDown(KeyCode.Space)||Input.GetKeyDown(KeyCode.Return)||Input.GetMouseButtonDown(0)))||filmTime>(page=="intro"?13:9)){Page("play");View(1);return true;}
   city.Stream(p,zero);hero.transform.position=p-up*.98f;hero.Pose("idle",0,filmTime,zero);
   Vector3 target=page=="intro"&&filmTime>6?encounter+up*2:p+up*.6f;
   if(drone&&page=="intro"){drone.transform.position=encounter+up*2;foreach(var rotor in droneParts)rotor.Rotate(0,900*dt,0);}
   float t=Clamp01(filmTime/(page=="intro"?13:9));
   Vector3 offset=page=="intro"&&filmTime>6?new Vector3(4,2,-5):new Vector3(Lerp(-8,-3,t),Lerp(4,2,t),Lerp(-10,-6,t));
   if(Physics.SphereCast(target,.22f,offset.normalized,out var h,offset.magnitude))offset=offset.normalized*Max(.6f,h.distance-.2f);
   cam.transform.position=Vector3.Lerp(cam.transform.position,target+offset,1-Exp(-3*dt));cam.transform.rotation=Quaternion.Slerp(cam.transform.rotation,Quaternion.LookRotation(target-cam.transform.position),1-Exp(-3*dt));
   return true;
  }
  if(auto||page!="title"&&page!="pause")return false;
  if(menuPage!=page){menuPage=page;menuIndex=0;}
  int count=page=="title"?6:7;
  if(Input.GetKeyDown(KeyCode.DownArrow)||Input.GetKeyDown(KeyCode.S))menuIndex=(menuIndex+1)%count;
  if(Input.GetKeyDown(KeyCode.UpArrow)||Input.GetKeyDown(KeyCode.W))menuIndex=(menuIndex+count-1)%count;
  if(Input.GetKeyDown(KeyCode.Return)||Input.GetKeyDown(KeyCode.KeypadEnter))MenuAction(menuIndex);
  return false;
 }
 void MenuAction(int i){bool title=page=="title";if(i==0){if(title){Begin();StartOpening();}else Page("play");return;}if(i==1){if(HasRoute)Restore();return;}if(!title&&i==2){Save();return;}int n=title?i:i-1;if(n==2||n==3||n==4){prior=page;Page(n==2?"settings":n==3?"controls":"credits");}else if(n==5)Application.Quit();}
 bool PresentationGUI(){
  if(page=="intro"||page=="outro"){
   Box(0,0,1280,65,Color.black);Box(0,655,1280,65,Color.black);
   string line=page=="intro"?(filmTime<4?"BLACKOUT":filmTime<8?"MARA  /  The clinic lost power. We are running out of time.":"MARA  /  That drone keeps cutting the line. Kite, can you reach it?"):(filmTime<4?(choice?"MARA  /  The clinic can make it through the night.":"MARA  /  The last train just left. Everyone has a ride home."):"KITE  /  I’ll keep watch. There are more people out there.");
   Box(88,556,1104,63,new Color(.025f,.068f,.092f,.85f));TextAt(110,574,line,20,Color.white,1060);TextAt(1020,679,"SPACE  /  SKIP",13,amber,240);return true;
  }
  if(page!="title"&&page!="pause")return false;
  bool title=page=="title";Box(0,0,510,720,new Color(.018f,.047f,.063f,.95f));Box(55,75,44,4,amber);
  TextAt(55,100,title?"MERIDIAN":"PAUSED",54,Color.white);TextAt(58,168,title?"BLACKOUT  /  A KITE STORY":"MANHATTAN  /  PATROL SUSPENDED",14,amber);
  string[] labels=title?new[]{"NEW PATROL","CONTINUE","SETTINGS","CONTROLS","CREDITS","EXIT TO DESKTOP"}:new[]{"RESUME","LOAD ROUTE","SAVE ROUTE","SETTINGS","CONTROLS","CREDITS","EXIT TO DESKTOP"};
  for(int i=0;i<labels.Length;i++){
   float y=238+i*51;Rect r=new Rect(55,y,395,42);bool hover=r.Contains(Event.current.mousePosition);if(i==1&&!HasRoute){TextAt(73,y+10,"NO SAVED PATROL",14,new Color(.41f,.48f,.5f));continue;}if(hover&&Event.current.type==EventType.MouseMove)menuIndex=i;bool selected=i==menuIndex;
   if(selected){Box(55,y,395,42,new Color(.15f,.24f,.26f,.9f));Box(55,y,3,42,amber);}TextAt(73,y+10,labels[i],16,selected?Color.white:new Color(.65f,.72f,.73f),350);
   if(GUI.Button(r,"",GUIStyle.none)){menuIndex=i;MenuAction(i);}
  }
  if(until>Time.unscaledTime)TextAt(58,611,toast,15,mint,404);
  TextAt(58,666,"↑ ↓  NAVIGATE     ENTER  SELECT",12,new Color(.65f,.72f,.73f));return true;
 }
}
