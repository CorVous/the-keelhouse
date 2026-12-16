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
    const string WitnessName="Witness Yard",WitnessScene="Assets/Scenes/Keelhouse Witness Yard.unity",WitnessOut=Out+"/Witness Yard",WitnessDir=Dir+"/Witness Yard";
    static Vector3 Wt(float x,float z,float y=0)=>Mouth(4,224+x,y,z);
    static Vector3 Firing=>Wt(-7.8f,24);
    [MenuItem("Tools/Nightjar/Save Witness Yard snapshot")]
    static void SavePottery(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=WitnessScene||!s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||!GameObject.Find(WitnessName))return;
        Directory.CreateDirectory("Backups/Witness");
        File.Copy(WitnessScene,"Backups/Witness/"+DateTime.UtcNow.Ticks+".unity");
        EditorSceneManager.SaveScene(s);
    }
    [MenuItem("Tools/Nightjar/Photograph Witness Yard")]
    static void WitnessViews(){
        if(!EditorApplication.isPlayingOrWillChangePlaymode&&SceneManager.GetActiveScene().path==WitnessScene)
            CaptureDistrict(WitnessOut,new Keelhouse().YardShots);
    }
    [MenuItem("Tools/Nightjar/Build Witness Yard")]
    static void MakePottery(){
        var s=SceneManager.GetActiveScene();
        if(s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.sceneCount!=1||(s.path!=WitnessScene&&s.path!=GaleScene))
            throw new Exception("Open the saved Windward or Witness Yard scene in Edit mode");
        Directory.CreateDirectory(WitnessOut);
        if(!File.Exists(WitnessScene)&&!AssetDatabase.CopyAsset(GaleScene,WitnessScene))throw new Exception("Copy failed");
        if(s.path!=WitnessScene)s=EditorSceneManager.OpenScene(WitnessScene,OpenSceneMode.Single);
        var previous=GameObject.Find(WitnessName);if(previous)Object.DestroyImmediate(previous);
        var k=new Keelhouse{root=new GameObject(WitnessName).transform,seaLine=GaleLine()};
        k.WitnessPier();k.Hovels();k.Noren();k.DryingCourt();k.FireLight();
        var renders=k.root.GetComponentsInChildren<MeshRenderer>();
        var data=new List<string>();
        int total=0;
        foreach(var r in renders){
            var m=r.sharedMaterial;if(!m||!m.shader||ShaderUtil.ShaderHasError(m.shader))throw new Exception("Material "+r.name);
            var count=r.GetComponent<MeshFilter>().sharedMesh.triangles.Length/3;
            total+=count;data.Add(r.name+" | "+count+" | "+m.name+" | "+AssetDatabase.GetAssetPath(m.mainTexture));
        }
        data.Add($"{renders.Length} yard meshes, {total} triangles");
        File.WriteAllLines(WitnessOut+"/Materials.txt",data);
        AssetDatabase.SaveAssets();Physics.SyncTransforms();
        EditorSceneManager.MarkSceneDirty(s);if(!EditorSceneManager.SaveScene(s))throw new Exception("Save failed");
        k.GaleChecks(WitnessOut);
    }
    // Keep the continuous passage deck and replace only its guard mesh in the new scene.
    void WitnessPier(){
        var target=GameObject.Find(GaleRoot+"/CLAY passage frames");
        if(!target||!target.GetComponent<MeshCollider>())throw new Exception("Clay rail missing");
        foreach(int side in sides){
            Vector3 At(float x)=>Mouth(4,x,0,-6.93f*side);
            float[] joints={-105,0,178,264,282.59f};
            for(int j=1;j<joints.Length;j++){
                var a=At(joints[j-1]);var b=At(joints[j]);
                if(j==3&&side<0){Rail(a,At(220));Rail(At(228),b);}
                else Rail(a,b,j%3==0);
                Beam(a-Y*1.03f,b-Y*1.03f,.25f,.42f,iron);
            }
        }
        var guards=WorksMesh("Witness threshold");
        target.GetComponent<MeshFilter>().sharedMesh=guards;
        target.GetComponent<MeshCollider>().sharedMesh=guards;
        Block(Wt(0,10.43f,-.675f),8,1.34f,7.2f,bone);
        Block(Wt(0,34.5f,-1.202f),42,2.4f,41,stone);
        foreach(int s in sides){
            Beam(Wt(4*s,7),Wt(4*s,14),.17f,.06f,umber);
            Rail(Wt(3.96f*s,6.89f),Wt(3.96f*s,14));
            Rail(Wt(4*s,14.12f),Wt(20.86f*s,14.12f));
            Rail(Wt(20.86f*s,14.12f),Wt(20.86f*s,54.86f));
        }
        Rail(Wt(-20.86f,54.86f),Wt(20.86f,54.86f));
        FirePart("Apron",0);
        for(int j=0;j<3;j++){
            int z=17+j*17;
            foreach(int side in sides){
                var a=Wt(16*side,z,-3.1f);
                Drum(a-Y*79,a,3.18f,1.46f,slate);
                Drum(a-Y*8,a,1.6f,3.06f,iron);
                Beam(a-Y*13,Wt(0,z,-3.12f),1.27f,1.48f,bronze);
                Beam(a-Y*7,Wt(20*side,z,-3.11f),1.23f,1.44f,gun);
            }
            Beam(Wt(-21,z,-2.84f),Wt(21,z,-2.84f),2.17f,1.29f,umber);
        }
        foreach(int side in sides){
            var p=Wt(3.69f*side,11.54f);
            Block(p+Y*2.7f,.34f,5.4f,.38f,wood);
            Beam(p+Y*2.74f,p+Y*4.42f-X*1.7f*side,.21f,.22f,wood);
            Lantern(p-X*side*.35f+Y*2.22f,false);
            Beam(p+Y*2.49f-X*side*.35f,p+Y*2.49f,.057f,.07f,gun);
        }
        Block(Wt(0,11.54f,4.91f),8.74f,1.21f,.45f,indigo);
        Block(Wt(0,11.54f,5.57f),9.02f,.143f,.94f,tide);
        Lettering("WITNESS YARD",Wt(0,11.30f,4.91f),X,.69f,cream);
        FirePart("Pier and gate",3);
        routes.Add(("To the sea walk",new[]{Wt(-329,0),Wt(-224,0),Wt(-46,0),Wt(40,0),Shore(-103,7.63f)}));
        routes.Add(("Through the gate",new[]{Wt(0,0),Wt(0,14.2f),Wt(0,19),Wt(1.55f,24),Wt(1.55f,30),Wt(0,35)}));
        routes.Add(("Platform approach",new[]{Shore(-103,7.63f),Shore(-56,7.63f),Shore(-56),Shore(-59)+Y*.032f,Shore(-94,0,9.52f),Shore(-103,0,9.52f),Shore(-103,3.62f,9.52f)}));
    }
 }
}
