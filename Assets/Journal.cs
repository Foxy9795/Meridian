using UnityEngine;
using static UnityEngine.Vector3;
public partial class Flight {
 int entry;
 readonly string[] guide={
  "Move close to the drone. Press E between strikes. Dodge with Q when the red bar fills.",
  "Look down to find the gold marker in the avenue. Stand next to the relay and hold E for two seconds.",
  "Hold Shift and sprint along the avenue. Keep F held inside 35 m. Follow until the handoff even after copying the key.",
  "Run at a wall with Shift held to climb. Press E in the green zone at each antenna. Left Alt now boosts you in midair.",
  "Press E at the case, then reach the clinic in 75 seconds. Press E again to deliver. If time runs out, return to the pickup.",
  "Pull a drone with F. Chain three E strikes for a heavy hit. Dodge with Q as the warning bar fills. Clear both waves.",
  "At the switchboard choose E to boost coolant time on future jobs or F for faster air dash recovery.",
  "Visit the gold marker to take a timed delivery. Press E at both ends. Find the ten missing recordings or press T to race."
 };
 float DashInterval=>4-(chapter==Patrol&&!choice?1:0)-(rankPoints>=900?.5f:0);
 float ContractTime=>Mathf.Max(90,Distance(contractStart,contractEnd)/11)+(choice?20:0);
 void JournalKeys(){
  if(Input.GetKeyDown(KeyCode.UpArrow))entry=(entry+9)%10;
  if(Input.GetKeyDown(KeyCode.DownArrow))entry=(entry+1)%10;
  if(Input.GetKeyDown(KeyCode.Return))TrackLog();
  if(Input.GetKeyDown(KeyCode.Delete))pin=zero;
 }
 void TrackLog(){
  if((archives&(1<<entry))!=0)return;
  pin=archivePoints[entry];Page("play");Notify("Tracking "+archiveNames[entry]+"    /    Delete to resume dispatch");
 }
 void JournalGUI(){
  Box(0,0,1280,720,ink);TextAt(62,42,"PATROL JOURNAL",34,Color.white);
  TextAt(63,102,"BLACKOUT     /     "+chapter+" OF 7 COMPLETE",14,amber);
  for(int i=0;i<8;i++){
   float y=147+34*i;
   if(i==chapter){Box(60,y,512,32,new Color(.11f,.25f,.27f));Box(60,y,3,32,amber);}
   TextAt(76,y+4,(i+1).ToString("00")+"      "+titles[i],16,i==chapter?amber:i<chapter?mint:Color.gray);
   if(i<chapter)TextAt(475,y+6,"DONE",12,mint);
  }
  TextAt(64,443,guide[chapter],18,Color.white,492);
  TextAt(64,562,rankPoints+" REP       /       "+contracts+" DELIVERIES",14,amber);
  TextAt(64,592,rankPoints>=900?"Veteran   /   Air dash recharges 0.5 s faster":"900 REP   /   Unlock faster air dash",15,mint);
  if(chapter==Patrol)TextAt(64,619,choice?"Clinic reserve    +20 s coolant":"Subway power    1 s faster air dash",15,mint);
  int found=0;
  for(int i=0;i<10;i++){
   bool known=(archives&(1<<i))!=0;if(known)found++;
   float y=147+34*i;var rect=new Rect(655,y,550,32);
   if(entry==i||rect.Contains(Event.current.mousePosition))Box(655,y,550,32,new Color(.11f,.25f,.27f));
   if(entry==i)Box(655,y,3,32,mint);
   TextAt(673,y+5,archiveNames[i],14,entry==i?mint:Color.white);
   TextAt(1020,y+5,known?"RECOVERED":Mathf.RoundToInt(Distance(p,archivePoints[i]))+" m",14,known?mint:amber);
   if(GUI.Button(rect,"",GUIStyle.none))entry=i;
  }
  TextAt(656,102,"FIELD LOGS     /     "+found+" OF 10",14,mint);
  if((archives&(1<<entry))!=0){TextAt(660,514,archiveVoices[entry],14,mint);TextAt(660,543,archiveText[entry],18,Color.white,531);}
  else if(Button(528,"Enter    /    Track field log",658,356))TrackLog();
  if(pin!=zero&&Button(592,"Delete    /    Resume dispatch",658,356))pin=zero;
  TextAt(63,670,"TAB    Return to patrol             ↑ ↓    Browse field logs             X    Read nearby recording",15,Color.white);
 }
}
