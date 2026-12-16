using System;
using VRCLightVolumes;
using UdonSharpEditor;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace Nightjar
{
    internal sealed partial class District
    {
        void WholeCoast()
        {
            var before=root.childCount;
            Terraces(-1);
            Terraces(1);
            WesternWall();
            EasternWall();
            BasinLinks();
            Waterways();
            TideOrgan();
            Kilns();
            Spines();
            // The opened rim is built with the outer structure, in a separate root.
            if (!GameObject.Find(OpenLock.Root)) Keel();
            Relief();
            var rig=GameObject.Find(AtmosphereRoot);
            var fog=rig.GetComponentInChildren<VolumetricFogManager>();
            fog.transform.position=new Vector3(35,13,10);
            fog.transform.localScale=new Vector3(620,54,486);
            PrefabUtility.RecordPrefabInstancePropertyModifications(fog.transform);
            // Preserve long sightlines to the next settlement.
            fog.TopDensity=.00125f;
            fog.BottomDensity=.0095f;
            Sync(fog);
            CoastLights(rig.transform);
            var cam=GameObject.Find("Main Camera").GetComponent<Camera>();
            cam.farClipPlane=Mathf.Max(cam.farClipPlane,850);
            if(!AssetDatabase.IsValidFolder(Folder+"/Works")) AssetDatabase.CreateFolder(Folder,"Works");
            for(int i=before;i<root.childCount;i++)
            {
                var part=root.GetChild(i);
                Pack(part);
                if(part.name.StartsWith("Pilot chart")) LightChart(part);
                foreach(var surface in part.GetComponentsInChildren<MeshRenderer>())
                {
                    GameObjectUtility.SetStaticEditorFlags(surface.gameObject,StaticEditorFlags.ContributeGI);
                    surface.scaleInLightmap=0;
                    surface.receiveGI=ReceiveGI.LightProbes;
                }
            }
            Debug.Log("Nightjar built "+(root.childCount-before)+" coast groups.");
        }

        // Raised tracing on the listening station's back wall. The player is
        // facing south here, so the organ lies above the brass position pin.
        void Relief()
        {
            Zone("Pilot chart - south up",0,2,-11.8f);
            const float k=.0068f;
            void Mark(string label,Material m,float x,float z,float w,float d,float t)
            {
                Box(label,m,(x-35)*k,2.24f-(z-15)*k,-11.767f+t/2,w*k,d*k,t,false);
            }
            Mark("Water",pond,35,15,514,407,.036f);
            foreach(int side in new[]{-1,1})
            {
                for(int n=0;n<=6;n++)
                    Mark("Bank",side<0?slate:reed,Shore(side,n,7),11,17,236,.052f+n*.015f);
                foreach(float z in new[]{-42,62})
                    Mark("Cut",pearl,Shore(side,0,67),z,128,4,.16f);
                Mark("Rim",copper,Shore(side,0,131),15,5,394,.16f);
                Mark("Aqueduct",copper,35,End(side),274,7,.081f);
                Mark("Channel",tile,35,side<0?-182:212,504,6,.058f);
            }
            Mark("Town",lime,22,60,78,43,.081f);
            Mark("Sluices",slate,-68,10,12,213,.08f);
            Mark("Gate crossing",oak,-45,68,80,6,.09f);
            Mark("Towpath",oak,5,20,6,51,.059f);
            Mark("Pier",oak,35,-59,5,138,.059f);
            Mark("Walk",oak,17,0,37,4,.06f);
            Mark("Nursery jetty",oak,50,25,84,5,.061f);
            Mark("Kiln ferry",oak,87,82,5,117,.06f);
            for(int j=0;j<5;j++) Mark("Bed",pearl,71+j*15,-7+16*(j%3),13,13,.066f);
            for(int j=0;j<11;j++) Mark("Pipe",tile,-65+20*j,-158,14,23,.11f);
            for(int j=0;j<9;j++) Mark("Firebox",clay,-57+23*j,181,17,26,.10f);
            for(int j=0;j<4;j++) Mark("Upper bridge",copper,35,-42+52*j,474,3,.177f);
            foreach(float x in new[]{-53,35,123}) Mark("Sky village",x==35?tile:clay,x,36,x==35?61:19,151,.095f);
            Mark("Rising east",oak,142,-23,25,6,.105f);
            Mark("Rising east",oak,131,-8,5,35,.105f);
            Mark("East lane",oak,109,7,46,5,.103f);
            Mark("East lane",oak,86,7,5,37,.103f);
            Mark("Upper reaches",lime,35,122,342,3,.136f);
            Mark("Centre court",pearl,35,36,29,29,.15f);
            Mark("Station pin",lamp,0,-7,10,10,.18f);
        }

        // Thin luminous inlays remain distinct even with the chart's hood closed.
        static void LightChart(Transform board)
        {
            var renderer=board.Find("Fabric").GetComponent<MeshRenderer>();
            var colours=renderer.sharedMaterials;
            for(int i=0;i<colours.Length;i++)
            {
                var original=colours[i];
                if(original.name.StartsWith("Chart - ") || original.name=="Honey lantern") continue;
                var name="Chart - "+original.name;
                var path=Folder+"/"+name+".mat";
                var coating=AssetDatabase.LoadAssetAtPath<Material>(path);
                if(!coating)
                {
                    coating=new Material(original){name=name};
                    var tint=original.color.linear;
                    if(original.name=="Reed green") tint=new Color(.14f,.55f,.25f);
                    if(original.name=="Roof slate") tint=new Color(.22f,.32f,.46f);
                    if(original.name=="Kiln brick") tint=new Color(.87f,.16f,.062f);
                    coating.EnableKeyword("_EMISSION");
                    coating.SetColor("_EmissionColor",tint*(original.name=="Reservoir" ? .29f : .75f));
                    coating.globalIlluminationFlags=MaterialGlobalIlluminationFlags.None;
                    AssetDatabase.CreateAsset(coating,path);
                }
                colours[i]=coating;
            }
            renderer.sharedMaterials=colours;
        }

        [MenuItem("Tools/Nightjar/Illuminate chart")]
        static void RestoreChart()
        {
            var board=GameObject.Find(RootName+"/Pilot chart - south up");
            if(!board || Application.isPlaying) return;
            Undo.RecordObject(board.transform.Find("Fabric").GetComponent<MeshRenderer>(),"Chart inlay");
            LightChart(board.transform);
            AssetDatabase.SaveAssets();
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(board.scene);
        }

        static void CoastLights(Transform rig)
        {
            if(rig.Find("Coastal lighting")) return;
            var group=new GameObject("Coastal lighting").transform;
            group.SetParent(rig,false);
            var manager=rig.GetComponent<LightVolumeManager>();
            var rooms=new List<LightVolumeInstance>(manager.LightVolumeInstances);
            var beacons=new List<PointLightVolumeInstance>(manager.PointLightVolumeInstances);
            GameObject At(string name,Vector3 p)
            {
                var instance=new GameObject(name);
                instance.transform.SetParent(group,false);
                instance.transform.position=p;
                return instance;
            }
            void Chamber(string label,Vector3 centre,Vector3 size,float spacing)
            {
                var obj=At(label,centre);
                obj.transform.localScale=size;
                var room=UdonSharpUndo.AddComponent<LightVolumeInstance>(obj);
                room.LightVolumeManager=manager;
                room.RegistryOrder=rooms.Count;
                room.ReserveUVSpace=false;
                room.Bake=true;
                room.SmoothBlending=1.27f;
                room.AdaptiveResolution=false;
                room.Resolution=Vector3Int.CeilToInt(size/spacing)+Vector3Int.one;
                LightVolumeTools.ApplyRuntimeState(room,false);
                rooms.Add(room);
                Sync(room);
            }
            void LightAt(string label,Vector3 point,bool cold=false)
            {
                var l=UdonSharpUndo.AddComponent<PointLightVolumeInstance>(At(label,point));
                l.LightVolumeManager=manager;
                l.RegistryOrder=beacons.Count;
                l.SetParametric();
                l.SetPointLight();
                l.SetLightSourceSize(.31f);
                l.SetColorAndIntensity(cold?new Color(.36f,.84f,1):new Color(1,.57f,.26f),42);
                l.UpdateTransform();
                beacons.Add(l);
                Sync(l);
            }
            Chamber("Brine School",P(35,4,-143),P(29,11,29),1.9f);
            Chamber("Organ ranks",P(35,28,-161),P(213,15,20),3);
            Chamber("Drying vaults",P(35,5,188),P(206,13,25),2.7f);
            Chamber("Tide court",P(35,136,36),P(64,10,44),2.7f);
            Chamber("Gatehouse",P(-68,5,68),P(15,12,42),1.9f);
            Chamber("Spat nursery",P(162,4,-18.5f),P(15,10,23),1.3f);
            Chamber("High water",P(-212,136,38),P(15,10,23),1.5f);
            foreach(int s in new[]{-1,1})
            {
                foreach(float z in new[]{-42,62})
                {
                    Chamber("Soundings "+s+" "+z,W(s,0,90,z)+Vector3.up*4,P(18,10,15),1.8f);
                    LightAt("Receiver bowl",W(s,0,90,z-3)+Vector3.up*1.39f,true);
                }
                for(int n=0;n<6;n++)
                    foreach(float z in new[]{-42,62})
                        LightAt("Gallery cross-cut",W(s,n,20,z)+Vector3.up*4,s>0);
            }
            for(int j=0;j<9;j++) LightAt("Firebox",P(-57+23*j,1.69f,193+3*Mathf.Sin(2*j)),false);
            for(int j=0;j<11;j++) LightAt("Lip",P(35+(j-5)*20,25,-160),true);
            manager.LightVolumeInstances=rooms.ToArray();
            manager.PointLightVolumeInstances=beacons.ToArray();
            Sync(manager);
        }

        // Bake the repeated construction pieces by district. A named box
        // collider and individual commissioned meshes remain inspectable.
        static void Pack(Transform group)
        {
            var pieces=new List<MeshFilter>();
            var batches=new Dictionary<Material,List<CombineInstance>>();
            var pivot=group.worldToLocalMatrix;
            foreach(var f in group.GetComponentsInChildren<MeshFilter>())
            {
                var mesh=f.sharedMesh;
                if(!mesh || mesh.subMeshCount!=1 || !mesh.isReadable || !f.TryGetComponent<MeshRenderer>(out var r)) continue;
                if(mesh.name!="Cube" && mesh.name!="Cylinder" && mesh.name!="Sphere") continue;
                if(!batches.TryGetValue(r.sharedMaterial,out var list))
                    batches.Add(r.sharedMaterial,list=new List<CombineInstance>());
                list.Add(new CombineInstance{mesh=mesh, transform=pivot*f.transform.localToWorldMatrix});
                pieces.Add(f);
            }
            if(pieces.Count==0) return;
            var sections=new List<CombineInstance>();
            var palette=new List<Material>();
            foreach(var pair in batches)
            {
                var section=new Mesh {indexFormat=IndexFormat.UInt32};
                section.CombineMeshes(pair.Value.ToArray(),true,true);
                sections.Add(new CombineInstance {mesh=section});
                palette.Add(pair.Key);
            }
            string title=group.name;
            foreach(char ch in Path.GetInvalidFileNameChars()) title=title.Replace(ch,'-');
            string path=Folder+"/Works/"+title+".asset";
            Mesh combined=AssetDatabase.LoadAssetAtPath<Mesh>(path);
            bool create=!combined;
            if(create) combined=new Mesh {name=title};
            else combined.Clear();
            combined.indexFormat=IndexFormat.UInt32;
            combined.CombineMeshes(sections.ToArray(),false,false);
            combined.RecalculateBounds();
            if(create) AssetDatabase.CreateAsset(combined,path);
            else EditorUtility.SetDirty(combined);
            foreach(var s in sections) Object.DestroyImmediate(s.mesh);
            foreach(var f in pieces)
            {
                if(f.transform.childCount==0 && !f.TryGetComponent<Collider>(out _)) Object.DestroyImmediate(f.gameObject);
                else
                {
                    Object.DestroyImmediate(f.GetComponent<MeshRenderer>());
                    Object.DestroyImmediate(f);
                }
            }
            var shell=new GameObject("Fabric",typeof(MeshFilter),typeof(MeshRenderer));
            shell.transform.SetParent(group,false);
            shell.GetComponent<MeshFilter>().sharedMesh=combined;
            var renderer=shell.GetComponent<MeshRenderer>();
            renderer.sharedMaterials=palette.ToArray();
            renderer.lightProbeUsage=LightProbeUsage.Off;
            renderer.reflectionProbeUsage=ReflectionProbeUsage.Off;
        }

        [MenuItem("Tools/Nightjar/Check player")]
        static void CheckPlayer()
        {
            var p=VRC.SDKBase.Networking.LocalPlayer;
            Directory.CreateDirectory("Library/NightjarReview");
            File.WriteAllText("Library/NightjarReview/player.txt",p==null?"Not in ClientSim":
                $"Player {p.GetPosition()}, Jump impulse {p.GetJumpImpulse()}, walking {p.GetWalkSpeed()}, running {p.GetRunSpeed()}");
        }
    }
}
