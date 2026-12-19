using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Nightjar
{
    // Pack the solid portions for back-face culling. Keep BOTH orientations of
    // every unverified triangle. Never rewrite source meshes, colliders or UVs.
    internal sealed class KeelSolids : IDisposable
    {
        const string Cull = "_KeelSolidCull";
        readonly List<(MeshRenderer renderer, MeshFilter filter, Mesh mesh, Material material)> originals =
            new List<(MeshRenderer, MeshFilter, Mesh, Material)>();
        readonly Dictionary<Mesh, Mesh> packed = new Dictionary<Mesh, Mesh>();
        readonly Dictionary<Material, Material> materials = new Dictionary<Material, Material>();

        internal static IDisposable Apply(IEnumerable<MeshRenderer> renderers)
        {
            var state = new KeelSolids();
            try
            {
                foreach (var r in renderers.Distinct()) state.Install(r);
                Debug.Log($"Keelhouse checked solids on {state.originals.Count} renderers.");
                return state;
            }
            catch { state.Dispose(); throw; }
        }

        void Install(MeshRenderer r)
        {
            if (!r || r.forceRenderingOff || r.isPartOfStaticBatch || r.additionalVertexStreams ||
                r.transform.localToWorldMatrix.determinant <= 0 ||
                GameObjectUtility.AreStaticEditorFlagsSet(r.gameObject, StaticEditorFlags.BatchingStatic)) return;
            var mat = r.sharedMaterial;
            if (!mat || !mat.HasProperty(Cull) || mat.GetFloat(Cull) != 0 ||
                r.sharedMaterials.Length != 1 || r.HasPropertyBlock() ||
                !r.TryGetComponent(out MeshFilter filter)) return;
            var mesh = filter.sharedMesh;
            if (!mesh || !mesh.isReadable || mesh.subMeshCount != 1 ||
                mesh.GetTopology(0) != MeshTopology.Triangles || mesh.blendShapeCount != 0 ||
                mesh.vertexCount < 256 || mesh.vertexCount > 300000) return;
            if (!packed.TryGetValue(mesh, out var result))
            {
                var indices = Exterior(mesh);
                if (indices != null)
                {
                    result = Object.Instantiate(mesh);
                    packed.Add(mesh, result);
                    result.SetIndices(indices, MeshTopology.Triangles, 0, false);
                }
                else packed.Add(mesh, null);
            }
            if (!result) return;
            if (!materials.TryGetValue(mat, out var copy))
            {
                copy = new Material(mat) { name = mat.name + " (checked faces)" };
                materials.Add(mat, copy);
                copy.SetFloat(Cull, (float)UnityEngine.Rendering.CullMode.Back);
            }
            originals.Add((r, filter, mesh, mat));
            filter.sharedMesh = result;
            r.sharedMaterial = copy;
        }

        public void Dispose()
        {
            foreach (var t in originals)
            {
                if (t.filter) t.filter.sharedMesh = t.mesh;
                if (t.renderer) t.renderer.sharedMaterial = t.material;
            }
            foreach (var m in packed.Values) if (m) Object.DestroyImmediate(m);
            foreach (var m in materials.Values) Object.DestroyImmediate(m);
        }

        static int[] Exterior(Mesh mesh)
        {
            // Relate split vertices by exact position only for the topology test.
            var vertices = mesh.vertices;
            var indices = mesh.triangles;
            var byPosition = new Dictionary<Vector3, int>(vertices.Length);
            var ids = new int[vertices.Length];
            var parent = new int[vertices.Length];
            for (int j = 0; j < vertices.Length; ++j)
            {
                if (!byPosition.TryGetValue(vertices[j], out int id))
                    byPosition.Add(vertices[j], id = j);
                ids[j] = id;
                parent[j] = j;
            }
            int Root(int a)
            {
                while (a != parent[a]) { parent[a] = parent[parent[a]]; a = parent[a]; }
                return a;
            }
            var edges = new Dictionary<(int, int), int>();
            void Edge(int a, int b)
            {
                a = ids[a];
                b = ids[b];
                if (a == b) return;
                int x = Root(a), y = Root(b);
                if (x != y) parent[x] = y;
                var key = a < b ? (a, b) : (b, a);
                edges.TryGetValue(key, out int n);
                edges[key] = n + (a < b ? 1 : 65536);
            }
            for (int j = 0; j < indices.Length; j += 3)
            {
                Edge(indices[j], indices[j + 1]);
                Edge(indices[j + 1], indices[j + 2]);
                Edge(indices[j + 2], indices[j]);
            }
            // One directed edge each way. Open or non-manifold components
            // stay two-sided. Use intrusive lists to avoid per-solid allocations.
            var bad = new bool[vertices.Length];
            var first = new int[vertices.Length];
            var next = new int[indices.Length / 3];
            var count = new int[vertices.Length];
            foreach (var e in edges)
                if (e.Value != 65537) bad[Root(e.Key.Item1)] = true;
            for (int j = 0; j < indices.Length; j += 3)
            {
                int k = Root(ids[indices[j]]);
                next[j / 3] = first[k];
                first[k] = j + 1;
                if (++count[k] > 96) bad[k] = true;
            }
            var sign = new int[vertices.Length];
            int solid = 0;
            for (int k = 0; k < first.Length; ++k)
            {
                if (count[k] < 4 || bad[k]) continue;
                int start = first[k] - 1;
                var origin = vertices[indices[start]];
                var center = Vector3.zero;
                for (int i = start; i >= 0; i = next[i / 3] - 1)
                    for (int j = i; j < i + 3; ++j) center += vertices[indices[j]] - origin;
                center /= 3 * count[k];

                // Prove convexity against every face plane. Require a thin axis
                // to avoid enclosing rooms and keep the sign stable at seams.
                int side = 0;
                float width = float.MaxValue;
                for (int i = start; i >= 0; i = next[i / 3] - 1)
                {
                    var a = vertices[indices[i]];
                    var n = Vector3.Cross(vertices[indices[i + 1]] - a, vertices[indices[i + 2]] - a);
                    float len = n.magnitude;
                    if (len < 1e-7f) { bad[k] = true; break; }
                    n /= len;
                    float depth = Vector3.Dot(n, a - origin - center);
                    if (Mathf.Abs(depth) < .00005f || side * depth < 0) { bad[k] = true; break; }
                    side = depth > 0 ? 1 : -1;
                    float span = 0;
                    for (int h = start; h >= 0 && !bad[k]; h = next[h / 3] - 1)
                    {
                        for (int j = h; j < h + 3; ++j)
                        {
                            float d = Vector3.Dot(n, vertices[indices[j]] - a) * side;
                            if (d > .0008f) { bad[k] = true; break; }
                            span = Mathf.Max(span, -d);
                        }
                    }
                    if (bad[k]) break;
                    width = Mathf.Min(width, span);
                }
                if (bad[k] || width >= 3.2f) continue;
                sign[k] = side;
                solid += count[k];
            }
            if (solid < indices.Length / 3 * .4f) return null;
            var output = new int[indices.Length * 2 - solid * 3];
            int offset = 0;
            for (int j = 0; j < indices.Length; j += 3)
            {
                int s = sign[Root(ids[indices[j]])];
                if (s >= 0)
                {
                    output[offset++] = indices[j];
                    output[offset++] = indices[j + 1];
                    output[offset++] = indices[j + 2];
                }
                if (s <= 0)
                {
                    output[offset++] = indices[j];
                    output[offset++] = indices[j + 2];
                    output[offset++] = indices[j + 1];
                }
            }
            return output;
        }
    }
}
