using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;

namespace Nightjar
{
    internal sealed partial class OpenLock
    {
        static GameObject Harbour()
        {
            var scene=SceneManager.GetActiveScene();
            if(EditorApplication.isPlayingOrWillChangePlaymode || scene.path!=District.ScenePath || !GameObject.Find(District.RootName))
                throw new InvalidOperationException("Open Nightjar in Edit mode.");
            return GameObject.Find(District.RootName);
        }

        [MenuItem("Tools/Nightjar/Preview structure")]
        static void Preview()
        {
            Directory.CreateDirectory(Output);
            var harbour=Harbour();
            if(!District.HasCoast(harbour))
                throw new InvalidOperationException("The old outer structure requires the expanded coast scene.");
            var old=GameObject.Find(Root);
            if(harbour.scene.isDirty && (!old || SessionState.GetInt(StagingKey,0)!=old.GetInstanceID()))
                throw new InvalidOperationException("Save edits to Nightjar first.");
            var cam=GameObject.Find("Main Camera").GetComponent<Camera>();
            var shader=Shader.Find("Nightjar/Open Lock Study");
            if(!shader || ShaderUtil.ShaderHasError(shader))throw new InvalidOperationException("Check the Open Lock shader import.");
            if(!AssetDatabase.IsValidFolder(Store))AssetDatabase.CreateFolder("Assets/Nightjar","Open Lock");
            var material=AssetDatabase.LoadAssetAtPath<Material>(Store+"/Study.mat");
            if(!material)
            {
                material=new Material(shader);
                AssetDatabase.CreateAsset(material,Store+"/Study.mat");
            }
            var draft=new GameObject("Open Lock draft");
            try
            {
                var design=new OpenLock(draft.transform,material);
                design.Draw();
                var openings=new GameObject("Through gates").transform;
                openings.SetParent(draft.transform,false);
                District.OpenRim(openings);
                foreach(Transform item in openings)
                {
                    var closed=harbour.transform.Find(item.name.Substring("Through - ".Length));
                    if(closed)closed.gameObject.SetActive(false);
                }
                BakeSun(draft,harbour,material);
            }
            catch
            {
                Object.DestroyImmediate(draft);
                throw;
            }
            if(old)Object.DestroyImmediate(old);
            draft.name=Root;
            cam.farClipPlane=Mathf.Max(cam.farClipPlane,9600);
            SessionState.SetInt(StagingKey,draft.GetInstanceID());
            EditorSceneManager.MarkSceneDirty(harbour.scene);
            AssetDatabase.SaveAssets();
            Physics.SyncTransforms();
            if(SceneView.lastActiveSceneView!=null)
                SceneView.lastActiveSceneView.LookAt(new Vector3(18,118,130),Quaternion.Euler(29,-12,0),1175,false,true);
            Check();
            Capture();
        }

        [MenuItem("Tools/Nightjar/Check structure")]
        static void Check()
        {
            Harbour();
            Directory.CreateDirectory(Output);
            var root=GameObject.Find(Root);
            if(!root)throw new InvalidOperationException("Preview the structure first.");
            Physics.SyncTransforms();
            var filters=root.GetComponentsInChildren<MeshFilter>();
            int tris=filters.Sum(f=>f.sharedMesh.triangles.Length/3);
            int routes=0;
            float length=0,peak=0,grade=0;
            var bounds=new Bounds(Vector3.zero,Vector3.zero);
            foreach(Transform o in root.transform)
                if(o.name!="25  Water levels" && o.TryGetComponent<MeshRenderer>(out var mr))bounds.Encapsulate(mr.bounds);
            Survey((name,p)=>{
                routes++;
                for(int i=1;i<p.Length;i++)
                {
                    var d=p[i]-p[i-1];
                    length+=d.magnitude;
                    grade=Mathf.Max(grade,Mathf.Abs(d.y)/new Vector2(d.x,d.z).magnitude);
                    peak=Mathf.Max(peak,p[i].y);
                }
            });
            DistrictReview.Review();
            var report=File.ReadAllLines("Library/NightjarReview/network.txt");
            var result=new[]{
                report[0],$"New routes {routes}, total centreline {length:F1} m, highest walking surface {peak:F1} m, steepest centreline {Mathf.Atan(grade)*Mathf.Rad2Deg:F1} degrees",
                $"Bounds excluding open sea {bounds.min} to {bounds.max}, size {bounds.size}",
                $"Added root including open gates {filters.Length} renderers, {tris} triangles, {root.GetComponentsInChildren<Collider>().Length} colliders",
                $"Camera far plane {GameObject.Find("Main Camera").GetComponent<Camera>().farClipPlane} m. Gravity {Physics.gravity}",
                $"Unwalked or disconnected {string.Join(", ",report.Skip(1))}"
            };
            File.WriteAllLines(Output+"/Survey.txt",result);
            Debug.Log(string.Join("\n",result));
        }

