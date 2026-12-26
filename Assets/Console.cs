using System;
using UnityEngine;
using System.IO;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;

public partial class Flight {
 string SaveFile=>Path.Combine(Application.persistentDataPath,auto?"test.json":"courier.json");
 string toast="",prior="title";float until,zoom=1;Vector2 pan;Vector3 pin;bool night;
 void Notify(string msg){toast=msg;until=Time.unscaledTime+3;}
 void LoadOptions(){
  cinematic=PlayerPrefs.GetInt("cam",1)>0;volume=PlayerPrefs.GetFloat("vol",.42f);sound.airLevel=PlayerPrefs.GetFloat("air",0);sound.scoreLevel=PlayerPrefs.GetFloat("music",0);sensitivity=PlayerPrefs.GetFloat("look",2);
  assist=PlayerPrefs.GetInt("assist",1)>0;hud=PlayerPrefs.GetInt("hud",1)>0;
  QualitySettings.vSyncCount=auto?0:PlayerPrefs.GetInt("vs",0);
  QualitySettings.shadowDistance=PlayerPrefs.GetInt("shadow",75);
 }
 void Options(){
  PlayerPrefs.SetInt("cam",cinematic?1:0);PlayerPrefs.SetFloat("vol",volume);PlayerPrefs.SetFloat("air",sound.airLevel);PlayerPrefs.SetFloat("music",sound.scoreLevel);PlayerPrefs.SetFloat("look",sensitivity);PlayerPrefs.SetInt("assist",assist?1:0);
  PlayerPrefs.SetInt("hud",hud?1:0);PlayerPrefs.SetInt("vs",QualitySettings.vSyncCount);PlayerPrefs.SetInt("shadow",(int)QualitySettings.shadowDistance);PlayerPrefs.Save();
 }
 void Keys(){
  bool K(KeyCode key)=>Input.GetKeyDown(key);
  if(K(KeyCode.F11))Screen.fullScreenMode=Screen.fullScreen?FullScreenMode.Windowed:FullScreenMode.FullScreenWindow;
  if(K(KeyCode.Escape)){
   if(page=="photo"){hero.gameObject.SetActive(true);Page("play");}
   else if(page=="controls"||page=="settings"||page=="credits"){Options();Page(prior);}
   else if(page=="play")Page("pause");else if(page!="title")Page("play");
  }
  if(!lab&&K(KeyCode.Tab)&&(page=="play"||page=="journal"))Page(page=="play"?"journal":"play");
  if(page=="journal"){JournalKeys();return;}
  if(page=="play"&&K(KeyCode.Delete))pin=zero;
  if(K(KeyCode.M)&&!lab&&(page=="play"||page=="map")){if(page=="play"){pan=new Vector2(-p.x,p.z-2750);zoom=12;}Page(page=="map"?"play":"map");}
  if(page=="map"){zoom=Clamp(zoom*Pow(1.25f,Input.mouseScrollDelta.y),1,22);if(K(KeyCode.C))pan=new Vector2(-p.x,p.z-2750);return;}

  if(page!="play")return;
  if(K(KeyCode.F3))debug=!debug;if(K(KeyCode.F5))Save();if(K(KeyCode.F9))Restore();
  if(K(KeyCode.H))hud=!hud;if(K(KeyCode.P))Page("photo");
  if(K(KeyCode.R)){p=safe+up*2;v=wall=zero;hooked=false;zip=0;}
  if(K(KeyCode.N))Lighting();
 }
 void Lighting(){
  {
   night=!night;StreetSet.Lights(night);RenderSettings.skybox.SetFloat("_Night",night?1:0);sun.intensity=night?.18f:1.16f;
   RenderSettings.ambientIntensity=night?.33f:1;
   RenderSettings.ambientSkyColor=night?new Color(.16f,.23f,.39f):new Color(.76f,.84f,.94f);
   RenderSettings.ambientEquatorColor=night?new Color(.18f,.19f,.31f):new Color(.56f,.58f,.65f);
   RenderSettings.fogColor=cam.backgroundColor=night?new Color(.072f,.1f,.18f):new Color(.73f,.83f,.89f);
  }
 }
 void Begin(){CleanRun();if(night)Lighting();SetChapter(0);Page("play");}
 void Photo(){
  var t=cam.transform;
  if(Input.GetMouseButton(1))t.rotation=Quaternion.Euler(t.eulerAngles.x-Input.GetAxis("Mouse Y")*2,t.eulerAngles.y+Input.GetAxis("Mouse X")*2,0);
  var d=t.TransformDirection(new Vector3(Input.GetAxis("Horizontal"),(Input.GetKey(KeyCode.E)?1:0)-(Input.GetKey(KeyCode.Q)?1:0),Input.GetAxis("Vertical")))*Time.deltaTime*8;
  if((t.position+d-p).magnitude<45&&!Physics.Raycast(t.position,d.normalized,d.magnitude+.15f))t.position+=d;
  cam.fieldOfView=Clamp(cam.fieldOfView-Input.mouseScrollDelta.y*3,20,90);
  if(Input.GetKeyDown(KeyCode.H))hero.gameObject.SetActive(!hero.gameObject.activeSelf);
  if(Input.GetKeyDown(KeyCode.F12))ScreenCapture.CaptureScreenshot(Path.Combine(Application.persistentDataPath,"Meridian-"+DateTime.Now.Ticks+".png"));
 }
 static Color ink=new Color(.025f,.068f,.092f,.92f),amber=new Color(1,.73f,.22f);
 GUIStyle style;
 void Box(float a,float b,float w,float h,Color c){GUI.color=c;GUI.DrawTexture(new Rect(a,b,w,h),Texture2D.whiteTexture);GUI.color=Color.white;}
 void TextAt(float a,float b,string msg,int size,Color c,float w=780){
  style.fontSize=size;style.normal.textColor=c;GUI.Label(new Rect(a,b,w,size*4+12),msg,style);
 }
 bool Button(float y,string msg,float a=64,float w=305){
  Rect r=new Rect(a,y,w,38);bool over=r.Contains(Event.current.mousePosition);
  Box(a,y,w,36,over?amber:new Color(.17f,.26f,.29f,.8f));TextAt(a+14,y+7,msg,16,over?ink:Color.white);
  return GUI.Button(r,"",GUIStyle.none);
 }
 void Map(){
  Box(0,0,1280,720,ink);
  float scale=690f/25500*zoom;Vector2 mid=new Vector2(640,360)+pan*scale;
  Vector2 To(Vector3 q)=>mid+new Vector2(q.x,2750-q.z)*scale;
  GUI.DrawTexture(new Rect(mid.x-3600*scale,mid.y-12750*scale,7200*scale,25500*scale),city.map);
  var e=Event.current;if(e.type==EventType.MouseDrag&&e.button==0)pan+=e.delta/scale;
  if(e.type==EventType.MouseDown&&e.button==1){var a=(e.mousePosition-mid)/scale;pin=new Vector3(a.x,0,2750-a.y);}
  if(e.type==EventType.KeyDown&&e.keyCode==KeyCode.Delete)pin=zero;
  void DotAt(Vector3 q,Color c,string name){var u=To(q);Box(u.x-5,u.y-5,10,10,ink);Box(u.x-3,u.y-3,6,6,c);float dx=name.StartsWith("KITE")?-136:10,dy=name=="WAYPOINT"?15:-10;Box(u.x+dx,u.y+dy,126,21,ink);TextAt(u.x+dx+6,u.y+dy+1,name,13,c);}
  DotAt(new Vector3(114,0,3227),Color.white,"CENTRAL PARK");DotAt(new Vector3(475,0,-956),Color.white,"EMPIRE STATE");
  DotAt(new Vector3(-800,0,7700),Color.white,"HARLEM");DotAt(new Vector3(604,0,-6616),Color.white,"THE BATTERY");
  ArchiveMap(To);if(goal!=zero)DotAt(goal,amber,"DISPATCH");if(pin!=zero)DotAt(pin,Color.cyan,"WAYPOINT");DotAt(p,mint,"KITE   "+RoundToInt(Repeat(yaw,360))+"°");
  TextAt(40,36,"MANHATTAN",31,Color.white);TextAt(40,84,"M    Return\nWheel    Zoom\nDrag    Pan\nC    Center on Kite\nRight click    Mark route\nDelete    Clear route",16,amber);
 }
 void OnGUI(){
  GUI.matrix=Matrix4x4.Scale(new Vector3(Screen.width/1280f,Screen.height/720f,1));style??=new GUIStyle(GUI.skin.label){fontStyle=FontStyle.Bold};
  if(page=="loading"){Box(0,0,1280,720,ink);TextAt(70,500,"M E R I D I A N",56,Color.white);TextAt(75,587,"MAPPING MANHATTAN    /    "+city.count+" STRUCTURES",16,amber);Box(75,639,1130*city.progress,4,amber);return;}
  if(PresentationGUI())return;
  if(page=="photo")return;
  if(page=="journal"){JournalGUI();return;}
  if(page=="map"){Map();return;}
  if(page=="play"){
   if(flash>0)Box(0,0,1280,720,new Color(.93f,.15f,.02f,flash));
   if(hud){
    if(!lab){CampaignHUD();ArchiveHUD();}
    RaceHUD();
    if(charging){Box(537,417,206,7,ink);Box(540,419,charge*200,3,amber);}
    Box(1068,630,174,52,ink);TextAt(1082,636,mode.ToUpperInvariant(),13,amber);TextAt(1082,654,$"{v.magnitude*3.6f:0} km/h    {p.y:0} m",16,Color.white);
    Box(638,358,4,4,Color.white);
   }
   if(debug){Box(34,490,480,179,ink);TextAt(47,503,$"GRID   {Borough.Key(p)}  {p:F1}\n{Time.unscaledDeltaTime*1000:F1} ms   /   {city.Active} detailed    {city.pending} queued\n{city.loads} swaps    {city.evictions} evicted    {city.latency:F2} ms avg\n{city.cache/1048576} MiB detail    {UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong()/1048576} MiB Unity\nTether   {hooked}    {rope:F1} m    {mode}",16,amber);}
  }else{
   Box(0,0,page=="controls"?820:480,720,ink);Box(64,72,52,5,amber);
   TextAt(62,97,page=="title"?"MERIDIAN":page.ToUpperInvariant(),54,Color.white);
   TextAt(65,169,lab?"TRAVERSAL RANGE   /   TEST":"M A N H A T T A N     /     0 1",15,amber);
   if(page=="settings"){    TextAt(65,196,"Master",15,Color.white);volume=GUI.HorizontalSlider(new Rect(165,202,195,18),volume,0,1);
    TextAt(65,219,"Wind",15,Color.white);sound.airLevel=GUI.HorizontalSlider(new Rect(165,225,195,18),sound.airLevel,0,1);
    TextAt(65,242,"Music",15,Color.white);sound.scoreLevel=GUI.HorizontalSlider(new Rect(165,248,195,18),sound.scoreLevel,0,1);
    TextAt(65,265,"Mouse",15,Color.white);sensitivity=GUI.HorizontalSlider(new Rect(165,271,195,20),sensitivity,.3f,5);
    if(Button(294,assist?"Swing assist    On":"Swing assist    Off"))assist=!assist;
    if(Button(337,"HUD    "+(hud?"On":"Off")))hud=!hud;
    if(Button(380,"VSync    "+QualitySettings.vSyncCount))QualitySettings.vSyncCount=1-QualitySettings.vSyncCount;
    if(Button(423,"Shadow range    "+QualitySettings.shadowDistance+" m"))QualitySettings.shadowDistance=QualitySettings.shadowDistance>50?35:75;
    if(Button(466,Screen.fullScreen?"Switch to window":"Borderless fullscreen"))Screen.fullScreen=!Screen.fullScreen;
    if(Button(552,"Camera follow    "+(cinematic?"On":"Off")))cinematic=!cinematic;
    if(Button(509,"1280 × 720",64,145))Screen.SetResolution(1280,720,Screen.fullScreenMode);
    if(Button(509,"1600 × 900",218,151))Screen.SetResolution(1600,900,Screen.fullScreenMode);
   }else if(page=="controls"){
    string[] keys={"WASD    /    Mouse       Move and look","Shift    /    C                  Run up walls or crawl on contact","Space    /    Shift + hold Space    Jump or charge, release to launch","Left mouse                   Hold for tether, release to coast","Right mouse                 Zip toward a visible surface","Ctrl    /    G    /    Q        Dive, glide or roll","E strike or interact    /    F trace or pull    /    Q evade    /    Left Alt air dash","Tab journal    /    M map    /    N lighting    /    H HUD    /    T time trial    /    X field log","F5    /    F9    /    R         Save, load or recover","P    /    F11    /    F3        Photo, fullscreen or diagnostics","Photo    •    WASD, Q/E, right drag, wheel, H hide, F12 capture"};
    for(int i=0;i<keys.Length;i++)TextAt(65,218+i*32,keys[i],17,Color.white);
   }else TextAt(65,240,"KITE   /   DAWN DISPATCH\n\nOriginal character and score\nBuilt in Unity and Blender\n\nGeography from NYC Open Data\nDepartment of City Planning\nNYC Parks and NYC OTI",17,Color.white);
   if(page!="title"&&page!="pause"&&Button(604,"Back")){Options();Page(prior);}
  }
  if(until>Time.unscaledTime){Box(314,660,680,36,ink);TextAt(330,666,toast,15,amber);}
 }
}
