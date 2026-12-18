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
    // Keep positions and normals together for the depth and shadow passes.
    // Move the remaining bytes to a second stream without converting values.
    public sealed class KeelStreams : IProcessSceneWithReport
    {
        // After the hull, beds and spawn passes. Include meshes hidden by the spawn pass.
        public int callbackOrder => -399;

        public void OnProcessScene(Scene scene, BuildReport report)
        {
            if (scene.path != "Assets/Scenes/Keelhouse.unity" ||
                (EditorApplication.isPlayingOrWillChangePlaymode && !BuildPipeline.isBuildingPlayer))
                return;

            var scratch = new Scratch();
            int changed = 0;
            long vertices = 0;
            foreach (var batch in Candidates(scene))
            {
                var replacement = scratch.Split(batch.Key);
                foreach (var f in batch) f.sharedMesh = replacement;
                vertices += replacement.vertexCount;
                changed++;
            }
            Debug.Log($"Keelhouse separated shading data for {vertices} vertices on {changed} meshes.");
        }

        internal static IEnumerable<IGrouping<Mesh, MeshFilter>> Candidates(Scene scene)
        {
            var roots = scene.GetRootGameObjects();
            var shared = roots.SelectMany(g => g.GetComponentsInChildren<MeshCollider>(true))
                .Select(c => c.sharedMesh).ToHashSet();
            shared.UnionWith(roots.SelectMany(g => g.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                .Select(r => r.sharedMesh));
            foreach (var batch in roots.SelectMany(g => g.GetComponentsInChildren<MeshFilter>(true))
                         .Where(f => f.sharedMesh).GroupBy(f => f.sharedMesh))
            {
                var m = batch.Key;
                if (shared.Contains(m) || !m.isReadable || m.vertexCount < 256 || m.vertexBufferCount != 1 ||
                    m.GetVertexBufferStride(0) < 36 || m.subMeshCount != 1 || m.blendShapeCount != 0 ||
                    m.GetTopology(0) != MeshTopology.Triangles || m.GetIndexStart(0) != 0 ||
                    !AssetDatabase.GetAssetPath(m).StartsWith("Assets/Nightjar/Keelhouse/", StringComparison.Ordinal))
                    continue;
                var a = m.GetVertexAttributes();
                if (a.Length < 3 || a[0].attribute != VertexAttribute.Position || a[0].dimension != 3 ||
                    a[0].format != VertexAttributeFormat.Float32 || a[1].attribute != VertexAttribute.Normal ||
                    a[1].dimension != 3 || a[1].format != VertexAttributeFormat.Float32 ||
                    m.GetVertexAttributeOffset(a[2].attribute) != 24 ||
                    m.HasVertexAttribute(VertexAttribute.BlendIndices) || m.HasVertexAttribute(VertexAttribute.BlendWeight))
                    continue;
                // Keep shared meshes shared, including every instance using the same buffer.
                if (batch.Any(f => !f.TryGetComponent(out MeshRenderer r) || !r.gameObject.activeInHierarchy ||
                    r.isPartOfStaticBatch || r.additionalVertexStreams || PrefabUtility.IsPartOfPrefabInstance(r) ||
                    GameObjectUtility.AreStaticEditorFlagsSet(f.gameObject, StaticEditorFlags.BatchingStatic))) continue;
                yield return batch;
            }
        }

        internal sealed class Scratch
        {
            byte[] raw = Array.Empty<byte>(), geometry = Array.Empty<byte>(), shading = Array.Empty<byte>();

            internal Mesh Split(Mesh source)
            {
                var attrs = source.GetVertexAttributes();
                for (int i = 2; i < attrs.Length; i++) attrs[i].stream = 1;
                int count = source.vertexCount, width = source.GetVertexBufferStride(0);
                int rest = width - 24;
                if (raw.Length < width * count) raw = new byte[width * count];
                if (geometry.Length < 24 * count) geometry = new byte[24 * count];
                if (shading.Length < rest * count) shading = new byte[rest * count];
                using (var data = Mesh.AcquireReadOnlyMeshData(source))
                {
                    Unity.Collections.NativeArray<byte>.Copy(data[0].GetVertexData<byte>(0), raw, width * count);
                }
                for (int i = 0; i < count; i++)
                {
                    Buffer.BlockCopy(raw, i * width, geometry, i * 24, 24);
                    Buffer.BlockCopy(raw, i * width + 24, shading, i * rest, rest);
                }
                var mesh = new Mesh { name = source.name, indexFormat = source.indexFormat };
                mesh.SetVertexBufferParams(count, attrs);
                if (mesh.GetVertexBufferStride(0) != 24 || mesh.GetVertexBufferStride(1) != rest)
                    throw new InvalidOperationException("Unexpected vertex padding in " + source.name);
                mesh.SetVertexBufferData(geometry, 0, 0, count * 24, 0);
                mesh.SetVertexBufferData(shading, 0, 0, count * rest, 1);
                mesh.SetIndices(source.GetIndices(0, false), MeshTopology.Triangles, 0, false, (int)source.GetBaseVertex(0));
                mesh.SetSubMesh(0, source.GetSubMesh(0), MeshUpdateFlags.DontRecalculateBounds);
                mesh.bounds = source.bounds;
                return mesh;
            }
        }
    }
}
