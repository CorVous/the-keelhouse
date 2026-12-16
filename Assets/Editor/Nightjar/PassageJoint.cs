using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    const string CxScene="Assets/Scenes/Keelhouse Passageways.unity";
    static Vector3 CxJoin=>P(883.51f,69.2f,-2588);
    void CxTongue(Material mat){
        // Short hinged fingers follow the crossfall of the through road.
        Vector3 V(float x,float z,float y=0)=>P(x,.046f+.1f*z*Clamp01((x-.09f)/.56f)+y,z);
        void Panel(float a,float b,float l,float r,float height,float thick,Color color){
            var p=V(a,l,height);var q=V(a,r,height);var s=V(b,r,height);var t=V(b,l,height);var u=Y*thick;
            Face(p,q,s,t,color);Face(t-u,s-u,q-u,p-u,deep);
            Face(q,p,p-u,q-u,slate);Face(t,s,s-u,t-u,slate);
            Face(s,q,q-u,s-u,gun);Face(p,t,t-u,p-u,gun);
        }
        for(int i=-10;i<10;i++){
            float z=i*.204f;
            var c=i==-10||i==9?ochre:i%2==0?slate:gun;
            Panel(-.485f,.09f,z,z+.204f,0,.128f,c);
            Panel(.09f,.65f,z,z+.204f,0,.128f,c);
            Panel(.65f,1.23f,z,z+.204f,0,.128f,c);
        }
        Mount(root,WorksMesh("Harbour arm hinged apron"),mat,CxJoin,true);
        for(int i=-10;i<10;i++){
            float z=(i+.5f)*.204f;
            foreach(float a in new[]{-.356f,1.105f}){
                var p=V(a,z);
                Drum(p-Y*.012f,p+Y*.009f,.036f,.032f,bronze,10);
                Drum(p+Y*.008f,p+Y*.015f,.019f,.018f,deep,6);
            }
            foreach(float a in new[]{-.17f,.007f,.73f,.915f})
                Panel(a,a+.031f,z-.079f,z+.079f,.005f,.015f,i%2==0?steelCx:bronze);
            if(i%2==0)Panel(.1f,.64f,z-.086f,z+.086f,.005f,.018f,ochre);
            Drum(V(-.38f,z-.09f,-.173f),V(-.38f,z+.09f,-.173f),.131f,.131f,copper,12);
            Beam(V(-.378f,z,-.215f),V(.885f,z,-.215f),.159f,.196f,deep);
        }
        foreach(int s in new[]{-1,1}){
            var a=V(-.341f,s*2.018f);var b=V(.706f,s*2.018f);
            foreach(var p in new[]{a,b}){
                Drum(p-Y*.218f,p+Y*.16f,.117f,.114f,copper,12);
                Drum(p+Y*.16f,p+Y*1.037f,.06f,.06f,deep,12);
                Drum(p+Y*.872f,p+Y*1.039f,.069f,.069f,ochre,12);
            }
            foreach(float h in new[]{.48f,1.016f})Drum(a+Y*h,b+Y*h,.044f,.044f,bronze,12);
            Beam(a-Y*.274f,b-Y*.275f,.189f,.452f,copper);
            Beam(b-Y*.29f,b+X*.761f-Y*.652f,.205f,.178f,gun);
            Beam(a+Y*.56f,b+Y*.56f,.108f,.962f,deep);
        }
        Mount(root,WorksMesh("Harbour arm cheek plates and pins"),mat,CxJoin,true);
    }
    static readonly Color steelCx=H("98A8A7");
    static void CxPlateView(string label){
        HazePhotos(label,CxOut,shot=>{
            var o=CxJoin;
            shot("01 The joint",o+P(-2,2.732f,1.21f),o+X*.405f,67);
            shot("02 Coming off the arm",o+P(5.42f,1.81f,-.41f),o-X*3.5f,69);
            shot("03 Over the channel",o+P(-3.6f,-.694f,6.14f),o-Y*.35f,63);
            shot("04 Inspection bridge",o+P(-11.5f,1.48f,.34f),o+X,58);
        },4);
        var data=new System.Collections.Generic.List<string>{"z\tx\ty\tfloor"};
        for(int i=-3;i<=3;i++)for(int j=-14;j<=36;j++){
            var p=CxJoin+P(j*.04f,0,i*.515f);
            bool on=Physics.Raycast(p+Y*.66f,-Y,out var hit,1.16f,~0,QueryTriggerInteraction.Ignore);
            data.Add($"{p.z:F3}\t{p.x:F3}\t{(on?hit.point.y.ToString("F3"):"-")}\t{(on?hit.collider.name:"-")}");
        }
        File.WriteAllLines(CxOut+"/"+label+".tsv",data);
    }
    [MenuItem("Tools/Nightjar/Join Passageways")]
    static void CxPlate(){
        HpClean();var s=SceneManager.GetActiveScene();
        if(s.path!=IpScene||File.Exists(CxScene))throw new Exception("Begin with original Imprint and a new scene");
        if(!AssetDatabase.CopyAsset(IpScene,CxScene))throw new Exception("Scene copy");
        s=EditorSceneManager.OpenScene(CxScene);
        if(s.path!=CxScene||!GameObject.Find("/"+IpRoot))throw new Exception("Check source");
        Physics.SyncTransforms();CxPlateView("Before");
        var deck=UnityEngine.Object.FindObjectsOfType<MeshRenderer>().First(m=>m.name=="Inspection swing bridge deck");
        var k=new Keelhouse{root=new GameObject("Harbour Arm expansion joint").transform};
        k.CxTongue(deck.sharedMaterial);
        Physics.SyncTransforms();CxPlateView("After");
        AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(s);
        if(!EditorSceneManager.SaveScene(s))throw new Exception("Save crossing");
        CxLog("Saved Harbour Arm joint");
        CxSolve();
    }
 }
}
