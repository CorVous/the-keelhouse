from pathlib import Path
p=Path('Output')
p.mkdir(exist_ok=True)
base=Path('../Dive/Replay/Doubles.cs').read_text()
(p/'Doubles.cs').write_text(base.replace('time,fixedDeltaTime','time,fixedDeltaTime,deltaTime').replace('public static class Mathf{','''public class AudioSource{public float volume;public Transform transform=new();}
 public class Transform{public Vector3 position;}
 public class AudioLowPassFilter{public float cutoffFrequency;}
 public static class Mathf{
  public static float Exp(float x)=>MathF.Exp(x);'''))
