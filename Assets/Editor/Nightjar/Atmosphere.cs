using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using UdonSharpEditor;
using VRCLightVolumes;
using Object = UnityEngine.Object;

namespace Nightjar
{
    internal sealed partial class District
    {
        const string AtmosphereRoot = "Lockwater - Light Volumes and reservoir mist";
        const string FogAsset = "Assets/RED_SIM/VRCLV Fog/Volumetric Fog.prefab";
        const string BakeSettings = Folder+"/Lockwater.lighting";

        // Lighting has its own persistent root. Reblocking the streets preserves
        // hand-tuned lights, prefab overrides and baked volume references.
        void Atmosphere()
        {
            RenderSettings.fog=false;
            var shader=Shader.Find("Light Volume Samples/Light Volume PBR");
            if(!shader) throw new InvalidOperationException("VRC Light Volumes PBR shader is missing.");
            foreach(var mat in new[]{iron,reed,pine,oak,clay,lime,stone,slate,copper,tile,cloth,pearl,glass,lamp,pond,mist})
            {
                if(mat.shader==shader) continue;
                mat.shader=shader;
                mat.EnableKeyword("_SPECULARS_ON");
                mat.SetFloat("_Glossiness",(mat==glass || mat==pearl) ? .36f : .17f);
                mat.globalIlluminationFlags=mat==lamp ? MaterialGlobalIlluminationFlags.BakedEmissive :
                    MaterialGlobalIlluminationFlags.EmissiveIsBlack;
                EditorUtility.SetDirty(mat);
            }
            // Opaque architecture blocks skylight in the probe bake. No per-block lightmap charts.
            foreach(var r in root.GetComponentsInChildren<MeshRenderer>())
            {
                Vector3 p=r.bounds.center;
                if(p.x>69 || p.x< -28 || p.z>85 || p.z< -16 || r.sharedMaterial==pond) continue;
                if(!r.TryGetComponent<Collider>(out _) && r.sharedMaterial!=lamp) continue;
                GameObjectUtility.SetStaticEditorFlags(r.gameObject,StaticEditorFlags.ContributeGI|StaticEditorFlags.BatchingStatic);
                r.scaleInLightmap=0;
                r.receiveGI=ReceiveGI.LightProbes;
            }
            foreach(var l in root.GetComponentsInChildren<Light>())
            {
                l.lightmapBakeType=LightmapBakeType.Baked;
                l.intensity=2.9f;
                l.shadows=LightShadows.Soft;
            }
            if(GameObject.Find(AtmosphereRoot)) return;
            var rig=new GameObject(AtmosphereRoot);
            try { Install(rig.transform); }
            catch { Object.DestroyImmediate(rig); throw; }
        }

        static void Sync(UdonSharp.UdonSharpBehaviour component)
        {
            UdonSharpEditorUtility.CopyProxyToUdon(component);
            EditorUtility.SetDirty(component);
            if(PrefabUtility.IsPartOfPrefabInstance(component))
            {
                PrefabUtility.RecordPrefabInstancePropertyModifications(component);
                PrefabUtility.RecordPrefabInstancePropertyModifications(UdonSharpEditorUtility.GetBackingUdonBehaviour(component));
            }
        }

