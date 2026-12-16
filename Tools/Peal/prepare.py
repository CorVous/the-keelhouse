from pathlib import Path
p=Path('Output')
p.mkdir(exist_ok=True)
base=Path('../Dive/Replay/Doubles.cs').read_text()
(p/'Doubles.cs').write_text(base.replace('time,fixedDeltaTime','time,fixedDeltaTime,deltaTime').replace('public class UdonSharpBehaviour {','public class UdonSharpBehaviour { public Transform transform=new();').replace('public static class Mathf{','''public class AudioSource{public int timeSamples;public Transform transform=new();public float volume;}
 public class Transform{public Vector3 position;public Quaternion localRotation;}
 public class AudioLowPassFilter{public float cutoffFrequency;}
 public static class Mathf{
  public static float Clamp01(float x)=>Math.Clamp(x,0,1);
  public static float Cos(float x)=>MathF.Cos(x);
  public static float Exp(float x)=>MathF.Exp(x);''').replace('public float pitch;', '''public float pitch,z;
  public static Quaternion Euler(float a,float b,float c)=>new(){z=c};
  public static Quaternion identity=>default;'''))
