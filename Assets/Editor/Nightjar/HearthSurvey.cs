using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;

namespace Nightjar {
 internal sealed partial class Keelhouse {
    const string HhScene="Assets/Scenes/Keelhouse Hearth.unity",HhDir=Dir+"/Hearth",HhOut=Out+"/Hearth",HhRoot="The cloth district";
    static readonly string[] HhFrames={"01 Cloth gate","02 Arcade","03 Steam row","04 Water court","05 At home","06 Sleeper","07 Weights","08 Forks","09 Dye house","10 Shift change","11 Egg cups","12 Net loft","13 Broth","14 Menders","15 Swifts","16 Book room","17 Counter","18 Blue","19 Clay","20 Curved roof","21 North row","22 Spindles","23 Leeward","24 Last stall","25 West","26 Across","27 Shade","28 The quay","29 Fork room","30 Vat","31 South","32 North","33 Window","34 Cradle","35 Old market","36 Two streets"};
    static Vector3 HhBase(int k)=>P(new[]{-35,-21,-1,11,22}[k%5],5,k<5?104:135);
    static int HhSign(int k)=>(k%5%2==0?1:-1)*(k<5?1:-1);
    static Vector3 HhCounter(int k)=>P(33.76f+8.62f*(k%4),5,k<4?104:135);
    static void HhPhotos(string dir){
        Directory.CreateDirectory(dir);
        CaptureDistrict(dir,shot=>{
            void View(int j,Vector3 p,Vector3 q,float angle=70)=>shot(HhFrames[j-1],p,q,angle);
            View(1,P(65.85f,6.62f,62.12f),P(65.85f,7,115));
            View(2,P(65,6.62f,104),P(29,7.45f,104),72);
            View(3,P(-41,6.62f,104),P(12,7,105),71);
            View(4,P(-29,2,117),P(12,7,117),69);
            View(5,P(11,6.63f,101.06f),P(11,6.75f,96.1f),73);
            View(6,P(-.36f,6.63f,112),P(-3.74f,6.44f,114.24f),74);
            for(int k=0;k<10;k++){
                Vector3 A(float x,float h,float z)=>HhBase(k)+P(x,h,z*HhSign(k));
                View(7+k,A(-.57f,1.63f,5.59f),A(2.37f,1.36f,8.17f),79);
            }
            for(int k=0;k<8;k++){
                Vector3 B(float x,float h,float z)=>HhCounter(k)+P(x,h,z*(k<4?1:-1));
                View(17+k,B(-.3f,1.62f,2.48f),B(.8f,1.72f,7.39f),84);
            }
            View(25,P(-42,6.61f,135),P(-16,7,134));
            View(26,P(29,6.62f,119.3f),P(46,8,115));
            View(27,P(21,6.62f,102),P(11,7.2f,98));
            View(28,P(37,20,170),P(0,7,114),55);
            View(29,P(-19.38f,6.51f,96),P(-17.96f,6.45f,95.72f),74);
            View(30,P(.39f,6.48f,112),P(1.94f,6.32f,113.2f),69);
            View(31,P(35,6.61f,103.3f),P(45,7,108));
            View(32,P(63,6.63f,135),P(40,7.6f,132));
            View(33,P(-.94f,6.56f,109.28f),P(-1,6.62f,114.3f),82);
            View(34,P(10.71f,6.66f,96.41f),P(7.9f,6.51f,94.95f),76);
            View(35,P(57,6.61f,103),P(52,9,85));
            View(36,P(-66,22,121),P(10,5,117),59);
        });
    }
    [MenuItem("Tools/Nightjar/Survey Hearth")]
    static void HhSurvey(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=BlScene||s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode)return;
        Directory.CreateDirectory(HhOut);
        Physics.SyncTransforms();
        var hits=new SortedSet<string>();
        for(int i=25;i<67;i+=2)foreach(int y in new[]{6,10,14}){
            foreach(var hit in Physics.RaycastAll(P(i,y,103.9f),-Z,50,~0,QueryTriggerInteraction.Ignore)){
                var c=hit.collider;var r=c.GetComponent<Renderer>();
                hits.Add(c.name+" | "+c.transform.parent+" | "+c.bounds+" | "+(r?r.sharedMaterial.name:""));
            }
        }
        foreach(var r in Object.FindObjectsOfType<MeshRenderer>()){
            var b=r.bounds;
            if(!b.Intersects(new Bounds(P(50,10,88),P(36,10,22)))||b.size.magnitude<4||b.size.magnitude>300)continue;
            hits.Add("Visual | "+r.name+" | "+r.transform.parent+" | "+b+" | "+r.sharedMaterial.name);
        }
        File.WriteAllLines(HhOut+"/South.txt",hits);
        HhPhotos(HhOut+"/Before");
    }
 }
}
