using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.Rendering;

namespace Nightjar
{
    // Editor only. The build keeps the new meshes. Editor comparisons dispose the
    // returned scope to restore shared filters, including disabled arrival proxies.
    internal sealed class KeelDistant : IDisposable
    {
        // Keep entire detached spans that the coarse pass removed. Generated
        // from the Seventh baseline by Tools/SurfaceReview/restore.py.
        const string TablePath = "Tools/SurfaceReview/Connected.indices.gz";
        readonly Dictionary<MeshFilter, Mesh> originals = new Dictionary<MeshFilter, Mesh>();
        readonly List<Mesh> temporary = new List<Mesh>();

        public static IDisposable Apply(LODGroup[] gs, Renderer[] distant)
        {
            var scope = new KeelDistant();
            try
            {
                scope.Install(gs, distant);
                scope.FitWallDrains(gs);
                return scope;
            }
            catch
            {
                scope.Dispose();
                throw;
            }
        }

        public void Dispose()
        {
            foreach (var pair in originals)
                if (pair.Key) pair.Key.sharedMesh = pair.Value;
            originals.Clear();
            foreach (var mesh in temporary)
                if (mesh) UnityEngine.Object.DestroyImmediate(mesh);
            temporary.Clear();
        }

        void Install(LODGroup[] gs, Renderer[] distant)
        {
            if (!BitConverter.IsLittleEndian) throw new PlatformNotSupportedException(TablePath);
            var targets = new HashSet<Renderer>(distant);
            var near = new HashSet<Renderer>();
            foreach (var group in gs)
            {
                if (!group) continue;
                var levels = group.GetLODs();
                if (levels.Length == 0) continue;
                near.UnionWith(levels[0].renderers);
                // Identical geometry can appear at different entry distances.
                // Keep the survey's 50 m limit for each LOD instance.
                var scale = group.transform.lossyScale;
                float size = group.size * Mathf.Max(Mathf.Abs(scale.x), Mathf.Max(Mathf.Abs(scale.y), Mathf.Abs(scale.z)));
                var center = group.transform.TransformPoint(group.localReferencePoint);
                for (int i = 1; i < levels.Length; i++)
                {
                    float distance = size / levels[i - 1].screenRelativeTransitionHeight;
                    foreach (var r in levels[i].renderers)
                    {
                        if (!r) continue;
                        var bounds = r.bounds;
                        float entry = distance - Vector3.Distance(bounds.center, center) - bounds.extents.magnitude;
                        if (entry >= 50f) targets.Add(r);
                        else near.Add(r);
                    }
                }
            }
            // Never modify a filter also used for the close view.
            targets.ExceptWith(near);
            var filters = new List<MeshFilter>();
            foreach (var r in targets.OfType<MeshRenderer>())
            {
                if (!r || r.isPartOfStaticBatch || r.additionalVertexStreams ||
                    !r.TryGetComponent(out MeshFilter f)) continue;
                var mesh = f.sharedMesh;
                if (!mesh || !mesh.isReadable || mesh.subMeshCount != 1 ||
                    mesh.GetTopology(0) != MeshTopology.Triangles || mesh.blendShapeCount != 0 ||
                    mesh.HasVertexAttribute(VertexAttribute.BlendWeight) ||
                    mesh.HasVertexAttribute(VertexAttribute.BlendIndices)) continue;
                filters.Add(f);
            }

            // Index the candidates by size. Hash each matching shared mesh once,
            // retaining separate vertex streams for sources with identical geometry.
            var batches = filters.GroupBy(f => f.sharedMesh)
                .ToLookup(b => (b.Key.vertexCount, (int)b.Key.GetIndexCount(0)));
            var hashes = new Dictionary<Mesh, string>();
            long before = 0, after = 0;
            using (var sha = SHA256.Create())
            using (var file = File.OpenRead(TablePath))
            using (var gzip = new GZipStream(file, CompressionMode.Decompress))
            using (var input = new BinaryReader(gzip))
            {
                if (input.ReadUInt32() != 0x31444A4E) throw new InvalidDataException("Expected NJD1");
                int records = input.ReadInt32();
                if (records <= 0) throw new InvalidDataException(TablePath);
                for (int i = 0; i < records; i++)
                {
                    int vertices = input.ReadInt32(), count = input.ReadInt32(), reduced = input.ReadInt32();
                    if (vertices <= 0 || reduced <= 0 || reduced > count || reduced % 3 != 0 || count % 3 != 0)
                        throw new InvalidDataException("Invalid index counts in " + TablePath);
                    string key = Convert.ToBase64String(input.ReadBytes(32));
                    int width = vertices <= 65535 ? 2 : 4;
                    int size = checked(reduced * width);
                    byte[] packed = input.ReadBytes(size);
                    if (packed.Length != size) throw new EndOfStreamException(TablePath);
                    foreach (var batch in batches[(vertices, count)])
                    {
                        var src = batch.Key;
                        if (!hashes.TryGetValue(src, out string hash))
                            hashes.Add(src, hash = GeometryHash(src, sha));
                        if (hash != key) continue;
                        var indices = new int[reduced];
                        if (width == 4) Buffer.BlockCopy(packed, 0, indices, 0, size);
                        else for (int j = 0; j < reduced; j++) indices[j] = BitConverter.ToUInt16(packed, 2 * j);
                        var replacement = Compact(src, indices);
                        foreach (var filter in batch)
                        {
                            originals.Add(filter, src);
                            filter.sharedMesh = replacement;
                        }
                        before += count / 3;
                        after += reduced / 3;
                    }
                }
                if (gzip.ReadByte() != -1) throw new InvalidDataException("Trailing data in " + TablePath);
            }
            // A whole shelf was disappearing within sight of the promenade.
            // Keep that final tier on the medium profile, including its holes.
            foreach (var group in gs)
            {
                if (!group || group.name != "Bloom White Forest shelves") continue;
                var levels = group.GetLODs();
                if (levels.Length != 3 || levels[1].renderers.Length != 1 || levels[2].renderers.Length != 1) continue;
                var from = levels[1].renderers[0];
                var to = levels[2].renderers[0];
                if (!from || !to || from.sharedMaterial != to.sharedMaterial ||
                    from.localToWorldMatrix != to.localToWorldMatrix ||
                    !from.TryGetComponent(out MeshFilter src) || !to.TryGetComponent(out MeshFilter dst) ||
                    !src.sharedMesh || !dst.sharedMesh || src.sharedMesh.GetIndexCount(0) > 15000) continue;
                if (!originals.ContainsKey(dst)) originals.Add(dst, dst.sharedMesh);
                dst.sharedMesh = src.sharedMesh;
            }
            Debug.Log($"Keelhouse distant detail: {temporary.Count} meshes, {originals.Count} filters, {before} to {after} triangles.");
        }

