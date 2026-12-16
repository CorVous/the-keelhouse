using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

namespace Nightjar {
 [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
 public class KeelPeal : UdonSharpBehaviour {
    public AudioSource music;
    public Transform[] tongues;
    public float[] degrees;
    public int[] samples, bells;
    private float survey;
    private bool near;
    private int next, previous = -100000;
    private int[] last = new int[8];
    private bool[] moving = new bool[8];

    // The recording is 24000 Hz. Use the local decoder as the only clock.
    // There is space for the full return stroke on both sides of the loop.
    private void Update() {
        if (Time.time >= survey) {
            VRCPlayerApi p = Networking.LocalPlayer;
            if (!Utilities.IsValid(p)) return;
            near = (p.GetPosition() - transform.position).sqrMagnitude < 38f * 38f;
            survey = Time.time + (near ? .5f : 1f);
            if (!near) previous = -100000;
        }
        if (!near) return;
        int frame = music.timeSamples;
        if (frame < previous || frame - previous > 12000) {
            next = 0;
            for (int j = 0; j < 8; j++) last[j] = -100000;
        }
        previous = frame;
        while (next < samples.Length && samples[next] <= frame + 8400) {
            last[bells[next]] = samples[next];
            next++;
        }
        for (int j = 0; j < 8; j++) {
            float t = (frame - last[j]) / 24000f;
            if (t > 1.22f) {
                if (moving[j]) {
                    tongues[j].localRotation = Quaternion.identity;
                    moving[j] = false;
                }
                continue;
            }
            // Draw back under pressure, hit the sound bow, recoil and settle.
            float angle;
            if (t < -.21f) {
                float u = Mathf.Clamp01((t + .35f) / .14f);
                angle = -.19f * u * u * (3f - 2f * u);
            } else if (t < 0) {
                float u = (t + .21f) / .21f;
                angle = -.19f + 1.19f * u * u * (2f - u);
            } else {
                angle = Mathf.Exp(-4.5f*t) * Mathf.Cos(9.2f*t) * (1f - Mathf.Clamp01((t - 1f) / .22f));
            }
            tongues[j].localRotation = Quaternion.Euler(0, 0, angle * degrees[j]);
            moving[j] = true;
        }
    }
 }
}
