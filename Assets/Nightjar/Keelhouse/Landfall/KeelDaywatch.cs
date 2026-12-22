using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRCLightVolumes;
#if COMPILER_UDONSHARP
using SkyGlobals = VRC.SDKBase.VRCShader;
#else
using SkyGlobals = UnityEngine.Shader;
#endif

namespace Nightjar
{
    [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
    public class KeelDaywatch : UdonSharpBehaviour
    {
        public Light key;
        public VolumetricFogManager mist;
        public LightVolumeInstance[] chambers;
        public Renderer[] pools;
        public Material[] sources;
        public Color bottom, top, clearSky, equator, ground;
        public Color keyColor;
        public float keyPower;
        public Quaternion keyRotation;
        public int[] slots;
        private MaterialPropertyBlock adjusted;
        private MaterialPropertyBlock[] saved;
        private Color[] glass;
        private float[] windows;
        private int[] individual;
        private int individualCount, waterId;
        private int sunId, moonId, skyId, timeId, keyId, seaId, rustId, iceId;
        private float next, paletteAt, lastDay = -1f, lastRose = -1f;
        private bool ready;

        private void Bind()
        {
            sunId = SkyGlobals.PropertyToID("_Udon_KeelSun");
            moonId = SkyGlobals.PropertyToID("_Udon_KeelMoon");
            keyId = SkyGlobals.PropertyToID("_Udon_KeelKey");
            skyId = SkyGlobals.PropertyToID("_Udon_KeelIrradiance");
            timeId = SkyGlobals.PropertyToID("_Udon_KeelWatch");
            seaId = SkyGlobals.PropertyToID("_UdonMochieSkyLight");
            rustId = SkyGlobals.PropertyToID("_Udon_KeelRust");
            iceId = SkyGlobals.PropertyToID("_Udon_KeelIce");
            waterId = SkyGlobals.PropertyToID("_Udon_KeelWaterPalette");
            individual = new int[sources.Length];
            individualCount = 0;
            adjusted = new MaterialPropertyBlock();
            saved = new MaterialPropertyBlock[sources.Length];
            glass = new Color[sources.Length];
            windows = new float[sources.Length];
            for(int i=0;i<sources.Length;i++)
            {
                // Only neutral Keelhouse variants can share one linear tint.
                // Preserve per-slot overrides for stock and tinted water.
                glass[i] = sources[i].GetColor("_ReflTint");
                if (sources[i].HasProperty("_KeelPalette") &&
                    sources[i].GetFloat("_KeelPalette") > .5f &&
                    glass[i].r == 1f && glass[i].g == 1f && glass[i].b == 1f) continue;
                individual[individualCount++] = i;
                saved[i] = new MaterialPropertyBlock();
                pools[i].GetPropertyBlock(saved[i],slots[i]);
                windows[i] = sources[i].GetFloat("_SnellsWindowBrightness");
            }
            ready = true;
        }

        // Epoch seconds, including the date. A zone-less network value is
        // treated as UTC. Explicit Local values need one conversion.
        private double EpochSeconds(System.DateTime stamp)
        {
            if (stamp.Kind == System.DateTimeKind.Local)
                stamp = stamp.ToUniversalTime();
            return System.Convert.ToDouble(stamp.Ticks - 621355968000000000L) / 10000000d;
        }

        private float Phase(double seconds, double period)
        {
            double within = seconds % period;
            if (within < 0d) within += period;
            return (float)(within / period);
        }

        private void SetSkyTime(double seconds)
        {
            float turn = Phase(seconds, 7200d);
            Vector3 pole = new Vector3(-.302268f,.9135455f,.272164f).normalized;
            Quaternion sky = Quaternion.AngleAxis(turn * 360f, pole);
            SetWatch(turn,sky);
            // Alignment above the cape on 16 December 2026 at 01:00 UTC.
            // Two inclined circular tracks take 11 and 31 local days.
            double offset = seconds - 1797382800d;
            Vector3 rust = new Vector3(-.920f,.184f,.247f).normalized;
            Vector3 ice = new Vector3(-.739f,.481f,.547f).normalized;
            Vector3 rAxis = Vector3.ProjectOnPlane(pole,rust).normalized;
            Vector3 iAxis = Vector3.ProjectOnPlane(pole,ice).normalized;
            Vector3 r = sky * (Quaternion.AngleAxis(-360f * Phase(offset,79200d),rAxis) * rust);
            Vector3 i = sky * (Quaternion.AngleAxis(-360f * Phase(offset,223200d),iAxis) * ice);
            SkyGlobals.SetGlobalVector(rustId,new Vector4(r.x,r.y,r.z,1f));
            SkyGlobals.SetGlobalVector(iceId,new Vector4(i.x,i.y,i.z,1f));
        }

        private void Update()
        {
            if (Time.time < next) return;
            if (!ready) Bind();
            next = Time.time + .17f;
            System.DateTime now = Networking.GetNetworkDateTime();
            if (now.Ticks == 0L) now = System.DateTime.UtcNow;
            SetSkyTime(EpochSeconds(now));
        }

        private float Fade(float a, float b, float x)
        {
            float u = Mathf.Clamp01((x-a)/(b-a));
            return u*u*(3f-2f*u);
        }

        private void SetWatch(float turn, Quaternion arc)
        {
            // Polar latitude. One revolution takes two hours. Both bodies
            // share the same axis, so the moon keeps its phase across midnight.
            Vector3 sun = arc * new Vector3(.6302226f,.5299193f,-.5674549f);
            Vector3 moon = arc * new Vector3(-.862f,.347f,.369f).normalized;
            float alt = sun.y;
            float day = Fade(-.135f,.265f,alt);
            float night = 1f-Fade(-.214f,-.019f,alt);
            float rose = Fade(-.144f,.014f,alt) * (1f-Fade(.015f,.33f,alt));
            float moonShare = 1f-Fade(-.115f,.006f,alt);
            Vector3 beam = Vector3.Slerp(sun,moon,moonShare);
            beam.y = Mathf.Max(.012f,beam.y);
            beam.Normalize();
            key.transform.rotation = Quaternion.LookRotation(-beam);
            key.color = Color.Lerp(Color.Lerp(keyColor,new Color(1f,.52f,.27f),rose),
                new Color(.56f,.748f,1f),moonShare);
            key.intensity = keyPower*(.028f+.972f*Fade(-.042f,.402f,alt))+.165f*moonShare;
            Vector3 scale = Vector3.Lerp(new Vector3(.047f,.083f,.149f),Vector3.one,day);
            scale += new Vector3(.205f,-.065f,-.118f)*rose;
            SkyGlobals.SetGlobalVector(sunId,new Vector4(sun.x,sun.y,sun.z,1f));
            SkyGlobals.SetGlobalVector(moonId,new Vector4(moon.x,moon.y,moon.z,1f));
            SkyGlobals.SetGlobalVector(keyId,new Vector4(beam.x,beam.y,beam.z,1f));
            SkyGlobals.SetGlobalVector(skyId,new Vector4(scale.x,scale.y,scale.z,1f));
            SkyGlobals.SetGlobalVector(timeId,new Vector4(day,night,rose,turn));
            Vector3 waterLight = Vector3.Lerp(new Vector3(.014f,.032f,.066f),
                new Vector3(.416f,.55f,.661f),day)+new Vector3(.124f,.017f,-.076f)*rose;
            SkyGlobals.SetGlobalVector(seaId,new Vector4(waterLight.x,waterLight.y,waterLight.z,1f));

            // The single shared palette updates far more slowly than the sun.
            if (Time.time < paletteAt && Mathf.Abs(day-lastDay)<.005f) return;
            paletteAt=Time.time+1.35f;
            // During full day and full night the sky keeps turning, but the
            // material and fog palette is constant. Keep its original cadence.
            if (day==lastDay && rose==lastRose) return;
            lastDay=day;
            lastRose=rose;
            Color shift = Color.Lerp(new Color(.27f,.376f,.522f), Color.white, day);
            shift += new Color(.093f,-.045f,-.106f,0f)*rose;
            RenderSettings.ambientSkyColor=clearSky*shift;
            RenderSettings.ambientEquatorColor=equator*shift;
            RenderSettings.ambientGroundColor=ground*shift;
            mist.BottomColor=bottom*shift;
            mist.TopColor=top*shift;
            mist.MarkFogSettingsDirty();
            for(int j=0;j<chambers.Length;j++)
                chambers[j].SetIntensity(Mathf.Lerp(.225f,1f,day));
            // Snell's window can sample the bright reference cubemap below
            // the surface. Match the night sky even outside the grab area.
            float brightness=Mathf.Lerp(.055f,1f,day);
            // Match MaterialPropertyBlock.SetColor in the linear desktop project.
            Color linear = shift.linear;
            SkyGlobals.SetGlobalVector(waterId,new Vector4(linear.r,linear.g,linear.b,brightness));
            for(int j=0;j<individualCount;j++)
            {
                int i=individual[j];
                pools[i].GetPropertyBlock(adjusted,slots[i]);
                if(sources[i].HasProperty("_KeelPalette")) adjusted.SetFloat("_KeelPalette",0f);
                adjusted.SetColor("_ReflTint",glass[i]*shift);
                adjusted.SetFloat("_SnellsWindowBrightness",windows[i]*brightness);
                pools[i].SetPropertyBlock(adjusted,slots[i]);
            }
        }

        private void OnDisable()
        {
            if (!ready) return;
            SkyGlobals.SetGlobalVector(sunId,Vector4.zero);
            SkyGlobals.SetGlobalVector(moonId,Vector4.zero);
            SkyGlobals.SetGlobalVector(keyId,Vector4.zero);
            SkyGlobals.SetGlobalVector(skyId,Vector4.zero);
            SkyGlobals.SetGlobalVector(timeId,Vector4.zero);
            SkyGlobals.SetGlobalVector(seaId,Vector4.zero);
            SkyGlobals.SetGlobalVector(rustId,Vector4.zero);
            SkyGlobals.SetGlobalVector(iceId,Vector4.zero);
            SkyGlobals.SetGlobalVector(waterId,Vector4.zero);
            if (Utilities.IsValid(key))
            {
                key.transform.rotation=keyRotation;
                key.color=keyColor;
                key.intensity=keyPower;
            }
            RenderSettings.ambientSkyColor=clearSky;
            RenderSettings.ambientEquatorColor=equator;
            RenderSettings.ambientGroundColor=ground;
            if (Utilities.IsValid(mist))
            {
                mist.BottomColor=bottom;
                mist.TopColor=top;
                mist.MarkFogSettingsDirty();
            }
            for(int j=0;j<chambers.Length;j++)
                if (Utilities.IsValid(chambers[j])) chambers[j].SetIntensity(1f);
            for(int j=0;j<individualCount;j++)
            {
                int i=individual[j];
                if (!Utilities.IsValid(pools[i])) continue;
                if(saved[i].isEmpty) pools[i].SetPropertyBlock(null,slots[i]);
                else pools[i].SetPropertyBlock(saved[i],slots[i]);
            }
            ready=false;next=0f;paletteAt=0f;lastDay=-1f;lastRose=-1f;
        }
    }
}
