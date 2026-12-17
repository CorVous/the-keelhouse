using Nightjar;
using VRC.SDKBase;
using UnityEngine;
using System.Reflection;

// Exercise the compiled controller source against a dump of the authored preorder
// tree. Export player feet, not capsule centres, for a second pass against PhysX.
static class Route {
 internal static KeelTide Load(string folder){
  using var r=new BinaryReader(File.OpenRead(Path.Combine(folder,"Tide.bin")));
  int n=r.ReadInt32(),m=r.ReadInt32();
  var w=new KeelTide{face=new int[n],nextNode=new int[n],boundsXZ=new Vector4[n]};
  float F()=>r.ReadSingle();
  for(int i=0;i<n;i++){
   w.boundsXZ[i]=new(F(),F(),F(),F());
   w.face[i]=r.ReadInt32();w.nextNode[i]=r.ReadInt32();
  }
  Vector3[] Corners()=>Enumerable.Range(0,m).Select(i=>new Vector3(F(),F(),F())).ToArray();
  w.cornerA=Corners();w.cornerB=Corners();w.cornerC=Corners();
  if(r.BaseStream.Position!=r.BaseStream.Length)throw new Exception("Unexpected water dump");
  return w;
 }
 public static void Run(string folder){
  static void Check(bool yes,string text){if(!yes)throw new Exception(text);}
  int count=0,frames=0;
  var w=Load(folder);
  var step=(Action)typeof(KeelTide).GetMethod("FixedUpdate",BindingFlags.NonPublic|BindingFlags.Instance)!.CreateDelegate(typeof(Action),w);
  using var csv=new StreamWriter(Path.Combine(folder,"Track.tsv"));
  using var summary=new StreamWriter(Path.Combine(folder,"Times.tsv"));
  summary.WriteLine("route\thz\theight\tseconds\tdeepestFeet\tsurfaceError");
  foreach(var hz in new[]{30,50,72,90,120})
  foreach(var height in new[]{.55f,1.15f,1.75f,2.3f}){
   var p=Networking.LocalPlayer=new VRCPlayerApi{height=height};
   Time.time=1f;
   // Reset the simulated clock between cases, including the release grace period.
   w.OnPlayerRespawn(p);Time.time=1.5f;
   Time.fixedDeltaTime=1f/hz;
   const float sea=-.608f;
   float target=sea-Math.Clamp(height-.22f,.29f,1.95f);
   p.feet=new(513.5f,sea-height+.08f,3896);
   float lowest=p.feet.y;
   int t=0;string stage="Start";
   void Write()=>csv.WriteLine($"{count}\t{t}\t{height}\t{p.feet.x:R}\t{p.feet.y:R}\t{p.feet.z:R}\t{stage}");
   Write();
   void Travel(string name,float pitch,float forward,Func<bool> done){
    stage=name;
    p.head.pitch=pitch*MathF.PI/180;
    w.InputMoveVertical(forward,default);
    for(int i=0;!done();i++){
     Check(i<hz*55,"Timeout "+stage+" "+p.feet.y+" "+p.feet.z);
     step();frames++;
     Check(w.swimming&&w.level==sea,$"Lost water {stage} t={t} level={w.level} swim={w.swimming} y={p.feet.y}");
     p.vel.y-=9.81f/hz;
     p.feet+=p.vel*Time.fixedDeltaTime;
     Time.time+=Time.fixedDeltaTime;t++;
     lowest=Math.Min(lowest,p.feet.y);
     if(t%Math.Max(1,hz/12)==0)Write();
    }
    Write();
   }
   void Hold(){int end=t+hz;Travel("Hold",0,0,()=>t>=end);}
   Travel("Slip",-90,1,()=>p.feet.y<=-20.8f);
   Hold();
   Travel("In",0,-1,()=>p.feet.z<=3855.48f);Hold();
   Check(MathF.Abs(p.feet.z-3855)<.23f,"Aim");
   Travel("Mouths",90,1,()=>p.feet.y>=-17.3f);Hold();
   Travel("Drop",-90,1,()=>p.feet.y<=-89.5f);Hold();
   Travel("Up",90,1,()=>p.feet.y>=-21.4f);Hold();
   Travel("Out",0,1,()=>p.feet.z>=3895.52f);Hold();
   w.InputJump(true,default);
   Travel("Surface",-85,0,()=>p.feet.y>=target-.10f);
   Check(MathF.Abs(p.feet.z-3896)<.23f&&lowest>-91,"Depth or return");
   summary.WriteLine($"{count}\t{hz}\t{height}\t{(float)t/hz:F3}\t{lowest:F3}\t{target-p.feet.y:F3}");
   count++;
  }
  for(int i=0;i<=600;i++)for(int j=0;j<=132;j++){
   var p=new Vector3(464+j,-64,3195+i*.05f);
   Check(w.WaterLevel(p)==-.608f,"Dry break "+p.z);
  }
  Check(w.WaterLevel(new(530,-8.7f,3211))<-100,"Trench flooded");
  Check(w.WaterLevel(new(222,-11.9f,345))<-100&&w.WaterLevel(new(222,-62,345))==-.608f,"Gallery");
  Console.WriteLine($"{count} complete route replays, {frames} fixed steps, {601*133} deep crossing samples");
 }
}