        // Keep the source collider. Only the build's long-view visual changes.
        void FitWallDrains(IEnumerable<LODGroup> groups)
        {
            foreach (var group in groups)
            {
                if (!group || group.lodCount != 2) continue;
                string label = group.name;
                if (!label.StartsWith("Rivetwork - Port ", StringComparison.Ordinal) &&
                    !label.StartsWith("Rivetwork - Starboard ", StringComparison.Ordinal)) continue;
                var levels = group.GetLODs();
                if (levels[0].renderers.Length != 1 || levels[1].renderers.Length != 1) continue;
                var near = levels[0].renderers[0];
                var far = levels[1].renderers[0];
                if (!near || !far || near.transform.localToWorldMatrix != far.transform.localToWorldMatrix ||
                    !near.TryGetComponent(out MeshFilter src) || !far.TryGetComponent(out MeshFilter dst) ||
                    !src.sharedMesh || !dst.sharedMesh || !src.sharedMesh.isReadable ||
                    src.sharedMesh.subMeshCount != 1) continue;
                var indices = DrainProfile(src.sharedMesh);
                if (indices == null || indices.Length == 0)
                {
                    Debug.LogWarning("Retaining authored drain profile on " + label + " after geometry change.");
                    continue;
                }
                if (!originals.ContainsKey(dst)) originals.Add(dst, dst.sharedMesh);
                var profile = Compact(src.sharedMesh, indices);
                profile.name = label + " rolled drain";
                dst.sharedMesh = profile;
            }
        }

