using Nightjar;
using VRC.SDKBase;
using UnityEngine;
using System.Reflection;
using static System.Math;

var src = File.ReadAllLines("../Wash/Output/Wet.tsv").Select(r=>r.Replace("(","").Replace(")","").Split(',', '\t').Select(float.Parse).ToArray()).ToArray();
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
var step=(Action)Delegate.CreateDelegate(typeof(Action),water,typeof(KeelTide).GetMethod("FixedUpdate",BindingFlags.NonPublic|BindingFlags.Instance)!);
Time.fixedDeltaTime=.02f;
Time.deltaTime=1f/60f;
float quiet=1;
foreach(float height in new[]{.54f,1.68f,2.41f}){
 p.height=height;
 foreach(int d in new[]{1,-1})foreach(float x in new[]{220.25f,222f,223.75f}){
  Listen(x,4,d>0?221:529,90);
  for(int j=0;j<=5900;j++){
   float z=d>0?225+j*.05f:520-j*.05f;
   float y=Max(-11.968f,Max(-.5f+(230-z)*11.5f/44f,-12+(z-470)*14f/58f));
   Listen(x,y+height,z,1);
   p.vel=Vector3.zero;step();
   Check(!water.swimming&&p.vel.sqrMagnitude==0&&a.swellFilter.cutoffFrequency>17000,$"False immersion {x} {y} {z}");
   quiet=Min(quiet,a.chamber.volume+a.draft.volume);
  }
 }
 foreach(float z in new[]{280,301,361,412,455})foreach(float x in new[]{218,222,226}){
  Listen(x,-7.39f+height,z,90);
  p.vel=Vector3.zero;step();
  Check(water.swimming&&a.swellFilter.cutoffFrequency<740,$"Dry sea {x} {z}");
  Listen(222,-11.97f+height,z,90);
  step();
  Check(!water.swimming&&a.swellFilter.cutoffFrequency>17000,"Re-entry");
 }
}
Console.WriteLine($"{tests} positions, {frames} updates, 18 dry passages, 45 immersions, minimum summed dry air gain {quiet:F4}");
