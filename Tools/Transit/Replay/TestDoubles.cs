// Narrow stand-ins for KeelRailway and KeelCrossing. Cars stay level and turn
// only about Y. Station pointers, rigidbody contacts and tracking are not simulated.
using UnityEngine;
namespace UdonSharp {
    public class UdonSharpBehaviour { }
    public enum BehaviourSyncMode { None }
    public class UdonBehaviourSyncMode : Attribute { public UdonBehaviourSyncMode(BehaviourSyncMode m) {} }
}
namespace Nightjar {
    public class KeelPassenger {
        public bool riding;
        public void Platform(bool a,bool b,bool c) => throw new Exception("Legacy boarding active");
    }
}
namespace UnityEngine {
    public static class Time { public static float deltaTime; }
    public class AudioSource { public float volume,pitch; }
    public static class Mathf {
        public static float Abs(float x)=>MathF.Abs(x);
        public static int Max(int x,int y)=>Math.Max(x,y);
        public static float Max(float x,float y)=>MathF.Max(x,y);
        public static float SmoothStep(float from,float to,float t) {
            t=Clamp01(t);
            return from+(to-from)*t*t*(3-2*t);
        }
        public static int Min(int x,int y)=>Math.Min(x,y);
        public static float Min(float x,float y)=>MathF.Min(x,y);
        public static float Clamp(float v,float lo,float hi)=>Math.Clamp(v,lo,hi);
        public static float Clamp01(float v)=>Clamp(v,0,1);
        public static float Repeat(float x,float period)=>Clamp(x-MathF.Floor(x/period)*period,0,period);
    }
    public struct Vector3(float x,float y,float z) {
        public float x=x,y=y,z=z;
        public static Vector3 zero=>default;
        public static Vector3 forward=>new(0,0,1);
        public static Vector3 right=>new(1,0,0);
        public static float Distance(Vector3 a,Vector3 b)=>(a-b).magnitude;
        public float sqrMagnitude=>x*x+y*y+z*z;
        public float magnitude=>MathF.Sqrt(sqrMagnitude);
        public Vector3 normalized=>magnitude>1e-5f ? this*(1/magnitude) : zero;
        public static Vector3 operator +(Vector3 a,Vector3 b)=>new(a.x+b.x,a.y+b.y,a.z+b.z);
        public static Vector3 operator -(Vector3 a,Vector3 b)=>new(a.x-b.x,a.y-b.y,a.z-b.z);
        public static Vector3 operator *(Vector3 a,float s)=>new(a.x*s,a.y*s,a.z*s);
        public static Vector3 Lerp(Vector3 a,Vector3 b,float f)=>a+(b-a)*Mathf.Clamp01(f);
    }
    public record struct Quaternion(float y,float w) {
        public static Quaternion Yaw(float radians)=>new(MathF.Sin(radians*.5f),MathF.Cos(radians*.5f));
        public static Quaternion LookRotation(Vector3 v)=>Yaw(MathF.Atan2(v.x,v.z));
        public static Quaternion Inverse(Quaternion q)=>new(-q.y,q.w);
        public static Quaternion operator *(Quaternion a,Quaternion b)=>new(a.y*b.w+b.y*a.w,a.w*b.w-a.y*b.y);
        public static Vector3 operator *(Quaternion q,Vector3 v) {
            float c=1-2*q.y*q.y,s=2*q.y*q.w;
            return new(c*v.x+s*v.z,v.y,c*v.z-s*v.x);
        }
        public static Quaternion AngleAxis(float degrees,Vector3 axis)=>default; // dial only
    }
    public class Transform {
        public Vector3 position,localPosition;
        public Quaternion rotation=Quaternion.Yaw(0),localRotation;
        public Nightjar.KeelPassenger[] seats;
        public Transform Find(string name)=>name=="Seat A"&&seats!=null?this:null;
        public T[] GetComponentsInChildren<T>()=>seats.Cast<T>().ToArray();
        public Vector3 InverseTransformPoint(Vector3 p)=>Quaternion.Inverse(rotation)*(p-position);
        public void SetPositionAndRotation(Vector3 p,Quaternion r)=>(position,rotation)=(p,r);
    }
}
namespace VRC.SDKBase {
    public static class Networking {
        public static VRCPlayerApi LocalPlayer;
        public static double now;
        public static double GetServerTimeInSeconds()=>now;
    }
    public static class Utilities { public static bool IsValid(object x)=>x!=null; }
    public class VRC_SceneDescriptor { public enum SpawnOrientation { Default,AlignRoomWithSpawnPoint } }
    public class VRCPlayerApi {
        public enum TrackingDataType { Origin }
        public bool vr=true;
        public int writes;
        public Vector3 feet,origin;
        public Quaternion roomYaw=Quaternion.Yaw(1.2f), bodyYaw=Quaternion.Yaw(-.8f);
        public bool IsUserInVR()=>vr;
        public Vector3 GetPosition()=>feet;
        public Quaternion GetRotation()=>bodyYaw;
        public (Vector3 position,Quaternion rotation) GetTrackingData(TrackingDataType kind)=>(origin,roomYaw);
        public void TeleportTo(Vector3 target,Quaternion yaw,VRC_SceneDescriptor.SpawnOrientation mode,bool lerp) {
            if(!lerp || vr!=(mode==VRC_SceneDescriptor.SpawnOrientation.AlignRoomWithSpawnPoint))
                throw new Exception("Wrong tracking mode");
            if(vr && yaw!=roomYaw) throw new Exception("Room rotated");
            if(vr) { feet+=target-origin; origin=target; }
            else { feet=target; bodyYaw=yaw; }
            writes++;
        }
    }
}