        // Tools/Rivetwork/forge.py builds each drain as a backing box, rolled
        // tube, four edge channels, two inspection boxes and a series of shoes.
        // Use the same faces at distance so the backlit pipe stays rounded.
        // Counts below are in triangles. Reject a changed layout as a whole.
        static int[] DrainProfile(Mesh source)
        {
            var p = source.vertices;
            var t = source.triangles;
            var sourceNormals = source.normals;
            if (sourceNormals.Length != p.Length) return null;
            var selected = new List<int>();
            int count = t.Length / 3;
            int cursor = 0;
            void Take(int offset, int length)
            {
                int start = 3 * (cursor + offset);
                for (int i = 0; i < length * 3; ++i) selected.Add(t[start + i]);
            }
            while (cursor < count)
            {
                if (cursor + 264 > count) return null;
                int k = cursor * 3;
                float run = Vector3.Distance(p[t[k]], p[t[k + 1]]);
                float width = Vector3.Distance(p[t[k + 1]], p[t[k + 2]]);
                if (run < 26f || Mathf.Abs(width - 8.9f) > .005f) return null;
                int shoes = Mathf.Max(1, Mathf.RoundToInt((run - 10f) / 22f));
                Take(2, 2);  // exposed bed between the channels
                Take(8, 4);  // returns into the wall
                // The two sides of the ship wind the barrel in opposite directions.
                // Keep the half facing away from the back of the bed.
                if (Vector3.Dot(sourceNormals[t[k + 36]], sourceNormals[t[k]]) < 0f) Take(12, 10);
                else Take(22, 10);
                for (int edge = 48; edge < 96; edge += 12)
                {
                    Take(edge + 2, 2);
                    Take(edge + 8, 4);
                }
                for (int end = 96; end < 264; end += 84)
                {
                    Take(end, 24); // end housing and lid
                    // Omit the five small grille blades at distance.
                }
                cursor += 264;
                for (int shoe = 0; shoe < shoes; ++shoe)
                {
                    int span = 54 + (shoe % 3 == 1 ? 52 : 0);
                    if (cursor + span > count) return null;
                    Take(2, 2); // bed under the strap
                    Take(8, 4); // outside edges
                    Take(12, 10); // rolled strap
                    cursor += span;
                }
            }
            return selected.ToArray();
        }

        static string GeometryHash(Mesh source, SHA256 sha)
            => GeometryHash(source.vertices, source.triangles, sha);

        internal static string GeometryHash(Vector3[] positions, int[] indices, SHA256 sha)
        {
            // Survey.cs.txt writes float32 XYZ in vertex order, then int32 triangle
            // indices with the base vertex applied. The record header is excluded.
            var xyz = new float[positions.Length * 3];
            for (int i = 0; i < positions.Length; i++)
            {
                xyz[3 * i] = positions[i].x;
                xyz[3 * i + 1] = positions[i].y;
                xyz[3 * i + 2] = positions[i].z;
            }
            var bytes = new byte[4 * (xyz.Length + indices.Length)];
            Buffer.BlockCopy(xyz, 0, bytes, 0, 4 * xyz.Length);
            Buffer.BlockCopy(indices, 0, bytes, 4 * xyz.Length, 4 * indices.Length);
            return Convert.ToBase64String(sha.ComputeHash(bytes));
        }

        Mesh Compact(Mesh source, int[] indices)
        {
            var order = new int[source.vertexCount];
            var remap = new int[source.vertexCount];
            int count = 0;
            for (int i = 0; i < indices.Length; i++)
            {
                int v = indices[i];
                if ((uint)v >= (uint)remap.Length) throw new InvalidDataException(source.name);
                if (remap[v] == 0)
                {
                    order[count++] = v;
                    remap[v] = count;
                }
                indices[i] = remap[v] - 1;
            }

            var mesh = new Mesh();
            temporary.Add(mesh);
            mesh.name = source.name;
            mesh.indexFormat = count >= 65535 ? IndexFormat.UInt32 : IndexFormat.UInt16;
            mesh.SetVertexBufferParams(count, source.GetVertexAttributes());
            using (var data = Mesh.AcquireReadOnlyMeshData(source))
            {
                for (int stream = 0; stream < source.vertexBufferCount; stream++)
                {
                    int stride = source.GetVertexBufferStride(stream);
                    if (mesh.GetVertexBufferStride(stream) != stride)
                        throw new InvalidOperationException("Unexpected stride in " + source.name);
                    var raw = data[0].GetVertexData<byte>(stream).ToArray();
                    var dest = new byte[stride * count];
                    for (int i = 0; i < count; i++)
                        Buffer.BlockCopy(raw, order[i] * stride, dest, i * stride, stride);
                    mesh.SetVertexBufferData(dest, 0, 0, dest.Length, stream);
                }
            }
            mesh.SetIndices(indices, MeshTopology.Triangles, 0, false);
            var sub = mesh.GetSubMesh(0);
            sub.bounds = source.GetSubMesh(0).bounds;
            mesh.SetSubMesh(0, sub, MeshUpdateFlags.DontRecalculateBounds);
            mesh.bounds = source.bounds;
            return mesh;
        }
    }
}
