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
    // Keep the original, individually culled renderers on the walkways. Across
    // the basin almost every part is visible together. There the same geometry
    // can be submitted in nine spatial groups, with no change to collision.
    public sealed class KeelBeds : IProcessSceneWithReport
    {
        public int callbackOrder => -402;

        public void OnProcessScene(Scene scene, BuildReport report)
        {
            if (scene.path != "Assets/Scenes/Keelhouse.unity" ||
                (EditorApplication.isPlayingOrWillChangePlaymode && !BuildPipeline.isBuildingPlayer))
                return;

            var beds = FindBeds(scene);
            if (beds == null)
            {
                Debug.LogWarning("First Soil layout changed. Keeping the original renderers at all distances.");
                return;
            }
            var level = CreateLevel(beds[0].transform.root.gameObject, beds);
            Debug.Log($"First Soil groups {beds.Length} fixed renderers into {level.GetLODs()[1].renderers.Length} distant sections.");
        }

        internal static MeshRenderer[] FindBeds(Scene scene)
        {
            var roots = scene.GetRootGameObjects();
            var district = roots.Where(g => g.name == "First Soil - Western beds").ToArray();
            if (district.Length != 1 || !district[0].activeInHierarchy || district[0].GetComponent<LODGroup>() ||
                district[0].transform.localToWorldMatrix != Matrix4x4.identity) return null;

            var controllers = roots.SelectMany(g => g.GetComponentsInChildren<KeelDistance>(true)).ToArray();
            if (controllers.Length != 1 || controllers[0].details == null || controllers[0].distant == null) return null;
            var owned = roots.SelectMany(g => g.GetComponentsInChildren<LODGroup>(true))
                .SelectMany(g => g.GetLODs()).SelectMany(l => l.renderers).ToHashSet();
            owned.UnionWith(controllers[0].details);
            owned.UnionWith(controllers[0].distant);
            var beds = district[0].GetComponentsInChildren<MeshRenderer>()
                .Where(r => r.enabled && !owned.Contains(r) && r.sharedMaterial &&
                    r.sharedMaterial.name == "Western silt").ToArray();
            if (beds.Length != 117) return null;
            var first = beds[0];
            foreach (var r in beds)
            {
                if (r.transform.localToWorldMatrix != Matrix4x4.identity || r.sharedMaterial != first.sharedMaterial ||
                    r.sharedMaterials.Length != 1 || r.sharedMaterial.shader.name != "Nightjar/Western Salt" ||
                    r.sharedMaterial.renderQueue != 2000 || r.gameObject.layer != first.gameObject.layer ||
                    r.shadowCastingMode != first.shadowCastingMode || r.receiveShadows != first.receiveShadows ||
                    r.lightProbeUsage != first.lightProbeUsage || r.reflectionProbeUsage != first.reflectionProbeUsage ||
                    r.HasPropertyBlock() || r.forceRenderingOff || r.additionalVertexStreams || r.isPartOfStaticBatch ||
                    GameObjectUtility.GetStaticEditorFlags(r.gameObject) != 0 || r.lightmapIndex != -1 ||
                    r.GetComponentsInParent<MonoBehaviour>(true).Length != 0 ||
                    r.GetComponentInParent<Animator>() || r.GetComponentInParent<Animation>() ||
                    !r.TryGetComponent(out MeshFilter filter)) return null;
                var m = filter.sharedMesh;
                if (!m || !m.isReadable || m.subMeshCount != 1 || m.GetTopology(0) != MeshTopology.Triangles ||
                    m.vertexBufferCount != 1 || m.GetVertexBufferStride(0) != 44 || m.blendShapeCount != 0 ||
                    !m.HasVertexAttribute(VertexAttribute.TexCoord3)) return null;
            }
            return beds;
        }

        internal static LODGroup CreateLevel(GameObject parent, MeshRenderer[] beds)
        {
            var far = new List<Renderer>();
            var area = beds[0].bounds;
            foreach (var cell in beds.GroupBy(r => new Vector2Int(Mathf.FloorToInt((r.bounds.center.x - 345) / 123f),
                                                                  Mathf.FloorToInt((r.bounds.center.z + 735) / 123f))))
            {
                var first = cell.First();
                var bounds = first.bounds;
                foreach (var r in cell) bounds.Encapsulate(r.bounds);
                // Allow for the Western Salt vertex shader's wind displacement.
                bounds.Expand(.25f);
                area.Encapsulate(bounds);
                var inputs = cell.Select(r => new CombineInstance {
                    mesh = r.GetComponent<MeshFilter>().sharedMesh, transform = Matrix4x4.identity
                }).ToArray();
                var mesh = new Mesh { name = $"Western beds {cell.Key.x} {cell.Key.y}", indexFormat = IndexFormat.UInt32 };
                mesh.CombineMeshes(inputs, true, false, false);
                mesh.bounds = bounds;
                mesh.UploadMeshData(false);
                var go = new GameObject(mesh.name) { layer = first.gameObject.layer };
                go.transform.SetParent(parent.transform, false);
                go.AddComponent<MeshFilter>().sharedMesh = mesh;
                var copy = go.AddComponent<MeshRenderer>();
                copy.sharedMaterial = first.sharedMaterial;
                copy.shadowCastingMode = first.shadowCastingMode;
                copy.receiveShadows = first.receiveShadows;
                copy.lightProbeUsage = first.lightProbeUsage;
                copy.reflectionProbeUsage = first.reflectionProbeUsage;
                copy.localBounds = bounds;
                far.Add(copy);
            }
            var group = parent.AddComponent<LODGroup>();
            group.SetLODs(new[] { new LOD(.5f, beds), new LOD(0f, far.ToArray()) });
            group.localReferencePoint = area.center;
            group.size = Mathf.Max(area.size.x, area.size.y, area.size.z);
            return group;
        }
    }
}
