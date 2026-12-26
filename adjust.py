from pathlib import Path
def edit(name,*pairs):
 p=Path('Assets/'+name+'.cs')
 s=p.read_text(encoding='utf-8-sig')
 for a,b in pairs:
  assert a in s,a
  s=s.replace(a,b)
 p.write_text(s,encoding='utf8')
edit('Swarm',('if(pull&&nearest!=null&&best','if(pull&&nearest!=null&&nearest.obj&&best'),('40,573','40,559'),('56,584','56,568'),('56,610','56,595'))
edit('Blackout',('>48?6:17','>30?9:15'),('contracts*3+5','contracts*3+(choice?5:3)'),('side?Max(90,Distance(p,goal)/11):75','side?ContractTime:75'),('dashCooldown=4;','dashCooldown=DashInterval;'),(' void BuildCampaign(){',''' Vector3 Landing(Vector3 center){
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
 void BuildCampaign(){'''),(']=Roof(new Vector3',']=Landing(new Vector3'),('package=Roof','package=Landing'),('clinic=Roof','clinic=Landing'))
edit('Overlay',('dashCooldown/4','dashCooldown/DashInterval'),('Max(90,Distance(contractEnd,contractStart)/11)','ContractTime'),('Box(247,591,786,55,ink);TextAt(263,608,speaker,14,mint,101);TextAt(368,600,message,16,Color.white,647);','Box(455,570,586,67,ink);TextAt(470,574,speaker,12,mint,360);TextAt(470,592,message,15,Color.white,554);'),('  Direct(pin','  TextAt(51,130,"TAB    Journal       M    Map",13,Color.white,300);\n  Direct(pin'))
edit('Console',('  if(K(KeyCode.M)','''  if(!lab&&K(KeyCode.Tab)&&(page=="play"||page=="journal"))Page(page=="play"?"journal":"play");
  if(page=="journal"){JournalKeys();return;}
  if(page=="play"&&K(KeyCode.Delete))pin=zero;
  if(K(KeyCode.M)'''),('  if(page=="map"){Map();','  if(page=="journal"){JournalGUI();return;}\n  if(page=="map"){Map();'),('Box(u.x+10,u.y-10,155,21,ink);TextAt(u.x+15,u.y-9,name,13,c);','float dx=name.StartsWith("KITE")?-136:10,dy=name=="WAYPOINT"?15:-10;Box(u.x+dx,u.y+dy,126,21,ink);TextAt(u.x+dx+6,u.y+dy+1,name,13,c);'),('DotAt(p,amber','DotAt(p,mint'),('M map    /','Tab journal    /    M map    /'))
edit('Archive',('int i=archiveNear; archives','int i=archiveNear;if(pin==archivePoints[i])pin=Vector3.zero; archives'))
edit('StoryTest',('Check(archives==16,"field log pickup");','''Check(archives==16,"field log pickup");
  entry=4;Page("journal");yield return null;Capture("journal");yield return new WaitForSecondsRealtime(.3f);
  entry=3;TrackLog();Check(pin==archivePoints[3]&&page=="play","track archive");pin=zero;'''),('chapter==Patrol&&!choice','chapter==Patrol&&!choice&&DashInterval==3'),('chapter==Patrol&&choice,"clinic','chapter==Patrol&&choice&&ContractTime>=110,"clinic'))