        static void Install(Transform rig)
        {
            GameObject At(string name,Vector3 position,Vector3 size)
            {
                var o=new GameObject(name);
                o.transform.SetParent(rig,false);
                o.transform.position=position;
                o.transform.localScale=size;
                return o;
            }
            var manager=UdonSharpUndo.AddComponent<LightVolumeManager>(rig.gameObject);
            manager.BakingMode=0;
            manager.LightsBrightnessCutoff=.32f;
            manager.FroxelDensity=.6f;
            manager.FroxelSlices=48;
            var volumes=new List<LightVolumeInstance>();
            var lights=new List<PointLightVolumeInstance>();
            var dry=new List<Transform>();
            void BakeRoom(string name,Vector3 center,Vector3 size,float spacing,bool indoors)
            {
                var obj=At(name,center,size);
                var v=UdonSharpUndo.AddComponent<LightVolumeInstance>(obj);
                v.LightVolumeManager=manager;
                v.RegistryOrder=volumes.Count;
                v.Bake=true;
                v.ReserveUVSpace=false;
                v.SmoothBlending=.76f;
                v.AdaptiveResolution=false;
                v.Resolution=Vector3Int.CeilToInt(size/spacing)+Vector3Int.one;
                LightVolumeTools.ApplyRuntimeState(v,false);
                volumes.Add(v);
                Sync(v);
                if(indoors) dry.Add(obj.transform);
            }
            BakeRoom("Listening station",new Vector3(0,2,-8),new Vector3(10,5,9),.74f,true);
            BakeRoom("Quay and repair hall",new Vector3(10,2.6f,48),new Vector3(20,6.8f,18),1,false);
            BakeRoom("Canal home",new Vector3(-6.5f,7.1f,56.7f),new Vector3(14,5.5f,14.7f),.85f,true);
            BakeRoom("Bathhouse",new Vector3(7.9f,7.4f,58.43f),new Vector3(12,6,6),.8f,false);
            BakeRoom("Kitchen and shift flat",new Vector3(5,9.9f,75),new Vector3(11.8f,11.5f,10),.85f,true);
            BakeRoom("Market and undercroft",new Vector3(46,6,51),new Vector3(46,14,28),1.45f,false);
            BakeRoom("Night train",new Vector3(.4f,2.1f,71),new Vector3(48,5.9f,15),1.16f,false);
            BakeRoom("Counterweight",new Vector3(35.6f,12.5f,73.5f),new Vector3(23,27,20),1.55f,true);

            void Beacon(string name,float x,float y,float z,float intensity,bool cool=false)
            {
                var obj=At(name,new Vector3(x,y,z),Vector3.one);
                var l=UdonSharpUndo.AddComponent<PointLightVolumeInstance>(obj);
                l.LightVolumeManager=manager;
                l.RegistryOrder=lights.Count;
                l.SetParametric();
                l.SetPointLight();
                l.SetLightSourceSize(.136f);
                l.SetColorAndIntensity(cool ? new Color(.54f,.94f,1) : new Color(1,.686f,.335f),intensity);
                l.UpdateTransform();
                lights.Add(l);
                Sync(l);
            }
            Beacon("Watch room porch",0,3.26f,-3.48f,23);
            Beacon("Instrument light",-3.34f,1.85f,-5.15f,4,true);
            Beacon("Marsh bend",-3.38f,2.32f,19.45f,18);
            Beacon("East turn",11.2f,2.32f,23.45f,17);
            Beacon("Trestle",16.3f,2.3f,51.5f,11);
            Beacon("Serving hatch",5.5f,2.57f,66.51f,26);
            Beacon("Weight gauge",39.51f,2.3f,70.51f,20);
            Beacon("Courtyard",14,7.35f,57,27);
            Beacon("Light well",38.7f,7.32f,48.44f,27);
            Beacon("Clockmaker",59,8,56.9f,32);
            Beacon("Quay crossing",84.52f,2.35f,42.12f,21);
            Beacon("Shell walk",89.37f,2.35f,26.34f,19);
            Beacon("Seed nursery",68.35f,1.5f,-10.71f,10,true);
            Beacon("Grafting bench",113.35f,1.5f,-10.71f,10,true);
            manager.LightVolumeInstances=volumes.ToArray();
            manager.PointLightVolumeInstances=lights.ToArray();
            Sync(manager);

            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(FogAsset);
            var box=(GameObject)PrefabUtility.InstantiatePrefab(prefab,rig);
            box.transform.position=new Vector3(36,13,27);
            box.transform.localScale=new Vector3(420,54,360);
            PrefabUtility.RecordPrefabInstancePropertyModifications(box.transform);
            var fog=box.GetComponent<VolumetricFogManager>();
            fog.Opacity=.91f;
            fog.ClipFogVolume=true;
            fog.LightVolumes=true;
            fog.LightVolumesThreshold=.20f;
            fog.LightVolumesBrightness=.55f;
            fog.PointLights=true;
            fog.PointLightsBrightness=.65f;
            fog.UnityLights=false;
            fog.UnityDirectionalLights=false;
            fog.AnalyticalLights=false;
            fog.VRChatMirror=false;
            fog.LightRenderDistance=32;
            fog.FroxelsPerDegree=.58f;
            fog.DepthSlices=64;
            fog.SamplesPerFroxel=4;
            fog.Atmosphere=true;
            fog.AtmosphereLayers=VolumetricFogManager.AtmosphereTwoLayers;
            fog.AtmosphereFalloff=1;
            fog.BottomColor=new Color(.60f,.75f,.77f);
            fog.TopColor=new Color(.71f,.79f,.86f);
            fog.BottomDensity=.0135f;
            fog.TopDensity=.0024f;
            fog.BetweenHeight=.25f;
            fog.BetweenFade=3.45f;
            fog.TopHeight=18;
            fog.TopFade=20;
            fog.Noise=false;
            fog.ExclusionBoxes=dry.ToArray();
            fog.ExclusionSettings=dry.ConvertAll(_=>new Vector3(1.08f,1,.85f)).ToArray();
            fog.EditorCollectUnityLights(true);
            Sync(fog);
            var settings=AssetDatabase.LoadAssetAtPath<LightingSettings>(BakeSettings);
            if(!settings)
            {
                settings=new LightingSettings {name="Lockwater",bakedGI=true,realtimeGI=false,
                    lightmapper=LightingSettings.Lightmapper.ProgressiveCPU,
                    lightmapResolution=2,directSampleCount=32,indirectSampleCount=64,
                    environmentSampleCount=64,maxBounces=2,lightProbeSampleCountMultiplier=1};
                AssetDatabase.CreateAsset(settings,BakeSettings);
            }
            Lightmapping.lightingSettings=settings;
        }

