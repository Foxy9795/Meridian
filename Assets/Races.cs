using UnityEngine;

public partial class Flight {
 bool raceActive, raceReady;
 int raceGate;
 float raceTime, raceBest, raceMessageTime;
 string raceMessage="";
 readonly Vector3[] raceRoute = new Vector3[8];
 GameObject raceRing;
 LineRenderer raceLine;
 Material raceMaterial;
 const string RaceBestKey="Meridian.BroadwayTrial.Best";

 void RacePrepare() {
  if(raceReady)return; raceReady=true;
  raceBest=PlayerPrefs.GetFloat(RaceBestKey,0);
  raceRing=new GameObject("Broadway trial gate");
  raceLine=raceRing.AddComponent<LineRenderer>();
  raceMaterial=Borough.Paint(new Color(.94f,.72f,.28f));
  raceMaterial.EnableKeyword("_EMISSION"); raceMaterial.SetColor("_EmissionColor",new Color(.6f,.35f,.08f));
  raceLine.sharedMaterial=raceMaterial; raceLine.useWorldSpace=false; raceLine.loop=true; raceLine.positionCount=64;
  raceLine.widthMultiplier=.13f; raceLine.numCapVertices=2; raceLine.numCornerVertices=2;
  for(int i=0;i<64;i++){float a=i*Mathf.PI*2/64;raceLine.SetPosition(i,new Vector3(Mathf.Cos(a)*4.5f,Mathf.Sin(a)*4.5f,0));}
  raceRing.SetActive(false);
 }
 void RaceStart() {
  RacePrepare();
  // Fixed route along the central Broadway corridor: north from the starting block.
  // Gates clear the nearby roofline and are spaced for tether and zip traversal.
  for(int i=0;i<raceRoute.Length;i++) {
   var point=new Vector3(-27+(i%2==0?-1:1)*3,0,-12+i*52);
   raceRoute[i]=point;
  }
  raceGate=0; raceTime=0; raceActive=true; raceMessageTime=0;
  raceRing.SetActive(true); RacePlaceGate(); raceRing.transform.rotation=Quaternion.identity;
  if(sound) sound.Cue("alert");
 }
 void RacePlaceGate() {
  var point=raceRoute[raceGate]; var roof=Roof(point); point.y=Mathf.Max(21+raceGate*3,roof.y+12); raceRoute[raceGate]=point; raceRing.transform.position=point;
 }
 void RaceTick(float dt) {
  if(!auto && Input.GetKeyDown(KeyCode.T)) {
   if(raceActive) {raceActive=false;raceRing.SetActive(false);raceMessage="TRIAL CANCELLED";raceMessageTime=3;}
   else RaceStart();
  }
  if(raceMessageTime>0)raceMessageTime-=dt;
  if(!raceActive)return;
  raceTime+=dt;
  // A spherical catch region makes gates forgiving at high speed and for alternate approaches.
  if(Vector3.Distance(p,raceRoute[raceGate])<6f) {
   raceGate++;
   if(raceGate==raceRoute.Length) {
    raceActive=false; raceRing.SetActive(false);
    bool record=raceBest<=0||raceTime<raceBest;
    if(record&&!auto){raceBest=raceTime;PlayerPrefs.SetFloat(RaceBestKey,raceBest);PlayerPrefs.Save();}
    raceMessage=(record?"NEW BEST  ":"TRIAL COMPLETE  ")+RaceClock(raceTime);raceMessageTime=7;
    if(sound)sound.Cue("clear");
   } else { RacePlaceGate(); if(sound)sound.Cue("attach"); }
  }
 }
 string RaceClock(float seconds) { int minutes=(int)(seconds/60); return minutes.ToString("00")+":"+(seconds-minutes*60).ToString("00.00"); }
 void RaceHUD() {
  if(!raceActive && raceMessageTime<=0)return;
  Box(480,25,320,68,new Color(.025f,.045f,.055f,.85f));
  TextAt(496,32,raceActive?"BROADWAY  /  "+(raceGate+1)+" OF 8":raceMessage,15,new Color(1,.78f,.35f));
  if(raceActive) TextAt(496,54,RaceClock(raceTime)+(raceBest>0?"     BEST  "+RaceClock(raceBest):"")+"     T CANCEL",14,Color.white);
 }
}
