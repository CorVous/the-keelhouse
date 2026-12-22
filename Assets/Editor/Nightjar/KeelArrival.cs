using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;
using VRC.SDK3.Components;

namespace Nightjar
{
    // Start the exported world in a state KeelDistance would select at spawn.
    // The editable scene retains the original meshes, including all colliders.
    public sealed class KeelArrival : IProcessSceneWithReport
    {
        // Read the source arrays before UdonSharp removes its editor proxies.
        public int callbackOrder => -400;

        public void OnProcessScene(Scene scene, BuildReport report)
        {
            if (scene.path != "Assets/Scenes/Keelhouse.unity" ||
                (EditorApplication.isPlayingOrWillChangePlaymode && !BuildPipeline.isBuildingPlayer))
                return;

            var roots = scene.GetRootGameObjects();
            var drivers = roots.SelectMany(r => r.GetComponentsInChildren<KeelDistance>()).ToArray();
            var descriptors = roots.SelectMany(r => r.GetComponentsInChildren<VRCSceneDescriptor>()).ToArray();
            if (drivers.Length != 1 || descriptors.Length != 1 || !drivers[0].enabled)
                return;
            var controller = drivers[0];
            var backing = UdonSharpEditor.UdonSharpEditorUtility.GetBackingUdonBehaviour(controller);
            if (!backing || !backing.enabled) return;
            var world = descriptors[0];
            var initial = Select(controller, world.spawns, world.spawnRadius);
            if (initial == null)
            {
                Debug.LogWarning("Keelhouse will start with its authored renderer states. Check the spawn and distance groups.");
                return;
            }

            var revised = Ranges(controller);
            controller.enterSquared = revised[0];
            controller.leaveSquared = revised[1];
            UdonSharpEditor.UdonSharpEditorUtility.CopyProxyToUdon(controller);
            if (!backing.publicVariables.TryGetVariableValue(nameof(controller.enterSquared), out float[] enter) ||
                !backing.publicVariables.TryGetVariableValue(nameof(controller.leaveSquared), out float[] leave) ||
                !enter.SequenceEqual(revised[0]) || !leave.SequenceEqual(revised[1]))
                throw new BuildFailedException("Keelhouse distance groups did not serialize.");
            initial = Select(controller, world.spawns, world.spawnRadius);

            int groups = 0, originals = 0;
            for (int i = 0; i < initial.Length; i++)
            {
                if (!initial[i]) continue;
                controller.distant[i].enabled = true;
                groups++;
                for (int j = controller.starts[i]; j < controller.starts[i + 1]; j++)
                {
                    controller.details[j].enabled = false;
                    originals++;
                }
            }
            Debug.Log($"Keelhouse arrival prepared {groups} distant meshes for {originals} original renderers.");
        }

        // Retain the original in/out gap and at least 74 m of approach beyond
        // the furthest corner of either representation. Only shorten long waits.
        internal static float[][] Ranges(KeelDistance c)
        {
            var near = c.enterSquared.ToArray();
            var far = c.leaveSquared.ToArray();
            for (int i = 0; i < near.Length; ++i)
            {
                float Reach(Renderer r)
                {
                    var b = r.bounds;
                    return Vector3.Distance(c.centers[i], b.center) + b.extents.magnitude;
                }
                float radius = Reach(c.distant[i]);
                for (int j = c.starts[i]; j < c.starts[i + 1]; ++j)
                    radius = Mathf.Max(radius, Reach(c.details[j]));
                float a = Mathf.Sqrt(near[i]), b = Mathf.Sqrt(far[i]);
                // On High the six tide ribs can still be showing their first
                // profile when the rest of the quay is ready to merge.
                float minimum = radius + 74f;
                if (i == 11 && c.starts[i + 1] - c.starts[i] == 42 &&
                    c.details.Skip(c.starts[i]).Take(42).Any(r => r.name == "Vela - the six tide ribs"))
                    minimum = Mathf.Max(minimum, 300f);
                // Looking up the Nursery from the water, the long rail and
                // raised deck are still distinct after the individual cuts.
                // Retain the authored 64 m hysteresis between both handoffs.
                if (i == 14 && c.starts[i + 1] - c.starts[i] == 31 &&
                    c.details.Skip(c.starts[i]).Take(31).Any(r => r.name == "01 Nursery rails"))
                    minimum = Mathf.Max(minimum, 360f);
                float shift = a - minimum;
                if (shift <= 0) continue;
                near[i] = (a - shift) * (a - shift);
                far[i] = (b - shift) * (b - shift);
            }
            return new[] { near, far };
        }

        // Validate every group before making any changes to the build scene.
        // A spawn anywhere within any allowed disc must be outside the leave radius.
        internal static bool[] Select(KeelDistance c, Transform[] spawns, float radius)
        {
            if (!c || spawns == null || spawns.Length == 0 || !(radius >= 0f) ||
                spawns.Any(s => !s || s.gameObject.scene != c.gameObject.scene) ||
                c.distant == null || c.details == null || c.starts == null ||
                c.centers == null || c.enterSquared == null || c.leaveSquared == null)
                return null;
            int count = c.distant.Length;
            if (c.starts.Length != count + 1 || c.starts[0] != 0 ||
                c.starts[count] != c.details.Length || c.centers.Length != count ||
                c.leaveSquared.Length != count || c.enterSquared.Length != count)
                return null;

            var seen = new HashSet<Renderer>();
            var result = new bool[count];
            for (int i = 0; i < count; i++)
            {
                var far = c.distant[i];
                if (!far || far.enabled || !far.gameObject.activeInHierarchy ||
                    far.gameObject.scene != c.gameObject.scene || !seen.Add(far) ||
                    !(c.enterSquared[i] > 0f && c.leaveSquared[i] >= c.enterSquared[i]) ||
                    c.starts[i] >= c.starts[i + 1] || c.starts[i + 1] > c.details.Length)
                    return null;
                for (int j = c.starts[i]; j < c.starts[i + 1]; j++)
                {
                    var r = c.details[j];
                    if (!r || !r.enabled || !r.gameObject.activeInHierarchy ||
                        r.gameObject.scene != c.gameObject.scene || !seen.Add(r))
                        return null;
                }

                float limit = Mathf.Sqrt(c.leaveSquared[i]) + radius;
                result[i] = spawns.All(s => (s.position - c.centers[i]).sqrMagnitude > limit * limit);
            }
            return result;
        }
    }
}
