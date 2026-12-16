using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    const string DraftName="Draft",DraftScene="Assets/Scenes/Keelhouse Draft.unity",DraftOut=Out+"/Draft",DraftDir=Dir+"/Draft";
    static Vector3 Air(float x,float z,float h=0)=>Mouth(2,x,h,z);
    static readonly int[] scoops={49,-68,160};
    static readonly float[] radii={12.4f,9.8f,14.1f};
    static readonly float[] axes={46,48,49};
    static Vector3 ScoopHub(int n)=>Air(170,scoops[n],axes[n]);
    static Vector3 DialDir(float a)=>Y*Cos(a)+Z*Sin(a);
    const float deckH=24.5f,insideH=42;
    [MenuItem("Tools/Nightjar/Save Draft snapshot")]
    static void SaveScoops(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=DraftScene||!s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||!GameObject.Find(DraftName))return;
        Directory.CreateDirectory("Backups/Draft");
        File.Copy(DraftScene,"Backups/Draft/"+DateTime.UtcNow.Ticks+".unity");
        EditorSceneManager.SaveScene(s);
    }
    [MenuItem("Tools/Nightjar/Photograph Draft")]
    static void DraftViews(){
        if(!EditorApplication.isPlayingOrWillChangePlaymode&&SceneManager.GetActiveScene().path==DraftScene)
            CaptureDistrict(DraftOut,new Keelhouse().CowlShots);
    }
    [MenuItem("Tools/Nightjar/Build Draft")]
    static void MakeScoops(){
        var s=SceneManager.GetActiveScene();
        if(s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1||(s.path!=DraftScene&&s.path!=WitnessScene))
            throw new Exception("Open the saved Witness Yard or Draft scene in Edit mode");
        Directory.CreateDirectory(DraftOut);
        if(!File.Exists(DraftScene)&&!AssetDatabase.CopyAsset(WitnessScene,DraftScene))throw new Exception("Copy failed");
        if(s.path!=DraftScene)s=EditorSceneManager.OpenScene(DraftScene,OpenSceneMode.Single);
        var previous=GameObject.Find(DraftName);if(previous)Object.DestroyImmediate(previous);
        var k=new Keelhouse{root=new GameObject(DraftName).transform,seaLine=GaleLine()};
        k.OpenAirways();k.OutletGallery();k.Turnbridge();k.WindHeads();k.SampleTable();k.CowlDrive();k.SaltCatch();k.StripKeepers();k.WeatherRoom();k.DraftLight();
        var renders=k.root.GetComponentsInChildren<MeshRenderer>();
        var data=new List<string>();
        int total=0;
        foreach(var r in renders){
            var m=r.sharedMaterial;if(!m||!m.shader||ShaderUtil.ShaderHasError(m.shader))throw new Exception("Material "+r.name);
            var count=r.GetComponent<MeshFilter>().sharedMesh.triangles.Length/3;
            total+=count;data.Add(r.name+" | "+count+" | "+m.name+" | "+AssetDatabase.GetAssetPath(m.mainTexture));
        }
        data.Add($"{renders.Length} Draft meshes, {total} triangles");
        File.WriteAllLines(DraftOut+"/Materials.txt",data);
        AssetDatabase.SaveAssets();Physics.SyncTransforms();
        EditorSceneManager.MarkSceneDirty(s);if(!EditorSceneManager.SaveScene(s))throw new Exception("Save failed");
        k.GaleChecks(DraftOut);k.CowlSurvey();
    }
    void OpenAirways(){
        var frame=GameObject.Find(GaleRoot+"/DRAFT passage frames");
        foreach(int side in sides){
            Vector3 At(float x)=>Air(x,-6.93f*side);
            float[] joints={-105,0,178,264,282.59f};
            for(int j=1;j<joints.Length;j++){
                var a=At(joints[j-1]);var b=At(joints[j]);
                if(j==3&&side<0){Rail(a,At(217.44f));Rail(At(222.56f),b);}
                else Rail(a,b,j%3==0);
                Beam(a-Y*1.03f,b-Y*1.03f,.25f,.42f,iron);
            }
        }
        var mesh=WorksMesh("Draft stair opening");
        frame.GetComponent<MeshFilter>().sharedMesh=mesh;frame.GetComponent<MeshCollider>().sharedMesh=mesh;
        var body=GameObject.Find(Root+"/02  Starboard caisson wall").GetComponent<MeshFilter>();
        var source=AssetDatabase.LoadAssetAtPath<Mesh>(WorksDir+"/Windward eight openings.asset");
        var cuts=new List<VoidSpace>();
        for(int i=0;i<3;i++){
            var a=ScoopHub(i)-X*340;
            float r=radii[i]+.36f;
            var hole=new VoidSpace(a,a+X*344,r,r,r);
            for(int k=0;k<32;k++)hole.Plane(DialDir((k+.5f)*PI/16),r);
            cuts.Add(hole);
        }
        BoreBatch(body,source,cuts,"Draft ventilated caisson");
        Physics.SyncTransforms();
    }
 }
}
