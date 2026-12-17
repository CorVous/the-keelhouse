using UnityEngine;
using Nightjar;
using VRC.SDKBase;
using System.Reflection;

int cases=0;
void Check(bool value,string what){if(!value)throw new Exception(what);}
foreach(int hz in new[]{30,50,72,90,120})
foreach(float height in new[]{.55f,1.15f,1.75f,2.3f})
foreach(bool small in new[]{false,true}){
 var p=Networking.LocalPlayer=new VRCPlayerApi{height=height};
 Time.fixedDeltaTime=1f/hz;
 float side=small?48f:46000f;
 var w=new KeelTide{
   cornerA=[new(-side,-.608f,-side)],cornerB=[new(-side,-.608f,side)],cornerC=[new(side,-.608f,-side)],
   boundsXZ=[new(-side,-side,side,side)],nextNode=[1],face=[0]
 };
 var tick=(Action)typeof(KeelTide).GetMethod("FixedUpdate",BindingFlags.NonPublic|BindingFlags.Instance)!.CreateDelegate(typeof(Action),w);
 float target=Math.Clamp(height-.22f,.29f,1.95f);
 p.feet=new(-side*.6f,-.608f-target,-side*.6f);
 float Depth()=>-.608f-p.feet.y;
 void Go(float duration,float degrees,float forward=1,float floor=-500){
  p.head.pitch=degrees*(MathF.PI/180);
  w.InputMoveVertical(forward,default);
  for(int i=0;i<MathF.Round(duration*hz);i++){
   Time.time+=Time.fixedDeltaTime;
   tick();
   p.vel.y-=9.81f*Time.fixedDeltaTime;
   p.feet+=p.vel*Time.fixedDeltaTime;
   if(p.feet.y<floor){p.feet.y=floor;p.vel.y=0;}
  }
 }
 Go(1,-12);Check(MathF.Abs(Depth()-target)<.095f,"level swim");
 Go(2,-32,.7f);Check(Depth()>target+.95f,"moderate dive");
 Go(1,-65);
 Go(2,0,0);
 float rest=Depth();Go(2,0);
 Check(MathF.Abs(Depth()-rest)<.015f,"level cruise");
 Go(1,0,0);Check(MathF.Abs(Depth()-rest)<.015f,"hold");
 Go(1.4f,40);Check(Depth()<rest-1.3f,"rise");
 Go(small?12:48,-89);Check(MathF.Abs(Depth()-(small?6:96))<.11f,"lower limit");
 w.InputJump(true,default);Go(small?10:46,-89);
 Check(MathF.Abs(Depth()-target)<.11f&&w.swimming,"return");
 Go(.5f,0,0);
 w.InputJump(true,default);tick();Check(!w.swimming&&p.vel.y>3.9f,"surface exit");
 w.OnPlayerRespawn(p);Time.time+=.5f;Go(1,0,0);
 Go(3,-80,1,-3.1f);Check(MathF.Abs(p.feet.y+3.1f)<.01f,"shallow bed");
 Go(1,65);Check(Depth()<2.41f,"leave bed");
 w.occupied=new GameObject();tick();Check(!w.swimming,"station");
 w.OnPlayerRespawn(p);Check(w.occupied==null&&!w.swimming,"respawn");
 Go(.5f,0,0);
 Physics.ramp=true;p.feet.y=-.608f-target;tick();
 Check(!w.swimming,"wade");Physics.ramp=false;
 cases++;
}
Console.WriteLine($"{cases} swim replays passed, 5 rates, 4 heights, 2 basins");
if(args.Length==2 && args[0]=="--route")Route.Run(args[1]);
if(args.Length==2 && args[0]=="--exits")Exits.Run(args[1]);
