using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Nightjar
{
    // Operate only on the build copy, after KeelBeds, KeelBays, KeelArrival and KeelStreams.
    // The desktop comparison uses the same Apply method and restores it with Dispose.
    public sealed class KeelAspect : IProcessSceneWithReport
    {
        public int callbackOrder => -398;

        const string Option = "Nightjar/Keelhouse/Real-time Sun Shadows in Builds";
        static string Preference => "Nightjar.SunShadows." + Application.dataPath;
        internal static bool Realtime => EditorPrefs.GetBool(Preference, false);

        [MenuItem(Option)]
        static void ToggleSun()
        {
            EditorPrefs.SetBool(Preference, !Realtime);
            Menu.SetChecked(Option, Realtime);
            Debug.Log("Keelhouse real-time sun shadows for subsequent builds are " + (Realtime ? "on." : "off."));
        }

        [MenuItem(Option, true)]
        static bool ShowSetting()
        {
            Menu.SetChecked(Option, Realtime);
            return !BuildPipeline.isBuildingPlayer;
        }

        public void OnProcessScene(Scene scene, BuildReport report)
        {
            if (scene.path != "Assets/Scenes/Keelhouse.unity" ||
                (EditorApplication.isPlayingOrWillChangePlaymode && !BuildPipeline.isBuildingPlayer))
                return;
            var roots = scene.GetRootGameObjects();
            var driver = roots.SelectMany(r => r.GetComponentsInChildren<KeelDistance>(true)).SingleOrDefault();
            if (!driver || driver.distant == null || driver.details == null ||
                driver.distant.Any(r => !r) || driver.details.Any(r => !r)) return;

            var controlled = driver.details.ToHashSet();
            var groups = roots.SelectMany(r => r.GetComponentsInChildren<LODGroup>(true))
                .Where(g => g.enabled && g.lodCount >= 2 && g.gameObject.activeInHierarchy).ToArray();
            var renderers = roots.SelectMany(r => r.GetComponentsInChildren<MeshRenderer>(true))
                .Where(r => r.gameObject.activeInHierarchy && (r.enabled || controlled.Contains(r)) &&
                    r.TryGetComponent(out MeshFilter f) && f.sharedMesh).ToArray();
            var root = new GameObject("Keelhouse sun silhouettes");
            SceneManager.MoveGameObjectToScene(root, scene);
            var skylineSources = driver.distant.Select(r => r.GetComponent<MeshFilter>().sharedMesh).ToArray();
            Apply(groups, driver, driver.distant, renderers, Array.Empty<MeshRenderer>(),
                new Dictionary<MeshRenderer, MeshRenderer>(), new Dictionary<Renderer, LODGroup>(), root);
            KeelDistant.PrepareSkyline(driver, driver.distant, skylineSources);
            KeelDistant.PrepareBanks(driver, groups);
            KeelDistant.PrepareMending(driver, groups);
            KeelBays.DivideShore(driver, root, scene);
            BindSkyline(driver);
        }

        internal static void BindSkyline(KeelDistance driver)
        {
            var backing = UdonSharpEditor.UdonSharpEditorUtility.GetBackingUdonBehaviour(driver);
            if (!backing) throw new BuildFailedException("Missing Keelhouse distance controller.");
            foreach (var filter in driver.skylineFilters)
            {
                var go = filter.gameObject;
                var flags = GameObjectUtility.GetStaticEditorFlags(go);
                GameObjectUtility.SetStaticEditorFlags(go, flags & ~StaticEditorFlags.BatchingStatic);
            }
            UdonSharpEditor.UdonSharpEditorUtility.CopyProxyToUdon(driver);
            bool Matches<T>(string name, T[] values) =>
                backing.publicVariables.TryGetVariableValue(name, out T[] actual) &&
                actual != null && actual.SequenceEqual(values);
            if (!Matches(nameof(driver.starts), driver.starts) ||
                !Matches(nameof(driver.details), driver.details) ||
                !Matches(nameof(driver.skylineFilters), driver.skylineFilters) ||
                !Matches(nameof(driver.skylineDetailed), driver.skylineDetailed) ||
                !Matches(nameof(driver.skylineReduced), driver.skylineReduced) ||
                !Matches(nameof(driver.skylineDistricts), driver.skylineDistricts) ||
                !Matches(nameof(driver.skylineEntry), driver.skylineEntry) ||
                !Matches(nameof(driver.skylineExit), driver.skylineExit))
                throw new BuildFailedException("Keelhouse distant profiles did not serialize.");
        }

        internal static IDisposable Apply(LODGroup[] groups, KeelDistance driver, Renderer[] distant,
            MeshRenderer[] renderers, MeshRenderer[] sections, Dictionary<MeshRenderer, MeshRenderer> pairs,
            Dictionary<Renderer, LODGroup> mirrors, GameObject root)
        {
            var state = new Changes();
            try
            {
                var key = driver.gameObject.scene.GetRootGameObjects()
                    .SelectMany(o => o.GetComponentsInChildren<Light>(true))
                    .SingleOrDefault(l => l.type == LightType.Directional && l.name == "Directional Light");
                if (!Realtime && key)
                {
                    state.sun = key;
                    state.previous = key.shadows;
                    key.shadows = LightShadows.None;
                }
                else
                    state.shadow = KeelShadows.Apply(groups, driver, distant, renderers, sections, pairs, root);
                state.models = KeelDistant.Apply(groups, distant, driver);
                var used = new HashSet<Renderer>();
                var singles = driver.gameObject.scene.GetRootGameObjects()
                    .SelectMany(o => o.GetComponentsInChildren<LODGroup>(true))
                    .Where(g => g.enabled && g.gameObject.activeInHierarchy && g.lodCount == 1).ToArray();
                foreach (var g in groups.Concat(singles).Distinct())
                {
                    var levels = g.GetLODs();
                    var members = levels.SelectMany(x => x.renderers).Where(r => r).ToArray();
                    used.UnionWith(members);
                    if (g.fadeMode != LODFadeMode.None || (levels.Length > 1 && levels.Last().screenRelativeTransitionHeight != 0) ||
                        levels.Any(x => x.renderers.Length == 0) ||
                        members.Any(r => !r.sharedMaterial || r.sharedMaterial.renderQueue > 2500)) continue;
                    if (!(levels[0].renderers[0] is MeshRenderer first) || !first) continue;
                    var center = g.transform.TransformPoint(g.localReferencePoint);
                    var size = g.size * LargestScale(g.transform);
                    if (size < .01f) continue;
                    var adjusted = levels.ToArray();
                    float ratio = levels.Length == 1 ? 1f : Transitions(levels, adjusted, first, center, size);
                    float radius = Radius(members, center);
                    if (radius <= 120f)
                    {
                        int endLevel = adjusted.Length - 1;
                        // Keep the close level past the entire bounds plus 38 m
                        // whenever the existing level extends that far.
                        if (endLevel > 0)
                            ratio *= Mathf.Clamp((38 + radius) * adjusted[0].screenRelativeTransitionHeight /
                                (size * ratio), .8f, 1f);
                        float limit = size * ratio / Range(radius);
                        if (endLevel > 0)
                            limit = Mathf.Min(limit, adjusted[endLevel - 1].screenRelativeTransitionHeight * .97f);
                        adjusted[endLevel].screenRelativeTransitionHeight =
                            Mathf.Max(limit, levels[endLevel].screenRelativeTransitionHeight);
                    }
                    // Authored single-level fittings are absent from the later horizon pass.
                    if (levels.Length == 1) ProtectPlatform(adjusted, center, size);
                    if (ratio == 1 && levels.Select(l => l.screenRelativeTransitionHeight)
                        .SequenceEqual(adjusted.Select(l => l.screenRelativeTransitionHeight))) continue;
                    state.Replace(g, adjusted, ratio);
                    // In the editor test, static batch levels are mirrored on separate temporary groups.
                    if (levels.Last().renderers.Length == 1 && levels.Last().renderers[0] is MeshRenderer last &&
                        pairs.TryGetValue(last, out var batch) && mirrors.TryGetValue(batch, out var mirror))
                        state.Replace(mirror, adjusted, ratio);
                }
                foreach (var r in renderers.Concat(sections).Concat(distant.OfType<MeshRenderer>()).Distinct())
                {
                    if (!r || used.Contains(r) || r.forceRenderingOff || !r.sharedMaterial ||
                        r.sharedMaterial.renderQueue > 2500 || r.GetComponent<LODGroup>() ||
                        !r.sharedMaterial.shader.name.StartsWith("Nightjar/", StringComparison.Ordinal)) continue;
                    var radius = r.bounds.extents.magnitude;
                    if (radius > 500 || r.transform.lossyScale.y < .0001f || r.isPartOfStaticBatch) continue;
                    state.Fitting(r, root, radius);
                }
                state.Runoff(renderers, used, root);
                state.StillWater(renderers.Concat(sections).Concat(distant.OfType<MeshRenderer>()).Concat(pairs.Values), root);
                state.solids = KeelSolids.Apply(renderers.Concat(sections).Concat(distant.OfType<MeshRenderer>()));
                state.enamel = KeelDistant.FitEnamel(renderers.Concat(pairs.Values).Concat(distant.OfType<MeshRenderer>()));
                var districts = distant.ToHashSet();
                state.horizon = new Changes();
                state.horizon.wash = KeelDistant.FitWash(groups, distant, driver);
                var spans = SpanRanges(renderers, driver, distant, groups.Concat(state.added), pairs, mirrors);
                foreach (var g in groups.Concat(mirrors.Values).Concat(state.added).Distinct())
                {
                    spans.TryGetValue(g, out float spanRange);
                    AdjustHorizon(g, districts, state.horizon, spanRange);
                }
                Debug.Log($"Keelhouse adjusted {state.original.Count} detail groups and {state.added.Count} fittings and spillways.");
                return state;
            }
            catch { state.Dispose(); throw; }
        }

        static float LargestScale(Transform t)
        {
            var s = t.lossyScale;
            return Mathf.Max(Mathf.Abs(s.x), Mathf.Max(Mathf.Abs(s.y), Mathf.Abs(s.z)));
        }

        static readonly HashSet<string> Structure = new HashSet<string>
        {
            "Piers", "Chalk", "Raised coast", "Limestone", "Shell sands", "Caissons", "Bed channels", "Promenade"
        };

        // The line is continuous across four LOD groups. The district replaces the
        // first three, while the fifth sail is independent of the district switch.
        // Keep their last profiles together at wide FOV and on the skyline.
        static bool IsFlightProfile(Renderer r)
        {
            if (!r || !r.sharedMaterial || r.sharedMaterial.shader.name != "Nightjar/Weather" ||
                !r.TryGetComponent(out MeshFilter f) || !f.sharedMesh) return false;
            switch (f.sharedMesh.name)
            {
                case "Long view 1173":
                case "Long view 1174":
                case "Long view 1175":
                case "Long view 1176":
                case "Quarter 512":
                    return true;
                default: return false;
            }
        }

        // A crossing can be split across several authored tiers and districts.
        // Measure reach from the walkable span and use the actual group centre,
        // including for the mirrored final tier in the editor preview.
        static Dictionary<LODGroup, float> SpanRanges(MeshRenderer[] candidates,
            KeelDistance controller, Renderer[] replacements, IEnumerable<LODGroup> groups,
            Dictionary<MeshRenderer, MeshRenderer> copies, Dictionary<Renderer, LODGroup> mirrors)
        {
            var limits = new Dictionary<LODGroup, float>();
            var districts = new Dictionary<Renderer, Renderer>();
            for (int i = 0; i < replacements.Length; i++)
                for (int j = controller.starts[i]; j < controller.starts[i + 1]; j++)
                    districts[controller.details[j]] = replacements[i];
            var owners = new Dictionary<Renderer, LODGroup>();
            var twins = new Dictionary<LODGroup, LODGroup>();
            foreach (var group in groups)
            {
                if (!group || group.lodCount == 0) continue;
                foreach (var level in group.GetLODs())
                    foreach (var item in level.renderers)
                    {
                        if (!item) continue;
                        owners[item] = group;
                        if (item is MeshRenderer mesh && copies.TryGetValue(mesh, out var copy) &&
                            mirrors.TryGetValue(copy, out var mirror)) twins[group] = mirror;
                    }
            }
            void Extend(Renderer item, Bounds span, float range)
            {
                if (!owners.TryGetValue(item, out var group)) return;
                var center = group.transform.TransformPoint(group.localReferencePoint);
                // At bias 1 and 112 degree vertical FOV, one metre of displacement
                // costs just under three metres of nominal range.
                float distance = range + 3f * Vector3.Distance(center, span.center);
                if (limits.TryGetValue(group, out var old) && old >= distance) return;
                limits[group] = distance;
                if (twins.TryGetValue(group, out var twin)) limits[twin] = distance;
            }
            void Keep(Renderer item, Bounds span, float range)
            {
                Extend(item, span, range);
                if (districts.TryGetValue(item, out var district)) Extend(district, span, range);
            }
            var frames = candidates.Where(r => r && r.name.EndsWith(" frames", StringComparison.Ordinal))
                .ToLookup(r => (r.transform.parent, r.name));
            foreach (var deck in candidates)
            {
                if (!deck) continue;
                bool tube = deck.name == "Immersed tube and dry ramps";
                if (!tube && !deck.name.EndsWith(" deck", StringComparison.Ordinal)) continue;
                var span = deck.bounds;
                // At 1080p protect the last tier down to a 16 pixel diameter.
                // A minimum reach keeps even the short landing slabs visible.
                float reach = Mathf.Max(540f, 1080f * span.extents.magnitude / 16f);
                Keep(deck, span, reach);
                string label = tube ? "Pressure frames" : deck.name.Substring(0, deck.name.Length - 5) + " frames";
                foreach (var support in frames[(deck.transform.parent, label)]) Keep(support, span, reach);
            }
            return limits;
        }

        // Begin with the material limits. Extend the near range on connected
        // walks where an observer can stand far from the group's centre.
        static void AdjustHorizon(LODGroup g, HashSet<Renderer> districts, Changes horizon, float spanRange)
        {
            if (!g || !g.enabled || !g.gameObject.activeInHierarchy || g.fadeMode != LODFadeMode.None) return;
            var levels = g.GetLODs();
            var members = levels.SelectMany(l => l.renderers).Where(r => r).ToArray();
            if (members.Length == 0 || members[0].name == "Living shell" ||
                members.Any(r => !r.sharedMaterial || r.sharedMaterial.renderQueue > 2500)) return;
            var first = members[0];
            float size = g.size * LargestScale(g.transform);
            if (size <= .0001f) return;
            var center = g.transform.TransformPoint(g.localReferencePoint);
            float radius = members.Max(r => Vector3.Distance(r.bounds.center, center) + r.bounds.extents.magnitude);
            int last = levels.Length - 1;
            float previous = 0;
            for (int j = 0; j < last; j++)
            {
                float old = size / levels[j].screenRelativeTransitionHeight;
                float keep = Mathf.Max(previous + 4, radius + 15 + 7 * j);
                if (j == last - 1 && last > 1) keep = Mathf.Max(keep, radius + 33);
                previous = Mathf.Min(old, Mathf.Max(keep, old * .20f));
                levels[j].screenRelativeTransitionHeight = size / Mathf.Max(.001f, previous);
            }
            float ratio = last > 0 ? Mathf.Min(1, .96f / levels[0].screenRelativeTransitionHeight) : 1;
            if (radius <= 500)
            {
                // Nominal diameter at 1080p, 90 degree vertical field and bias 2.
                // Preserve the ribs, piers and tall shafts well beyond small fittings.
                float pixels = districts.Contains(first) ? 180 : 200;
                if (radius > 120) pixels *= .88f;
                string material = first.sharedMaterial.name.Replace(" (checked faces)", "");
                if (Structure.Contains(material)) pixels = 75;
                if (material == "Tidal ivory" && radius > 120) pixels *= .75f;
                var extent = first.bounds.size;
                if (extent.y > 90 && extent.y > extent.x + extent.z) pixels = Mathf.Min(pixels, 64);
                float range = Mathf.Max(142, 1080 * radius / pixels);
                levels[last].screenRelativeTransitionHeight = Mathf.Max(levels[last].screenRelativeTransitionHeight,
                    Mathf.Min(size / range, .95f / ratio));
            }
            if (last > 0)
                levels[last].screenRelativeTransitionHeight = Mathf.Min(levels[last].screenRelativeTransitionHeight,
                    levels[last - 1].screenRelativeTransitionHeight * .96f);
            // Quarter 180 already controls visibility for its whole suspension system.
            // A second cutoff leaves holes between the quarter and the local profiles
            // on wide-angle approaches. The quarter carries these same four assemblies.
            bool suspension = first.name == "Slings Approach trusses" || first.name == "Slings Backstays" ||
                              first.name == "Slings Long collar" || first.name == "Slings Short collar";
            // The Sling pool stays visible at every distance. Its roof and
            // suspended cradles have no district replacement. Retain their
            // existing two end models (2,145 triangles) above the dark water.
            bool slingRoof = last > 0 && levels[0].renderers.Any(r => r && r.sharedMaterial &&
                r.sharedMaterial.shader.name == "Nightjar/Shell passage" &&
                (r.name == "13 Gantry" || r.name == "14 Eight live cradles and one empty"));
            if (slingRoof || suspension || levels[last].renderers.Any(IsFlightProfile))
                levels[last].screenRelativeTransitionHeight = 0;
            ProtectSlings(first, levels, size, radius);
            ProtectIntakes(first, levels, size);
            ProtectHarbour(first, levels, size);
            ProtectShore(first, levels, size, radius, center);
            ProtectCanals(levels, center, size);
            ProtectPetals(levels, center, size);
            ProtectWaterfront(first, levels, size, radius);
            if (last == 2 && first.name.StartsWith("Holdfast - bank", StringComparison.Ordinal))
            {
                // A bank can extend past the original cutoff. Measure its
                // actual outermost foot, including depth, in world metres.
                float span2 = 0;
                foreach (var part in levels[0].renderers)
                {
                    var matrix = part.localToWorldMatrix;
                    foreach (var v in part.GetComponent<MeshFilter>().sharedMesh.vertices)
                        span2 = Mathf.Max(span2, (matrix.MultiplyPoint3x4(v) - center).sqrMagnitude);
                }
                // Keep the forks and sockets past the edge. Allow a second
                // stretch of water before using the long-view pile mesh.
                float full = Mathf.Max(Mathf.Sqrt(span2) + 42f, size / levels[0].screenRelativeTransitionHeight);
                float shelf = Mathf.Max(full + 62f, size / levels[1].screenRelativeTransitionHeight);
                levels[0].screenRelativeTransitionHeight = size / full;
                levels[1].screenRelativeTransitionHeight = size / shelf;
                // The last cutoff must also clear the bank at bias 1 and
                // 112 degrees vertical FOV, even when the last slot is detailed.
                float endBank = Mathf.Max(shelf + 12f, (Mathf.Sqrt(span2) + 65f) * 3f);
                levels[2].screenRelativeTransitionHeight = Mathf.Min(levels[2].screenRelativeTransitionHeight, size / endBank);
            }
            if (last == 2 && horizon.wash != null && horizon.wash.continuous.Contains(g) &&
                first.name.StartsWith("Lace Molt fan ", StringComparison.Ordinal))
            {
                // The fan beds wrap around the paths. Leave the entire bed
                // plus walking clearance before simplifying even at wide FOV.
                float reach = (radius + 12f) * 3.3f;
                levels[0].screenRelativeTransitionHeight = Mathf.Min(levels[0].screenRelativeTransitionHeight, size / reach);
                levels[1].screenRelativeTransitionHeight = Mathf.Min(levels[1].screenRelativeTransitionHeight,
                    .84f * levels[0].screenRelativeTransitionHeight);
            }
            // Give the complete raft time to recede before its final cutoff.
            // The bias-one view sees only about a third of these nominal ranges.
            if (levels[0].renderers.Any(r => r && r.name.StartsWith("Wash Batea ", StringComparison.Ordinal)) &&
                levels[last].renderers.Length == 1 && levels[last].renderers[0] &&
                levels[last].renderers[0].TryGetComponent(out MeshFilter raft) && raft.sharedMesh &&
                raft.sharedMesh.name.Contains(" raft frames"))
            {
                float reach = levels[0].renderers.Length > 1 ? 660f : 395f;
                // Allow a swimmer to clear the entire footprint before the
                // individual shells recede, even at 112 degrees and bias one.
                float close = (radius + 14f) * 2.98f;
                for (int tier = 0; tier < last; tier++)
                    levels[tier].screenRelativeTransitionHeight = Mathf.Min(levels[tier].screenRelativeTransitionHeight,
                        size / (close + tier * 14f));
                levels[last].screenRelativeTransitionHeight = Mathf.Min(levels[last].screenRelativeTransitionHeight, size / reach);
            }
            ProtectPassage(first, levels, size, radius);
            ProtectRouteEdges(levels, center, size);
            if (last == 0 && horizon.wash != null && horizon.wash.marketReach.TryGetValue(first, out float marketReach))
                levels[0].screenRelativeTransitionHeight = Mathf.Min(levels[0].screenRelativeTransitionHeight, size / marketReach);
            if (horizon.wash != null && horizon.wash.continuous.Contains(g))
            {
                // A Hearth room must not drop its furnishings while the
                // visitor is still inside. Keep linked stalls on one rhythm.
                bool hearth = KeelDistant.IsHearth(first);
                bool loom = !hearth && levels[0].renderers.Any(KeelDistant.IsLoom);
                if (hearth || loom)
                {
                    float reach = hearth ? 52f : Mathf.Min(166f, (radius + 9f) * 2.98f);
                    for (int j = 0; j < last; j++)
                    {
                        if (levels[j].screenRelativeTransitionHeight <= 0) break;
                        reach = Mathf.Max(reach, size / levels[j].screenRelativeTransitionHeight);
                        levels[j].screenRelativeTransitionHeight = size / reach;
                        reach += hearth ? 42f : 30f;
                    }
                }
                levels[last].screenRelativeTransitionHeight = 0;
            }
            // Both district models and their stand-alone members must
            // survive the fittings cutoff while the controller shows them.
            if (last == 0 && horizon.wash != null &&
                horizon.wash.skyline.Contains(first))
                levels[0].screenRelativeTransitionHeight = 0;
            for (int j = 0; j <= last; j++)
            {
                levels[j].screenRelativeTransitionHeight *= ratio;
                if (j > 0 && levels[j].screenRelativeTransitionHeight >= levels[j - 1].screenRelativeTransitionHeight) return;
            }
            ProtectPlatform(levels, center, size * ratio);
            ProtectNursery(levels, center, size * ratio);
            if (spanRange > 0)
                levels[last].screenRelativeTransitionHeight = Mathf.Min(levels[last].screenRelativeTransitionHeight,
                    size * ratio / spanRange);
            horizon.Replace(g, levels, ratio);
        }

        // The nursery walk can still be underfoot when its centre is far away.
        // Keep changes beyond the last fitting even at bias 1 and a 115-degree view.
        static void ProtectNursery(LOD[] levels, Vector3 center, float size)
        {
            if (levels.Length < 2 || levels[0].renderers.Length == 0) return;
            var first = levels[0].renderers[0];
            if (!first) return;
            float margin, step;
            switch (first.name)
            {
                case "01 Nursery rails":
                case "03 Pools rails":
                case "05 Slip rails":
                case "07 Cradles rails":
                case "09 West return rails":
                case "19 Cliff stair rails":
                case "21 Landing rails":
                    margin = 104f; step = 68f; break;
                case "03 Pools lights":
                case "09 West return lights":
                    margin = 38f; step = 42f; break;
                case "11 Growth bands":
                    margin = 78f; step = 95f; break;
                case "12 Samphire and reed":
                    margin = 68f; step = 130f; break;
                case "19 Cliff stair walk":
                case "01 Nursery planks":
                    margin = 86f; step = 70f; break;
                case "19 Cliff stair planks":
                    margin = 221f; step = 108f; break;
                case "14 Eight live cradles and one empty":
                    margin = 228f; step = 293f; break;
                case "08 Windlass":
                case "02 Grading pier":
                    margin = 105f; step = 98f; break;
                case "20 Hoist head":
                    margin = 470f; step = 148f; break;
                default: return;
            }
            float edge = 0;
            foreach (var r in levels[0].renderers)
            {
                if (!r) continue;
                var box = r.bounds;
                var d = box.center - center;
                edge = Mathf.Max(edge, (new Vector3(Mathf.Abs(d.x), Mathf.Abs(d.y), Mathf.Abs(d.z)) + box.extents).magnitude);
            }
            if (edge <= 0) return;
            float distance = (edge + margin) * 3.15f;
            for (int j = 0; j < levels.Length; j++)
            {
                float height = levels[j].screenRelativeTransitionHeight;
                if (height <= 0) break;
                distance = Mathf.Max(distance, size / height);
                levels[j].screenRelativeTransitionHeight = size / distance;
                distance += step * 3.15f;
            }
        }

        // The last post on a walk can lie a whole quay away from its LOD
        // centre. Measure each matching part before its reduced profile
        // removes posts, slats or the cross members of an overhead track.
        static void ProtectRouteEdges(LOD[] levels, Vector3 center, float size)
        {
            if (levels.Length < 2 || levels.Length > 3) return;
            float reach = 0;
            bool frontage = false;
            foreach (var part in levels[0].renderers)
            {
                if (!part) continue;
                string feature = part.name;
                if (!(feature == "Pilo - lantern rail" || feature == "Mero - tide lanterns" ||
                      feature == "Pinu - inspection boards and incline" || feature == "Pinu - lantern walk" ||
                      feature == "Naku - drying net and window bays" || feature == "Teku - sealed tunnel" ||
                      feature.StartsWith("Vela - canal stalls", StringComparison.Ordinal) ||
                      feature.StartsWith("Cantor Guard ", StringComparison.Ordinal) ||
                      feature.StartsWith("Fen Flag bed ", StringComparison.Ordinal) ||
                      feature.Contains(" meridian "))) continue;
                if (feature == "Naku - drying net and window bays" || feature == "Teku - sealed tunnel") frontage = true;
                var box = part.bounds;
                Vector3 d = box.center - center;
                var corner = new Vector3(Mathf.Abs(d.x), Mathf.Abs(d.y), Mathf.Abs(d.z)) + box.extents;
                reach = Mathf.Max(reach, corner.magnitude);
            }
            if (reach <= 0) return;
            // A 112 degree view at bias one leaves 0.337 of the nominal range.
            // Allow room to pass the last fitting. The facing net loft remains
            // exposed for the full width of the approach across the basin.
            float limit = (reach + (frontage ? 36f : 10f)) * 2.98f;
            for (int j = 0; j < levels.Length; j++)
            {
                levels[j].screenRelativeTransitionHeight = Mathf.Min(levels[j].screenRelativeTransitionHeight, size / limit);
                if (levels[j].screenRelativeTransitionHeight <= 0) break;
                limit = Mathf.Max(limit + 54f, 1.04f * size / levels[j].screenRelativeTransitionHeight);
            }
        }

        // Distance is measured to the group's centre. On these long walks a
        // player may be standing on the last few metres of the same group.
        // Bias 1 and 112 degrees vertical FOV reduce the nominal range to 0.337x.
        static void ProtectPassage(Renderer first, LOD[] levels, float size, float radius)
        {
            if (levels.Length < 2) return;
            string id = first.name;
            float margin;
            if (id == "Transfer truss") margin = 80f;
            else if (id.StartsWith("Caisson ", StringComparison.Ordinal)) margin = 70f;
            // The sign and handrails are part of the full pier frame. Its centre is
            // below the road, so a wide view can switch both off at the lift junction.
            else if (id == "Splice Pier frames -1" || id == "Splice Pier frames 1") margin = 36f;
            else if (id.EndsWith(" passage frames", StringComparison.Ordinal) ||
                     (id.StartsWith("Feeder ", StringComparison.Ordinal) &&
                      id.EndsWith(" frames", StringComparison.Ordinal))) margin = 40f;
            else if (id.StartsWith("Bloom Tuning beds ", StringComparison.Ordinal)) margin = 12f;
            else if (id.StartsWith("Gallery ", StringComparison.Ordinal)) margin = 24f;
            else if (id.StartsWith("Cantor Deck ", StringComparison.Ordinal)) margin = 30f;
            // Mixed stall groups extend from their paving to racks on the
            // opposite bank. A wide view can still be inside the last rack.
            else if (levels[0].renderers.Any(r => r && r.name.StartsWith("Inlay Landing ", StringComparison.Ordinal)))
                margin = 14f;
            else if (id.StartsWith("Gauge walk meridian ", StringComparison.Ordinal)) margin = 24f;
            else return;

            // Retain the finer profile until the observer has cleared the end.
            // Leave room for each subsequent tier, including the final cull.
            float distance = 3f * (radius + margin);
            for (int i = 0; i < levels.Length; i++)
            {
                float height = levels[i].screenRelativeTransitionHeight;
                if (height <= 0f) break;
                distance = Mathf.Max(distance, size / height);
                levels[i].screenRelativeTransitionHeight = size / distance;
                distance += 84f;
            }
        }

        // The first shoreline walk sees the sides of the cars through the stair
        // canopy and the white dwellings through the crane. Keep those openings
        // while the observer is close. Distances are for bias 2 at 90 degrees.
        internal static bool IsStationPart(string id, string suffix)
        {
            return id.EndsWith(suffix, StringComparison.Ordinal) &&
                (id.StartsWith("Sound ", StringComparison.Ordinal) ||
                 id.StartsWith("Salt ", StringComparison.Ordinal) ||
                 id.StartsWith("Gale ", StringComparison.Ordinal));
        }

        // These courts span several shells. Measure outwards from the last
        // arch, including the end of the water stairs. At bias one and 112
        // degrees vertical FOV, Unity switches at 0.337 of the nominal range.
        // At the final cut, projected area grows with the number of valves.
        static void ProtectLace(LOD[] levels, Vector3 center, float size)
        {
            float reach = 0;
            int valves = 0;
            foreach (var part in levels[0].renderers)
            {
                if (!part) continue;
                if (part.name.StartsWith("Bloom Lace valve ", StringComparison.Ordinal)) valves++;
                var box = part.bounds;
                var d = box.center - center;
                var edge = new Vector3(Mathf.Abs(d.x), Mathf.Abs(d.y), Mathf.Abs(d.z)) + box.extents;
                reach = Mathf.Max(reach, edge.magnitude);
            }
            if (valves == 0) return;
            for (int k = 0; k < levels.Length; k++)
            {
                float margin = k == 0 ? 142f : k == levels.Length - 1 ? 238f * Mathf.Sqrt(valves) : 200f;
                float distance = (reach + margin) * 2.98f;
                levels[k].screenRelativeTransitionHeight = Mathf.Min(levels[k].screenRelativeTransitionHeight, size / distance);
            }
        }

        // Long trolley runs and truss spans are grouped around a common centre.
        // Measure to the farthest corner, including platform fixtures and feet.
        static void ProtectPlatform(LOD[] levels, Vector3 center, float size)
        {
            if (levels.Length == 0 || levels[0].renderers.Length == 0) return;
            var first = levels[0].renderers[0];
            if (!first) return;
            string label = first.name;
            float close, middle, end;
            if (label.StartsWith("Cabin ", StringComparison.Ordinal) &&
                first.TryGetComponent(out MeshFilter filter) && filter.sharedMesh &&
                filter.sharedMesh.name.EndsWith(" observation car", StringComparison.Ordinal))
            {
                close = 52f; middle = 94f; end = 168f;
            }
            else if (label.StartsWith("Frame Sound ", StringComparison.Ordinal) ||
                     label.StartsWith("Frame Salt ", StringComparison.Ordinal) ||
                     label.StartsWith("Frame Gale ", StringComparison.Ordinal))
            {
                close = 58f; middle = 123f; end = 158f;
            }
            else if (label.StartsWith("Carried Sound ", StringComparison.Ordinal) ||
                     label.StartsWith("Carried Salt ", StringComparison.Ordinal) ||
                     label.StartsWith("Carried Gale ", StringComparison.Ordinal))
            {
                close = 44f; middle = 65f; end = 95f;
            }
            else if (label.StartsWith("Mending Spare cloth ", StringComparison.Ordinal))
            {
                // The long seat trim expands at the edge of a wide view.
                // Keep the complete strip through the turn at the waterline.
                close = 62f; middle = 65f; end = 95f;
            }
            else if (label.StartsWith("Sound bents ", StringComparison.Ordinal) ||
                     label.StartsWith("Salt bents ", StringComparison.Ordinal) ||
                     label.StartsWith("Gale bents ", StringComparison.Ordinal))
            {
                close = 112f; middle = 520f; end = 610f;
            }
            else if (label.StartsWith("Wash Needle ", StringComparison.Ordinal) &&
                     !label.StartsWith("Wash Needle causeway rails ", StringComparison.Ordinal))
            {
                // The last web spans multiple bays. Its lower profile lacks
                // the transverse members and must only appear across open water.
                close = levels.Length == 2 ? 520f : 210f;
                middle = levels.Length == 2 ? 825f : 385f;
                end = 650f;
            }
            else if (label == "Vela - the six tide ribs")
            {
                close = 65f; middle = 120f; end = 240f;
            }
            else if (label.StartsWith("Cantor Guard ", StringComparison.Ordinal) ||
                     label == "Wash Lace Molt Long staple hanks" ||
                     label.StartsWith("Mature shell ", StringComparison.Ordinal))
            {
                close = 72f; middle = 110f; end = 225f;
            }
            else return;

            float reach = 0;
            foreach (var r in levels[0].renderers)
            {
                if (!r) continue;
                var box = r.bounds;
                var d = box.center - center;
                var corner = new Vector3(Mathf.Abs(d.x), Mathf.Abs(d.y), Mathf.Abs(d.z)) + box.extents;
                reach = Mathf.Max(reach, corner.magnitude);
            }
            float distance = 0;
            for (int k = 0; k < levels.Length; k++)
            {
                float height = levels[k].screenRelativeTransitionHeight;
                if (height <= 0) break;
                float margin = k == 0 ? close : k == 1 ? middle : end;
                distance = Mathf.Max(distance + 36f, Mathf.Max(size / height, (reach + margin) * 3.15f));
                levels[k].screenRelativeTransitionHeight = size / distance;
            }
        }

        // The fan beds and bath piers each span several paths. Reserve
        // space beyond the outer edge even at bias 1 and a 115 degree view.
        static void ProtectPetals(LOD[] levels, Vector3 center, float size)
        {
            if (levels.Length < 2) return;
            bool molt = false, bed = false, bath = false, standards = true;
            float reach = 0;
            foreach (var part in levels[0].renderers)
            {
                if (!part) continue;
                string label = part.name;
                molt |= label.StartsWith("Lace Molt fan ", StringComparison.Ordinal);
                bed |= label.StartsWith("Bloom Tuning beds ", StringComparison.Ordinal);
                bath |= label.StartsWith("Return ", StringComparison.Ordinal) && label.Length == 9 &&
                    char.IsDigit(label[7]) && char.IsDigit(label[8]);
                standards &= label.StartsWith("Inlay Standard ", StringComparison.Ordinal);
                var d = part.bounds.center - center;
                var edge = new Vector3(Mathf.Abs(d.x), Mathf.Abs(d.y), Mathf.Abs(d.z)) + part.bounds.extents;
                reach = Mathf.Max(reach, edge.magnitude);
            }
            if (reach == 0 || !(molt || bed || bath || standards)) return;
            float distance = 0;
            for (int k = 0; k < levels.Length; k++)
            {
                float height = levels[k].screenRelativeTransitionHeight;
                if (height <= 0) break;
                float margin = standards ? (k == 0 ? 32f : 60f) :
                    bath ? (k == 0 ? 60f : k == 1 ? 105f : 175f) :
                    (k == 0 ? 110f : k == 1 ? 180f : 270f);
                distance = Mathf.Max(distance + 48f, Mathf.Max(size / height, (reach + margin) * 3.15f));
                levels[k].screenRelativeTransitionHeight = size / distance;
            }
        }

        // A canal lot may include two different streets, their landings
        // and the full crane line. Keep every accessible edge on the same
        // profile until the eye has cleared even the outlying boardwalks.
        static void ProtectCanals(LOD[] levels, Vector3 center, float size)
        {
            if (levels.Length != 3) return;
            float reach = 0;
            bool lot = false;
            foreach (var part in levels[0].renderers)
            {
                if (!part) continue;
                string label = part.name;
                if (label.StartsWith("Bloom ", StringComparison.Ordinal) && label.Length > 9 &&
                    label[8] == ' ' && int.TryParse(label.Substring(6, 2), out int street) &&
                    street >= 3 && street <= 32) lot = true;
                var delta = part.bounds.center - center;
                var edge = new Vector3(Mathf.Abs(delta.x), Mathf.Abs(delta.y), Mathf.Abs(delta.z)) + part.bounds.extents;
                reach = Mathf.Max(reach, edge.magnitude);
            }
            if (!lot) return;
            float distance = 0;
            for (int k = 0; k < levels.Length; k++)
            {
                float height = levels[k].screenRelativeTransitionHeight;
                if (height <= 0) break;
                float margin = k == 0 ? 100f : k == 1 ? 155f : 220f;
                distance = Mathf.Max(distance + 64f, Mathf.Max(size / height, (reach + margin) * 3.15f));
                levels[k].screenRelativeTransitionHeight = size / distance;
            }
        }

        static void ProtectShore(Renderer first, LOD[] levels, float size, float radius, Vector3 center)
        {
            if (levels.Length < 2 || levels.Length > 3) return;
            string id = first.name;
            float near, middle;
            if (id.StartsWith("Cabin ", StringComparison.Ordinal) &&
                first.TryGetComponent(out MeshFilter filter) && filter.sharedMesh &&
                filter.sharedMesh.name.EndsWith(" observation car", StringComparison.Ordinal))
            {
                near = 64f;
                middle = 104f;
                // The approaching car should remain visible from the platform
                // for the same sightline as the roof over it.
                int end = levels.Length - 1;
                levels[end].screenRelativeTransitionHeight = Mathf.Min(levels[end].screenRelativeTransitionHeight, size / 286f);
            }
            else if (IsStationPart(id, " landing"))
            {
                // The landing is centred about 18 m from the canopy. Keep its
                // foundation through the roof transition and the frame beyond it.
                int end = levels.Length - 1;
                levels[end].screenRelativeTransitionHeight = Mathf.Min(
                    levels[end].screenRelativeTransitionHeight, size / 320f);
                return;
            }
            else if (IsStationPart(id, " canopy"))
            {
                int end = levels.Length - 1;
                levels[end].screenRelativeTransitionHeight = Mathf.Min(
                    levels[end].screenRelativeTransitionHeight, size / 286f);
                near = 86f;
                middle = 120f;
            }
            else if (id == "Open tide")
            {
                near = 76f;
                middle = 112f;
            }
            // At 112 degrees and bias one the handoff distance is only
            // one third of the nominal range. Measure from the closest
            // edge so the rafters and chart markings survive a wide view.
            else if (levels.Length == 3 && id.StartsWith("Hearth Roof and frame ", StringComparison.Ordinal))
            {
                near = 52f;
                middle = Mathf.Max(94f, 3f * (radius + 36f));
            }
            else if (id.EndsWith(" chart", StringComparison.Ordinal) &&
                     levels[1].renderers.Any(r => r && r.name == "Distant profile"))
            {
                near = 72f;
                middle = Mathf.Max(105f, 3f * (radius + 24f));
                // The 30 m ring is especially clear against the ceiling
                // from underneath high stations. Leave at least 210 m
                // before culling, even at bias one and a 112 degree view.
                int end = levels.Length - 1;
                levels[end].screenRelativeTransitionHeight = Mathf.Min(levels[end].screenRelativeTransitionHeight, size / 630f);
            }
            else if (id.StartsWith("Bloom Lace stair mantle ", StringComparison.Ordinal))
            {
                ProtectLace(levels, center, size);
                return;
            }
            else if (id == "Bloom 16 By the steam yard")
            {
                // A single group spans the piers on both sides of the basin.
                near = 185f;
                middle = 242f;
            }
            else return;

            // Keep the existing final cut and enough room for the other levels.
            for (int j = levels.Length - 2; j >= 0; j--)
            {
                float height = Mathf.Max(size / (j == 0 ? near : middle),
                    levels[j + 1].screenRelativeTransitionHeight * 1.05f);
                levels[j].screenRelativeTransitionHeight =
                    Mathf.Min(levels[j].screenRelativeTransitionHeight, height);
            }
        }

        internal static bool IsBeaconWalk(Renderer[] near)
        {
            return near.Length == 3 && near[0] && near[0].name == "Teku - island paving" &&
                near[1] && near[1].name == "Vela - balustrades and beacon shades" &&
                near[2] && near[2].name == "Vela - landing and pit rails";
        }

        static void ProtectWaterfront(Renderer first, LOD[] levels, float size, float radius)
        {
            float near, middle, end;
            if (levels.Length == 2 && IsBeaconWalk(levels[0].renderers))
            {
                // Leave room beyond the last rail on the widest approach.
                near = (radius + 10f) * 2.98f; middle = 0f; end = Mathf.Max(290f, near + 45f);
            }
            else if (first.name == "Vela - outer galleries" && levels.Length == 2)
            {
                near = Mathf.Max(88f, (radius + 22f) * 2.98f); middle = 0f; end = Mathf.Max(320f, near + 45f);
            }
            else if (levels.Length != 3) return;
            else if (first.name == "Vela - winding stair 1" || first.name == "Vela - the six tide ribs")
            {
                near = Mathf.Max(93f, (radius + 10f) * 2.98f);
                middle = Mathf.Max(184f, near + 48f);
                end = Mathf.Max(first.name == "Vela - winding stair 1" ? 590f : 445f, middle + 45f);
            }
            else if (first.name.StartsWith("Cantor Guard ", StringComparison.Ordinal))
            {
                near = 124f; middle = 196f; end = 470f;
            }
            else if (KeelDistant.IsReturnWalk(levels[0].renderers))
            {
                // One LOD group can straddle both sides of the bathing pool.
                // At 112 degrees and bias one the real range is 0.337 times
                // the nominal range. Clear the entire pier before simplifying.
                near = (radius + 8f) * 2.98f;
                middle = Mathf.Max(128f, near + 40f);
                end = Mathf.Max(420f, middle + 30f);
            }
            else if (first.name.StartsWith("Tally - tide brake ", StringComparison.Ordinal))
            {
                near = (radius + 6f) * 2.98f;
                middle = near + 24f;
                end = Mathf.Max(290f, middle + 30f);
            }
            else return;
            for (int i = 0; i < levels.Length; i++)
            {
                float range = i == 0 ? near : i == levels.Length - 1 ? end : middle;
                if (range <= 0) continue;
                levels[i].screenRelativeTransitionHeight = Mathf.Min(levels[i].screenRelativeTransitionHeight, size / range);
            }
        }

        // From the station a single switch used to remove the whole row
        // of chimehouse lights or the ribs of the arched roof at once.
        static void ProtectHarbour(Renderer first, LOD[] levels, float size)
        {
            float near, middle, far;
            switch (first.name)
            {
                case "Teku - western weather shed":
                case "Vela - winding stair 1":
                case "Vela - the six tide ribs":
                    near = 93f;
                    middle = 165f;
                    far = 238f;
                    break;
                case "Cantor Guard 1":
                case "Cantor Guard 3":
                    near = 78f;
                    middle = 145f;
                    far = 205f;
                    break;
                default:
                    if (!first.name.StartsWith("Mature shell ", StringComparison.Ordinal) || levels.Length != 2) return;
                    levels[0].screenRelativeTransitionHeight = Mathf.Min(levels[0].screenRelativeTransitionHeight, size / 100f);
                    return;
            }
            if (levels.Length != 3) return;
            levels[0].screenRelativeTransitionHeight = Mathf.Min(levels[0].screenRelativeTransitionHeight, size / near);
            levels[1].screenRelativeTransitionHeight = Mathf.Min(levels[1].screenRelativeTransitionHeight, size / middle);
            levels[2].screenRelativeTransitionHeight = Mathf.Min(levels[2].screenRelativeTransitionHeight, size / far);
        }

        // At 112 degrees vertical FOV and LOD bias 1, Unity changes levels at
        // about one third of the nominal distance. A walk can reach the end
        // of any member's bounds while the viewer is still on the planks.
        static void ProtectSlings(Renderer first, LOD[] levels, float size, float radius)
        {
            switch (first.name)
            {
                case "Slings East descent":
                case "Slings Between the shells":
                case "Slings Loop to the lintel":
                case "Slings Seed tunnel":
                    if (levels.Length != 4) return;
                    float span = (radius + 20f) * 3f;
                    for (int i = 0; i < 3; i++)
                        levels[i].screenRelativeTransitionHeight = Mathf.Min(
                            levels[i].screenRelativeTransitionHeight, size / (span + 48f * i));
                    // Quarters 521 and 522 own the transition to the distant walk.
                    break;
                case "Slings Mending shell":
                    if (levels.Length != 2) return;
                    // The farthest point of the fluted lip is 197.4 m from centre.
                    levels[0].screenRelativeTransitionHeight = Mathf.Min(
                        levels[0].screenRelativeTransitionHeight, size / 700f);
                    break;
                case "Slings Seed case":
                    if (levels.Length != 1) return;
                    break;
                default: return;
            }
            // The two shells have no quarter proxy. Keep their silhouettes
            // with their suspension and avoid an empty collar on the horizon.
            levels[levels.Length - 1].screenRelativeTransitionHeight = 0;
        }

        // Gale sees the three throats end-on. The movable throat is its own
        // district, but it belongs to the same skyline as the other two.
        // Keep the ironwork through the local district handoff. The middle
        // profile still has the rotating shaft and the separate diagonal stays.
        static void ProtectIntakes(Renderer first, LOD[] levels, float size)
        {
            if (!first.TryGetComponent(out MeshFilter filter) || !filter.sharedMesh) return;
            int last = levels.Length - 1;
            float range;
            switch (filter.sharedMesh.name)
            {
                case "Quarter 493":
                    range = 1750f; // Quarter 494 reaches 1731 m at bias 2 and 90 degrees.
                    break;
                case "Draft Ninety six teeth":
                    range = 1100f;
                    break;
                case "Draft Thrust block 1":
                case "Draft Thrust block 2":
                    if (last != 2) return;
                    // Quarter 160 releases at 490 m and its centre is up to
                    // 203 m off-axis. Allow for a 98 degree field of view.
                    levels[1].screenRelativeTransitionHeight =
                        Mathf.Min(levels[1].screenRelativeTransitionHeight, size / 810f);
                    range = 880f;
                    break;
                case "Draft Thrust block 0":
                case "Pinion":
                    range = 810f;
                    break;
                default: return;
            }
            levels[last].screenRelativeTransitionHeight =
                Mathf.Min(levels[last].screenRelativeTransitionHeight, size / range);
        }

        // Nominal screen diameter at 1080p, 90 degree vertical field and desktop detail bias two.
        static float Range(float radius)
        {
            // Larger fittings use the longer distance limit. Retain the
            // previous limits for tiny fittings and short rail sections.
            float limit = Mathf.Max(780, radius * 1080 / 24f);
            if (radius <= 46) limit = Mathf.Min(limit, Mathf.Max(500, radius * 1080 / 13f));
            if (radius <= 23) limit = Mathf.Min(limit, Mathf.Max(260, radius * 1080 / 6f));
            return limit;
        }

        static float Radius(IEnumerable<Renderer> members, Vector3 center)
        {
            float radius = 0;
            foreach (var r in members)
            {
                if (!r) continue;
                var bounds = r.bounds;
                var d = bounds.center - center;
                var corner = new Vector3(Mathf.Abs(d.x), Mathf.Abs(d.y), Mathf.Abs(d.z)) + bounds.extents;
                radius = Mathf.Max(radius, corner.magnitude);
            }
            return radius;
        }

        // The authored thresholds vary by construction. Protect walking surfaces,
        // lanterns, workshop windows and the ridged shell profiles on approach.
        static float Transitions(LOD[] levels, LOD[] adjusted, MeshRenderer first, Vector3 center, float size)
        {
            string mat = first.sharedMaterial.name;
            if (first.name == "Living shell" || first.name.StartsWith("Bloom Breathing eyes", StringComparison.Ordinal)
                || first.name == "Bloom Shoal sea fan") return 1;
            bool quay = mat == "Lockwater daylight";
            bool below = mat == "Submerged banks" || mat == "Drowned supports";
            bool timber = mat == "Tide marks" || mat == "Indigo" || mat == "oak" || mat == "Rope walk";
            bool work = mat == "Polished steps" || mat == "The Exchange" || mat == "Byssus" || mat == "Pale bank"
                || mat == "Watch" || mat == "Window light" || mat == "Sedge and alder";
            bool sea = mat == "Tidal ivory" || mat == "Wick rush" || mat == "Salt";
            var radius = Radius(levels[0].renderers, center);
            var cuts = new float[levels.Length - 1];
            bool changed = false;
            for (int j = 0; j < cuts.Length; j++)
            {
                float old = size / levels[j].screenRelativeTransitionHeight;
                bool last = j == cuts.Length - 1;
                float keep = last ? (quay ? 143 : timber ? 96 : sea ? 35 : 69) : j == 0 ? (timber ? 36 : 17) : 32;
                if (below) keep = last ? 16 : 9;
                if (work) keep = last ? (mat == "Window light" ? 62 : 48) : 12;
                float factor = last ? (quay ? .63f : timber ? .48f : .22f) : .19f;
                if (!last && (quay || mat == "Watch")) factor = .82f;
                float lower = Mathf.Max(keep + radius * (below ? .75f : work ? .74f : .98f), j == 0 ? 0 : cuts[j - 1] + 7);
                cuts[j] = Mathf.Min(old, Mathf.Max(lower, old * factor));
                if (cuts[j] < old - .1f) changed = true;
            }
            if (!changed) return 1;
            float span = Mathf.Min(size, cuts[0] * .959f);
            for (int j = 0; j < cuts.Length; j++) adjusted[j].screenRelativeTransitionHeight = span / cuts[j];
            return span / size;
        }

        sealed class Changes : IDisposable
        {
            internal readonly List<(LODGroup group, LOD[] levels, Vector3 center, float size)> original =
                new List<(LODGroup, LOD[], Vector3, float)>();
            internal readonly List<LODGroup> added = new List<LODGroup>();
            internal IDisposable shadow, models, solids, enamel;
            internal Changes horizon;
            internal KeelDistant wash;
            internal Light sun;
            internal LightShadows previous;
            readonly Dictionary<MeshRenderer, Material[]> changedWater = new Dictionary<MeshRenderer, Material[]>();
            readonly List<Material> sharedWater = new List<Material>();
            readonly List<GameObject> spills = new List<GameObject>();

            // Both desktop water shaders use the same shading code. The second
            // capture is useful where a sheet of falling water overlaps a pool.
            // Keep that layer nearby and reuse the pool grab for distant spray.
            internal void Runoff(MeshRenderer[] renderers, HashSet<Renderer> used, GameObject root)
            {
                var runoff = Shader.Find("Mochie/Water (Keelhouse runoff)");
                var pool = Shader.Find("Mochie/Water (Keelhouse pools)");
                if (!pool || !runoff || !pool.isSupported) return;
                bool preview = (root.hideFlags & HideFlags.DontSaveInEditor) != 0;
                var slots = new List<Material>();
                foreach (var r in renderers)
                {
                    if (!r || !r.enabled || r.isPartOfStaticBatch || !r.sharedMaterial ||
                        r.sharedMaterial.renderQueue <= 2500 || r.HasPropertyBlock()) continue;
                    r.GetSharedMaterials(slots);
                    int slot = slots.FindIndex(m => m && m.shader == runoff);
                    if (slot < 0) continue;
                    var source = slots[slot];
                    // KeelDaywatch sends the tint for these neutral materials globally.
                    if (!source.HasProperty("_KeelPalette") || source.GetFloat("_KeelPalette") <= .5f ||
                        source.GetColor("_ReflTint") != Color.white) continue;
                    bool share = source.name == "Broken water" || source.name == "Harp returns" ||
                        source.name == "Spill - Draft Spray return far";
                    if (!share && (used.Contains(r) || r.GetComponent<LODGroup>() ||
                        !source.name.StartsWith("Spill", StringComparison.Ordinal))) continue;
                    var materials = r.sharedMaterials;
                    var copy = new Material(source) { shader = pool, shaderKeywords = source.shaderKeywords,
                        renderQueue = source.renderQueue, name = source.name + " (pool refraction)" };
                    sharedWater.Add(copy);
                    if (preview) copy.hideFlags = HideFlags.HideAndDontSave;
                    if (share)
                    {
                        changedWater.Add(r, r.sharedMaterials);
                        materials[slot] = copy;
                        r.sharedMaterials = materials;
                        continue;
                    }

                    // Reuse the full mesh, including any non-water submeshes. Only
                    // the refraction source changes between the two exclusive LODs.
                    var go = new GameObject("Distant " + r.name) { layer = r.gameObject.layer };
                    spills.Add(go);
                    if (preview) go.hideFlags = HideFlags.HideAndDontSave;
                    go.transform.SetParent(preview ? root.transform : r.transform, false);
                    if (preview)
                    {
                        go.transform.SetPositionAndRotation(r.transform.position, r.transform.rotation);
                        go.transform.localScale = r.transform.lossyScale;
                    }
                    go.AddComponent<MeshFilter>().sharedMesh = r.GetComponent<MeshFilter>().sharedMesh;
                    var far = go.AddComponent<MeshRenderer>();
                    EditorUtility.CopySerialized(r, far);
                    materials[slot] = copy;
                    far.sharedMaterials = materials;
                    var g = (preview ? go : r.gameObject).AddComponent<LODGroup>();
                    added.Add(g);
                    float range = Mathf.Max(150, r.bounds.extents.magnitude * 32);
                    g.SetLODs(new[] { new LOD(1 / range, new Renderer[] { r }), new LOD(0, new Renderer[] { far }) });
                    g.localReferencePoint = g.transform.InverseTransformPoint(r.bounds.center);
                    g.size = 1 / LargestScale(g.transform);
                }
            }

            // Specialize only the build copy. Keep the editable desktop water
            // materials and any renderer with per-instance overrides untouched.
            internal void StillWater(IEnumerable<MeshRenderer> sources, GameObject root)
            {
                bool preview = (root.hideFlags & HideFlags.DontSaveInEditor) != 0;
                var copies = new Dictionary<Material, Material>();
                var slots = new List<Material>();
                var off = new[] { "_VertOffsetToggle", "_FlowToggle", "_RainToggle", "_EmissionToggle",
                    "_SpecularOcclusionToggle", "_SubsurfaceToggle", "_EdgeFadeToggle", "_BaseColorStochasticToggle" };
                bool Inactive(Material m, string key) => m.HasProperty(key) && m.GetFloat(key) == 0;
                foreach (var r in sources.Concat(spills.Select(go => go.GetComponent<MeshRenderer>())).Distinct())
                {
                    if (!r || r.HasPropertyBlock() || !r.gameObject.activeInHierarchy) continue;
                    r.GetSharedMaterials(slots);
                    bool changed = false;
                    for (int i = 0; i < slots.Count; ++i)
                    {
                        Material m = slots[i];
                        if (!m || !m.shader) continue;
                        string shader = m.shader.name;
                        bool sea = shader == "Mochie/Water (Keelhouse sea)";
                        bool runoff = shader == "Mochie/Water (Keelhouse runoff)";
                        if (!sea && !runoff && shader != "Mochie/Water (Keelhouse pools)") continue;
                        if (!copies.TryGetValue(m, out var copy))
                        {
                            // Far spray reuses the pool shader with foam enabled.
                            if (off.Any(k => !Inactive(m, k)) || m.IsKeywordEnabled("_VERT_FLIPBOOK_ON") ||
                                (sea && !Inactive(m, "_FoamToggle")) || (runoff && !Inactive(m, "_DepthEffectsToggle"))) continue;
                            copy = new Material(m) { name = m.name };
                            sharedWater.Add(copy);
                            if (preview) copy.hideFlags = HideFlags.HideAndDontSave;
                            copy.EnableKeyword("_KEEL_REST");
                            copies.Add(m, copy);
                        }
                        slots[i] = copy;
                        changed = true;
                    }
                    if (!changed) continue;
                    if (!changedWater.ContainsKey(r)) changedWater.Add(r, r.sharedMaterials);
                    r.sharedMaterials = slots.ToArray();
                }
            }

            internal void Replace(LODGroup g, LOD[] reference, float ratio)
            {
                var old = g.GetLODs();
                var updated = old.ToArray();
                for (int i = 0; i < updated.Length; i++)
                    updated[i].screenRelativeTransitionHeight = reference[i].screenRelativeTransitionHeight;
                var center = g.localReferencePoint;
                float size = g.size;
                original.Add((g, old, center, size));
                g.SetLODs(updated);
                g.localReferencePoint = center;
                g.size = size * ratio;
            }

            internal void Fitting(MeshRenderer r, GameObject root, float radius)
            {
                bool preview = (root.hideFlags & HideFlags.DontSaveInEditor) != 0;
                var go = r.gameObject;
                var center = r.bounds.center;
                if (preview)
                {
                    go = new GameObject("Fittings") { hideFlags = HideFlags.HideAndDontSave, layer = r.gameObject.layer };
                    go.transform.SetParent(root.transform, false);
                    go.transform.position = center;
                }
                var g = go.AddComponent<LODGroup>();
                added.Add(g);
                g.SetLODs(new[] { new LOD(1 / Range(radius), new Renderer[] { r }) });
                g.localReferencePoint = go.transform.InverseTransformPoint(center);
                g.size = 1 / LargestScale(go.transform);
            }

            public void Dispose()
            {
                horizon?.Dispose();
                wash?.Dispose();
                if (sun) sun.shadows = previous;
                // A preview spill owns both a temporary renderer and its LOD
                // group. Restore its materials before destroying that group.
                foreach (var entry in changedWater)
                    if (entry.Key) entry.Key.sharedMaterials = entry.Value;
                foreach (var g in added)
                {
                    g.SetLODs(Array.Empty<LOD>());
                    if (g.gameObject.hideFlags == HideFlags.HideAndDontSave) Object.DestroyImmediate(g.gameObject);
                    else Object.DestroyImmediate(g);
                }
                foreach (var entry in original)
                {
                    entry.group.SetLODs(entry.levels);
                    entry.group.localReferencePoint = entry.center;
                    entry.group.size = entry.size;
                }
                foreach (var go in spills) if (go) Object.DestroyImmediate(go);
                foreach (var mat in sharedWater) Object.DestroyImmediate(mat);
                enamel?.Dispose();
                solids?.Dispose();
                models?.Dispose();
                shadow?.Dispose();
            }
        }
    }
}
