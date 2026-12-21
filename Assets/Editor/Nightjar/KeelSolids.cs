using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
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
        readonly HashSet<Mesh> twoSided = new HashSet<Mesh>();
        readonly Dictionary<MeshFilter, Mesh> coveredOriginals = new Dictionary<MeshFilter, Mesh>();
        readonly Dictionary<Mesh, Mesh> coveredOnly = new Dictionary<Mesh, Mesh>();
        readonly HashSet<Mesh> animated = new HashSet<Mesh>();
        readonly List<Vector4> flags = new List<Vector4>();
        readonly Dictionary<Material, Material> materials = new Dictionary<Material, Material>();
        int trimmed, covered;

        // These opaque shaders leave positions alone and draw both sides.
        // They can lose an enclosed cap but must never inherit the solid material.
        static readonly HashSet<string> Rigid = new HashSet<string>
        {
            "Nightjar/Galleries", "Nightjar/Undercurrent", "Nightjar/Borrowed daylight",
            "Nightjar/Shellworks", "Nightjar/Shell passage", "Nightjar/Bank nacre",
            "Nightjar/Swifts", "Nightjar/Spindle", "Nightjar/First light",
            "Nightjar/Witness", "Nightjar/Almanac", "Nightjar/Mulberry",
            "Nightjar/Walking Wood", "Nightjar/Saltern", "Nightjar/Shipwright",
            "Nightjar/Fleece", "Nightjar/Chandler", "Nightjar/Low market",
            "Nightjar/Pageant", "Nightjar/Undertone"
        };

        bool CanTrim(Material mat, Mesh m)
        {
            string shader=mat.shader.name;
            if (Rigid.Contains(shader)) return true;
            if (shader=="Nightjar/Ropewalk")return Mathf.Abs(mat.GetVector("_Grade").w-5)>.1f;
            if (shader=="Nightjar/Cloth district")
            {
                // Type four is an open net. Never use it as an occluder.
                if(mat.GetFloat("_Return")>.5f)return Mathf.Abs(mat.GetFloat("_Return")-5)>.5f;
                m.GetUVs(3,flags);
                return !flags.Any(f=>Mathf.Abs(f.w-4)<=.5f);
            }
            if (shader!="Nightjar/Last Mat" && shader!="Nightjar/Egg Sieve" &&
                shader!="Nightjar/Second Wash" && shader!="Nightjar/First Soil") return false;
            if (animated.Contains(m)) return false;
            // TEXCOORD3.w identifies wind-driven pieces. A mesh may contain
            // both rigid metalwork and flexible reeds. Leave those intact.
            m.GetUVs(3,flags);
            int code=shader=="Nightjar/First Soil"?4:9;
            for(int j=0;j<flags.Count;j++)
                if (Math.Abs(flags[j].w-code)<.11f) { animated.Add(m); return false; }
            return true;
        }

        // The coverage proof is local to one actual mesh. Never assume that
        // today's neighbouring renderer, lod or moving object will be present.
        // A different vertex position or triangle order invalidates the mask.
        sealed class Masks
        {
            internal readonly KeelPanels panels;
            readonly HashSet<(int,int)> sizes = new HashSet<(int,int)>();
            readonly Dictionary<string,int[]> drops = new Dictionary<string,int[]>();
            internal bool Candidate(Mesh mesh) =>
                sizes.Contains((mesh.vertexCount,(int)mesh.GetIndexCount(0)));
            internal Masks()
            {
                panels=new KeelPanels(sizes);
                const string path = "Tools/SurfaceReview/Covered.indices.gz";
                using (var file = File.OpenRead(path))
                using (var zip = new GZipStream(file, CompressionMode.Decompress))
                using (var reader = new BinaryReader(zip))
                {
                    if (reader.ReadUInt32() != 0x31434a4e) throw new InvalidDataException(path);
                    int count = reader.ReadInt32();
                    if (count < 1 || count > 100000) throw new InvalidDataException(path);
                    for (int i=0; i<count; i++)
                    {
                        int n=reader.ReadInt32(), m=reader.ReadInt32(), k=reader.ReadInt32();
                        if (n<3 || m<6 || m%3!=0 || k<1 || k>=m/3 || k>1000000)
                            throw new InvalidDataException(path);
                        string key=Convert.ToBase64String(reader.ReadBytes(32));
                        int[] mask=new int[k];
                        for (int j=0; j<k; j++)
                        {
                            int face=reader.ReadInt32();
                            if (face<0 || face>=m/3 || (j>0 && face<=mask[j-1]))
                                throw new InvalidDataException(path);
                            mask[j]=face;
                        }
                        sizes.Add((n,m));
                        drops.Add(key,mask);
                    }
                    if (zip.ReadByte()!=-1) throw new InvalidDataException(path);
                }
            }

            internal int[] Remove(Mesh mesh,ref Vector3[] positions,int[] indices,SHA256 sha,out Mesh built,out int count)
            {
                built=null;count=0;
                if (!sizes.Contains((positions.Length,indices.Length)))return indices;
                string key=KeelDistant.GeometryHash(positions,indices,sha);
                if(!drops.TryGetValue(key,out var skip))skip=Array.Empty<int>();
                count=skip.Length;
                var clipped=panels.Fit(key,mesh,ref positions,indices,skip,out built);
                if(clipped!=null)return clipped;
                if(count==0)return indices;
                var result=new int[indices.Length-3*skip.Length];
                int at=0,head=0;
                foreach (int face in skip)
                {
                    int amount=3*face-head;
                    Array.Copy(indices,head,result,at,amount);
                    at+=amount;
                    head=3*face+3;
                }
                Array.Copy(indices,head,result,at,indices.Length-head);
                return result;
            }
        }

        internal static IDisposable Apply(IEnumerable<MeshRenderer> renderers)
        {
            var state = new KeelSolids();
            try
            {
                var masks=new Masks();
                using (var sha=SHA256.Create())
                    foreach (var r in renderers.Distinct()) state.Install(r,masks,sha);
                Debug.Log($"Keelhouse checked solids on {state.originals.Count} renderers and retained two-sided materials on {state.coveredOriginals.Count} cleaned filters. Removed {state.covered} fully covered triangles in {state.trimmed} mesh variants.");
                Debug.Log($"Keelhouse fitted {masks.panels.fitted} partial faces with {masks.panels.extra} additional triangles and {masks.panels.added} new vertices.");
                return state;
            }
            catch { state.Dispose(); throw; }
        }

        void Install(MeshRenderer r,Masks masks,SHA256 sha)
        {
            if (!r || r.forceRenderingOff || r.isPartOfStaticBatch || r.additionalVertexStreams ||
                r.transform.localToWorldMatrix.determinant <= 0 ||
                GameObjectUtility.AreStaticEditorFlagsSet(r.gameObject, StaticEditorFlags.BatchingStatic)) return;
            var mat = r.sharedMaterial;
            if (!mat || mat.renderQueue>2500 ||
                r.sharedMaterials.Length != 1 || r.HasPropertyBlock() ||
                !r.TryGetComponent(out MeshFilter filter)) return;
            var mesh = filter.sharedMesh;
            if (!mesh || !mesh.isReadable || mesh.subMeshCount != 1 ||
                mesh.GetTopology(0) != MeshTopology.Triangles || mesh.blendShapeCount != 0 ||
                mesh.vertexCount < 3 || mesh.vertexCount > 300000) return;
            if (!mat.HasProperty(Cull))
            {
                if (!masks.Candidate(mesh) || !CanTrim(mat,mesh)) return;
                if (!coveredOnly.TryGetValue(mesh,out var clean))
                {
                    var raw=mesh.triangles;
                    var points=mesh.vertices;
                    var keep=masks.Remove(mesh,ref points,raw,sha,out var fitted,out int count);
                    if (raw!=keep)
                    {
                        clean=fitted?fitted:Object.Instantiate(mesh);
                        coveredOnly.Add(mesh,clean);
                        clean.SetIndices(keep,MeshTopology.Triangles,0,false);
                        trimmed++;
                        covered+=count;
                    }
                    else coveredOnly.Add(mesh,null);
                }
                if (clean)
                {
                    coveredOriginals.Add(filter,mesh);
                    filter.sharedMesh=clean;
                }
                return;
            }
            if (mat.GetFloat(Cull) != 0) return;
            if (!packed.TryGetValue(mesh, out var result))
            {
                var positions=mesh.vertices;
                var source=mesh.triangles;
                var visible=masks.Remove(mesh,ref positions,source,sha,out var fitted,out int count);
                int[] indices;
                try {indices = DeckSkins(fitted ? fitted : mesh,positions,visible) ?? (positions.Length<256 ? null : Exterior(positions,visible));}
                catch { if(fitted) Object.DestroyImmediate(fitted); throw; }
                if (source!=visible)
                {
                    trimmed++;
                    covered+=count;
                    // Opened components keep both sides, even if the remaining
                    // mesh no longer qualifies for the normal solids pass.
                    if (indices==null)
                    {
                        indices=visible;
                        twoSided.Add(mesh);
                    }
                }
                if (indices != null)
                {
                    result = fitted?fitted:Object.Instantiate(mesh);
                    packed.Add(mesh, result);
                    result.SetIndices(indices, MeshTopology.Triangles, 0, false);
                }
                else packed.Add(mesh, null);
            }
            if (!result) return;
            if (twoSided.Contains(mesh))
            {
                coveredOriginals.Add(filter,mesh);
                filter.sharedMesh=result;
                return;
            }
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
            foreach (var t in coveredOriginals)
                if(t.Key)t.Key.sharedMesh=t.Value;
            foreach (var m in coveredOnly.Values) if(m) Object.DestroyImmediate(m);
            foreach (var t in originals)
            {
                if (t.filter) t.filter.sharedMesh = t.mesh;
                if (t.renderer) t.renderer.sharedMaterial = t.material;
            }
            foreach (var m in packed.Values) if (m) Object.DestroyImmediate(m);
            foreach (var m in materials.Values) Object.DestroyImmediate(m);
        }

        // Some distant walkways flatten the soffit onto the plank tops.
        // Give the two finishes their own viewing sides, leaving every other
        // face visible from both sides as with the incoming Cull Off material.
        static int[] DeckSkins(Mesh mesh, Vector3[] points, int[] faces)
        {
            if (!mesh.name.StartsWith("Quarter ", StringComparison.Ordinal) ||
                !mesh.HasVertexAttribute(UnityEngine.Rendering.VertexAttribute.TexCoord3)) return null;
            var uv = new List<Vector4>();
            mesh.GetUVs(3, uv);
            if (uv.Count != points.Length || !uv.Any(x => x.w == 42)) return null;
            Vector3 P(int i) => points[faces[i]];
            bool Panel(int j, float kind, float side)
            {
                if (faces[j] != faces[j + 3] || faces[j + 2] != faces[j + 4]) return false;
                for (int k = j; k < j + 6; k++)
                    if (uv[faces[k]].w != kind || P(k).y != P(j).y) return false;
                return Vector3.Cross(P(j+1)-P(j), P(j+2)-P(j)).y * side > .0001f &&
                       Vector3.Cross(P(j+2)-P(j), P(j+5)-P(j)).y * side > .0001f;
            }
            List<int> result = null;
            int head = 0;
            void Both(int end)
            {
                for (; head < end; head += 3)
                {
                    result.Add(faces[head]); result.Add(faces[head+1]); result.Add(faces[head+2]);
                    result.Add(faces[head]); result.Add(faces[head+2]); result.Add(faces[head+1]);
                }
            }
            for (int j = 0; j + 12 <= faces.Length; j += 3)
            {
                // Exact vertex equality and positive areas across both diagonals
                // establish the same convex quad, even with opposite triangle cuts.
                if (uv[faces[j+6]].w != 42 || !Panel(j, 0, -1) || !Panel(j+6, 42, 1) ||
                    !P(j).Equals(P(j+7)) || !P(j+1).Equals(P(j+6)) ||
                    !P(j+2).Equals(P(j+11)) || !P(j+5).Equals(P(j+8))) continue;
                if (result == null) result = new List<int>(faces.Length * 2);
                Both(j);
                for (; head < j + 12; head++) result.Add(faces[head]);
                j += 9;
            }
            if (result == null) return null;
            Both(faces.Length);
            return result.ToArray();
        }

        static int[] Exterior(Vector3[] vertices,int[] indices)
        {
            // Relate split vertices by exact position only for the topology test.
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
