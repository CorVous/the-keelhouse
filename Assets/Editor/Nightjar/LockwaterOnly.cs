using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using VRCLightVolumes;
using Object=UnityEngine.Object;

namespace Nightjar
{
    internal sealed partial class District
    {
        internal static bool HasCoast(GameObject harbour) =>
            harbour!=null && harbour.transform.Find("Western embankment 0")!=null;

        // These four edges had openings where the longer walks attached.
        void TownRails()
        {
            area=root.Find("Listening station - watch room and tide gauge");
            Fence(5.85f,-2.5f,5.85f,2.5f);
            area=root.Find("Forgotten Platform - lending library and night shift window");
            Fence(-22.86f,65.5f,-22.86f,70.5f);
            area=root.Find("Orchard - cultivation walk");
            Fence(84.1f,48.87f,89.9f,48.87f);
            Fence(127.12f,4.13f,134.88f,4.13f);
        }

        const string TownReview="Library/NightjarReview/TownOnly";
        [MenuItem("Tools/Nightjar/Isolate original Lockwater",true)]
        static bool CanIsolate()
        {
            var scene=SceneManager.GetActiveScene();
            return scene.path==ScenePath && !scene.isDirty && !EditorApplication.isPlayingOrWillChangePlaymode
                && !Lightmapping.isRunning && GameObject.Find(OpenLock.Root) && HasCoast(GameObject.Find(RootName));
        }

        [MenuItem("Tools/Nightjar/Isolate original Lockwater")]
        static void Isolate()
        {
            if(!CanIsolate() || SceneManager.sceneCount!=1)
                throw new InvalidOperationException("Expected a saved, expanded Nightjar scene in Edit mode.");
            var scene=SceneManager.GetActiveScene();
            var harbour=GameObject.Find(RootName);
            var rig=GameObject.Find(AtmosphereRoot);
            var mgr=rig.GetComponent<LightVolumeManager>();
            var coastal=rig.transform.Find("Coastal lighting");
            var district=harbour.transform;
            var originalEnd=district.Find("Counterweight - fly loft and operator's booth");
            // Only the backed-up layout with these generated groups is eligible.
            if(!originalEnd || originalEnd.GetSiblingIndex()!=16 || district.childCount!=72 ||
               district.GetChild(17).name!="Western embankment 0" || district.GetChild(71).name!="Pilot chart - south up" ||
               !coastal || !File.ReadAllBytes(ScenePath).SequenceEqual(File.ReadAllBytes("Backups/BeforeTownOnly/Nightjar.unity")))
                throw new InvalidOperationException("The current hierarchy or file differs from the saved snapshot.");
            var rooms=mgr.LightVolumeInstances.Where(v=>v && !v.transform.IsChildOf(coastal)).ToArray();
            var lights=mgr.PointLightVolumeInstances.Where(v=>v && !v.transform.IsChildOf(coastal)).ToArray();
            if(rooms.Length!=8 || lights.Length!=14)
                throw new InvalidOperationException($"Check the local lights before continuing. Found {rooms.Length} rooms and {lights.Length} lights.");
            Directory.CreateDirectory(TownReview);
            var outer=GameObject.Find(OpenLock.Root);
            // Keep every local object and file ID in place, including the spawn,
            // Reedphone and light volume references.
            mgr.LightVolumeInstances=rooms;
            mgr.PointLightVolumeInstances=lights;
            Sync(mgr);
            Object.DestroyImmediate(coastal.gameObject);
            Object.DestroyImmediate(outer);
            for(int i=district.childCount-1;i>16;i--) Object.DestroyImmediate(district.GetChild(i).gameObject);
            new District(district).TownRails();
            var fog=rig.GetComponentInChildren<VolumetricFogManager>();
            fog.transform.position=new Vector3(36,13,27);
            fog.transform.localScale=new Vector3(420,54,360);
            PrefabUtility.RecordPrefabInstancePropertyModifications(fog.transform);
            fog.BottomDensity=.0135f;
            fog.TopDensity=.0024f;
            Sync(fog);
            GameObject.Find("Main Camera").GetComponent<Camera>().farClipPlane=850;
            EditorSceneManager.MarkSceneDirty(scene);
            Physics.SyncTransforms();
            DistrictReview.Review();
            var line=File.ReadLines("Library/NightjarReview/network.txt").First();
            var counts=line.Split(' ')[0].Split('/');
            if(counts[0]!=counts[1] || int.Parse(counts[0])<20 || HasCoast(harbour) || GameObject.Find(OpenLock.Root))
                throw new InvalidOperationException("Check the local paths before saving. "+line);
            if(!EditorSceneManager.SaveScene(scene))throw new InvalidOperationException("Could not save town.");
            if(SceneView.lastActiveSceneView!=null)
                SceneView.lastActiveSceneView.LookAt(new Vector3(36,3,35),Quaternion.Euler(26,17,0),95,false,true);
            File.WriteAllLines(TownReview+"/retained.txt",district.Cast<Transform>().Select(x=>x.name));
            Debug.Log("Saved original Lockwater. "+line);
            SurveyTown();
        }

        [MenuItem("Tools/Nightjar/Inspect retained town")]
        static void SurveyTown()
        {
            var harbour=GameObject.Find(RootName);
            if(!harbour || HasCoast(harbour) || SceneManager.GetActiveScene().path!=ScenePath)return;
            Directory.CreateDirectory(TownReview);
            DistrictReview.Review();
            Inspect();
            var camera=new GameObject("Town survey",typeof(Camera)).GetComponent<Camera>();
            camera.gameObject.hideFlags=HideFlags.HideAndDontSave;
            camera.CopyFrom(GameObject.Find("Main Camera").GetComponent<Camera>());
            var previous=RenderTexture.active;
            var rt=RenderTexture.GetTemporary(1600,900,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
            var image=new Texture2D(1600,900,TextureFormat.RGB24,false);
            try
            {
                camera.aspect=16f/9;
                camera.targetTexture=rt;
                void Take(string file,Vector3 eye,Vector3 target,float fov)
                {
                    camera.transform.position=eye;
                    camera.transform.LookAt(target);
                    camera.fieldOfView=fov;
                    camera.Render();
                    RenderTexture.active=rt;
                    image.ReadPixels(new Rect(0,0,1600,900),0,0);
                    image.Apply();
                    File.WriteAllBytes(TownReview+"/"+file+".jpg",image.EncodeToJPG(94));
                }
                Take("Lockwater",P(76,100,-103),P(49,5,32),44);
                Take("Listening post",P(0,1.6f,1.4f),P(2,3,39),64);
                Take("Quay",P(11,18,15),P(21,4,58),54);
            }
            finally
            {
                RenderTexture.active=previous;
                camera.targetTexture=null;
                RenderTexture.ReleaseTemporary(rt);
                Object.DestroyImmediate(image);
                Object.DestroyImmediate(camera.gameObject);
            }
        }
    }
}
