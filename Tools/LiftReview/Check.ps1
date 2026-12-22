# Run in a fresh PowerShell process. Compiles the actual two scripts against
# minimal synchronous doubles. No scene writes, Unity, physics or network.
$ErrorActionPreference = 'Stop'
$runtime = Join-Path $PSScriptRoot '../../Assets/Nightjar/Keelhouse/Transit'
$code = @"
using System;
using System.Linq;
using UnityEngine;
using VRC.SDKBase;
using UdonSharp;
using Nightjar;
namespace UnityEngine {
 public struct Vector3 {
  public float x,y,z;
  public Vector3(float a,float b,float c){x=a;y=b;z=c;}
  public static Vector3 zero=>new Vector3();
  public static Vector3 up=>new Vector3(0,1,0);
  public static Vector3 right=>new Vector3(1,0,0);
  public static Vector3 forward=>new Vector3(0,0,1);
  public float sqrMagnitude=>x*x+y*y+z*z;
  public static Vector3 operator +(Vector3 a,Vector3 b)=>new Vector3(a.x+b.x,a.y+b.y,a.z+b.z);
  public static Vector3 operator -(Vector3 a,Vector3 b)=>a+b*(-1);
  public static Vector3 operator *(Vector3 a,float s)=>new Vector3(a.x*s,a.y*s,a.z*s);
 }
 public struct Quaternion {public float yaw; public static Quaternion AngleAxis(float a,Vector3 b)=>new Quaternion();}
 public class Transform {
  public Vector3 localPosition,localScale;
  public Vector3 position=>localPosition;
  public Quaternion localRotation;public Quaternion rotation=>localRotation;
  public Vector3 InverseTransformPoint(Vector3 p)=>p-position;
 }
 public class AudioSource {public float volume,pitch;public int plays;public void Play(){plays++;}}
 public class GameObject {public string name="";public bool active;public void SetActive(bool v){active=v;}}
 public static class Time {public static float time,deltaTime;}
 public static class Mathf {
  public static float Repeat(float a,float b)=>a-(float)Math.Floor(a/b)*b;
  public static int Min(int a,int b)=>Math.Min(a,b);
  public static float Min(float a,float b)=>Math.Min(a,b);
  public static float Max(float a,float b)=>Math.Max(a,b);
  public static float Abs(float a)=>Math.Abs(a);
  public static float Clamp(float a,float lo,float hi)=>Min(hi,Max(lo,a));
  public static float Clamp01(float a)=>Clamp(a,0,1);
  public static float SmoothStep(float a,float b,float c)=>Clamp01(c);
 }
}
namespace VRC.SDK3.Components {
 public class VRCStation {public int uses;public void UseStation(VRCPlayerApi p){uses++;}public void ExitStation(VRCPlayerApi p){throw new Exception("exit");}}
}
namespace VRC.SDKBase {
 public class VRC_SceneDescriptor {public enum SpawnOrientation {Default, AlignRoomWithSpawnPoint}}
 public class Utilities {public static bool IsValid(object p)=>p!=null;}
 public class Networking {public static VRCPlayerApi LocalPlayer;public static double GetServerTimeInSeconds()=>Time.time;}
 public class VRCPlayerApi {
  public enum TrackingDataType {Origin}
  public bool isLocal=true,vr;
  public int writes;
  public Vector3 feet;
  public Vector3 GetPosition()=>feet;
  public Vector3 GetVelocity()=>Vector3.zero;
  public bool IsUserInVR()=>vr;
  public Quaternion GetRotation()=>new Quaternion{yaw=37};
  public Transform GetTrackingData(TrackingDataType t)=>new Transform{localPosition=feet+Vector3.right,localRotation=new Quaternion{yaw=82}};
  public void TeleportTo(Vector3 dest,Quaternion q,VRC_SceneDescriptor.SpawnOrientation mode,bool smooth){
   if(!smooth||q.yaw!=(vr?82:37)||(int)mode!=(vr?1:0))throw new Exception("tracking changed");
   writes++;feet=vr?dest-Vector3.right:dest;
  }
 }
}
namespace UdonSharp {
 public enum BehaviourSyncMode {None}
 public class UdonBehaviourSyncMode:Attribute { public UdonBehaviourSyncMode(BehaviourSyncMode v){} }
 public class UdonSharpBehaviour {
  public Transform transform=new Transform();public GameObject gameObject=new GameObject();public bool DisableInteractive;public string InteractionText;
  public virtual void Interact(){}public virtual void OnStationEntered(VRCPlayerApi player){}public virtual void OnStationExited(VRCPlayerApi player){}
 }
}
"@
foreach ($file in 'KeelCounterlift.cs','KeelPassenger.cs') {
    $code += (Get-Content (Join-Path $runtime $file) -Raw) -replace '(?m)^using .*?;', ''
}
$code += @"
public static class LiftCheck {
 static Transform[] Parts(int n)=>Enumerable.Range(0,n).Select(i=>new Transform()).ToArray();
 static KeelPassenger Cord(int i)=>new KeelPassenger{flag=new GameObject(),bell=new AudioSource(),seat=new VRC.SDK3.Components.VRCStation()};
 static void Check(bool ok,string message){if(!ok)throw new Exception(message);}
 static void Test(int lane,bool vr){
  var p=Networking.LocalPlayer=new VRCPlayerApi{vr=vr};
  var d=new KeelCounterlift{height=400,travel=20,cars=Parts(2),falls=Parts(2),markers=Parts(8),shutters=Parts(6),carDoors=Parts(2),sheave=new Transform(),motors=new[]{new AudioSource(),new AudioSource()},riders=Enumerable.Range(0,4).Select(Cord).ToArray()};
  Action<float> tick=(dt)=>{Time.deltaTime=dt;Time.time+=dt;typeof(KeelCounterlift).GetMethod("Update",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).Invoke(d,null);};
  Time.time=1;tick(.02f);
  var car=d.cars[lane];p.feet=car.position+Vector3.right;
  tick(.02f);Check(p.writes==0,"dock");
  var c=d.riders[2*lane];c.Interact();Check(c.bell.plays==1&&c.flag.active&&c.seat.uses==0&&c.InteractionText=="use","bell");
  for(int j=0;j<2000;j++){
   var old=p.feet;
   tick(j==1100?1.2f:.02f);
   Check(Math.Abs(p.feet.y-car.position.y)<.001f&&p.feet.x==1&&p.feet.z==car.position.z,"lost deck");
   Check(Math.Abs(old.y-p.feet.y)<1.61f,"stall jump");
  }
  Check(!c.flag.active&&car.position.y==200,"arrival");
  p.feet=new Vector3(-2,200,p.feet.z);int writes=p.writes;
  for(int j=0;j<600;j++)tick(.02f);
  Check(writes==p.writes&&car.position.y!=200,"platform capture");
 }
 public static void Run(){
  Test(0,false);Test(1,true);
  var s=Cord(0);s.gameObject.name="Seat A";
  typeof(KeelPassenger).GetMethod("Start",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).Invoke(s,null);
  s.Interact();Check(s.seat.uses==1,"trolley seat");
 }
}
"@
Add-Type -TypeDefinition $code
[LiftCheck]::Run()
Write-Output 'PASS desktop ascent, VR descent, 1.2 s stall, arrival, walk-off, bell, trolley seat'
