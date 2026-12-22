using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Nightjar
{
    // A single renderer can span over six kilometres of the hull. Use smaller
    // bounds in the export so the frustum test can reject off-camera sections.
    // Keep every face. Leave the scene file, collision and distance groups alone.
    public sealed class KeelBays : IProcessSceneWithReport
    {
        const int Limit = 6500;
        public int callbackOrder => -401;

        public void OnProcessScene(Scene scene, BuildReport report)
        {
            if (scene.path != "Assets/Scenes/Keelhouse.unity" ||
                (EditorApplication.isPlayingOrWillChangePlaymode && !BuildPipeline.isBuildingPlayer))
                return;

            var inputs = Candidates(scene);
            int changed = 0, parts = 0;
            foreach (var r in inputs)
            {
                var sections = Section(r.GetComponent<MeshFilter>().sharedMesh);
                if (sections.Count == 0) continue;
                Install(r, sections);
                changed++;
                parts += sections.Count;
            }
            Debug.Log($"Keelhouse separated {changed} large surfaces into {parts} render sections.");
        }

        internal static List<MeshRenderer> Candidates(Scene scene)
        {
            var roots = scene.GetRootGameObjects();
            var drivers = roots.SelectMany(g => g.GetComponentsInChildren<KeelDistance>(true)).ToArray();
            var result = new List<MeshRenderer>();
            if (drivers.Length != 1 || drivers[0].details == null || drivers[0].distant == null) return result;
            var owned = roots.SelectMany(g => g.GetComponentsInChildren<LODGroup>(true))
                .SelectMany(g => g.GetLODs()).SelectMany(l => l.renderers).ToHashSet();
            owned.UnionWith(drivers[0].details);
            owned.UnionWith(drivers[0].distant);
            var materials = new HashSet<string> { "Chalk", "Piers", "Raised coast", "Caissons",
                "Shell sands", "Promenade", "Bed channels", "Limestone" };
            foreach (var r in roots.SelectMany(g => g.GetComponentsInChildren<MeshRenderer>()))
            {
                if (!r.enabled || owned.Contains(r) || r.forceRenderingOff || !r.sharedMaterial ||
                    !materials.Contains(r.sharedMaterial.name) || r.sharedMaterial.renderQueue != 2000 ||
                    r.sharedMaterials.Length != 1 || r.HasPropertyBlock() || r.additionalVertexStreams ||
                    r.isPartOfStaticBatch || GameObjectUtility.GetStaticEditorFlags(r.gameObject) != 0 ||
                    r.lightmapIndex != -1 || r.lightProbeUsage != LightProbeUsage.Off ||
                    r.reflectionProbeUsage != ReflectionProbeUsage.Off || r.bounds.size.magnitude < 150f ||
                    r.transform.localToWorldMatrix != Matrix4x4.identity ||
                    r.GetComponentsInParent<MonoBehaviour>(true).Length != 0 ||
                    r.GetComponentInParent<Animator>() || r.GetComponentInParent<Animation>() ||
                    !r.TryGetComponent(out MeshFilter filter)) continue;
                var m = filter.sharedMesh;
                if (!m || !m.isReadable || m.subMeshCount != 1 || m.vertexBufferCount != 1 ||
                    m.GetTopology(0) != MeshTopology.Triangles || m.GetIndexCount(0) <= Limit * 3 ||
                    m.vertexCount < 2500 || m.blendShapeCount != 0 ||
                    !AssetDatabase.GetAssetPath(m).StartsWith("Assets/Nightjar/Keelhouse/")) continue;
                result.Add(r);
            }
            return result;
        }

        // The original MeshCollider still points at the unsplit mesh.
        internal static void Install(MeshRenderer r, List<Mesh> sections)
        {
            for (int i = 1; i < sections.Count; i++)
            {
                var part = sections[i];
                var go = new GameObject(part.name) { layer = r.gameObject.layer };
                go.transform.SetParent(r.transform, false);
                Attach(go, r, part);
            }
            r.GetComponent<MeshFilter>().sharedMesh = sections[0];
            r.localBounds = sections[0].bounds;
        }

        static MeshRenderer Attach(GameObject go, MeshRenderer r, Mesh part)
        {
            go.AddComponent<MeshFilter>().sharedMesh = part;
            var copy = go.AddComponent<MeshRenderer>();
            copy.sharedMaterial = r.sharedMaterial;
            copy.shadowCastingMode = r.shadowCastingMode;
            copy.receiveShadows = r.receiveShadows;
            copy.lightProbeUsage = r.lightProbeUsage;
            copy.reflectionProbeUsage = r.reflectionProbeUsage;
            copy.motionVectorGenerationMode = r.motionVectorGenerationMode;
            copy.allowOcclusionWhenDynamic = r.allowOcclusionWhenDynamic;
            copy.renderingLayerMask = r.renderingLayerMask;
            copy.sortingLayerID = r.sortingLayerID;
            copy.sortingOrder = r.sortingOrder;
            copy.localBounds = part.bounds;
            copy.enabled = r.enabled;
            return copy;
        }

        // These two wide surfaces already have distance owners after KeelAspect.
        // Split only the original tier. The shelf district has room for one more
        // renderer. Its shorter side sets the width of the square western panel.
        // The return action is used only by the editor preview.
        internal static Action DivideShore(KeelDistance driver, GameObject root, Scene scene)
        {
            var restore = new Stack<Action>();
            void UndoPreview()
            {
                while (restore.Count > 0) restore.Pop()();
            }
            try
            {
                var all = scene.GetRootGameObjects()
                    .SelectMany(g => g.GetComponentsInChildren<LODGroup>(true))
                    .Concat(root.GetComponentsInChildren<LODGroup>(true))
                    .Distinct().Where(g => g.enabled && g.gameObject.activeInHierarchy);
                foreach (var g in all.ToArray())
                {
                    var levels = g.GetLODs();
                    if (levels.Length == 0 || levels[0].renderers.Length != 1 ||
                        !(levels[0].renderers[0] is MeshRenderer r) || !r) continue;
                    bool shelf = r.name == "Fen Intertidal shelf";
                    if (!shelf && r.name != "10 Pearl arcade") continue;
                    if (r.transform.localToWorldMatrix != Matrix4x4.identity ||
                        root.transform.localToWorldMatrix != Matrix4x4.identity ||
                        !r.TryGetComponent(out MeshFilter filter) || r.isPartOfStaticBatch ||
                        r.sharedMaterials.Length != 1 || r.additionalVertexStreams ||
                        r.HasPropertyBlock() || r.lightmapIndex >= 0 ||
                        r.GetComponentInParent<Animator>() || r.GetComponentInParent<Animation>()) continue;
                    var mesh = filter.sharedMesh;
                    if (!mesh || !mesh.isReadable || mesh.vertexBufferCount != 1 ||
                        mesh.subMeshCount != 1 || mesh.GetTopology(0) != MeshTopology.Triangles ||
                        mesh.GetIndexCount(0) != (shelf ? 118400 : 57507) * 3 ||
                        r.sharedMaterial.shader.name != (shelf ? "Nightjar/Red Fen" : "Nightjar/White Forest")) continue;

                    var original = driver.details;
                    var offsets = driver.starts;
                    int index = Array.IndexOf(original, r);
                    if (shelf != (index >= 0)) continue;
                    int district = index < 0 ? -1 : Array.FindIndex(offsets, start => start > index) - 1;
                    if (shelf && (district < 0 || offsets[district + 1] - offsets[district] >= 48 ||
                        Array.LastIndexOf(original, r) != index)) continue;
                    var pieces = Partition(mesh, 18000, 95f, shelf, 2f);
                    restore.Push(() => { foreach (var part in pieces) UnityEngine.Object.DestroyImmediate(part); });
                    if (pieces.Count != (shelf ? 2 : 4) ||
                        pieces.Sum(p => (long)p.GetIndexCount(0)) != mesh.GetIndexCount(0))
                        throw new BuildFailedException("Unexpected shore partition for " + r.name);
                    var bounds = r.localBounds;
                    var center = g.localReferencePoint;
                    var size = g.size;
                    var members = new Renderer[pieces.Count];
                    members[0] = r;
                    for (int i = 1; i < pieces.Count; ++i)
                    {
                        var part = pieces[i];
                        var go = new GameObject(part.name) { layer = r.gameObject.layer, hideFlags = root.hideFlags };
                        go.transform.SetParent(root.transform, false);
                        restore.Push(() => UnityEngine.Object.DestroyImmediate(go));
                        members[i] = Attach(go, r, part);
                    }
                    restore.Push(() =>
                    {
                        filter.sharedMesh = mesh;
                        r.localBounds = bounds;
                        g.SetLODs(levels);
                        g.localReferencePoint = center;
                        g.size = size;
                    });
                    filter.sharedMesh = pieces[0];
                    r.localBounds = pieces[0].bounds;
                    var changed = (LOD[])levels.Clone();
                    changed[0].renderers = members;
                    g.SetLODs(changed);
                    g.localReferencePoint = center;
                    g.size = size;
                    if (!shelf) continue;
                    restore.Push(() => { driver.details = original; driver.starts = offsets; });
                    var updated = original.ToList();
                    updated.Insert(index + 1, members[1]);
                    driver.details = updated.ToArray();
                    driver.starts = offsets.Select((value, j) => j > district ? value + 1 : value).ToArray();
                }
                return UndoPreview;
            }
            catch { UndoPreview(); throw; }
        }

        // Split along the widest spread of triangle centers. Keep source triangle
        // order in each part, including across seams with duplicated vertices.
        internal static List<Mesh> Section(Mesh m)
            => Partition(m, Limit, 180f, false, 0f);

        static List<Mesh> Partition(Mesh m, int limit, float minSpan, bool squarePanel, float padding)
        {
            var v = m.vertices;
            var tri = m.triangles;
            var count = tri.Length / 3;
            var centers = new Vector3[count];
            for (int i = 0; i < count; i++)
                centers[i] = (v[tri[i*3]] + v[tri[i*3+1]] + v[tri[i*3+2]]) / 3f;
            var groups = new List<int[]>();
            void Split(int[] ids)
            {
                var box = new Bounds(centers[ids[0]], Vector3.zero);
                foreach (int id in ids) box.Encapsulate(centers[id]);
                var span = box.size;
                int axis = span.z > span.x ? 2 : 0;
                if (span.y > span[axis]) axis = 1;
                if (ids.Length <= limit || span[axis] < minSpan || squarePanel && ids.Length < count)
                {
                    groups.Add(ids);
                    return;
                }
                var cuts = ids.Select(i => centers[i][axis]).ToArray();
                Array.Sort(cuts);
                float cut = squarePanel ? box.min.x + Mathf.Max(span.y, span.z) : cuts[cuts.Length / 2];
                var left = new List<int>();
                var right = new List<int>();
                foreach (int id in ids)
                    (centers[id][axis] < cut ? left : right).Add(id);
                if (Math.Min(left.Count, right.Count) < ids.Length / 8)
                {
                    groups.Add(ids);
                    return;
                }
                Split(left.ToArray());
                Split(right.ToArray());
            }
            Split(Enumerable.Range(0, count).ToArray());
            var result = new List<Mesh>();
            if (groups.Count < 2) return result;
            var desc = m.GetVertexAttributes();
            int stride = m.GetVertexBufferStride(0);
            byte[] src = new byte[v.Length * stride];
            using (var data = Mesh.AcquireReadOnlyMeshData(m))
                data[0].GetVertexData<byte>(0).CopyTo(src);

            var lookup = new int[v.Length];
            foreach (var ids in groups)
            {
                int n = 0;
                Array.Clear(lookup, 0, lookup.Length);
                foreach (var id in ids)
                    for (int k = id*3; k < id*3+3; k++) lookup[tri[k]] = 1;
                for (int i = 0; i < lookup.Length; i++) if (lookup[i] != 0) lookup[i] = ++n;
                byte[] raw = new byte[stride * n];
                for (int i = 0; i < lookup.Length; i++)
                    if (lookup[i] != 0) Buffer.BlockCopy(src, i*stride, raw, (lookup[i]-1)*stride, stride);
                var ix = new int[ids.Length * 3];
                int index = 0;
                foreach (var id in ids)
                    for (int k = id*3; k < id*3+3; k++) ix[index++] = lookup[tri[k]]-1;
                var part = new Mesh { name = m.name + " " + (result.Count+1), indexFormat =
                    n >= 65535 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16 };
                part.SetVertexBufferParams(n, desc);
                part.SetVertexBufferData(raw, 0, 0, raw.Length);
                part.SetTriangles(ix, 0, false);
                var bounds = new Bounds(v[tri[ids[0]*3]],Vector3.zero);
                foreach (int id in ids)
                    for (int k = id*3; k < id*3+3; k++) bounds.Encapsulate(v[tri[k]]);
                if (padding > 0) bounds.Expand(padding);
                var sub = part.GetSubMesh(0);
                sub.bounds = bounds;
                sub.firstVertex = 0;
                sub.vertexCount = n;
                part.SetSubMesh(0, sub, MeshUpdateFlags.DontRecalculateBounds);
                part.bounds = bounds;
                part.UploadMeshData(false);
                result.Add(part);
            }
            return result;
        }
    }
}
