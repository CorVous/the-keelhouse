using Nightjar;
using VRC.SDKBase;
using UnityEngine;
using System.Reflection;
static class Exits {
 public static void Run(string folder){
  var w=Route.Load("Tools/SoundingLine/Output");
  var tick=(Action)typeof(KeelTide).GetMethod("FixedUpdate",BindingFlags.Instance|BindingFlags.NonPublic)!.CreateDelegate(typeof(Action),w);
  var ramps=File.ReadLines(Path.Combine(folder,"Ramps.tsv")).Select(x=>x.Split('\t')).ToDictionary(x=>x[0]);
  using var log=new StreamWriter(Path.Combine(folder,"Transition.tsv"));
  int trials=0,fail=0;
  foreach(var line in File.ReadLines(Path.Combine(folder,"BeforeSlopes.tsv"))){
   var q=line.Split('\t');var a=ramps[q[0]];
   float F(int i)=>float.Parse(a[i]);
   var toe=new Vector3(F(4),F(5),F(6));
   var dir=new Vector3(F(1)-F(4),0,F(3)-F(6)).normalized;
   float offset=float.Parse(q[1]), grade=float.Parse(q[2]);
   toe+=Vector3.Cross(Vector3.up,dir)*offset;
   float Along(Vector3 p)=>(p.x-toe.x)*dir.x+(p.z-toe.z)*dir.z;
   Physics.surface=p=>Along(p)<0?null:toe.y+grade*Along(p);
   foreach(int hz in new[]{30,50,90,120})
   foreach(float height in new[]{.55f,1.15f,1.75f,2.3f}){
    var p=Networking.LocalPlayer=new VRCPlayerApi{height=height};
    Time.time=0;w.OnPlayerRespawn(p);Time.time=1;Time.fixedDeltaTime=1f/hz;
    p.head.yaw=MathF.Atan2(dir.x,dir.z);
    p.feet=toe-dir*3.5f;
    var sea=w.Surface(p.feet.x,p.feet.z);
    p.feet.y=sea-height+.08f;
    w.InputMoveVertical(1,default);
    bool entered=false,exit=false;
    float worst=0,step=0;
    for(int i=0;i<9*hz;i++){
     tick();
     if(entered&&!w.swimming){exit=true;break;}
     entered|=w.swimming;
     p.vel.y-=9.81f/hz;
     var next=p.feet+p.vel*Time.fixedDeltaTime;
     float? floor=Physics.surface(next);
     if(floor.HasValue&&floor.Value>next.y){
      if(Along(p.feet)<0)step=floor.Value-next.y;
      worst=MathF.Max(worst,floor.Value-next.y);
      next.y=floor.Value;p.vel.y=0;
     }
     p.feet=next;
     Time.time+=Time.fixedDeltaTime;
    }
    bool ok=exit&&Along(p.feet)>=0&&Along(p.feet)<F(8)&&worst<.22f;
    log.WriteLine($"{a[0]}\t{height}\t{hz}\t{offset}\t{entered}\t{exit}\t{Along(p.feet)}\t{worst}\t{step}\t{ok}");
    trials++;if(!ok)fail++;
   }
  }
  Physics.surface=null;
  Console.WriteLine($"{trials} swim to walk transitions, {fail} to review");
  if(fail>0)Environment.ExitCode=1;
 }
}
