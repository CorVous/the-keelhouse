using Nightjar;
using VRC.SDKBase;
using UnityEngine;
using System.Reflection;
var hits=File.ReadAllLines("Output/Strikes.tsv").Select(s=>s.Split('\t')).ToArray();
var angles=File.ReadAllLines("Output/Hinges.tsv").Select(s=>float.Parse(s.Split('\t')[4])).ToArray();
var p=Networking.LocalPlayer=new VRCPlayerApi();
var a=new KeelPeal{music=new(),tongues=Enumerable.Range(0,8).Select(i=>new Transform()).ToArray(),degrees=angles,bells=hits.Select(h=>int.Parse(h[1])).ToArray(),samples=hits.Select(h=>int.Parse(h[0])).ToArray()};
var tick=(Action)Delegate.CreateDelegate(typeof(Action),a,typeof(KeelPeal).GetMethod("Update",BindingFlags.NonPublic|BindingFlags.Instance)!);
void Check(bool ok,string msg){if(!ok)throw new Exception(msg);}
int frames=0;
void Advance(int sample,float dt){
 Time.time+=dt;a.music.timeSamples=sample;tick();frames++;
 for(int i=0;i<8;i++){
  float swing=a.tongues[i].localRotation.z/angles[i];
  Check(swing>=-.35f&&swing<=1.0001f,"Exceeded the bell");
 }
}
foreach(int hz in new[]{30,60,72,90,120}){
 float[] peak=new float[hits.Length*2];int[] timing=new int[peak.Length];
 for(int frame=0;frame<hz*56*2;frame++){
  int sample=(int)Math.Round(frame% (56*hz)*24000d/hz);
  Advance(sample,1f/hz);
  for(int i=0;i<8;i++){
   float swing=a.tongues[i].localRotation.z/angles[i];
   if(swing<=0)continue;
   int j=Array.FindIndex(a.samples,x=>x>=sample-36000);
   while(j<a.samples.Length && j>=0 && a.samples[j]<sample+8400 && a.bells[j]!=i)j++;
   Check(j>=0 && j<a.samples.Length && a.bells[j]==i && a.samples[j]<sample+8400,"Unexpected swing");
   int k=j+(frame/(hz*56))*hits.Length;
   if(swing>peak[k]){peak[k]=swing;timing[k]=Math.Abs(sample-a.samples[j]);}
  }
 }
 Check(peak.Min()>.86f&&timing.Max()<=Math.Ceiling(24000d/hz),"Strike timing");
 Console.WriteLine($"84 peaks at {hz} Hz, max offset {timing.Max()/24f:F1} ms. Minimum reach {peak.Min():P1}");
}
foreach(var j in Enumerable.Range(0,hits.Length).Reverse()){
 p.feet=new(0,0,80);Advance(0,2);
 p.feet=new(0,0,2);Advance(a.samples[j],1.1f);
 Check(Math.Abs(a.tongues[a.bells[j]].localRotation.z-angles[a.bells[j]])<.0001f,"Jump to hit");
}
Console.WriteLine($"42 seeks matched, {frames} frames");
// Use the four actual faces of the Trials pool. The two levels overlap.
var pool=File.ReadAllLines("Output/Trial/Wet.tsv").Select(r=>r.Replace("(","").Replace(")","").Split(',', '\t').Select(float.Parse).ToArray()).ToArray();
Vector3[] Corner(int i)=>pool.Select(a=>new Vector3(a[i],a[i+1],a[i+2])).ToArray();
var sea=new KeelTide{cornerA=Corner(0),cornerB=Corner(3),cornerC=Corner(6)};
sea.face=Enumerable.Range(0,4).ToArray();
sea.nextNode=sea.face.Select(i=>i+1).ToArray();
sea.boundsXZ=pool.Select(r=>new Vector4(r[0],-76,67,-66)).ToArray();
var m=new KeelWash{sea=sea,swell=new(),draft=new(),chamber=new(),swellFilter=new(),draftFilter=new(),chamberFilter=new()};
var mix=(Action)Delegate.CreateDelegate(typeof(Action),m,typeof(KeelWash).GetMethod("Update",BindingFlags.NonPublic|BindingFlags.Instance)!);
int checks=0;
foreach(int hz in new[]{30,60,90,120}){
 Time.deltaTime=1f/hz;
 foreach(float h in new[]{.54f,1.68f,2.41f}){
  p.height=h;
  foreach(var (x,y,wet,water) in new[]{(60,-.54f,false,true),(62.5f,-.54f,true,true),(60,-.54f,false,true),(60,-3.6f,true,true),(60,.2f,false,true),(52,-1f,false,false)}){
   p.feet=new(x,y-h,-71);
   for(int j=0;j<2*hz;j++){
    Time.time+=Time.deltaTime;mix();
    Check(m.chamber.volume+m.draft.volume>0,"Silence in Trials");
   }
   Check(wet?m.swellFilter.cutoffFrequency<=730:m.swellFilter.cutoffFrequency>17000,"Trial immersion");
   Check(water?m.swell.volume>.2f:m.swell.volume<.002f,"Trial water");
   checks++;
  }
 }
}
Console.WriteLine($"{checks} pool and air checks passed");
