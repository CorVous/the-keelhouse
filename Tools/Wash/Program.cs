using Nightjar;
using VRC.SDKBase;
using UnityEngine;
using System.Reflection;
using static System.Math;
if(args.Contains("audio")) Field.Make();
var src = File.ReadAllLines("Output/Wet.tsv").Select(r=>r.Replace("(","").Replace(")","").Split(',', '\t').Select(float.Parse).ToArray()).ToArray();
var water = new KeelTide();
Vector3[] Corner(int i)=>src.Select(a=>new Vector3(a[i],a[i+1],a[i+2])).ToArray();
water.cornerA=Corner(0);water.cornerB=Corner(3);water.cornerC=Corner(6);
water.face=Enumerable.Range(0,src.Length).ToArray();
water.nextNode=water.face.Select(i=>i+1).ToArray();
water.boundsXZ=src.Select(a=>new Vector4(Min(a[0],Min(a[3],a[6])),Min(a[2],Min(a[5],a[8])),Max(a[0],Max(a[3],a[6])),Max(a[2],Max(a[5],a[8])))).ToArray();
var p=Networking.LocalPlayer=new VRCPlayerApi();
var a=new KeelWash{sea=water,swell=new(),draft=new(),chamber=new(),swellFilter=new(),draftFilter=new(),chamberFilter=new()};
var tick=(Action)Delegate.CreateDelegate(typeof(Action),a,typeof(KeelWash).GetMethod("Update",BindingFlags.NonPublic|BindingFlags.Instance)!);
void Check(bool ok,string msg){if(!ok)throw new Exception(msg);}
int frames=0,tests=0;
void Listen(float x,float y,float z,int steps){
 p.feet=new(x,y-p.height,z);
 for(int i=0;i<steps;i++){
  Time.time+=Time.deltaTime;tick();frames++;
  Check(a.chamber.volume+a.draft.volume+a.swell.volume>.001f,"Silence");
  Check(a.draftFilter.cutoffFrequency==a.swellFilter.cutoffFrequency && a.chamberFilter.cutoffFrequency==a.draftFilter.cutoffFrequency,"Stale filter");
 }
 tests++;
}
foreach(int hz in new[]{30,60,90,120}){
 Time.deltaTime=1f/hz;
 foreach(float height in new[]{.54f,1.68f,2.41f}){
  p.height=height;
  foreach(var (x,z,sea) in new[]{(530,0,-.608f),(80,-100,-.548f),(100,-200,-.548f),(1475,785,-.608f),(-520,950,-.608f)}){
   Listen(x,sea+.22f,z,hz*2);
   Check(a.swellFilter.cutoffFrequency>17000&&a.swell.volume>.31f,"Surface");
   Listen(x,sea-.28f,z,hz);
   Check(a.swellFilter.cutoffFrequency<740&&a.swellFilter.cutoffFrequency>640,"Immersion");
   Check(Abs(a.swell.transform.position.y-sea)<.001,"Water elevation");
   Listen(x,sea-12,z,hz);
   Check(a.swellFilter.cutoffFrequency<350&&a.swell.volume>.23,"Deep");
   Listen(x,sea+.15f,z,hz);
   Check(a.swellFilter.cutoffFrequency>17000,"Recovery");
  }
  Listen(530,-7,3211.5f,3*hz);
  Check(a.swell.volume<.001&&a.swellFilter.cutoffFrequency>17000,"Dry trench");
  foreach(var q in new[]{(530f,-63f,3211.5f),(513.5f,-35.3f,3855f),(513.5f,-91f,3855f),(222f,-25f,345f)}){
   Listen(q.Item1,q.Item2,q.Item3,hz*2);
   Check(a.swellFilter.cutoffFrequency<350&&a.swell.volume>.23,"Deep channel");
  }
  Listen(222,-10,345,2*hz);
  Check(a.swell.volume<.001&&a.swellFilter.cutoffFrequency>17000,"Dry pressure gallery");
  Listen(530,27,0,hz*2);Check(a.chamber.volume>a.draft.volume,"Vault");
  Listen(530,985,0,hz*2);Check(a.draft.volume>a.chamber.volume&&a.swell.volume<.001,"Roof");
 }
}
for(int i=-9;i<=22;i++)for(int j=-36;j<=40;j+=2)foreach(float altitude in new[]{-4,3,51,180,445,850,1150})
 Listen(i*100,altitude,j*100,2);
Console.WriteLine($"{tests} positions, {frames} frames. Air, deck, dry dock, pools, dive and recovery passed.");
// Render an audition with the same runtime gain and cutoff envelopes.
Time.deltaTime=1f/100;
Listen(50,2,-100,500);
using var csv=new StreamWriter("Output/Envelope.tsv");
for(int i=0;i<2600;i++){
 float s=i*.01f;
 float Ease(float lo,float hi){float f=Clamp((s-lo)/(hi-lo),0,1);return f*f*(3-2*f);}
 float y=2.4f-3.7f*Ease(4,6)-8*Ease(6,9)+11.7f*Ease(11,14)+165*Ease(16,20)+870*Ease(20,24);
 Listen(50,y,-100,1);
 csv.WriteLine($"{s}\t{y}\t{a.swell.volume}\t{a.chamber.volume}\t{a.draft.volume}\t{a.swellFilter.cutoffFrequency}");
}
// Optional local swim survey. Keep the audition deterministic by sampling after it.
int survey=Array.IndexOf(args,"--lanes");
if(survey>=0){
 int lines=0,points=0;
 var uncovered=new List<string>();
 foreach(string row in File.ReadLines(args[survey+1])){
  var cols=row.Split('\t');
  var path=cols[^1].Split(" to ").Select(v=>v.Trim('(',')').Split(',').Select(float.Parse).ToArray()).ToArray();
  Check(path.Length==2 && path.All(v=>v.Length==3),row);
  for(int n=0;n<=4;n++){
   float At(int k)=>path[0][k]+(path[1][k]-path[0][k])*(n*.25f);
   Listen(At(0),At(1),At(2),100);
   if(a.swellFilter.cutoffFrequency>750 || a.swell.volume<.20f)
    uncovered.Add($"{cols[0]} at {n}/4, {a.swellFilter.cutoffFrequency:F0} Hz, gain {a.swell.volume:F2}");
   points++;
  }
  lines++;
 }
 Console.WriteLine($"{lines} lines, {points} listening points, {uncovered.Count} outside the underwater mix.");
 Check(points>0 && uncovered.Count==0,string.Join("\n",uncovered.Take(12)));
}