        [MenuItem("Tools/Nightjar/Save structure")]
        static void Save()
        {
            var scene=Harbour().scene;
            var current=GameObject.Find(Root);
            if(!current || SessionState.GetInt(StagingKey,0)!=current.GetInstanceID())throw new InvalidOperationException("Preview required.");
            Check();
            string line=File.ReadLines("Library/NightjarReview/network.txt").First();
            var totals=line.Split(' ')[0].Split('/');
            if(totals[0]!=totals[1] || int.Parse(totals[0])<245)throw new InvalidOperationException("Check failed. "+line);
            AssetDatabase.SaveAssets();
            if(!EditorSceneManager.SaveScene(scene))throw new InvalidOperationException("Scene save failed.");
            SessionState.EraseInt(StagingKey);
            Debug.Log("Saved "+scene.path+" with "+line);
        }

        [MenuItem("Tools/Nightjar/Photograph structure")]
        static void Capture()
        {
            Harbour();
            Directory.CreateDirectory(Output);
            var cam=new GameObject("Open Lock survey",typeof(Camera)).GetComponent<Camera>();
            cam.gameObject.hideFlags=HideFlags.HideAndDontSave;
            cam.CopyFrom(GameObject.Find("Main Camera").GetComponent<Camera>());
            var old=RenderTexture.active;
            var rt=RenderTexture.GetTemporary(1920,1080,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
            var img=new Texture2D(1920,1080,TextureFormat.RGB24,false);
            void Shot(string name,Vector3 eye,Vector3 target,float fov)
            {
                cam.transform.position=eye;cam.transform.LookAt(target);
                cam.fieldOfView=fov;
                cam.targetTexture=rt;
                cam.aspect=16f/9;
                cam.Render();
                RenderTexture.active=rt;
                img.ReadPixels(new Rect(0,0,1920,1080),0,0);
                img.Apply();
                File.WriteAllBytes(Output+"/"+name+".jpg",img.EncodeToJPG(94));
            }
            try
            {
                Shot("01 - Whole",V(490,1360,-2260),V(0,106,74),33);
                cam.orthographic=true;
                cam.orthographicSize=968;
                Shot("02 - Plan",V(25,2150,162),V(25,0,162.01f),40);
                cam.orthographic=false;
                Shot("03 - Embankment",V(281,133.6f,-42),V(-590,224,236),57);
                Shot("04 - Salt",V(1155,360,-668),V(521,50,-139),59);
                Shot("05 - Axle",V(-398,7.6f,-72),V(-697,139,134),72);
                Shot("06 - From the saddle",high+V(9,1.65f,-25.7f),V(-287,107,-37),65);
                Shot("07 - Aqueduct",V(-330,316.24f,266.13f),V(130,89,-278),65);
                Shot("08 - Approach",V(236,82,-736),V(-90,155,164),61);
                Shot("09 - Rear",V(-1480,922,1521),V(0,157,172),46);
                Shot("10 - Under",V(43,51,312),V(-466,135,269),70);
                Shot("11 - Arch",V(-104,265,-1196),V(-30,200,84),49);
                Shot("12 - Race",axle+up*1.64f,V(50,113,-380),66);
                Shot("13 - Crown",crest+outward*11.15f+up*1.64f,V(63,22,17),66);
                Shot("14 - Mouth",V(835,820,-1894),V(-20,107,94),43);
                Shot("15 - From the water",westTip+up*1.64f,V(-466,194,153),60);
                Shot("16 - Looking up",V(-215,1.64f,-123),V(-267,92,-165),78);
                Shot("17 - Canyon",V(35,19.64f,-410),V(128,133,-105),73);
                Shot("18 - Inner span",V(-18.2f,DeckLevel(-25)+1.64f,-392),V(133,124,-50),72);
                Shot("19 - Sea elevation",V(245,115,-1349),V(-74,184,-145),57);
                Shot("20 - Sluice",V(25,34,300),V(151,82,377),73);
                Shot("21 - Tank top",V(-796,878,-1452),V(-92,145,86),54);
                Shot("22 - Return",V(48,104,-865),V(-157,218,-119),73);
                Shot("23 - Header",V(942,706,980),V(54,167,54),65);
                Shot("24 - Wheel",V(-387,27,-224),V(-686,163,117),71);
                Shot("25 - Sill",V(-215,1.62f,-69),V(-310,81,-366),81);
                Shot("26 - Fork",V(-64,13.64f,-716),V(-198,114,-451),71);
                Shot("27 - Organ outfalls",V(35,19.62f,-403),V(52,68,-195),70);
                Shot("28 - Between tanks",V(92,267.26f,-317.8f),V(182,54,-640),67);
                Shot("29 - At the turn",V(-64,13.64f,-716),V(-42,125,-203),71);
                Shot("30 - Cutaway",V(373,222,-817),V(-110,127,-155),71);
            }
            finally
            {
                cam.targetTexture=null; RenderTexture.active=old;
                RenderTexture.ReleaseTemporary(rt);
                Object.DestroyImmediate(cam.gameObject);
                Object.DestroyImmediate(img);
            }
        }
    }
}
