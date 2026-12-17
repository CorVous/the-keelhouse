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
            }
            r.GetComponent<MeshFilter>().sharedMesh = sections[0];
            r.localBounds = sections[0].bounds;
        }

        // Split along the widest spread of triangle centers. Keep source triangle
        // order in each part, including across seams with duplicated vertices.
        internal static List<Mesh> Section(Mesh m)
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
                if (ids.Length <= Limit || span[axis] < 180f)
                {
                    groups.Add(ids);
                    return;
                }
                var cuts = ids.Select(i => centers[i][axis]).ToArray();
                Array.Sort(cuts);
                float cut = cuts[cuts.Length / 2];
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
