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

        public static IDisposable Apply(LODGroup[] gs, Renderer[] distant, KeelDistance driver)
        {
            var scope = new KeelDistant();
            try
            {
                scope.FitApproaches(gs);
                scope.FitHarbourProfiles(gs);
                scope.FitRafts(gs);
                scope.Install(gs, distant);
                scope.FitBanksAndBoards(gs);
                scope.FitCrossingAndForks(gs);
                scope.FitCanalDecks(gs);
                scope.FitMarketDetails(gs);
                scope.FitWallDrains(gs);
                scope.FitTuningBeds(gs);
                scope.FitBedDistrict(gs, distant, driver);
                return scope;
            }
            catch
            {
                scope.Dispose();
                throw;
            }
        }

        // Follow the construction of each object across the approach. Keep
        // complete connected timbers, rails and treads so their endpoints
        // never migrate as the observer moves. Only replace visual meshes.
        void FitApproaches(LODGroup[] groups)
        {
            var cache = new Dictionary<(Mesh, float), Mesh>();
            Mesh SelectMembers(Renderer r, float span, bool vehicle)
            {
                var src = r.GetComponent<MeshFilter>().sharedMesh;
                if (span == 0f) return src;
                if (vehicle && cache.TryGetValue((src, span), out var shared)) return shared;
                // Every car of a line uses the same gauge, independent of its
                // rotation on the track. Work in car coordinates for this case.
                var indices = LongMembers(src, vehicle ? Matrix4x4.identity : r.localToWorldMatrix, span);
                if (indices.Length == 0) return null;
                var part = Compact(src, indices);
                part.name = src.name + (vehicle && span >= .52f ? " outer frame" : " approach");
                if (vehicle) cache.Add((src, span), part);
                return part;
            }
            foreach (var g in groups)
            {
                if (!g || !g.enabled || g.lodCount < 2 || g.lodCount > 3 || g.fadeMode != LODFadeMode.None) continue;
                var levels = g.GetLODs();
                var near = levels[0].renderers;
                var mid = levels[1].renderers;
                if (near.Length == 0 || !near[0] || near.Length != mid.Length || !near[0].sharedMaterial) continue;
                string label = near[0].name, material = near[0].sharedMaterial.name;
                bool landing = levels.Length == 2 && KeelAspect.IsStationPart(label, " landing") && material == "Shell lime 0";
                bool roof = KeelAspect.IsStationPart(label, " canopy") && material == "Foundry bronze 0";
                bool car = levels.Length == 3 && label.StartsWith("Cabin ", StringComparison.Ordinal) && material == "Car enamel";
                bool chart = levels.Length == 3 && label.EndsWith(" chart", StringComparison.Ordinal) && material == "Foundry bronze 0";
                bool brake = levels.Length == 3 && label.StartsWith("Tally - tide brake ", StringComparison.Ordinal);
                bool bath = levels.Length == 3 && material == "Foundry bronze 0" && IsReturnWalk(near);
                if (!landing && !roof && !car && !chart && !brake && !bath) continue;
                if (levels.Last().renderers.Length != 1 || (!brake && !bath && near.Length != 1)) continue;
                var all = levels.SelectMany(l=>l.renderers).ToArray();
                if (all.Distinct().Count() != all.Length || all.Any(r => !(r is MeshRenderer m) || !m ||
                    m.additionalVertexStreams || r.isPartOfStaticBatch || r.sharedMaterials.Length != 1 ||
                    r.sharedMaterial != near[0].sharedMaterial || !r.TryGetComponent(out MeshFilter f) ||
                    !f.sharedMesh || !f.sharedMesh.isReadable || f.sharedMesh.subMeshCount != 1 ||
                    f.sharedMesh.GetTopology(0) != MeshTopology.Triangles || originals.ContainsKey(f))) continue;
                if (near.Where((r,j)=>r.localToWorldMatrix != mid[j].localToWorldMatrix).Any()) continue;
                if (roof && (near[0].GetComponent<MeshFilter>().sharedMesh.GetIndexCount(0) > 15000 ||
                    levels.Last().renderers[0].localToWorldMatrix != near[0].localToWorldMatrix)) continue;
                if (car && (!near[0].GetComponent<MeshFilter>().sharedMesh.name.EndsWith(" observation car", StringComparison.Ordinal)
                    || levels[2].renderers[0].localToWorldMatrix != near[0].localToWorldMatrix)) continue;
                var replacements = new Mesh[near.Length];
                for (int j=0; j<near.Length; j++)
                {
                    // Carry the complete station portals and the bath's stair
                    // flights. The old roof omitted ribs over the platform.
                    bool flight = near[j].name == "Thirty treads" || near[j].name == "Bath steps";
                    // The window surround and the hanger disappear together
                    // when the car loses everything shorter than half a metre.
                    float span = landing || roof || flight ? 0f : car ? .22f : chart ? .42f : brake ? .25f :
                        near[j].name.EndsWith("pilings", StringComparison.Ordinal) ? .58f : .40f;
                    replacements[j] = SelectMembers(near[j], span, car);
                }
                if (replacements.Any(m=>!m)) continue;
                var frame = car ? SelectMembers(near[0], .52f, true) : null;
                if (car && !frame) continue;
                for (int j=0; j<mid.Length; j++) ReplaceWash(mid[j], replacements[j]);
                if (car) ReplaceWash(levels[2].renderers[0], frame);
                if (roof && levels.Length == 3) ReplaceWash(levels[2].renderers[0], replacements[0]);
                // The bath's final tier is assembled by FitHarbourProfiles.
                if (chart || brake)
                    JoinWash(levels[2].renderers[0], mid, label + " distant frame");
                // Keep the small brass marks while the large enamel plaque
                // is still legible. The outer frame is already assembled.
                if (chart)
                {
                    var marks = SelectMembers(near[0], .22f, false);
                    if (marks) ReplaceWash(mid[0], marks);
                }
            }
        }

        void FitMarketDetails(LODGroup[] groups)
        {
            foreach (var g in groups)
            {
                if (!g || g.lodCount < 2 || g.lodCount > 3) continue;
                var levels = g.GetLODs();
                var near = levels[0].renderers;
                if (near.Length == 0 || !near[0] || !near[0].sharedMaterial) continue;
                string label = near[0].name;
                bool meridian = label.StartsWith("Gauge walk meridian ", StringComparison.Ordinal);
                bool roof = label.StartsWith("Hearth Roof and frame ", StringComparison.Ordinal);
                bool inlay = near.Any(r => r && r.name.StartsWith("Inlay Landing ", StringComparison.Ordinal));
                if (!meridian && !roof && !inlay) continue;
                var all = levels.SelectMany(l => l.renderers).ToArray();
                var mid = levels[1].renderers;
                var last = levels.Last().renderers;
                if (last.Length != 1 || levels.Length != (meridian ? 2 : 3) ||
                    near.Length != mid.Length || (!inlay && near.Length != 1) ||
                    all.Any(r => !(r is MeshRenderer mr) || !mr || mr.isPartOfStaticBatch ||
                        mr.additionalVertexStreams || r.sharedMaterials.Length != 1 ||
                        r.sharedMaterial != near[0].sharedMaterial || !r.TryGetComponent(out MeshFilter f) ||
                        !f.sharedMesh || !f.sharedMesh.isReadable || f.sharedMesh.subMeshCount != 1))
                    throw new InvalidDataException("Review market detail levels for " + label);
                if (inlay)
                {
                    // These motifs sit millimetres above the paving. Reuse the
                    // actual surface and batch it with the existing rack frames
                    // so it cannot become a stripe at the next handoff.
                    foreach (var r in near)
                    {
                        if (!r.name.StartsWith("Inlay Landing ", StringComparison.Ordinal) &&
                            !r.name.StartsWith("Inlay Pavement ", StringComparison.Ordinal)) continue;
                        var target = mid.Single(m => m.GetComponent<MeshFilter>().sharedMesh.name ==
                            "Inlay far " + r.name.Substring("Inlay ".Length));
                        if (target.localToWorldMatrix != r.localToWorldMatrix)
                            throw new InvalidDataException("Inlay transform " + r.name);
                        ReplaceWash(target, r.GetComponent<MeshFilter>().sharedMesh);
                    }
                    JoinWash(last[0], mid, g.name + " paving and racks");
                    continue;
                }
                // Keep continuous rails on the elevated spans and entire ribs
                // on the roofs. The middle roof already omits its small fittings.
                var basis = meridian ? near[0] : mid[0];
                var mesh = basis.GetComponent<MeshFilter>().sharedMesh;
                var faces = LongMembers(mesh, basis.localToWorldMatrix, 1.5f);
                if (faces.Length == 0) throw new InvalidDataException("No frame for " + label);
                var profile = Compact(mesh, faces);
                profile.name = label + " continuous frame";
                if (basis.localToWorldMatrix != last[0].localToWorldMatrix)
                    profile = JoinQuay(profile.name, new List<CombineInstance> {
                        new CombineInstance { mesh = profile, transform = last[0].worldToLocalMatrix * basis.localToWorldMatrix }
                    });
                ReplaceWash(last[0], profile);
            }
        }

        // The final passage mesh can contain flat, back-to-back folds left
        // by reduction. Galleries is two-sided. Run AFTER the solid/panel
        // pass because it changes the face order. Never edit collider meshes.
        // Regenerate with Tools/ThirdVisit/fin_cover.py on the untrimmed export.
        internal static IDisposable FitEnamel(IEnumerable<MeshRenderer> renderers)
        {
            const string file = "Tools/ThirdVisit/Enamel.faces";
            var scope = new KeelDistant();
            try
            {
                var recipes = File.ReadAllLines(file).Select(x => x.Split('\t')).ToDictionary(x => x[0]);
                using (var sha = SHA256.Create())
                foreach (var r in renderers.Distinct())
                {
                    if (!r || !r.sharedMaterial || r.sharedMaterial.shader.name != "Nightjar/Galleries" ||
                        !r.TryGetComponent(out MeshFilter f) || !f.sharedMesh) continue;
                    var source = f.sharedMesh;
                    var key = source.name;
                    if (key.EndsWith("(Clone)", StringComparison.Ordinal)) key = key.Substring(0, key.Length - 7);
                    if (!recipes.TryGetValue(key, out var row) || row[2].Length == 0 ||
                        !source.isReadable || source.subMeshCount != 1 || source.GetTopology(0) != MeshTopology.Triangles)
                        continue;
                    var indices = source.triangles;
                    var positions = source.vertices;
                    // Ignore unreferenced vertices left by packing. Every
                    // referenced position and the entire index order must match.
                    if (GeometryHash(indices.Select(i => positions[i]).ToArray(), indices, sha) != row[1])
                    {
                        Debug.LogWarning("Keelhouse skipped stale gallery repair for " + source.name);
                        continue;
                    }
                    var drop = new HashSet<int>(row[2].Split(',').Select(int.Parse));
                    if (drop.Any(i => i < 0 || i >= indices.Length / 3) || drop.Count >= indices.Length / 3)
                        throw new InvalidDataException(source.name);
                    var keep = indices.Where((v,i) => !drop.Contains(i / 3)).ToArray();
                    var replacement = UnityEngine.Object.Instantiate(source);
                    scope.temporary.Add(replacement);
                    replacement.name = source.name;
                    replacement.SetIndices(keep, MeshTopology.Triangles, 0, false);
                    scope.originals.Add(f, source);
                    f.sharedMesh = replacement;
                }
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
            foreach (var pair in washBounds)
                if (pair.Key) pair.Key.localBounds = pair.Value;
            washBounds.Clear();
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
                // Keep the authored courts with their rounded eyes and intact
                // double walls. Applying the general reduction a second time
                // flattens the arches and changes the moving nacre highlight.
                if (levels.Length >= 2 && levels[0].renderers.Any(r => r &&
                    r.name.StartsWith("Bloom Lace stair mantle ", StringComparison.Ordinal)))
                    near.UnionWith(levels[1].renderers);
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
            // The bath already has an authored far model. A second reduction
            // collapsed its fluted openings as seen from the crane approach.
            targets.RemoveWhere(r => r && r.name == "Open tide at distance" &&
                r.TryGetComponent(out MeshFilter f) && f.sharedMesh &&
                f.sharedMesh.name.StartsWith("Far_Open_tide", StringComparison.Ordinal));
            var filters = new List<MeshFilter>();
            foreach (var r in targets.OfType<MeshRenderer>())
            {
                if (!r || r.isPartOfStaticBatch || r.additionalVertexStreams ||
                    !r.TryGetComponent(out MeshFilter f)) continue;
                if (originals.ContainsKey(f)) continue;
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
                        if (batch.All(f => f.TryGetComponent(out MeshRenderer r) && r.sharedMaterial &&
                            r.sharedMaterial.shader.name == "Nightjar/Low Road"))
                            indices = SinglePlankSkin(src, indices);
                        var replacement = Compact(src, indices);
                        foreach (var filter in batch)
                        {
                            originals.Add(filter, src);
                            filter.sharedMesh = replacement;
                        }
                        before += count / 3;
                        after += indices.Length / 3;
                    }
                }
                if (gzip.ReadByte() != -1) throw new InvalidDataException("Trailing data in " + TablePath);
            }
            // The shelf holes and station roof ribs collapse at the last switch.
            // Share the existing middle mesh through the final visibility range.
            // Keep the renderer, so district ownership and LOD membership stay intact.
            foreach (var group in gs)
            {
                if (!group || (group.name != "Bloom White Forest shelves" &&
                    !KeelAspect.IsStationPart(group.name, " canopy"))) continue;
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

        // The quay can switch while the viewer is standing on its outlying
        // planks. Keep the same wood through the first change. At the last
        // change omit only long internal edges between adjoining boards.
        void FitBanksAndBoards(IEnumerable<LODGroup> groups)
        {
            foreach (var g in groups)
            {
                if (!g || (g.lodCount != 2 && g.lodCount != 3)) continue;
                var levels = g.GetLODs();
                var close = levels[0].renderers;
                if (close.Length == 0 || !close[0]) continue;
                bool bank = close[0].name.StartsWith("Holdfast - bank", StringComparison.Ordinal);
                if (!bank && !IsQuayBoard(close[0])) continue;
                var mid = levels[1].renderers;
                var last = levels.Length == 3 ? levels[2].renderers.Single() : null;
                if (mid.Length != close.Length || close.Any(r => !r || !(bank ?
                    r.name.StartsWith("Holdfast - bank", StringComparison.Ordinal) : IsQuayBoard(r))))
                    throw new InvalidDataException("Mixed quay group " + g.name);
                var pieces = new List<CombineInstance>();
                foreach (var near in close)
                {
                    var target = mid.Single(m => m && m.transform.parent == near.transform);
                    var src = near.GetComponent<MeshFilter>().sharedMesh;
                    var dst = target.GetComponent<MeshFilter>();
                    var profile = originals.TryGetValue(dst, out var old) ? old : dst.sharedMesh;
                    if (target.localToWorldMatrix != near.localToWorldMatrix ||
                        near.sharedMaterial != target.sharedMaterial || (last && near.sharedMaterial != last.sharedMaterial) ||
                        src.subMeshCount != 1 || profile.subMeshCount != 1)
                        throw new InvalidDataException("Quay profile " + near.name);
                    var middle = bank ? BankProfile(near, src, profile) : src;
                    ReplaceWash(target, middle);
                    if (!last) continue;
                    // The far bank is visible from level with the seabed.
                    // Keep the authored shafts, taper and foot positions.
                    var part = bank ? profile : BoardProfile(near, src);
                    pieces.Add(new CombineInstance { mesh = part, transform = last.worldToLocalMatrix * near.localToWorldMatrix });
                }
                if (last) ReplaceWash(last, JoinQuay(g.name + " waterline", pieces));
            }
        }

        static bool IsQuayBoard(Renderer r) => r.name.StartsWith("Bloom Planks ", StringComparison.Ordinal) ||
            r.name.StartsWith("Bloom Landing oak ", StringComparison.Ordinal);

        Mesh BoardProfile(Renderer r, Mesh source)
        {
            var v = source.vertices;
            var t = source.triangles;
            var keep = new List<int>(t.Length);
            var world = r.localToWorldMatrix;
            for (int i = 0; i < v.Length; i++) v[i] = world.MultiplyPoint3x4(v[i]);
            for (int j = 0; j < t.Length; j += 3)
            {
                var a = v[t[j]]; var b = v[t[j+1]]; var c = v[t[j+2]];
                var n = Vector3.Cross(b-a, c-a);
                if (n.y * n.y < .25f * n.sqrMagnitude &&
                    Mathf.Max((b-a).sqrMagnitude, Mathf.Max((c-b).sqrMagnitude, (a-c).sqrMagnitude)) > .49f) continue;
                keep.Add(t[j]); keep.Add(t[j+1]); keep.Add(t[j+2]);
            }
            if (keep.Count == 0) throw new InvalidDataException("Empty board " + r.name);
            return keep.Count == t.Length ? source : Compact(source, keep.ToArray());
        }

        // The authored deep reef omits small braces. Keep entire shallow
        // components down to swimmer depth, never cut faces at the waterline.
        Mesh BankProfile(Renderer r, Mesh source, Mesh profile)
        {
            var pieces = new List<CombineInstance>();
            void Include(Mesh m, bool shallow)
            {
                var v = m.vertices;
                var t = m.triangles;
                var parent = new int[v.Length];
                for (int i = 0; i < v.Length; i++) parent[i] = i;
                int Root(int i)
                {
                    while (parent[i] != i) { parent[i] = parent[parent[i]]; i = parent[i]; }
                    return i;
                }
                for (int j = 0; j < t.Length; j += 3)
                {
                    int a = Root(t[j]);
                    parent[Root(t[j+1])] = a;
                    parent[Root(t[j+2])] = a;
                }
                var high = new bool[v.Length];
                var world = r.localToWorldMatrix;
                for (int i = 0; i < v.Length; i++)
                    if (world.MultiplyPoint3x4(v[i]).y > -2.5f) high[Root(i)] = true;
                var keep = new List<int>();
                for (int j = 0; j < t.Length; j += 3)
                    if (high[Root(t[j])] == shallow) { keep.Add(t[j]); keep.Add(t[j+1]); keep.Add(t[j+2]); }
                if (keep.Count > 0) pieces.Add(new CombineInstance { mesh = keep.Count == t.Length ?
                    m : Compact(m, keep.ToArray()), transform = Matrix4x4.identity });
            }
            Include(source, true);
            Include(profile, false);
            if (pieces.Count == 1) return pieces[0].mesh;
            return JoinQuay(r.name + " shelf", pieces);
        }

        Mesh JoinQuay(string label, List<CombineInstance> pieces)
        {
            if (pieces.Count == 0) throw new InvalidDataException(label);
            var result = new Mesh { name = label,
                indexFormat = pieces.Sum(p => p.mesh.vertexCount) >= 65535 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
            temporary.Add(result);
            result.CombineMeshes(pieces.ToArray(), true, true);
            result.RecalculateBounds();
            if (result.vertexCount == 0 || result.GetIndexCount(0) != pieces.Sum(p => (int)p.mesh.GetIndexCount(0)))
                throw new InvalidDataException("Incomplete quay " + label);
            return result;
        }

        // The Crossing spans hundreds of metres. The nearest board can still
        // be right beside the player when the group changes. Batch its actual
        // posts and script in the existing end renderer, before static batching.
        void FitCrossingAndForks(LODGroup[] groups)
        {
            foreach (var g in groups)
            {
                if (!g || g.lodCount < 2) continue;
                var levels = g.GetLODs();
                var close = levels[0].renderers;
                if (close.Length == 0 || !close[0]) continue;
                if (levels.Length == 2 && levels[1].renderers.Length == 1 &&
                    close[0].transform.parent && close[0].transform.parent.name == "The Crossing")
                {
                    var end = levels[1].renderers[0];
                    if (!end || !end.sharedMaterial || end.sharedMaterial.name != "Foundry bronze 0" ||
                        close.Any(r => !r || r.transform.parent != close[0].transform.parent ||
                            r.sharedMaterial != end.sharedMaterial || r.sharedMaterials.Length != 1 ||
                            !r.TryGetComponent(out MeshFilter f) || !f.sharedMesh || f.sharedMesh.subMeshCount != 1))
                        continue;
                    JoinWash(end, close, end.name + " wayposts");
                }

                if (levels.Length != 3 || levels[2].renderers.Length != 1) continue;
                var tower = close.FirstOrDefault(r => r && r.name == "Bloom Tuning forks");
                if (!tower) continue;
                var mid = levels[1].renderers.SingleOrDefault(r => r && r.transform.parent == tower.transform);
                var far = levels[2].renderers[0];
                if (!mid || !far || tower.sharedMaterial != mid.sharedMaterial ||
                    tower.sharedMaterial != far.sharedMaterial) continue;
                FitForks(tower, mid, far);
            }
        }

        void FitForks(Renderer tower, Renderer mid, Renderer far)
        {
            // ForkBl emits nine identical sequences in the source mesh. Keep
            // every brace, cable and tine. Omit internal caps at beam junctions
            // and between the short bars forming the curved gold fork.
            var source = tower.GetComponent<MeshFilter>().sharedMesh;
            var deck = far.GetComponent<MeshFilter>().sharedMesh;
            const int stride = 3384;
            int[] full = source.triangles;
            if (full.Length != 9 * stride * 3 || deck.triangles.Length != 1001 * 3)
                throw new InvalidDataException("Review BloomBanks.ForkBl and the long view");
            var points = source.vertices;
            var feet = new Vector3[9];
            var reduced = new List<int>();
            for (int j = 0; j < feet.Length; ++j)
            {
                int start = j * stride;
                var bounds = new Bounds(points[full[start * 3]], Vector3.zero);
                for (int f = start * 3; f < (start + 56) * 3; ++f) bounds.Encapsulate(points[full[f]]);
                feet[j] = tower.localToWorldMatrix.MultiplyPoint3x4(bounds.center);
                void Take(int offset, int count)
                {
                    for (int k = 3 * (start + offset); k < 3 * (start + offset + count); ++k) reduced.Add(full[k]);
                }
                Take(0, 72); // drum and plinth
                foreach (int a in new[] { 72, 1352 })
                {
                    for (int b = 0; b < 44; ++b) Take(a + 16 * b, 8);
                    Take(a + 704, 16);
                    Take(a + 736, 16);
                    for (int b = 0; b < 32; ++b) Take(a + 768 + 16 * b, 8);
                }
                Take(2632, 64); // top chord, counterweight, cabin
                Take(2696, 16);
                Take(2728, 16);
                Take(2760, 48);
                for (int b = 0; b < 18; ++b) Take(2808 + b * 28, 14);
                Take(3312, 72);
            }

            // Long view 969 also includes unrelated timber crossings. Only
            // remove fragments of the old reduction within a crane footprint.
            var v = deck.vertices;
            var c = deck.colors32;
            var ix = deck.triangles;
            var saved = new List<int>();
            for (int i = 0; i < ix.Length; i += 3)
            {
                var center = far.localToWorldMatrix.MultiplyPoint3x4((v[ix[i]] + v[ix[i+1]] + v[ix[i+2]]) / 3f);
                bool onFoot = feet.Any(p => (p.x-center.x)*(p.x-center.x) + (p.z-center.z)*(p.z-center.z) < 289f);
                if (onFoot && c[ix[i]].r != 100 && c[ix[i]].r != 144) continue;
                saved.Add(ix[i]); saved.Add(ix[i+1]); saved.Add(ix[i+2]);
            }
            if (saved.Count != 691 * 3) throw new InvalidDataException("Check Bloom crane footprints");
            var frame = Compact(source, reduced.ToArray());
            var rest = Compact(deck, saved.ToArray());
            var merged = new Mesh { name = "Bloom crossings and tuning cranes" };
            temporary.Add(merged);
            merged.CombineMeshes(new[] {
                new CombineInstance { mesh = rest, transform = Matrix4x4.identity },
                new CombineInstance { mesh = frame, transform = far.worldToLocalMatrix * tower.localToWorldMatrix }
            }, true, true);
            if (merged.GetIndexCount(0) != saved.Count + reduced.Count)
                throw new InvalidDataException("Incomplete Bloom frames");
            merged.RecalculateBounds();
            ReplaceWash(far, merged);
            // Keep the complete model at the first change. The middle profile
            // otherwise loses whole mast sections and leaves floating arms.
            if (mid.localToWorldMatrix == tower.localToWorldMatrix) ReplaceWash(mid, source);
            else JoinWash(mid, new[] { tower }, "Bloom full trusses");
        }

        // BloomRoads lays boards 22 mm above their backing. Simplification
        // sometimes welds that backing to the kerb or the top of a post.
        // Refit broad faces under the walking strip to the sloping boards.
        // Do this after assembly so crossings mixed with stairs and tuning
        // cranes retain their existing draws and distance thresholds.
        void FitCanalDecks(LODGroup[] groups)
        {
            var beds = new Dictionary<Vector2Int, List<(Vector3 a, Vector3 b, Vector3 c, Vector3 n)>>();
            Vector2Int Cell(Vector3 p) => new Vector2Int(Mathf.FloorToInt(p.x / 4), Mathf.FloorToInt(p.z / 4));
            var targets = new List<Renderer>();
            var envelope = new Bounds();
            bool any = false;
            foreach (var group in groups)
            {
                if (!group || group.lodCount != 3) continue;
                var tiers = group.GetLODs();
                bool support = false;
                foreach (var near in tiers[0].renderers)
                {
                    if (!near) continue;
                    var label = near.name;
                    if (label.StartsWith("Bloom ", StringComparison.Ordinal) && label.Length > 9 &&
                        label[8] == ' ' && int.TryParse(label.Substring(6, 2), out var id) && id >= 3 && id <= 15)
                        support = true;
                    const string prefix = "Bloom Planks ";
                    if (!label.StartsWith(prefix, StringComparison.Ordinal) ||
                        !int.TryParse(label.Substring(prefix.Length), out var number) || number < 3 || number > 15) continue;
                    if (!any) envelope = near.bounds;
                    else envelope.Encapsulate(near.bounds);
                    any = true;
                    var source = near.GetComponent<MeshFilter>().sharedMesh;
                    var v = source.vertices;
                    var t = source.triangles;
                    var world = near.localToWorldMatrix;
                    for (int i = 0; i < v.Length; i++) v[i] = world.MultiplyPoint3x4(v[i]);
                    for (int j = 0; j < t.Length; j += 3)
                    {
                        var a = v[t[j]]; var b = v[t[j+1]]; var c = v[t[j+2]];
                        var n = Vector3.Cross(b-a, c-a).normalized;
                        if (n.y < .75f) continue;
                        // Stay inside the kerbs. The top of each slat is two triangles.
                        var middle = (a+b+c)/3f;
                        a = Vector3.Lerp(a, middle, .2f);
                        b = Vector3.Lerp(b, middle, .2f);
                        c = Vector3.Lerp(c, middle, .2f);
                        var cell = Cell(middle);
                        if (!beds.TryGetValue(cell, out var bucket)) beds[cell] = bucket = new List<(Vector3,Vector3,Vector3,Vector3)>();
                        bucket.Add((a,b,c,n));
                    }
                }
                if (support) targets.AddRange(tiers.Skip(1).SelectMany(l => l.renderers));
            }
            if (!any) return;
            envelope.Expand(1.4f);
            // Projected triangles both wind clockwise in XZ.
            bool Outside(Vector3 p, Vector3 q, Vector3 a, Vector3 b, Vector3 c)
            {
                bool Left(Vector3 v) => (q.x-p.x)*(v.z-p.z) > (q.z-p.z)*(v.x-p.x);
                return Left(a) && Left(b) && Left(c);
            }
            foreach (var target in targets)
            {
                if (!target) continue;
                var source = target.GetComponent<MeshFilter>().sharedMesh;
                var world = target.localToWorldMatrix;
                var v = source.vertices;
                var t = source.triangles;
                for (int i = 0; i < v.Length; i++) v[i] = world.MultiplyPoint3x4(v[i]);
                var limit = new Dictionary<Vector3,float>();
                for (int j = 0; j < t.Length; j += 3)
                {
                    var p = v[t[j]]; var q = v[t[j+1]]; var r = v[t[j+2]];
                    var low = Vector3.Min(p,Vector3.Min(q,r));
                    var high = Vector3.Max(p,Vector3.Max(q,r));
                    if (!envelope.Intersects(new Bounds((high+low)*.5f, high-low))) continue;
                    var area = Vector3.Cross(q-p,r-p).y;
                    // Small wedges appear at the joins with the landing blocks.
                    if (Mathf.Abs(area) < .002f) continue;
                    if (area < 0) (q,r) = (r,q);
                    // The centroid lies less than two metres from either end of a slat.
                    var first = Cell(low - Vector3.one*2); var last = Cell(high + Vector3.one*2);
                    for (int x = first.x; x <= last.x; ++x)
                    for (int z = first.y; z <= last.y; ++z)
                    {
                        if (!beds.TryGetValue(new Vector2Int(x,z), out var bucket)) continue;
                        foreach (var f in bucket)
                        {
                            var a = f.a; var b = f.b; var c = f.c;
                            if (Outside(p,q,a,b,c) || Outside(q,r,a,b,c) || Outside(r,p,a,b,c) ||
                                Outside(a,b,p,q,r) || Outside(b,c,p,q,r) || Outside(c,a,p,q,r)) continue;
                            void Fit(Vector3 u)
                            {
                                float drop = Vector3.Dot(u-a,f.n) / f.n.y + .022f;
                                // Leave upright posts and the overhead structures alone.
                                if (drop < .001f || drop > .65f) return;
                                // Retain ordering for two stacked corners above the plane.
                                drop *= .98f;
                                if (!limit.TryGetValue(u, out var y) || u.y-drop < y) limit[u] = u.y-drop;
                            }
                            Fit(p); Fit(q); Fit(r);
                        }
                    }
                }
                if (limit.Count == 0) continue;
                // Move coincident vertices together even across split UVs and normals.
                var fitted = UnityEngine.Object.Instantiate(source);
                temporary.Add(fitted);
                var local = fitted.vertices;
                var inverse = target.worldToLocalMatrix;
                for (int i = 0; i < v.Length; ++i)
                    if (limit.TryGetValue(v[i], out var y))
                        local[i] = inverse.MultiplyPoint3x4(new Vector3(v[i].x, y, v[i].z));
                fitted.vertices = local;
                fitted.RecalculateBounds();
                ReplaceWash(target, fitted);
            }
        }

        // The tuning beds are hollow, with flared entrances on both banks.
        // Keep the real lip curves instead of collapsing faces across their mouths.
        void FitTuningBeds(IEnumerable<LODGroup> groups)
        {
            foreach (var group in groups)
            {
                if (!group || !group.name.StartsWith("Bloom Tuning beds ", StringComparison.Ordinal)) continue;
                var levels = group.GetLODs();
                if ((levels.Length != 2 && levels.Length != 3) || levels.Last().renderers.Length != 1 ||
                    levels[0].renderers.Length == 0 || (levels.Length == 3 && levels[0].renderers.Length != levels[1].renderers.Length)) continue;
                var far = levels.Last().renderers[0];
                var all = levels.SelectMany(l => l.renderers).ToArray();
                if (!far || !far.sharedMaterial || far.sharedMaterial.shader.name != "Nightjar/Bank nacre" ||
                    all.Any(r => !r || r.sharedMaterial != far.sharedMaterial || r.isPartOfStaticBatch ||
                        r.localToWorldMatrix != far.localToWorldMatrix ||
                        !r.TryGetComponent(out MeshFilter f) || !f.sharedMesh || !f.sharedMesh.isReadable ||
                        f.sharedMesh.subMeshCount != 1)) continue;
                var near = levels[0].renderers.Select(r => r.GetComponent<MeshFilter>().sharedMesh).ToArray();
                var indices = near.Select(TuningRings).ToArray();
                if (indices.Any(t => t == null)) continue;
                void Assign(Renderer r, Mesh profile)
                {
                    var f = r.GetComponent<MeshFilter>();
                    if (!originals.ContainsKey(f)) originals.Add(f, f.sharedMesh);
                    f.sharedMesh = profile;
                }
                // A single row already has an uncollapsed 36 x 19 course
                // mesh at the middle tier. Its lip is seen at arm's length.
                if (levels.Length == 3 && near.Length == 1)
                {
                    var middle = levels[1].renderers[0].GetComponent<MeshFilter>().sharedMesh;
                    if (middle.vertexCount * 2520 == near[0].vertexCount * 684 &&
                        middle.GetIndexCount(0) == middle.vertexCount * 6)
                    {
                        Assign(far, middle);
                        continue;
                    }
                }
                var parts = new List<CombineInstance>();
                for (int i = 0; i < near.Length; i++)
                {
                    var profile = Compact(near[i], indices[i]);
                    profile.name = near[i].name + " lip profile";
                    if (levels.Length == 3) Assign(levels[1].renderers[i], profile);
                    parts.Add(new CombineInstance { mesh = profile, transform = Matrix4x4.identity });
                }
                if (parts.Count == 1) Assign(far, parts[0].mesh);
                else
                {
                    var joined = new Mesh { name = group.name + " joined lips" };
                    temporary.Add(joined);
                    joined.CombineMeshes(parts.ToArray(), true, false);
                    Assign(far, joined);
                }
            }
        }

        static int[] TuningRings(Mesh source)
        {
            // GrowHouseBl in BloomBanks.cs makes 35 closed courses of 72
            // samples each. Reject reordered indices or a different topology.
            const int sides = 72, stride = 35 * sides;
            if (!source.name.StartsWith("Bloom Tuning beds ", StringComparison.Ordinal) ||
                source.vertexCount == 0 || source.vertexCount % stride != 0) return null;
            var p = source.vertices;
            var t = source.triangles;
            if (t.Length != 6 * p.Length) return null;
            var result = new List<int>();
            int[] rings = { 0, 1, 5, 9, 13, 16, 18, 19, 20, 24, 28, 31, 34 };
            for (int start = 0; start < p.Length; start += stride)
            {
                for (int k = 0; k < stride; k++)
                {
                    int a = start + k, b = start + (k + sides) % stride;
                    int next = k % sides == sides - 1 ? 1 - sides : 1;
                    if (t[6*a] != a || t[6*a+1] != b || t[6*a+2] != b+next ||
                        t[6*a+3] != a || t[6*a+4] != b+next || t[6*a+5] != a+next) return null;
                }
                // Refine the widest errors along any course. Use the same
                // angular cuts inside and outside for a continuous folded rim.
                var cuts = new List<int> { 0, 9, 18, 27, 36, 45, 54, 63, 72 };
                while (cuts.Count <= 36)
                {
                    float worst = -1;
                    int split = -1;
                    for (int j = 1; j < cuts.Count; j++)
                    {
                        int left = cuts[j-1], right = cuts[j];
                        for (int a = left+1; a < right; a++)
                        {
                            float u = (float)(a-left)/(right-left);
                            foreach (int ring in rings)
                            {
                                int offset = start + ring * sides;
                                var chord = Vector3.Lerp(p[offset+left], p[offset+right%sides], u);
                                float error = (p[offset+a]-chord).sqrMagnitude;
                                if (error > worst) { worst = error; split = a; }
                            }
                        }
                    }
                    if (split < 0) return null;
                    cuts.Insert(~cuts.BinarySearch(split), split);
                }
                for (int i = 0; i < rings.Length; i++)
                {
                    int a = start + rings[i]*sides, b = start + rings[(i+1)%rings.Length]*sides;
                    for (int k = 1; k < cuts.Count; k++)
                    {
                        int j = cuts[k-1], l = cuts[k]%sides;
                        result.Add(a+j); result.Add(b+j); result.Add(b+l);
                        result.Add(a+j); result.Add(b+l); result.Add(a+l);
                    }
                }
            }
            return result.ToArray();
        }

        // At desktop bias the district can take over before the individual
        // row switches. Keep the rolled lips there too, in one renderer.
        void FitBedDistrict(LODGroup[] groups, Renderer[] distant, KeelDistance driver)
        {
            if (!driver || driver.starts.Length != distant.Length + 1) return;
            for (int index = 0; index < distant.Length; index++)
            {
                var target = distant[index];
                if (!target || !target.TryGetComponent(out MeshFilter dst) || !dst.sharedMesh ||
                    !target.sharedMaterial || target.sharedMaterial.shader.name != "Nightjar/Bank nacre" ||
                    driver.starts[index + 1] - driver.starts[index] != 24) continue;
                var original = originals.TryGetValue(dst, out var prior) ? prior : dst.sharedMesh;
                if (original.name != "Quarter 009") continue;
                var members = new HashSet<Renderer>(driver.details.Skip(driver.starts[index]).Take(24));
                var candidates = groups.Where(g => g && g.enabled && g.lodCount > 0)
                    .Select(g => g.GetLODs()).Where(l => l[0].renderers.Any(members.Contains)).ToArray();
                if (candidates.Length != 10 || candidates.Any(l => l.Last().renderers.Length != 1)) continue;
                var covered = new HashSet<Renderer>();
                var parts = new List<CombineInstance>();
                foreach (var levels in candidates)
                {
                    var all = levels.SelectMany(l => l.renderers).ToArray();
                    if (all.Any(r => !r || !members.Contains(r)) || covered.Overlaps(all)) continue;
                    covered.UnionWith(all);
                    foreach (var r in levels.Last().renderers)
                    {
                        if (!r.TryGetComponent(out MeshFilter src) || !src.sharedMesh ||
                            src.sharedMesh.subMeshCount != 1 || !src.sharedMesh.isReadable ||
                            r.isPartOfStaticBatch || r.sharedMaterial != target.sharedMaterial) continue;
                        parts.Add(new CombineInstance { mesh = src.sharedMesh,
                            transform = target.worldToLocalMatrix * r.localToWorldMatrix });
                    }
                }
                if (!covered.SetEquals(members) || parts.Count != 10 ||
                    parts.Count(p => p.mesh.name.EndsWith(" joined lips", StringComparison.Ordinal)) != 2 ||
                    parts.Sum(p => p.mesh.vertexCount) > 18000) continue;
                var mesh = new Mesh { name = "Quarter 009 rolled lips" };
                temporary.Add(mesh);
                mesh.CombineMeshes(parts.ToArray(), true, true);
                if (!originals.ContainsKey(dst)) originals.Add(dst, dst.sharedMesh);
                dst.sharedMesh = mesh;
            }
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

        // Preserve complete structural members. Collapsing individual triangles
        // folded several separate pilings into one sail and cut the crane jib off.
        // Coincident positions are used only for connectivity. Keep every selected
        // triangle's original corner data, including UV seams and hard normals.
        static int[] LongMembers(Mesh source, Matrix4x4 toWorld, float minimum)
        {
            var vertices = source.vertices;
            var triangles = source.triangles;
            var parent = new int[vertices.Length];
            var joint = new Dictionary<Vector3Int, int>();
            int Root(int i)
            {
                while (parent[i] != i)
                {
                    parent[i] = parent[parent[i]];
                    i = parent[i];
                }
                return i;
            }
            for (int i = 0; i < vertices.Length; i++)
            {
                var p = Vector3Int.RoundToInt(vertices[i] * 1000f);
                if (!joint.TryGetValue(p, out int other)) joint.Add(p, other = i);
                parent[i] = other;
            }
            for (int i = 0; i < triangles.Length; i += 3)
            {
                int a = Root(triangles[i]);
                parent[Root(triangles[i + 1])] = a;
                parent[Root(triangles[i + 2])] = a;
            }
            var boxes = new Bounds[vertices.Length];
            for (int i = 0; i < vertices.Length; i++)
                if (parent[i] == i) boxes[i] = new Bounds(toWorld.MultiplyPoint3x4(vertices[i]), Vector3.zero);
            for (int i = 0; i < vertices.Length; i++)
                boxes[Root(i)].Encapsulate(toWorld.MultiplyPoint3x4(vertices[i]));
            var kept = new List<int>();
            for (int i = 0; i < triangles.Length; i += 3)
            {
                var extent = boxes[Root(triangles[i])].size;
                if (Mathf.Max(extent.x, Mathf.Max(extent.y, extent.z)) < minimum) continue;
                kept.Add(triangles[i]);
                kept.Add(triangles[i + 1]);
                kept.Add(triangles[i + 2]);
            }
            return kept.ToArray();
        }

        // Second Wash and the Cantor wharves switch as units. Use their last local
        // models as the source of the district instead of reducing a second
        // time. A foot or pier must not vanish before its neighbours switch.
        internal readonly HashSet<LODGroup> continuous = new HashSet<LODGroup>();
        internal readonly HashSet<Renderer> skyline = new HashSet<Renderer>();
        readonly Dictionary<Renderer, Bounds> washBounds = new Dictionary<Renderer, Bounds>();

        // The large banks are closed surfaces. Follow the rings of OrchardV,
        // including the rolled edge and the turn back under the shell.
        Mesh FlutedBed(Mesh source)
        {
            const int width = 192, count = 70;
            if (source.vertexCount != width * count || source.GetIndexCount(0) != 6 * width * count) return null;
            var input = source.triangles;
            for (int v = 0; v < source.vertexCount; v++)
            {
                int next = (v + width) % source.vertexCount;
                int stride = v % width == width - 1 ? 1 - width : 1;
                int i = 6 * v;
                if (input[i] != v || input[i+1] != next || input[i+2] != next + stride ||
                    input[i+3] != v || input[i+4] != next + stride || input[i+5] != v + stride) return null;
            }
            int[] rings = { 0,2,3,5,7,10,13,16,19,22,25,28,31,34,35,36,37,38,39,40,41,45,49,53,57,61,65,67,69 };
            var faces = new List<int>();
            for (int j=0; j<rings.Length; j++)
            {
                int a = width * rings[j], b = width * rings[(j+1) % rings.Length];
                for (int x=0; x<width; x+=2)
                {
                    int u = (x+2) % width;
                    faces.Add(a+x); faces.Add(b+x); faces.Add(b+u);
                    faces.Add(a+x); faces.Add(b+u); faces.Add(a+u);
                }
            }
            var result = Compact(source, faces.ToArray());
            result.name = source.name + " rolled bed";
            return result;
        }

        // MoGrow emits two hollow valves followed by a living fold per fan.
        // Keep both skins, closed edges and the coloured lip on every fan.
        // Reject any source that no longer matches the generator's layout.
        Mesh FlutedFans(Mesh source)
        {
            var tris = source.triangles;
            var faces = new List<int>();
            void Quad(int a,int b,int c,int d)
            {
                faces.Add(a); faces.Add(b); faces.Add(c); faces.Add(a); faces.Add(c); faces.Add(d);
            }
            int pos = 0, first = 0;
            while (pos < tris.Length)
            {
                if (pos+6 > tris.Length || tris[pos] != first || tris[pos+1] != first+1) return null;
                int w = tris[pos+2] - first - 2;
                if (w != 36 && w != 22 && w != 12) return null;
                int step = w + 1;
                int h = w == 36 ? 8 : 4;
                // A 22-column shell can be four or eight courses high.
                // The last course of a valve closes directly to its first.
                if (w == 22 && (pos+13*w*6+2 >= tris.Length || tris[pos+13*w*6+2] != first+1)) h = 8;
                int rows = 2*h + 6;
                int end = first + (rows*2+11)*step;
                pos += 6*(2*(w*rows+rows-2)+10*w);
                if (end > source.vertexCount || pos > tris.Length || tris[pos-6] != end-1 ||
                    tris[pos-1] != end-1-step) return null;
                int[] tracks = h == 8 ? new[]{0,3,6,8,10,11,13,15,18,21} : new[]{0,2,4,6,7,9,11,13};
                int columns = w == 36 ? 12 : w == 22 ? 8 : 4;
                for (int side=0; side<2; side++)
                {
                    int start = first + side*rows*step;
                    for (int j=0; j<tracks.Length; j++)
                    {
                        int a = start+tracks[j]*step, b = start+tracks[(j+1)%tracks.Length]*step;
                        for (int i=0; i<columns; i++)
                        {
                            int x = i*w/columns, u = (i+1)*w/columns;
                            if (side==0) Quad(a+x,a+u,b+u,b+x);
                            else Quad(a+x,b+x,b+u,a+u);
                        }
                        if (j >= tracks.Length/2-1) continue;
                        int c = start+tracks[tracks.Length-1-j]*step, d = start+tracks[tracks.Length-2-j]*step;
                        if (side==0) { Quad(a,b,d,c); Quad(a+w,c+w,d+w,b+w); }
                        else { Quad(a,c,d,b); Quad(a+w,b+w,d+w,c+w); }
                    }
                }
                int fold = first+2*rows*step;
                for (int j=0; j<4; j++)
                for (int i=0; i<columns; i++)
                {
                    int a = fold+j*10/4*step, b = fold+(j+1)*10/4*step;
                    int x = i*w/columns, u = (i+1)*w/columns;
                    Quad(b+u,b+x,a+x,a+u);
                }
                first = end;
            }
            if (first != source.vertexCount || faces.Count == 0) return null;
            return Compact(source, faces.ToArray());
        }

        bool FitFlutes(int index, LOD[][] sets)
        {
            var changes = new Dictionary<Renderer, Mesh>();
            var parts = new Dictionary<Renderer, List<CombineInstance>>();
            Mesh Source(Renderer r) => r.GetComponent<MeshFilter>().sharedMesh;
            foreach (var levels in sets)
            {
                var near = levels[0].renderers;
                var end = levels.Last().renderers.Single();
                var lead = near[0];
                if (index == 497)
                {
                    if (levels.Length != 3 || near.Any(r=>!r.name.StartsWith("Lace Molt fan ", StringComparison.Ordinal))) return false;
                    var middle = levels[1].renderers;
                    if (middle.Length == 0) return false;
                    foreach (var r in middle) parts.Add(r, new List<CombineInstance>());
                    foreach (var r in near)
                    {
                        var fan = FlutedFans(Source(r));
                        if (!fan) return false;
                        var dst = middle.OrderBy(m=>m.bounds.SqrDistance(r.bounds.center)).First();
                        parts[dst].Add(new CombineInstance { mesh=fan, transform=dst.worldToLocalMatrix*r.localToWorldMatrix });
                    }
                }
                else if (lead.name.StartsWith("Mature shell ", StringComparison.Ordinal))
                {
                    if (levels.Length != 2 || near.Length != 1 || lead.localToWorldMatrix != end.localToWorldMatrix) return false;
                    var bed = FlutedBed(Source(lead));
                    if (!bed) return false;
                    changes.Add(end, bed);
                }
                else if (lead.name == "Open tide" || lead.name == "Hearth Lift inspection shutters")
                {
                    // Retain the pierced arches and shutter blades. Each can
                    // reuse a single existing mesh at identical transforms.
                    if (near.Length != 1 || lead.localToWorldMatrix != end.localToWorldMatrix) return false;
                    if (index == 9 && Source(lead).name == "Open_tide") changes.Add(end, Source(lead));
                    if (index == 238 && levels.Length == 3 && levels[1].renderers.Length == 1 &&
                        levels[1].renderers[0].localToWorldMatrix == end.localToWorldMatrix)
                        changes.Add(end, Source(levels[1].renderers[0]));
                }
            }
            if (index == 497)
            {
                if (parts.Count != 5 || parts.Values.Sum(p=>p.Count) != 20 || parts.Values.Any(p=>p.Count==0)) return false;
                foreach (var item in parts)
                {
                    var mesh = new Mesh { name=item.Key.name+" valves",
                        indexFormat=item.Value.Sum(p=>p.mesh.vertexCount)>=65535 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
                    temporary.Add(mesh);
                    mesh.CombineMeshes(item.Value.ToArray(),true,true);
                    mesh.RecalculateBounds();
                    changes.Add(item.Key, mesh);
                }
            }
            else if (changes.Count != (index == 6 || index == 8 ? 2 : 1)) return false;
            foreach (var item in changes) ReplaceWash(item.Key, item.Value);
            if (index == 497)
                foreach (var levels in sets)
                {
                    var end = levels.Last().renderers.Single();
                    JoinWash(end, levels[1].renderers, end.name+" valves");
                }
            return true;
        }

        // The district scheduler already determines when to retire an entire
        // market. Give it the actual final shells and frames instead of an
        // independently simplified copy. Include both sides of a crossing.
        internal readonly Dictionary<Renderer, float> marketReach = new Dictionary<Renderer, float>();

        internal static bool IsLoom(Renderer r)
        {
            if (!r) return false;
            return r.name.StartsWith("Wash Lace ", StringComparison.Ordinal) ||
                r.name.StartsWith("Wash Molt ", StringComparison.Ordinal);
        }

        internal static bool IsHearth(Renderer r)
        {
            if (!r) return false;
            return r.name.StartsWith("Hearth Roof and frame ", StringComparison.Ordinal) ||
                r.name.StartsWith("Hearth Workshop ", StringComparison.Ordinal) ||
                r.name.StartsWith("Hearth Living room ", StringComparison.Ordinal) ||
                r.name.StartsWith("Hearth Stall ", StringComparison.Ordinal);
        }

        // Keep each rib's original cross-section and the cuts where a beam
        // begins or ends. Only join aligned, complete rings of quads. The
        // envelope is measured in world metres along every edge, including
        // the inner radius, before removing an intermediate ring.
        Mesh CourtFrame(Renderer r)
        {
            var src = r.GetComponent<MeshFilter>().sharedMesh;
            var points = src.vertices;
            var matrix = r.localToWorldMatrix;
            for (int i=0; i<points.Length; i++) points[i] = matrix.MultiplyPoint3x4(points[i]);
            bool foundry = IsFoundry(r);
            var source = foundry ? LongMembers(src, matrix, .38f) : src.triangles;
            if (source.Length == 0) return src;
            var kept = new List<int>(source.Length);
            bool Same(int a, int b) => (points[source[a]] - points[source[b]]).sqrMagnitude < 1e-7f;
            bool Quad(int a) => a+5 < source.Length && source[a]==source[a+3] &&
                source[a+2]==source[a+4] && !Same(a,a+1) && !Same(a,a+5);
            int Ring(int a)
            {
                for (int j=0; j<16; j++)
                {
                    int i = a+j*6;
                    if (!Quad(i) || (j>0 && (!Same(i-5,i) || !Same(i-4,i+5)))) break;
                    if (j>=2 && Same(i+1,a) && Same(i+2,a+5)) return (j+1)*6;
                }
                return 0;
            }
            bool Matches(int a, int width)
            {
                int b=a+width;
                if (Ring(b)!=width) return false;
                for (int i=0; i<width; i+=6)
                    if (!Same(a+i+5,b+i) || !Same(a+i+2,b+i+1)) return false;
                return true;
            }
            void Span(int first, int last, int width)
            {
                // Split at the largest error so long flat runs cost one band.
                int split = -1;
                float worst = .05f*.05f;
                for (int corner=0; corner<width; corner+=6)
                {
                    var a=points[source[first+corner]];
                    var ab=points[source[last+corner+5]]-a;
                    float along=0;
                    for (int j=first; j<last; j+=width)
                    {
                        var delta=points[source[j+corner+5]]-a;
                        float fraction=Vector3.Dot(delta,ab)/Mathf.Max(ab.sqrMagnitude,1e-12f);
                        float error=(delta-ab*Mathf.Clamp01(fraction)).sqrMagnitude;
                        if (fraction < along || fraction > 1) error = float.PositiveInfinity;
                        if (error>worst) { worst=error; split=j; }
                        along=fraction;
                    }
                }
                if (split>=0)
                {
                    Span(first,split,width);
                    Span(split+width,last,width);
                    return;
                }
                for (int j=0; j<width; j+=6)
                {
                    int a=first+j, b=last+j;
                    kept.Add(source[a]); kept.Add(source[a+1]); kept.Add(source[b+2]);
                    kept.Add(source[a]); kept.Add(source[b+2]); kept.Add(source[b+5]);
                }
            }
            for (int i=0; i<source.Length;)
            {
                int width=Ring(i);
                if (width==0)
                {
                    kept.Add(source[i]); kept.Add(source[i+1]); kept.Add(source[i+2]);
                    i+=3;
                    continue;
                }
                int end=i;
                while (end-i<64*width && Matches(end,width)) end+=width;
                Span(i,end,width);
                i=end+width;
            }
            if (kept.Count==src.GetIndexCount(0)) return src;
            var reduced=Compact(src,kept.ToArray());
            reduced.name=src.name+" framing";
            return reduced;
        }

        static bool IsFoundry(Renderer r) =>
            (r.name.StartsWith("Lace Dawn wing ", StringComparison.Ordinal) ||
             r.name.StartsWith("Lace Dusk wing ", StringComparison.Ordinal)) &&
            r.name.EndsWith(" foundry", StringComparison.Ordinal);

        // The materials of each wing have independent levels. Only
        // replace foundry metal here. Glass, lamps and shell stay separate.
        void FitWings(Renderer[] near, Renderer[] courts)
        {
            var wings = near.Where(IsFoundry).ToArray();
            if (wings.Length==0) return;
            var spans = new Dictionary<Renderer,List<Renderer>>();
            foreach (var wing in wings)
            {
                var matches = courts.Where(c => {
                    var b=c.bounds;
                    b.Expand(1f);
                    return b.Contains(wing.bounds.min) && b.Contains(wing.bounds.max);
                }).ToArray();
                if (matches.Length!=1) return;
                if (!spans.TryGetValue(matches[0],out var set))
                    spans.Add(matches[0],set=new List<Renderer>());
                set.Add(wing);
            }
            foreach (var pair in spans)
            {
                var b=pair.Value[0].bounds;
                foreach(var r in pair.Value) b.Encapsulate(r.bounds);
                if ((b.min-pair.Key.bounds.min).magnitude>.6f ||
                    (b.max-pair.Key.bounds.max).magnitude>.6f) return;
            }
            foreach (var pair in spans)
                JoinWash(pair.Key, pair.Value, pair.Key.name+" ribs", true);
        }

        // These bays are longer than the first wide-angle switch distance.
        // Keep the actual green arches around anyone still under the cloth.
        // Take whole ribs and posts from the detailed model so that both
        // their feet and their roof connections stay put.
        void RetainClothFrames(Renderer[] near, Renderer[] courts)
        {
            foreach (var source in near)
            {
                if (!source.name.StartsWith("Wash Lace sailcloth ", StringComparison.Ordinal)) continue;
                var match = courts.Where(r => r.name == "Across - " + source.name).ToArray();
                if (match.Length != 1 || match[0].localToWorldMatrix != source.localToWorldMatrix) continue;
                var mesh = source.GetComponent<MeshFilter>().sharedMesh;
                ReplaceWash(match[0], mesh);
            }
        }

        void FitMarketDistricts((LODGroup group, LOD[] levels)[] candidates, Renderer[] distant, KeelDistance driver)
        {
            if (!driver || driver.starts.Length != distant.Length + 1) return;
            // 238 already carries the adjoining stalls with the fluted bath.
            for (int index = 0; index < distant.Length; index++)
            {
                var target = distant[index];
                if (!target || !target.sharedMaterial) continue;
                string mat = target.sharedMaterial.name;
                if (mat != "Window light" && mat != "The Needle" && mat != "The Exchange") continue;
                var members = new HashSet<Renderer>(driver.details.Skip(driver.starts[index])
                    .Take(driver.starts[index + 1] - driver.starts[index]));
                bool Rail(Renderer r) => r && r.name.StartsWith("Wash Needle causeway rails ", StringComparison.Ordinal);
                if (mat == "Window light" ? index == 238 || !members.Any(IsHearth) :
                    mat == "The Needle" ? !members.Any(Rail) : !members.Any(IsLoom)) continue;
                bool Ready(Renderer r) => r is MeshRenderer mr && mr && !mr.additionalVertexStreams &&
                    !r.isPartOfStaticBatch && r.sharedMaterials.Length == 1 && r.sharedMaterial == target.sharedMaterial &&
                    !r.HasPropertyBlock() && r.TryGetComponent(out MeshFilter f) && f.sharedMesh && f.sharedMesh.isReadable &&
                    f.sharedMesh.subMeshCount == 1 && f.sharedMesh.GetTopology(0) == MeshTopology.Triangles &&
                    !originals.ContainsKey(f);
                if (!Ready(target) || !members.All(Ready)) continue;
                var linked = candidates.Where(x => x.levels[0].renderers.Any(members.Contains)).ToArray();
                var covered = linked.SelectMany(x => x.levels).SelectMany(l => l.renderers).ToArray();
                if (linked.Length == 0 || linked.Any(x => x.levels.Last().renderers.Length != 1) ||
                    covered.Length != members.Count || !members.SetEquals(covered)) continue;
                // On the side with the return bridge the railings survive
                // intact, but the shared final tier has only the deck outline.
                // Match the long cradles and parapets seen from the upper walk.
                bool cradles = mat == "The Needle" && linked.Length == 3 &&
                    linked.Count(x => x.levels[0].renderers.Length == 1 && Rail(x.levels[0].renderers[0])) == 2 &&
                    linked.Any(x => x.levels.Length == 3 && x.levels[0].renderers.Length == 9 &&
                        x.levels[0].renderers.Any(r => r.name == "Wash Needle cradles 1"));
                var ends = new List<Renderer>();
                foreach (var entry in linked)
                {
                    var levels = entry.levels;
                    var near = levels[0].renderers;
                    var end = levels.Last().renderers[0];
                    var previous = levels[levels.Length - 2].renderers;
                    if (cradles && near.Length == 9)
                    {
                        ends.AddRange(near);
                        continue;
                    }
                    // Rail posts carried the long run of handrail, and the
                    // courts already have a shared, simplified timber frame.
                    if (near.Length == 1 && Rail(near[0]) && levels.Length == 2 &&
                        near[0].localToWorldMatrix == end.localToWorldMatrix)
                        ReplaceWash(end, near[0].GetComponent<MeshFilter>().sharedMesh);
                    else if (levels.Length == 2 && near.Any(r =>
                        r.name.StartsWith("Wash Lace doorstep ", StringComparison.Ordinal)))
                        JoinWash(end, near, end.name + " landings", true);
                    else if (levels.Length >= 3 && near.Any(IsLoom) && previous.Length != 0)
                    {
                        // Capture the coarse arch here before fitting the full
                        // ribs to the approach. Only the latter needs close trim.
                        FitWings(near, previous);
                        JoinWash(end, previous, end.name + " court");
                        RetainClothFrames(near, levels[1].renderers);
                    }
                    ends.Add(end);
                }
                JoinWash(target, ends, "Quarter " + index + " market", minimum: cradles ? 3.5f : 0f,
                    preserve: cradles ? new HashSet<Renderer>(linked.Where(x => Rail(x.levels[0].renderers[0]))
                        .Select(x => x.levels.Last().renderers[0])) : null);
                continuous.UnionWith(linked.Select(x => x.group));
                // Leave the final model visible beyond both switching radii,
                // including the widest lens at bias one.
                marketReach.Add(target, (Mathf.Sqrt(driver.leaveSquared[index]) +
                    Vector3.Distance(target.bounds.center, driver.centers[index]) + 16f) * 2.98f);
            }
        }

        // Several storeys separate the reed bed from the hanging canopy.
        // Keep the upper strands intact in the middle view. The simplified
        // ground mesh used to lose the whole upper outline in one step.
        void FitSamphire((LODGroup group, LOD[] levels)[] candidates)
        {
            foreach (var item in candidates)
            {
                var levels = item.levels;
                if (levels.Length != 3 || levels[0].renderers.Length != 1 ||
                    levels[1].renderers.Length != 1) continue;
                var near = levels[0].renderers[0] as MeshRenderer;
                var mid = levels[1].renderers[0] as MeshRenderer;
                if (!near || !mid || near.name != "12 Samphire and reed" ||
                    !near.sharedMaterial || near.sharedMaterial.name != "Nacre" ||
                    near.sharedMaterial != mid.sharedMaterial || near.additionalVertexStreams ||
                    mid.additionalVertexStreams || near.isPartOfStaticBatch || mid.isPartOfStaticBatch ||
                    near.localToWorldMatrix != mid.localToWorldMatrix ||
                    !near.TryGetComponent(out MeshFilter src) || !mid.TryGetComponent(out MeshFilter dst) ||
                    !dst.sharedMesh || !src.sharedMesh) continue;
                var mesh = src.sharedMesh;
                if (!mesh.isReadable || mesh.subMeshCount != 1 || mesh.GetTopology(0) != MeshTopology.Triangles)
                    continue;
                var positions = mesh.vertices;
                var indices = mesh.triangles;
                var strands = new List<int>();
                bool gap = true;
                for (int i = 0; i < indices.Length; i += 3)
                {
                    float a = positions[indices[i]].y;
                    float b = positions[indices[i + 1]].y;
                    float c = positions[indices[i + 2]].y;
                    if (a < 3 && b < 3 && c < 3) continue;
                    if (a < 17 || b < 17 || c < 17) { gap = false; break; }
                    strands.Add(indices[i]);
                    strands.Add(indices[i + 1]);
                    strands.Add(indices[i + 2]);
                }
                // Fall back to the authored view if the planting has been reworked.
                if (!gap || strands.Count == 0 || strands.Count == indices.Length) continue;
                var crown = Compact(mesh, strands.ToArray());
                crown.name = "Samphire canopy";
                ReplaceWash(mid, crown);
            }
        }

        // These quarters span multiple local cutoffs. Their old combined
        // models dropped the bracing and roof openings in a single frame.
        void FitCrossings((LODGroup group, LOD[] levels)[] candidates, Renderer[] distant, KeelDistance driver)
        {
            if (!driver) return;
            foreach (int index in new[] { 11, 324 })
            {
                if (index >= distant.Length || driver.starts.Length <= index + 1) continue;
                bool bridge = index == 324;
                var target = distant[index];
                if (!target || !target.sharedMaterial ||
                    target.sharedMaterial.name != (bridge ? "The Needle" : "Lockwater daylight")) continue;
                var members = new HashSet<Renderer>(driver.details.Skip(driver.starts[index])
                    .Take(driver.starts[index + 1] - driver.starts[index]));
                if (members.Count != (bridge ? 22 : 42)) continue;
                var linked = candidates.Where(x => x.levels[0].renderers.Any(members.Contains)).ToArray();
                if (linked.Length != 4) continue;
                var covered = linked.SelectMany(x => x.levels).SelectMany(l => l.renderers).ToArray();
                var extras = members.Except(covered).ToArray();
                if (covered.Length != members.Count - extras.Length || covered.Any(r => !members.Contains(r)) ||
                    (bridge ? extras.Length != 1 || extras[0].name != "Wash Needle stone shoes" : extras.Length != 0))
                    continue;
                bool Eligible(Renderer r) => r is MeshRenderer mr && mr && !mr.additionalVertexStreams &&
                    !r.isPartOfStaticBatch && !r.HasPropertyBlock() && r.sharedMaterials.Length == 1 && r.sharedMaterial &&
                    (r.sharedMaterial == target.sharedMaterial || r.sharedMaterial.name == target.sharedMaterial.name + " (checked faces)") &&
                    r.TryGetComponent(out MeshFilter f) && f.sharedMesh && f.sharedMesh.isReadable &&
                    f.sharedMesh.subMeshCount == 1 && f.sharedMesh.GetTopology(0) == MeshTopology.Triangles;
                if (!Eligible(target) || !members.All(Eligible)) continue;
                // Keep the full transverse webs but use the intermediate pivot
                // assemblies. Vela has complete stair and rib profiles already.
                var parts = linked.SelectMany(x => bridge ? x.levels[x.levels.Length - 2].renderers :
                    x.levels.Last().renderers).Concat(extras).ToArray();
                if (parts.Length != (bridge ? 12 : 4)) continue;
                JoinWash(target, parts, "Quarter " + index + " crossing", minimum: bridge ? 2.5f : 2.25f);
                continuous.UnionWith(linked.Select(x => x.group));
                // A separate fittings cutoff can hide the entire combined
                // mesh before Survey enables it. Skyline owns its far profile.
                skyline.Add(target);
                skyline.UnionWith(extras);
            }
        }

        // The western weather shed, net loft and quay shops occupy one whole
        // quarter. The old hull approximation stripped out their storefronts.
        // Select connected members from the same 22 buildings and fittings at
        // each distance, in the coordinate frame of the actual destination.
        void FitShedRow((LODGroup group, LOD[] levels)[] candidates, Renderer[] distant, KeelDistance driver)
        {
            const int index = 12;
            if (!driver || distant.Length <= index || driver.starts.Length <= index + 1) return;
            var district = distant[index];
            if (!district || !district.sharedMaterial || district.sharedMaterial.name != "Lockwater daylight") return;
            var members = driver.details.Skip(driver.starts[index])
                .Take(driver.starts[index + 1] - driver.starts[index]).ToHashSet();
            if (members.Count != 45) return;
            var linked = candidates.Where(c => c.levels[0].renderers.Any(members.Contains)).ToArray();
            if (linked.Length != 1 || linked[0].levels.Length != 3) return;
            var levels = linked[0].levels;
            var near = levels[0].renderers;
            var middle = levels[1].renderers;
            if (near.Length != 22 || middle.Length != near.Length || levels[2].renderers.Length != 1 ||
                !members.SetEquals(levels.SelectMany(l => l.renderers))) return;
            foreach (var r in members.Append(district))
            {
                if (!(r is MeshRenderer mr) || !mr || mr.additionalVertexStreams || r.isPartOfStaticBatch ||
                    r.HasPropertyBlock() || r.sharedMaterials.Length != 1 || !r.sharedMaterial ||
                    (r.sharedMaterial != district.sharedMaterial && r.sharedMaterial.name != "Lockwater daylight (checked faces)") ||
                    !r.TryGetComponent(out MeshFilter filter) || !filter.sharedMesh || !filter.sharedMesh.isReadable ||
                    filter.sharedMesh.subMeshCount != 1 || filter.sharedMesh.GetTopology(0) != MeshTopology.Triangles) return;
            }
            if (near[0].name != "Teku - western weather shed" ||
                !near.Any(r => r.name == "Naku - drying net and window bays")) return;
            for (int i = 0; i < near.Length; i++)
                if (middle[i].name != "Across - " + near[i].name) return;
            for (int i = 0; i < near.Length; i++)
            {
                var source = near[i].GetComponent<MeshFilter>().sharedMesh;
                var keep = LongMembers(source, near[i].localToWorldMatrix, .60f);
                var piece = keep.Length > 0 ? Compact(source, keep) : source;
                var part = new Mesh { name = near[i].name + " frontage", indexFormat = piece.indexFormat };
                temporary.Add(part);
                part.CombineMeshes(new[] { new CombineInstance { mesh = piece,
                    transform = middle[i].worldToLocalMatrix * near[i].localToWorldMatrix } }, true, true);
                if (part.GetIndexCount(0) != piece.GetIndexCount(0)) throw new InvalidDataException(part.name);
                part.RecalculateBounds();
                ReplaceWash(middle[i], part);
            }
            JoinWash(levels[2].renderers[0], near, "Weather shed row", minimum: 1.50f);
            JoinWash(district, near, "Quarter 12 shed row", minimum: 2.50f);
            continuous.Add(linked[0].group);
            skyline.Add(district);
        }

        internal static KeelDistant FitWash(LODGroup[] groups, Renderer[] distant, KeelDistance driver)
        {
            var scope = new KeelDistant();
            try
            {
                var candidates = groups.Where(g => g && g.enabled && g.lodCount > 1 && g.fadeMode == LODFadeMode.None)
                    .Select(g => (group: g, levels: g.GetLODs())).ToArray();
                scope.FitMarketDistricts(candidates, distant, driver);
                scope.FitCrossings(candidates, distant, driver);
                scope.FitShedRow(candidates, distant, driver);
                scope.FitSamphire(candidates);
                foreach (int index in new[] { 295, 504, 450, 451, 3, 6, 8, 9, 238, 497 })
                {
                    if (!driver || index >= distant.Length || driver.starts.Length <= index + 1) continue;
                    var target = distant[index];
                    bool cantor = index == 450 || index == 451;
                    if (!target || !target.sharedMaterial) continue;
                    bool fluted = index < 10 || index == 238 || index == 497;
                    if (fluted ? target.sharedMaterial.name != (index == 497 ? "Byssus" : index == 238 ? "Window light" : "Pale bank") :
                        cantor ? target.sharedMaterial.name != "Watch" :
                        target.sharedMaterial.shader.name != "Nightjar/Second Wash") continue;
                    bool Eligible(Renderer r) => r is MeshRenderer mr && mr && !mr.additionalVertexStreams &&
                        !r.isPartOfStaticBatch && r.sharedMaterials.Length == 1 && r.sharedMaterial == target.sharedMaterial &&
                        r.TryGetComponent(out MeshFilter filter) && filter.sharedMesh && filter.sharedMesh.isReadable &&
                        filter.sharedMesh.subMeshCount == 1 && filter.sharedMesh.GetTopology(0) == MeshTopology.Triangles;
                    if (!Eligible(target)) continue;
                    var old = target.GetComponent<MeshFilter>().sharedMesh;
                    int faces = index == 450 ? 532 : index == 451 ? 347 : index == 295 ? 784 : 82;
                    int groupCount = index == 450 ? 5 : index == 451 ? 3 : index == 295 ? 11 : 3;
                    int singles = index == 450 ? 7 : index == 451 ? 5 : index == 295 ? 1 : 0;
                    if (fluted)
                    {
                        groupCount = index == 497 ? 2 : index == 238 ? 16 : index == 9 ? 10 : index == 3 ? 23 : 24;
                        singles = index == 238 ? 5 : index == 3 ? 1 : 0;
                        if (old.name.Replace("(Clone)", "") != "Quarter " + index.ToString("000") +
                            (index == 9 ? " rolled lips" : "")) continue;
                    }
                    else if (old.name.Replace("(Clone)", "") != "Quarter " + index ||
                             old.GetIndexCount(0) != faces * 3) continue;
                    var members = new HashSet<Renderer>(driver.details.Skip(driver.starts[index])
                        .Take(driver.starts[index + 1] - driver.starts[index]));
                    var linked = candidates.Where(x => x.levels[0].renderers.Any(members.Contains)).ToArray();
                    if (linked.Length != groupCount || linked.Any(x => x.levels.Last().renderers.Length != 1)) continue;
                    var covered = linked.SelectMany(x => x.levels).SelectMany(l => l.renderers).ToArray();
                    var extras = members.Except(covered).ToArray();
                    if (covered.Any(r => !members.Contains(r)) || covered.Distinct().Count() != covered.Length ||
                        !members.All(Eligible) || extras.Length != singles) continue;
                    var ends = linked.Select(x => x.levels.Last().renderers[0]).ToArray();
                    if (fluted)
                    {
                        if (!scope.FitFlutes(index, linked.Select(x=>x.levels).ToArray())) continue;
                        scope.JoinWash(target, ends.Concat(extras), "Quarter " + index.ToString("000") + " fluted");
                        scope.skyline.Add(target);
                        // Single objects such as the Sounding chamber receive
                        // their own Fittings cutoff outside the authored groups.
                        // The quarter already owns their visibility.
                        scope.skyline.UnionWith(extras);
                        scope.continuous.UnionWith(linked.Select(x => x.group));
                        continue;
                    }
                    if (cantor)
                    {
                        // Keep the sounding forks, masts, inlaid paths, nursery and
                        // signposts in one draw, using the same paint and transforms.
                        var cranes = linked.Where(x => x.levels[0].renderers[0].name.StartsWith("Cantor Guard ", StringComparison.Ordinal)).ToArray();
                        if (cranes.Length != 1 || cranes[0].levels.Length != 3 ||
                            !cranes[0].levels[1].renderers.All(r => r.GetComponent<MeshFilter>().sharedMesh.name.EndsWith(" lattice", StringComparison.Ordinal))) continue;
                        scope.JoinWash(target, ends.Concat(extras), "Quarter " + index + " lattice");
                        scope.skyline.Add(target);
                        scope.continuous.UnionWith(linked.Select(x => x.group));
                        continue;
                    }
                    if (extras.Any(r => r.name != "Wash Tea for two")) continue;
                    if (ends.Count(r => r.GetComponent<MeshFilter>().sharedMesh.name.EndsWith(" raft frames", StringComparison.Ordinal))
                        != (index == 295 ? 1 : 2)) continue;

                    foreach (var item in linked)
                    {
                        var levels = item.levels;
                        var end = levels.Last().renderers[0];
                        // Preserve the two bends, the descent, the quay deck
                        // and all three fabric roofs with their supporting posts.
                        if (end.name != "Long view 112" && end.name != "Long view 804" &&
                            end.name != "Long view 1385") continue;
                        scope.JoinWash(end, levels[levels.Length - 2].renderers, end.name + " shore");
                    }
                    scope.JoinWash(target, ends.Concat(extras), "Quarter " + index + " wash frames");
                    scope.continuous.UnionWith(linked.Select(x => x.group));
                }
                return scope;
            }
            catch { scope.Dispose(); throw; }
        }

        void JoinWash(Renderer target, IEnumerable<Renderer> sources, string name, bool frame = false, float minimum = 0f,
            HashSet<Renderer> preserve = null)
        {
            var pieces = new List<CombineInstance>();
            foreach (var r in sources)
            {
                // WashSink stores only the bowls and individual shells in
                // Sorting. The tables are separate from these close props.
                if (r.name == "Wash Sorting") continue;
                var part = frame ? CourtFrame(r) : r.GetComponent<MeshFilter>().sharedMesh;
                if (minimum > 0f && (preserve == null || !preserve.Contains(r)))
                {
                    var keep = LongMembers(part, r.localToWorldMatrix, minimum);
                    if (keep.Length == 0) continue;
                    part = Compact(part, keep);
                }
                pieces.Add(new CombineInstance { mesh = part,
                    transform = target.worldToLocalMatrix * r.localToWorldMatrix });
            }
            var joined = new Mesh { name = name,
                indexFormat = pieces.Sum(p => p.mesh.vertexCount) >= 65535 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
            temporary.Add(joined);
            joined.CombineMeshes(pieces.ToArray(), true, true);
            joined.RecalculateBounds();
            if (joined.vertexCount == 0 || joined.GetIndexCount(0) != pieces.Sum(p => (int)p.mesh.GetIndexCount(0)))
                throw new InvalidOperationException("Incomplete shoreline " + name);
            ReplaceWash(target, joined);
        }

        void ReplaceWash(Renderer target, Mesh joined)
        {
            var dst = target.GetComponent<MeshFilter>();
            if (!originals.ContainsKey(dst)) originals.Add(dst, dst.sharedMesh);
            var prior = target.localBounds;
            dst.sharedMesh = joined;
            if (target.localBounds.Contains(joined.bounds.min) && target.localBounds.Contains(joined.bounds.max)) return;
            washBounds.Add(target, prior);
            prior.Encapsulate(joined.bounds);
            prior.Expand(.002f);
            target.localBounds = prior;
        }

        // A batea stays legible by the grid connecting its floats. Reducing the
        // grid again leaves disconnected drums, especially from above the water.
        // Share the first coarse meshes until the cluster becomes one draw.
        // One cluster also includes a shell foot. Include its full coarse shape.
        void FitRafts(LODGroup[] groups)
        {
            foreach (var group in groups)
            {
                if (!group || group.lodCount < 3 || group.lodCount > 4) continue;
                var levels = group.GetLODs();
                if (!levels[0].renderers.Any(r => r && r.name.StartsWith("Wash Batea ", StringComparison.Ordinal))) continue;
                var end = levels.Last().renderers;
                var parts = levels[1].renderers;
                if (end.Length != 1 || parts.Length == 0 || !end[0] || !end[0].sharedMaterial) continue;
                bool Eligible(Renderer r)
                {
                    return r is MeshRenderer mr && mr && !mr.additionalVertexStreams && !mr.isPartOfStaticBatch &&
                        mr.sharedMaterial == end[0].sharedMaterial && mr.sharedMaterials.Length == 1 && mr.lightmapIndex < 0 &&
                        mr.TryGetComponent(out MeshFilter f) && !originals.ContainsKey(f) &&
                        f.sharedMesh && f.sharedMesh.isReadable && f.sharedMesh.subMeshCount == 1 &&
                        f.sharedMesh.GetTopology(0) == MeshTopology.Triangles;
                }
                if (!Eligible(end[0]) || !parts.All(Eligible)) continue;
                var far = end[0].GetComponent<MeshFilter>();
                var source = parts.Select(r => r.GetComponent<MeshFilter>()).ToArray();
                if (source.Any(f => !f.sharedMesh.name.StartsWith("Wash far Batea ", StringComparison.Ordinal) &&
                                    !f.sharedMesh.name.StartsWith("Wash far Shell foot ", StringComparison.Ordinal))) continue;
                var aliases = new Dictionary<MeshFilter, Mesh>();
                // The dropper spindle and its sleeve remain visible from swimming
                // height. Keep their original faces, leaving only the small
                // individual shells for the close model.
                foreach (var part in source)
                {
                    var grid = part.sharedMesh;
                    if (!grid.name.StartsWith("Wash far Batea ", StringComparison.Ordinal)) continue;
                    var near = levels[0].renderers.Single(r => r && r.name == grid.name.Replace("Wash far ", "Wash "));
                    if (!Eligible(near) || near.localToWorldMatrix != part.transform.localToWorldMatrix)
                        throw new InvalidOperationException("Changed raft layout " + near.name);
                    var full = near.GetComponent<MeshFilter>().sharedMesh;
                    var v = full.vertices;
                    var indices = full.triangles;
                    var keep = new List<int>();
                    // These are the two cap planes of each authored type in
                    // Second Wash. Tall corner posts are already in the grid.
                    int Plane(int i)
                    {
                        float y = v[i].y;
                        if (Mathf.Abs(y - .058f) < .0002f || Mathf.Abs(y + 3.052f) < .0002f) return 1;
                        if (Mathf.Abs(y + .302f) < .0002f || Mathf.Abs(y + 2.662f) < .0002f) return 2;
                        return 0;
                    }
                    int spindles = 0, sleeves = 0;
                    for (int j = 0; j < indices.Length; j += 3)
                    {
                        int p = Plane(indices[j]);
                        if (p == 0 || Plane(indices[j + 1]) != p || Plane(indices[j + 2]) != p) continue;
                        if (p == 1) spindles++; else sleeves++;
                        keep.Add(indices[j]);
                        keep.Add(indices[j + 1]);
                        keep.Add(indices[j + 2]);
                    }
                    if (spindles != 35 * 24 || sleeves != 35 * 28)
                        throw new InvalidOperationException("Changed shell lines " + grid.name);
                    var lines = Compact(full, keep.ToArray());
                    var fixedGrid = new Mesh { name = grid.name,
                        indexFormat = grid.vertexCount + lines.vertexCount >= 65535 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
                    temporary.Add(fixedGrid);
                    fixedGrid.CombineMeshes(new[] { new CombineInstance { mesh = grid }, new CombineInstance { mesh = lines } }, true, false);
                    fixedGrid.RecalculateBounds();
                    aliases.Add(part, fixedGrid);
                }
                Mesh Coarse(MeshFilter part) => aliases.TryGetValue(part, out var mesh) ? mesh : part.sharedMesh;
                if (levels.Length == 4)
                {
                    var targets = levels[2].renderers;
                    if (targets.Length != parts.Length || !targets.All(Eligible)) continue;
                    foreach (var r in targets)
                    {
                        var f = r.GetComponent<MeshFilter>();
                        var model = source.FirstOrDefault(x => "Gossamer " + x.sharedMesh.name == f.sharedMesh.name);
                        if (!model || model.transform.localToWorldMatrix != f.transform.localToWorldMatrix) break;
                        aliases.Add(f, Coarse(model));
                    }
                    if (aliases.Count != parts.Length * 2 || aliases.Values.Distinct().Count() != parts.Length) continue;
                }

                var joined = new Mesh { name = far.sharedMesh.name + " raft frames",
                    indexFormat = source.Sum(f => Coarse(f).vertexCount) >= 65535 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
                temporary.Add(joined);
                joined.CombineMeshes(source.Select(f => new CombineInstance {
                    mesh = Coarse(f), transform = end[0].worldToLocalMatrix * f.transform.localToWorldMatrix
                }).ToArray(), true, true);
                joined.RecalculateBounds();
                if (joined.vertexCount == 0 || joined.GetIndexCount(0) != source.Sum(f => (int)Coarse(f).GetIndexCount(0)))
                    throw new InvalidOperationException("Incomplete raft " + group.name);
                aliases.Add(far, joined);
                foreach (var pair in aliases)
                {
                    originals.Add(pair.Key, pair.Key.sharedMesh);
                    pair.Key.sharedMesh = pair.Value;
                }
            }
        }

        // Cantor's low model was drawn with seven mast bays instead of eleven
        // and eleven boom panels instead of eighteen. Match entire members
        // in the original frame so the joints stay put while approaching.
        bool FitCantor(Renderer[] near, Renderer[] middle, Material paint)
        {
            if (near.Length != middle.Length || near.Length == 0) return false;
            var matches = new List<(MeshFilter dst, Mesh src, int[] faces)>();
            foreach (var r in near)
            {
                if (!(r is MeshRenderer mr) || !mr || mr.isPartOfStaticBatch || mr.additionalVertexStreams ||
                    !(r.name.StartsWith("Cantor Guard ", StringComparison.Ordinal) ||
                      r.name.StartsWith("Cantor Voice ", StringComparison.Ordinal)) ||
                    r.sharedMaterial != paint || r.sharedMaterials.Length != 1 ||
                    !r.TryGetComponent(out MeshFilter f) || !f.sharedMesh) return false;
                var src = f.sharedMesh;
                if (!src.isReadable || src.subMeshCount != 1 || src.GetTopology(0) != MeshTopology.Triangles)
                    return false;
                string expected = "Cantor far " + r.name.Substring("Cantor ".Length);
                var mate = middle.FirstOrDefault(m => m.transform.parent == r.transform &&
                    m.GetComponent<MeshFilter>().sharedMesh.name == expected);
                if (!mate || mate.localToWorldMatrix != r.localToWorldMatrix) return false;
                var dst = mate.GetComponent<MeshFilter>();
                if (originals.ContainsKey(dst) || matches.Any(x => x.dst == dst)) return false;
                // Keep ladder treads and the slender stay cables. Drop small
                // shaft hardware and the collars around each handrail post.
                var faces = LongMembers(src, r.localToWorldMatrix, .48f);
                if (faces.Length == 0) return false;
                matches.Add((dst, src, faces));
            }
            foreach (var m in matches)
            {
                var frame = Compact(m.src, m.faces);
                frame.name = m.src.name + " lattice";
                originals.Add(m.dst, m.dst.sharedMesh);
                m.dst.sharedMesh = frame;
            }
            return true;
        }

        // Vela's old intermediate meshes move the hanging facade and split
        // the verticals at the joints. Start both tiers with complete pieces
        // from the original frame, including the arcs of the winding stairs.
        bool FitBellTower(Renderer[] near, Renderer[] middle, Material paint)
        {
            if (near.Length != middle.Length || near.Length == 0) return false;
            var selected = new List<(MeshFilter dst, Mesh src, int[] faces)>();
            for (int j = 0; j < near.Length; j++)
            {
                var r = near[j];
                var mate = middle[j];
                if (!(r is MeshRenderer model) || !model || model.additionalVertexStreams ||
                    model.isPartOfStaticBatch || r.sharedMaterials.Length != 1 || r.sharedMaterial != paint ||
                    r.localToWorldMatrix != mate.localToWorldMatrix || mate.name != "Across - " + r.name ||
                    !r.TryGetComponent(out MeshFilter f) || !f.sharedMesh || mate.sharedMaterials.Length != 1 ||
                    !mate.TryGetComponent(out MeshFilter dst) || originals.ContainsKey(dst)) return false;
                var mesh = f.sharedMesh;
                if (!mesh.isReadable || mesh.subMeshCount != 1 ||
                    mesh.GetTopology(0) != MeshTopology.Triangles) return false;
                var faces = LongMembers(mesh, r.localToWorldMatrix, .60f);
                if (faces.Length == 0) return false;
                selected.Add((dst, mesh, faces));
            }
            foreach (var item in selected)
            {
                var mesh = Compact(item.src, item.faces);
                mesh.name = item.src.name + " frame";
                originals.Add(item.dst, item.dst.sharedMesh);
                item.dst.sharedMesh = mesh;
            }
            return true;
        }

        void FitHarbourProfiles(LODGroup[] groups)
        {
            foreach (var g in groups)
            {
                if (!g || !g.name.StartsWith("Long view ", StringComparison.Ordinal)) continue;
                var levels = g.GetLODs();
                if (levels.Length < 2 || levels.Length > 3 || levels.Last().renderers.Length != 1) continue;
                var near = levels[0].renderers;
                if (near.Length == 0 || !near[0]) continue;
                bool gallery = near[0].name == "Vela - outer galleries";
                bool tower = near[0].name == "Vela - winding stair 1" || near[0].name == "Vela - the six tide ribs";
                bool crane = near[0].name.StartsWith("Cantor Guard ", StringComparison.Ordinal);
                bool docks = IsReturnWalk(near);
                bool rails = KeelAspect.IsBeaconWalk(near) && levels.Length == 2;
                if (!gallery && !tower && !crane && !docks && !rails) continue;

                var target = levels.Last().renderers[0];
                var sources = levels[levels.Length - 2].renderers;
                if (!target || target.isPartOfStaticBatch || !(target is MeshRenderer final) || final.additionalVertexStreams || !target.sharedMaterial ||
                    !target.TryGetComponent(out MeshFilter dst) || !dst.sharedMesh ||
                    sources.Length == 0 || sources.Any(r => !r || r.isPartOfStaticBatch ||
                    !(r is MeshRenderer member) || member.additionalVertexStreams ||
                    r.sharedMaterial != target.sharedMaterial || r == target ||
                    !r.TryGetComponent(out MeshFilter f) || !f.sharedMesh ||
                    !f.sharedMesh.isReadable || f.sharedMesh.subMeshCount != 1)) continue;
                if (originals.ContainsKey(dst)) continue;
                bool lattice = crane && levels.Length == 3 && FitCantor(near, sources, target.sharedMaterial);
                bool bellFrame = tower && levels.Length == 3 && FitBellTower(near, sources, target.sharedMaterial);
                // Keep the facade, arcade and winding drums together at the
                // second handoff. Only consolidate the draws into one mesh.
                bool combineOnly = lattice || (bellFrame && near[0].name == "Vela - winding stair 1");
                var parts = new List<CombineInstance>();
                foreach (var r in sources)
                {
                    var src = r.GetComponent<MeshFilter>().sharedMesh;
                    // Hold the gallery railing and the stair flights. On the
                    // returns retain timber spans, tents and their vertical piles.
                    float limit = rails ? .50f : gallery ? .85f : crane ? 1.1f : docks ? 1.75f :
                        bellFrame ? 2.15f : 1.25f;
                    if (combineOnly)
                    {
                        parts.Add(new CombineInstance { mesh = src,
                            transform = target.worldToLocalMatrix * r.localToWorldMatrix });
                        continue;
                    }
                    var indices = LongMembers(src, r.localToWorldMatrix, limit);
                    if (indices.Length == 0) continue;
                    parts.Add(new CombineInstance { mesh = Compact(src, indices),
                        transform = target.worldToLocalMatrix * r.localToWorldMatrix });
                }
                if (parts.Count == 0) continue;
                var profile = new Mesh { name = dst.sharedMesh.name + " supports",
                    indexFormat = parts.Sum(p => p.mesh.vertexCount) >= 65535 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
                temporary.Add(profile);
                profile.CombineMeshes(parts.ToArray(), true, true);
                profile.RecalculateBounds();
                if (profile.vertexCount == 0 || profile.GetIndexCount(0) != parts.Sum(p => (int)p.mesh.GetIndexCount(0)))
                    throw new InvalidOperationException("Incomplete harbour profile " + g.name);
                // Combined inputs are also the active middle tier.
                if (!combineOnly) foreach (var part in parts)
                {
                    temporary.Remove(part.mesh);
                    UnityEngine.Object.DestroyImmediate(part.mesh);
                }
                originals.Add(dst, dst.sharedMesh);
                dst.sharedMesh = profile;
            }
        }

        internal static bool IsReturnWalk(Renderer[] near)
        {
            return near.Any(r => r && r.name.Length == 9 &&
                r.name.StartsWith("Return ", StringComparison.Ordinal) &&
                int.TryParse(r.name.Substring(7), out int id) && id >= 1 && id <= 20);
        }

        // Called on a build copy after fitting the market, walls and forest.
        // The original district switch continues to own the renderer.
        internal static void PrepareSkyline(KeelDistance driver, Renderer[] districts, Mesh[] prior)
        {
            var scope = new KeelDistant();
            var ids = new List<int>();
            var close = new List<Mesh>();
            var far = new List<Mesh>();
            var filters = new List<MeshFilter>();
            var enter = new List<float>();
            var leave = new List<float>();
            for (int i = 0; i < districts.Length; i++)
            {
                var r = districts[i];
                if (!r || !r.TryGetComponent(out MeshFilter filter) || r.isPartOfStaticBatch ||
                    r.GetComponent<MeshCollider>() || r.sharedMaterials.Length != 1 ||
                    !r.sharedMaterial || r.sharedMaterial.renderQueue > 2500 ||
                    !(r is MeshRenderer mr) || mr.additionalVertexStreams) continue;
                var mesh = filter.sharedMesh;
                var old = prior[i];
                if (!mesh || !old || mesh == old || !mesh.isReadable || mesh.subMeshCount != 1 ||
                    old.subMeshCount != 1 || mesh.GetTopology(0) != MeshTopology.Triangles ||
                    mesh.GetIndexCount(0) < 30000 || old.GetIndexCount(0) * 2 > mesh.GetIndexCount(0)) continue;
                float radius = Vector3.Distance(driver.centers[i], r.bounds.center) + r.bounds.extents.magnitude;
                float inner = Mathf.Ceil(780f + radius);
                float outer = inner + 96f;
                if (Mathf.Sqrt(driver.leaveSquared[i]) + 64f >= inner) continue;
                var reduced = scope.Taper(r, mesh, .6f);
                if (reduced == mesh) continue;
                reduced.name = mesh.name + " skyline";
                filters.Add(filter);
                close.Add(mesh);
                far.Add(reduced);
                ids.Add(i);
                enter.Add(inner * inner);
                leave.Add(outer * outer);
            }
            driver.skylineFilters = filters.ToArray();
            driver.skylineDetailed = close.ToArray();
            driver.skylineReduced = far.ToArray();
            driver.skylineDistricts = ids.ToArray();
            driver.skylineEntry = enter.ToArray();
            driver.skylineExit = leave.ToArray();
        }

        // Unity can select even the last native LOD while a low-quality,
        // wide-angle camera is among the piles. Keep the original visual
        // meshes in both slots locally. The existing one-filter-per-frame
        // controller hands them back beyond the visible dive approach.
        internal static void PrepareBanks(KeelDistance driver, LODGroup[] groups)
        {
            var banks = groups.Where(g => g && g.lodCount == 3)
                .Select(g => g.GetLODs()).Where(l => l[0].renderers.Length > 0 &&
                    l[0].renderers.All(r => r && r.name.StartsWith("Holdfast - bank", StringComparison.Ordinal))).ToArray();
            if (banks.Length == 0) return;

            // Anchor the complete family to a single existing distance point.
            // The containing districts have very different centres.
            var footprint = banks[0][0].renderers[0].bounds;
            foreach (var levels in banks)
                foreach (var r in levels[0].renderers) footprint.Encapsulate(r.bounds);
            int anchor = Enumerable.Range(0, driver.centers.Length)
                .OrderBy(i => (driver.centers[i] - footprint.center).sqrMagnitude).First();
            var origin = driver.centers[anchor];
            var ids = driver.skylineDistricts.ToList();
            var filters = driver.skylineFilters.ToList();
            var detailed = driver.skylineDetailed.ToList();
            var reduced = driver.skylineReduced.ToList();
            var entry = driver.skylineEntry.ToList();
            var exit = driver.skylineExit.ToList();

            foreach (var levels in banks)
            {
                var sources = levels[0].renderers;
                if (levels[1].renderers.Length != sources.Length || levels[2].renderers.Length != 1)
                    throw new InvalidDataException("Changed bank levels " + sources[0].name);
                float span2 = 0;
                foreach (var r in sources)
                {
                    var world = r.localToWorldMatrix;
                    foreach (var v in r.GetComponent<MeshFilter>().sharedMesh.vertices)
                        span2 = Mathf.Max(span2, (world.MultiplyPoint3x4(v) - origin).sqrMagnitude);
                }
                // Preserve 52 m of clearance even when the swimmer has
                // crossed two 8 m sampling intervals before this slot runs.
                float inner = Mathf.Ceil(Mathf.Sqrt(span2) + 52f + 16f);
                float outer = inner + 18f;

                void Protect(Renderer target, Renderer[] parts)
                {
                    if (!target || target.isPartOfStaticBatch || target.GetComponent<Collider>() ||
                        !(target is MeshRenderer mr) || mr.additionalVertexStreams ||
                        !target.TryGetComponent(out MeshFilter dst) || !dst.sharedMesh ||
                        dst.sharedMesh.subMeshCount != 1 || target.sharedMaterials.Length != 1 ||
                        filters.Contains(dst) || parts.Any(r => r.sharedMaterial != target.sharedMaterial))
                        throw new InvalidDataException("Invalid bank renderer " + sources[0].name);

                    Mesh full;
                    if (parts.Length == 1 && target.localToWorldMatrix == parts[0].localToWorldMatrix)
                        full = parts[0].GetComponent<MeshFilter>().sharedMesh;
                    else
                    {
                        var pieces = parts.Select(r => new CombineInstance {
                            mesh = r.GetComponent<MeshFilter>().sharedMesh,
                            transform = target.worldToLocalMatrix * r.localToWorldMatrix }).ToArray();
                        full = new Mesh { name = target.name + " submerged",
                            indexFormat = pieces.Sum(p => p.mesh.vertexCount) >= 65535 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
                        full.CombineMeshes(pieces, true, true);
                        full.RecalculateBounds();
                        if (full.GetIndexCount(0) != pieces.Sum(p => (int)p.mesh.GetIndexCount(0)))
                            throw new InvalidDataException("Incomplete bank " + target.name);
                    }
                    if (!full || full.GetIndexCount(0) <= dst.sharedMesh.GetIndexCount(0))
                        throw new InvalidDataException("Invalid dive profile " + target.name);
                    // Preserve source meshes and the original tier bindings.
                    // Every slot starts with its own ordinary mesh until the
                    // local player's first distance update.
                    filters.Add(dst);
                    detailed.Add(full);
                    reduced.Add(dst.sharedMesh);
                    ids.Add(anchor);
                    entry.Add(inner * inner);
                    exit.Add(outer * outer);
                }

                foreach (var part in sources)
                    Protect(levels[1].renderers.Single(r => r && r.transform.parent == part.transform), new[] { part });
                Protect(levels[2].renderers[0], sources);
            }
            driver.skylineFilters = filters.ToArray();
            driver.skylineDetailed = detailed.ToArray();
            driver.skylineReduced = reduced.ToArray();
            driver.skylineDistricts = ids.ToArray();
            driver.skylineEntry = entry.ToArray();
            driver.skylineExit = exit.ToArray();
        }

        // The 112-degree view at bias one otherwise changes the pearlescent
        // lip while the viewer is still on the bridge. Protect a physical
        // radius without extending the high tier across the whole vessel.
        internal static void PrepareMending(KeelDistance driver, LODGroup[] groups)
        {
            var shells = groups.Where(g => g && g.lodCount == 2)
                .Select(g => g.GetLODs()).Where(l => l[0].renderers.Any(r => r && r.name == "Slings Mending shell")).ToArray();
            if (shells.Length == 0) return;
            var levels = shells.Single();
            var inside = levels[0].renderers.Single() as MeshRenderer;
            var outside = levels[1].renderers.Single() as MeshRenderer;
            if (!inside || !outside || outside.isPartOfStaticBatch || outside.GetComponent<Collider>() ||
                inside.additionalVertexStreams || outside.additionalVertexStreams ||
                inside.localToWorldMatrix != outside.localToWorldMatrix ||
                inside.sharedMaterials.Length != 1 || outside.sharedMaterials.Length != 1 ||
                inside.sharedMaterial != outside.sharedMaterial ||
                !inside.TryGetComponent(out MeshFilter source) || !source.sharedMesh ||
                !outside.TryGetComponent(out MeshFilter target) || !target.sharedMesh ||
                source.sharedMesh.subMeshCount != 1 || target.sharedMesh.subMeshCount != 1 ||
                driver.skylineFilters.Contains(target) ||
                (inside.bounds.center - outside.bounds.center).sqrMagnitude > .0001f ||
                (inside.bounds.size - outside.bounds.size).sqrMagnitude > .0001f)
                throw new System.IO.InvalidDataException("Changed Mending shell bindings");

            var center = inside.bounds.center;
            int anchor = Enumerable.Range(0, driver.centers.Length)
                .OrderBy(i => (driver.centers[i] - center).sqrMagnitude).First();
            if ((driver.centers[anchor] - center).sqrMagnitude > 20f * 20f)
                throw new System.IO.InvalidDataException("Mending shell has no nearby distance anchor");

            // Reuse the actual shell. Keep its collider on the original object.
            // Leave a 24 m band between changes for a walking group.
            driver.skylineFilters = driver.skylineFilters.Concat(new[] { target }).ToArray();
            driver.skylineDetailed = driver.skylineDetailed.Concat(new[] { source.sharedMesh }).ToArray();
            driver.skylineReduced = driver.skylineReduced.Concat(new[] { target.sharedMesh }).ToArray();
            driver.skylineDistricts = driver.skylineDistricts.Concat(new[] { anchor }).ToArray();
            driver.skylineEntry = driver.skylineEntry.Concat(new[] { 1300f * 1300f }).ToArray();
            driver.skylineExit = driver.skylineExit.Concat(new[] { 1324f * 1324f }).ToArray();
        }

        Mesh Taper(Renderer r, Mesh fine, float step)
        {
            // Snap coincident corners together in world metres. Keep separate
            // attributes at material, grain, hard normal and UV boundaries.
            var points=fine.vertices;
            var world=r.localToWorldMatrix;
            var local=r.worldToLocalMatrix;
            var cells=new Dictionary<Vector3Int,int>();
            var cell=new int[points.Length];
            var totals=new Vector3[points.Length];
            var counts=new int[points.Length];
            var origin=r.bounds.center;
            for(int i=0;i<points.Length;i++){
                Vector3 delta=world.MultiplyPoint3x4(points[i])-origin;
                var key=Vector3Int.RoundToInt(delta/step);
                if(!cells.TryGetValue(key,out int n)){n=cells.Count;cells.Add(key,n);}
                totals[n]+=delta;
                counts[n]++;
                cell[i]=n;
            }
            for(int i=0;i<cells.Count;i++)totals[i]=local.MultiplyPoint3x4(origin+totals[i]/counts[i]);
            var src=fine.triangles;
            var kept=new List<int>(src.Length/3);
            for(int i=0;i<src.Length;i+=3){
                int a=cell[src[i]],b=cell[src[i+1]],c=cell[src[i+2]];
                if(a==b||b==c||c==a)continue;
                kept.Add(src[i]);kept.Add(src[i+1]);kept.Add(src[i+2]);
            }
            if(kept.Count==0)return fine;
            var map=new Dictionary<int,int>();
            var xyz=new List<Vector3>();
            foreach(int v in kept)if(!map.ContainsKey(v)){
                map.Add(v,xyz.Count);xyz.Add(totals[cell[v]]);
            }
            var output=Compact(fine,kept.ToArray());
            output.SetVertices(xyz);
            output.bounds=fine.bounds;
            return output;
        }

        // Low Road shades both sides and turns its normal toward the eye.
        // A collapsed board can contain a second, darker fascia across its
        // entire top. Keep one two-sided top only for an exact reverse quad.
        static int[] SinglePlankSkin(Mesh mesh, int[] indices)
        {
            if (!mesh.HasVertexAttribute(VertexAttribute.TexCoord3)) return indices;
            var tags = new List<Vector4>();
            mesh.GetUVs(3, tags);
            if (tags.Count != mesh.vertexCount || !tags.Any(t => t.w == 43)) return indices;
            var p = mesh.vertices;
            Vector3 At(int k) => p[indices[k]];
            bool Quad(int k, int tag)
            {
                if (indices[k] != indices[k + 3] || indices[k + 2] != indices[k + 4]) return false;
                for (int i = k; i < k + 6; ++i)
                    if (tags[indices[i]].w != tag || At(i).y != At(k).y) return false;
                return true;
            }
            int dst = 0;
            for (int j = 0; j < indices.Length; j += 3)
            {
                if (j + 12 <= indices.Length && Quad(j, 41) && Quad(j + 6, 43) &&
                    At(j).Equals(At(j + 11)) && At(j + 1).Equals(At(j + 8)) &&
                    At(j + 2).Equals(At(j + 7)) && At(j + 5).Equals(At(j + 6)) &&
                    Vector3.Cross(At(j+1)-At(j), At(j+2)-At(j)).y > .0001f &&
                    Vector3.Cross(At(j+2)-At(j), At(j+5)-At(j)).y > .0001f &&
                    Vector3.Cross(At(j+7)-At(j+6), At(j+8)-At(j+6)).y < -.0001f &&
                    Vector3.Cross(At(j+8)-At(j+6), At(j+11)-At(j+6)).y < -.0001f)
                {
                    Array.Copy(indices, j, indices, dst, 6);
                    dst += 6;
                    j += 9;
                    continue;
                }
                if (j != dst) Array.Copy(indices, j, indices, dst, 3);
                dst += 3;
            }
            if (dst == indices.Length) return indices;
            return indices.Take(dst).ToArray();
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
