using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Nightjar
{
    // Run on the exported scene after KeelArrival. The editor benchmark disposes
    // its changes. The build keeps the ordinary children of the supplied root.
    internal sealed class KeelShadows : IDisposable
    {
        private readonly List<Renderer> muted = new List<Renderer>();
        private readonly List<GameObject> copies = new List<GameObject>();
        public int Count => copies.Count;

        public static IDisposable Apply(LODGroup[] gs, KeelDistance driver, Renderer[] distant,
            MeshRenderer[] renderers, MeshRenderer[] splits,
            Dictionary<MeshRenderer, MeshRenderer> pairs, GameObject root)
        {
            var changes = new KeelShadows();
            var sun = RenderSettings.sun;
            // Hidden editor stand-ins have scene handle zero. Validate their authored
            // counterparts and insist that the copies are the same hidden inventory.
            bool preview = root && root.hideFlags == HideFlags.HideAndDontSave &&
                pairs != null && pairs.Count > 0 && distant != null && driver && driver.distant != null &&
                distant.Length == driver.distant.Length &&
                distant.All(r => r && r.gameObject.hideFlags == HideFlags.HideAndDontSave);
            if (!sun || !sun.isActiveAndEnabled || sun.type != LightType.Directional ||
                !root || !root.activeInHierarchy || root.transform.localToWorldMatrix != Matrix4x4.identity ||
                gs == null || gs.Length == 0 || renderers == null || splits == null ||
                !driver || (!preview && root.scene != driver.gameObject.scene) ||
                !ValidRanges(driver, preview ? driver.distant : distant))
                return changes;

            try
            {
                var plan = new Planner(sun.transform.worldToLocalMatrix, driver.details, gs);
                plan.Install(changes, root, pairs, driver, distant);
                // Use the pre-install inventory so the new shadow children remain intact.
                foreach (var r in renderers.Concat(splits))
                {
                    if (!r || r.shadowCastingMode != ShadowCastingMode.On || !r.sharedMaterial ||
                        !r.sharedMaterial.shader || !r.sharedMaterial.shader.name.StartsWith("Nightjar/"))
                        continue;
                    var bounds = r.bounds;
                    if (bounds.max.y < -.1f || bounds.size.sqrMagnitude < 2.25f ||
                        (r.sharedMaterial.name == "Sedge and alder" && bounds.max.y < 1.1f))
                        changes.MuteSource(r, pairs);
                }
                return changes;
            }
            catch
            {
                changes.Dispose();
                throw;
            }
        }

        private static bool ValidRanges(KeelDistance driver, Renderer[] distant)
        {
            var starts = driver.starts;
            var details = driver.details;
            if (distant == null || distant.Length == 0 || starts == null || details == null ||
                starts.Length != distant.Length + 1 || starts[0] != 0 ||
                starts[distant.Length] != details.Length)
                return false;

            var seen = new HashSet<Renderer>();
            for (int i = 0; i < distant.Length; i++)
                if (starts[i] >= starts[i + 1]) return false;
            foreach (var r in details.Concat(distant))
                if (!r || !r.gameObject.activeInHierarchy || r.gameObject.scene != driver.gameObject.scene ||
                    !seen.Add(r)) return false;
            return true;
        }

        private void Mute(Renderer r)
        {
            if (!r || r.shadowCastingMode != ShadowCastingMode.On) return;
            muted.Add(r);
            r.shadowCastingMode = ShadowCastingMode.Off;
        }

        private void MuteSource(MeshRenderer r, Dictionary<MeshRenderer, MeshRenderer> pairs)
        {
            Mute(r);
            // The benchmark simulates static batching with a second renderer.
            if (pairs != null && pairs.TryGetValue(r, out var batch)) Mute(batch);
        }

        private void CopyCaster(MeshRenderer source, GameObject root)
        {
            var child = new GameObject("Sun " + source.name);
            copies.Add(child);
            if (root.hideFlags == HideFlags.HideAndDontSave) child.hideFlags = HideFlags.HideAndDontSave;
            child.layer = source.gameObject.layer;
            var t = source.transform;
            child.transform.SetParent(root.transform, false);
            child.transform.SetPositionAndRotation(t.position, t.rotation);
            child.transform.localScale = t.lossyScale;
            child.AddComponent<MeshFilter>().sharedMesh = Geometry(source);
            var copy = child.AddComponent<MeshRenderer>();
            copy.sharedMaterial = source.sharedMaterial;
            copy.renderingLayerMask = source.renderingLayerMask;
            copy.shadowCastingMode = ShadowCastingMode.ShadowsOnly;
            copy.lightProbeUsage = LightProbeUsage.Off;
            copy.reflectionProbeUsage = ReflectionProbeUsage.Off;
            copy.receiveShadows = false;
        }

        public void Dispose()
        {
            foreach (var r in muted)
                if (r) r.shadowCastingMode = ShadowCastingMode.On;
            muted.Clear();
            foreach (var child in copies)
                if (child) UnityEngine.Object.DestroyImmediate(child);
            copies.Clear();
        }

        private static Mesh Geometry(MeshRenderer r) => r.GetComponent<MeshFilter>().sharedMesh;
        private static int Faces(IEnumerable<MeshRenderer> tier) =>
            tier.Sum(r => (int)(Geometry(r).GetIndexCount(0) / 3));

        // Keep scratch storage out of the rollback handle.
        private sealed class Planner
        {
            private readonly Matrix4x4 toSun;
            private readonly HashSet<Renderer> zones;
            private readonly Dictionary<Renderer, LODGroup> owner = new Dictionary<Renderer, LODGroup>();
            private readonly Dictionary<LODGroup, MeshRenderer[][]> groups = new Dictionary<LODGroup, MeshRenderer[][]>();
            private readonly HashSet<LODGroup> invalid = new HashSet<LODGroup>();
            private readonly Dictionary<Shader, bool> yardPass = new Dictionary<Shader, bool>();

            public Planner(Matrix4x4 toSun, Renderer[] details, LODGroup[] gs)
            {
                this.toSun = toSun;
                zones = new HashSet<Renderer>(details);
                foreach (var g in gs)
                {
                    if (!g) continue;
                    var levels = g.GetLODs();
                    if (!g.enabled || !g.gameObject.activeInHierarchy || levels.Length < 2 ||
                        g.fadeMode != LODFadeMode.None ||
                        levels.Last().screenRelativeTransitionHeight != 0) invalid.Add(g);
                    foreach (var level in levels)
                    {
                        if (level.renderers.Length == 0) invalid.Add(g);
                        foreach (var r in level.renderers)
                        {
                            if (!r || !(r is MeshRenderer))
                            {
                                invalid.Add(g);
                                continue;
                            }
                            if (owner.TryGetValue(r, out var other))
                            {
                                invalid.Add(other);
                                invalid.Add(g);
                            }
                            owner[r] = g;
                        }
                    }
                    groups[g] = levels.Select(l => l.renderers.OfType<MeshRenderer>().ToArray()).ToArray();
                }
            }

            private bool Supported(MeshRenderer r)
            {
                // Arrival may already have selected the distant representation.
                if (!r || (!r.enabled && !zones.Contains(r)) || !r.gameObject.activeInHierarchy ||
                    r.isPartOfStaticBatch || r.additionalVertexStreams || r.HasPropertyBlock() ||
                    r.shadowCastingMode != ShadowCastingMode.On || r.sharedMaterials.Length != 1 ||
                    !r.sharedMaterial || r.sharedMaterial.renderQueue != 2000 ||
                    !r.TryGetComponent(out MeshFilter f) || !f.sharedMesh || !f.sharedMesh.isReadable ||
                    f.sharedMesh.subMeshCount != 1 || f.sharedMesh.GetTopology(0) != MeshTopology.Triangles ||
                    f.sharedMesh.GetIndexCount(0) == 0) return false;

                var mat = r.sharedMaterial;
                if (!mat.shader || (mat.HasProperty("_Vehicle") && mat.GetFloat("_Vehicle") > .5f)) return false;
                if (!yardPass.TryGetValue(mat.shader, out bool ok))
                {
                    var path = AssetDatabase.GetAssetPath(mat.shader);
                    ok = mat.shader.name.StartsWith("Nightjar/") && File.Exists(path) &&
                        File.ReadAllText(path).Contains("UsePass \"Hidden/Nightjar/Yard Depth/SHADOWCASTER\"");
                    yardPass.Add(mat.shader, ok);
                }
                var t = r.transform;
                if (!ok || Matrix4x4.TRS(t.position, t.rotation, t.lossyScale) != t.localToWorldMatrix)
                    return false;
                return zones.Contains(r) || !r.GetComponentsInParent<Component>(true)
                    .Any(c => c is Animator || c is Animation || c is MonoBehaviour);
            }

            public void Install(KeelShadows changes, GameObject root, Dictionary<MeshRenderer, MeshRenderer> pairs,
                KeelDistance driver, Renderer[] distant)
            {
                for (int i = 0; i < distant.Length; i++)
                {
                    if (distant[i].shadowCastingMode != ShadowCastingMode.On) continue;
                    int start = driver.starts[i];
                    var members = new MeshRenderer[driver.starts[i + 1] - start];
                    for (int j = 0; j < members.Length; j++)
                        members[j] = driver.details[start + j] as MeshRenderer;
                    Replace(members, distant[i], changes, root, pairs);
                }
                foreach (var entry in groups)
                {
                    if (invalid.Contains(entry.Key)) continue;
                    var members = entry.Value.SelectMany(t => t).ToArray();
                    if (!members.Any(r => zones.Contains(r))) Replace(members, null, changes, root, pairs);
                }
            }

            // Reject partial groups. An accepted range has one fixed shadow
            // representation independent of both Udon states and camera LOD.
            private void Replace(MeshRenderer[] members, Renderer district, KeelShadows changes,
                GameObject root, Dictionary<MeshRenderer, MeshRenderer> pairs)
            {
                if (members.Length == 0 || members.Any(r => !Supported(r))) return;
                var owned = new HashSet<MeshRenderer>(members);
                var visited = new HashSet<LODGroup>();
                var high = new List<MeshRenderer>();
                var chosen = new List<MeshRenderer>();
                foreach (var r in members)
                {
                    if (!owner.TryGetValue(r, out var g))
                    {
                        high.Add(r);
                        chosen.Add(r);
                        continue;
                    }
                    if (!visited.Add(g)) continue;
                    var tiers = groups[g];
                    if (invalid.Contains(g) || tiers.SelectMany(t => t).Any(a => !owned.Contains(a))) return;
                    high.AddRange(tiers[0]);
                    chosen.AddRange(Choose(tiers));
                }
                int before = Faces(high);
                if (before < 500 || Faces(chosen) > before * .87f) return;
                foreach (var r in members) changes.MuteSource(r, pairs);
                changes.Mute(district);
                foreach (var r in chosen) changes.CopyCaster(r, root);
            }

            private const int Side = 64;
            private readonly List<Vector3> vertices = new List<Vector3>();
            private readonly List<int> indices = new List<int>();
            private readonly float[] reference = new float[Side * Side];
            private readonly float[] candidate = new float[Side * Side];

            private MeshRenderer[] Choose(MeshRenderer[][] tiers)
            {
                var high = tiers[0];
                var bounds = high[0].bounds;
                foreach (var r in tiers.SelectMany(t => t)) bounds.Encapsulate(r.bounds);
                float span = Mathf.Max(.01f, bounds.size.magnitude);
                float tolerance = Mathf.Clamp(span * .025f, .3f, 2f);
                var project = Matrix4x4.Translate(new Vector3(31.5f, 31.5f, 0)) *
                    Matrix4x4.Scale(new Vector3(62 / span, 62 / span, 1)) *
                    Matrix4x4.Translate(-toSun.MultiplyPoint3x4(bounds.center)) * toSun;
                int cost = Faces(high);
                bool ready = false;
                for (int j = tiers.Length - 1; j > 0; j--)
                {
                    if (Faces(tiers[j]) >= cost * .8f) continue;
                    if (!ready) Project(high, project, reference);
                    ready = true;
                    Project(tiers[j], project, candidate);
                    int area = 0, hits = 0;
                    for (int k = 0; k < reference.Length; k++)
                    {
                        if (float.IsInfinity(reference[k]) && float.IsInfinity(candidate[k])) continue;
                        area++;
                        if (Math.Abs(reference[k] - candidate[k]) <= tolerance) hits++;
                    }
                    if (area < 24 ? hits > 0 : hits >= area * .4f) return tiers[j];
                }
                return high;
            }

            // The shared Yard Depth pass is two-sided. Compare the nearest
            // surface along each sun ray, including holes between surfaces.
            private void Project(MeshRenderer[] tier, Matrix4x4 project, float[] grid)
            {
                for (int i = 0; i < grid.Length; i++) grid[i] = float.PositiveInfinity;
                foreach (var r in tier)
                {
                    var mesh = Geometry(r);
                    var matrix = project * r.transform.localToWorldMatrix;
                    mesh.GetVertices(vertices);
                    mesh.GetTriangles(indices, 0);
                    for (int i = 0; i < vertices.Count; i++) vertices[i] = matrix.MultiplyPoint3x4(vertices[i]);
                    for (int i = 0; i < indices.Count; i += 3)
                        Rasterize(vertices[indices[i]], vertices[indices[i + 1]], vertices[indices[i + 2]], grid);
                }
            }

            private static void Rasterize(Vector3 a, Vector3 b, Vector3 c, float[] grid)
            {
                int x0 = Math.Max(0, Mathf.CeilToInt(Math.Min(a.x, Math.Min(b.x, c.x))));
                int x1 = Math.Min(Side - 1, Mathf.FloorToInt(Math.Max(a.x, Math.Max(b.x, c.x))));
                if (x0 > x1) return;
                int y0 = Math.Max(0, Mathf.CeilToInt(Math.Min(a.y, Math.Min(b.y, c.y))));
                int y1 = Math.Min(Side - 1, Mathf.FloorToInt(Math.Max(a.y, Math.Max(b.y, c.y))));
                if (y0 > y1) return;
                b -= a;
                c -= a;
                float det = b.x * c.y - b.y * c.x;
                if (Math.Abs(det) < 1e-8f) return;
                float inv = 1f / det;
                for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                {
                    float u = ((x - a.x) * c.y - (y - a.y) * c.x) * inv;
                    float v = ((y - a.y) * b.x - (x - a.x) * b.y) * inv;
                    if (u < 0 || v < 0 || u + v > 1) continue;
                    int slot = y * Side + x;
                    float z = a.z + u * b.z + v * c.z;
                    if (z < grid[slot]) grid[slot] = z;
                }
            }
        }
    }
}
