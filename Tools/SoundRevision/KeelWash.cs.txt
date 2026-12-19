using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

namespace Nightjar {
 [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
 public class KeelWash : UdonSharpBehaviour {
    public KeelTide sea;
    public AudioSource swell, chamber, draft;
    public AudioLowPassFilter swellFilter, chamberFilter, draftFilter;
    private float plane = -.608f, nextSurvey, wet, nearWater, outside, airGain, cutoff;
    private bool primed;
    private Vector3 surveyed;

    private float Ease(float lo, float hi, float x) {
        float u = Mathf.InverseLerp(lo, hi, x);
        return u * u * (3f - 2f * u);
    }
    // Same spring line and cross section as the caissons and roof in Keelhouse.cs.
    private float Exposure(Vector3 p) {
        float z = p.z;
        float width = 655 + 375 * Ease(-3320, -560, z) + 132 * Ease(-410, 1270, z) - 580 * Ease(1770, 3020, z);
        float spring = 112 + 128 * Ease(-3270, 300, z) + 93 * Ease(250, 1870, z) - 124 * Ease(2020, 3020, z);
        float rise = 152 + 290 * Ease(-3200, -1070, z) + 172 * Ease(-300, 1600, z) - 364 * Ease(1770, 3020, z);
        float x = Mathf.Abs(p.x - 530f);
        float roof = spring + rise * Mathf.Sqrt(Mathf.Max(0, 1 - x*x/(width*width)));
        float end = Mathf.Max(Ease(2810, 3080, z), 1 - Ease(-3430, -3110, z));
        float wall = Ease(width - 40, width + 125, x);
        float crown = Ease(roof - 82, roof + 25, p.y);
        return Mathf.Max(Mathf.Max(wall, end), Mathf.Max(crown, .46f * Ease(25, roof - 6, p.y)));
    }
    private void OnDisable() {
        primed = false;
        if (Utilities.IsValid(swell)) swell.volume = 0;
        if (Utilities.IsValid(chamber)) chamber.volume = 0;
        if (Utilities.IsValid(draft)) draft.volume = 0;
    }
    private void Update() {
        VRCPlayerApi local = Networking.LocalPlayer;
        if (!Utilities.IsValid(local)) return;
        Vector3 p = local.GetTrackingData(VRCPlayerApi.TrackingDataType.Head).position;
        // The hull changes slowly. Resample immediately on a teleport, and
        // evaluate ear depth every frame even when the player is standing still.
        bool jump = !primed || (p - surveyed).sqrMagnitude > 625f;
        float dt = Mathf.Min(.1f, Time.deltaTime);
        if (jump || Time.time >= nextSurvey) {
            surveyed = p;
            nextSurvey = Time.time + .085f;
            plane = p.y < 100 && p.y > -108 ? sea.WaterLevel(p) : -999f;
            float exposure = Exposure(p);
            outside = jump ? exposure : outside + (exposure - outside) * .14f;
        }
        bool waterHere = plane > -10f;
        float depth = waterHere ? plane - p.y : -100f;
        float immersion = Ease(-.035f, .12f, depth);
        float shore = waterHere ? (1 - Ease(3, 85, -depth)) / (1 + .065f * Mathf.Max(0,-depth)) : 0;
        wet = jump ? immersion : wet + (immersion - wet) * (1 - Mathf.Exp(-dt * 12));
        nearWater += (shore - nearWater) * (1 - Mathf.Exp(-dt * (jump ? 10 : 3)));
        airGain += (1 - airGain) * (1 - Mathf.Exp(-dt * 2));
        primed = true;
        float high = 17500;
        float low = 710 - 380 * Ease(.15f, 10, depth);
        float freq = low + (high - low) * (1-wet) * (1-wet);
        if (Mathf.Abs(freq - cutoff) > 2) {
            cutoff = freq;
            swellFilter.cutoffFrequency = freq;
            chamberFilter.cutoffFrequency = freq;
            draftFilter.cutoffFrequency = freq;
        }
        // These sources belong to this listener only. The water stays on its
        // own level while the two diffuse, stereo beds overlap at the shell.
        // Give the watch room a fixed source at the outer face of Yera's gauge pile.
        // Through the doorway the source stays put. Return to the local water
        // surface beyond the pier, or on a dive. Keep the open weather intact.
        float dx = p.x, dz = p.z + 7f;
        float watch = (1f - Ease(144f, 900f, dx*dx + dz*dz))
            * (1f - Ease(4f, 12f, Mathf.Abs(p.y))) * (1f - wet);
        float waterY = waterHere ? plane : -.608f;
        swell.transform.position = new Vector3(
            Mathf.Lerp(p.x, -4.7f, watch), waterY, Mathf.Lerp(p.z, 3.26f, watch));
        float sheltered = (1f - outside) * (1f - wet);
        swell.volume = nearWater * (.34f - .085f * wet) * (1f - .16f * sheltered) * (1f - .55f * watch);
        chamber.volume = airGain * (.21f - .15f * outside) * (1f - .57f * wet) * (1f - .49f * watch);
        draft.volume = airGain * (.039f + .173f * outside) * (1f - .90f * wet) * (1f - .33f * watch);
    }
 }
}
