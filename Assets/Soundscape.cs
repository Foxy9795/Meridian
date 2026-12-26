using UnityEngine;
using System.Collections.Generic;
public class Soundscape:MonoBehaviour {
 AudioSource wind,score,events;
 readonly Dictionary<string,AudioClip> cues=new Dictionary<string,AudioClip>();
 readonly Dictionary<string,float> last=new Dictionary<string,float>();
 public float airLevel,scoreLevel;
 bool live;
 AudioSource Channel(string name,bool loop){
  var s=gameObject.AddComponent<AudioSource>();
  s.volume=0;s.playOnAwake=false;s.loop=loop;s.spatialBlend=0;s.dopplerLevel=0;
  if(loop)s.clip=Resources.Load<AudioClip>("Audio/"+name);
  return s;
 }
 void Awake(){
  wind=Channel("air",true);score=Channel("score",true);events=Channel("",false);
  foreach(string key in new[]{"attach","zip","release","jump","land","alert","hit","clear"})cues[key]=Resources.Load<AudioClip>("Audio/"+key);
 }
 public void Silence(){
  live=false;
  foreach(var s in new[]{wind,score,events}){s.volume=0;s.Stop();}
 }
 void Bed(AudioSource source,float target){
  if(target>0&&!source.isPlaying)source.Play();
  source.volume=Mathf.MoveTowards(source.volume,target,Time.unscaledDeltaTime*.42f);
  if(target==0&&source.volume<=0&&source.isPlaying)source.Stop();
 }
 public void Mix(float speed,float altitude,string mode,float volume){
  live=true;events.volume=volume*.75f;
  float rush=Mathf.SmoothStep(0,1,Mathf.InverseLerp(21,70,speed));
  Bed(wind,volume*airLevel*rush);Bed(score,volume*scoreLevel*.42f);
 }
 public void Cue(string key){
  if(!live||!cues.TryGetValue(key,out var clip)||!clip||events.volume<=0)return;
  if(last.TryGetValue(key,out float stamp)&&Time.unscaledTime-stamp<(key=="attach"?.38f:.20f))return;
  last[key]=Time.unscaledTime;
  events.PlayOneShot(clip,key=="release"?.4f:1);
 }
}
