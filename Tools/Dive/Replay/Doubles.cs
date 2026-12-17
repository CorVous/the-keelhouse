using UnityEngine;
using VRC.SDKBase;
using VRC.Udon.Common;
namespace UdonSharp {
 public class UdonSharpBehaviour {
   public virtual void InputMoveHorizontal(float v,UdonInputEventArgs e){}
   public virtual void InputMoveVertical(float v,UdonInputEventArgs e){}
   public virtual void InputJump(bool b,UdonInputEventArgs e){}
   public virtual void OnAvatarChanged(VRCPlayerApi p){}
   public virtual void OnPlayerRespawn(VRCPlayerApi p){}
 }
 public enum BehaviourSyncMode{None}
 public class UdonBehaviourSyncMode:Attribute{public UdonBehaviourSyncMode(BehaviourSyncMode m){}}
}
namespace UnityEngine{
 public class GameObject{}
 public class HideInInspector:Attribute{}
 public static class Time{public static float time,fixedDeltaTime;}
 public static class Mathf{
  public static float Abs(float a)=>MathF.Abs(a);
  public static float Min(float a,float b)=>MathF.Min(a,b);
  public static float Max(float a,float b)=>MathF.Max(a,b);
  public static float Clamp(float a,float b,float c)=>Math.Clamp(a,b,c);
  public static float Sqrt(float x)=>MathF.Sqrt(x);
  public static float InverseLerp(float a,float b,float t)=>Clamp((t-a)/(b-a),0,1);
 }
 public struct Vector4(float x,float y,float z,float w){public float x=x,y=y,z=z,w=w;}
 public struct Vector3(float x,float y,float z){
  public float x=x,y=y,z=z;
  public static Vector3 zero=>default;
  public static Vector3 up=>new(0,1,0);
  public static Vector3 down=>new(0,-1,0);
  public static Vector3 forward=>new(0,0,1);
  public static Vector3 operator +(Vector3 a,Vector3 b)=>new(a.x+b.x,a.y+b.y,a.z+b.z);
  public static Vector3 operator -(Vector3 a,Vector3 b)=>new(a.x-b.x,a.y-b.y,a.z-b.z);
  public static Vector3 operator *(Vector3 a,float b)=>new(a.x*b,a.y*b,a.z*b);
  public float sqrMagnitude=>x*x+y*y+z*z;
  public Vector3 normalized=>sqrMagnitude>1e-10f?this*(1/MathF.Sqrt(sqrMagnitude)):zero;
  public void Normalize()=>this=normalized;
  public static Vector3 Cross(Vector3 a,Vector3 b)=>new(a.y*b.z-a.z*b.y,a.z*b.x-a.x*b.z,a.x*b.y-a.y*b.x);
  public static Vector3 ClampMagnitude(Vector3 p,float m)=>p.sqrMagnitude<=m*m?p:p.normalized*m;
  public static Vector3 MoveTowards(Vector3 p,Vector3 d,float w)=>p+ClampMagnitude(d-p,w);
 }
 public struct Quaternion{
  public float pitch,yaw;
  public static Vector3 operator *(Quaternion q,Vector3 v)=>new(MathF.Sin(q.yaw)*MathF.Cos(q.pitch),MathF.Sin(q.pitch),MathF.Cos(q.yaw)*MathF.Cos(q.pitch));
 }
 public enum QueryTriggerInteraction{Ignore}
 public struct RaycastHit{public Vector3 normal,point;}
 public static class Physics{
  public static Vector3 gravity=>new(0,-9.81f,0);
  public static bool ramp;
  public static Func<Vector3,float?> surface;
  public static bool Raycast(Vector3 p,Vector3 dir,out RaycastHit hit,float length,int mask,QueryTriggerInteraction rule){
    if(surface!=null){
     float? y=surface(p);
     hit=new(){normal=Vector3.up,point=new(p.x,y??0,p.z)};
     return y!=null && y<=p.y && y>=p.y-length;
    }
    hit=new(){normal=Vector3.up,point=p+dir*(Networking.LocalPlayer.height+.08f)};return ramp;
  }
 }
}
namespace VRC.Udon.Common{public struct UdonInputEventArgs{}}
namespace VRC.SDKBase{
 public static class Networking{public static VRCPlayerApi LocalPlayer;}
 public static class Utilities{public static bool IsValid(object a)=>a!=null;}
 public class VRCPlayerApi{
  public bool isLocal=true;
  public float height;
  public Quaternion head;
  public Vector3 vel,feet;
  public enum TrackingDataType{Head}
  public (Vector3 position,Quaternion rotation) GetTrackingData(TrackingDataType t)=>(feet+Vector3.up*height,head);
  public Vector3 GetPosition()=>feet;
  public Quaternion GetRotation()=>default;
  public Vector3 GetVelocity()=>vel;
  public void SetVelocity(Vector3 v)=>vel=v;
  public float GetGravityStrength()=>1;
  public bool IsPlayerGrounded()=>false;
 }
}
