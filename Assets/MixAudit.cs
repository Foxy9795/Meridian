using UnityEngine;
using System.IO;
using System;

// Attached only in scripted runs. Keep validation silent and collect the game mix before output.
public class MixAudit:MonoBehaviour {
 readonly float[] samples=new float[48000*70];
 volatile int used;int rate;
 void Awake(){rate=AudioSettings.outputSampleRate;}
 void OnAudioFilterRead(float[] data,int channels){
  int n=used;
  for(int i=0;i<data.Length&&n<samples.Length;i+=channels)samples[n++]=data[i];
  used=n;Array.Clear(data,0,data.Length);
 }
 public void Export(string path){
  int n=used;float peak=0;double power=0;
  using var w=new BinaryWriter(File.Create(path));
  w.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));w.Write(36+n*2);w.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt "));
  w.Write(16);w.Write((short)1);w.Write((short)1);w.Write(rate);w.Write(rate*2);w.Write((short)2);w.Write((short)16);
  w.Write(System.Text.Encoding.ASCII.GetBytes("data"));w.Write(n*2);
  for(int i=0;i<n;i++){float x=samples[i];peak=Math.Max(peak,Math.Abs(x));power+=x*x;w.Write((short)(Mathf.Clamp(x,-1,1)*32767));}
  Debug.Log($"Mix bus {n} samples {rate} Hz peak {peak:F5} RMS {Math.Sqrt(power/Math.Max(n,1)):F6}");
 }
}