        [MenuItem("Tools/Nightjar/Bake volumes")]
        static void Bake()
        {
            var scene=SceneManager.GetActiveScene();
            if(scene.path!=ScenePath || scene.isDirty || EditorApplication.isPlayingOrWillChangePlaymode || Lightmapping.isRunning)
                throw new InvalidOperationException("Save Nightjar in Edit mode before starting another light bake.");
            if(!Lightmapping.BakeAsync()) throw new InvalidOperationException("Unity could not start the probe bake.");
        }

        [MenuItem("Tools/Nightjar/Inspect lighting")]
        static void Inspect()
        {
            var rig=GameObject.Find(AtmosphereRoot);
            if(!rig) return;
            var m=rig.GetComponent<LightVolumeManager>();
            var f=rig.GetComponentInChildren<VolumetricFogManager>();
            var atlas=m.LightVolumeAtlasBase;
            int ready=Array.FindAll(m.LightVolumeInstances,v=>v && v.Texture0 && v.Texture1 && v.Texture2).Length;
            var report=$"Baking {Lightmapping.isRunning}, volumes {ready}/{m.LightVolumeInstances.Length}, lights {m.PointLightVolumeInstances.Length}, "+
                $"atlas {(atlas ? AssetDatabase.GetAssetPath(atlas) : "missing")}, fog {f.isActiveAndEnabled}, "+
                $"density {f.BottomDensity} to {f.TopDensity}, exclusions {f.ExclusionBoxes.Length}, Unity fog {RenderSettings.fog}";
            System.IO.Directory.CreateDirectory("Library/NightjarReview");
            System.IO.File.WriteAllText("Library/NightjarReview/lighting.txt",report);
        }
    }
}
