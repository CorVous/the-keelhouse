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
    const string FnScene="Assets/Scenes/Keelhouse Fen.unity",FnDir=Dir+"/Fen",FnOut=Out+"/Fen",FnRoot="The reed cutters";
    static readonly Vector3 reedYard=P(-152,1.03f,36),fenHide=P(-91,.88f,.75f),rainStage=P(-158.58f,2.5f,-221.01f);
    static readonly Vector3[] waterEnds={P(-152,1.2f,18),P(-91,1,-16),P(-160.32f,2.15f,-209.77f)};
    static readonly string[] fnFrames={"01 Steam yard","02 First reeds","03 Inlet","04 Tying floor","05 Tall barn","06 Bundles","07 South table","08 Under the eaves","09 At the water","10 Warm shore","11 Toward the fork","12 Low bridge","13 Hide","14 North slit","15 The nest","16 Tangles","17 Low crossing","18 The elbow","19 Carpet","20 High bank","21 Among the roots","22 Shaded turn","23 Detour","24 Under the arch","25 Water music","26 Old survey","27 Gutter","28 Above","29 Through the reeds","30 On foot","31 Halfway","32 The entrance","33 Pool","34 Loft","35 Far marsh","36 Cut edge"};
    static void PhotosFn(string dir){
        Directory.CreateDirectory(dir);
        CaptureDistrict(dir,shot=>{
            void V(int i,Vector3 a,Vector3 b,float f=69)=>shot(fnFrames[i-1],a,b,f);
            V(1,P(-43,6.62f,66),P(-144,1,15),67);
            V(2,P(-86,4.6f,57),P(-121,2,30),70);
            V(3,P(-121,3.09f,30),P(-153,3,26),68);
            V(4,P(-152,2.82f,18),P(-152,4,36),54);
            V(5,P(-168,7,26),P(-152,3,36),62);
            V(6,reedYard+P(.4f,1.63f,-2.69f),reedYard+P(3.31f,1,1));
            V(7,reedYard+P(.1f,1.6f,-1.55f),reedYard+P(-2.82f,.92f,.3f));
            V(8,reedYard+P(0,1.61f,2.63f),reedYard+P(0,1.62f,-8),82);
            V(9,P(-147,.33f,23.33f),P(-153,1.3f,26.9f),61);
            V(10,P(-159,4,20),P(-189,2,21),58);
            V(11,P(-136,2.46f,-3),P(-152,3,30),54);
            V(12,P(-91,2.62f,-16),P(-91,2.81f,1),59);
            V(13,fenHide+P(0,1.62f,-3.94f),fenHide+P(0,1.75f,1.41f),80);
            V(14,fenHide+P(.14f,1.55f,1),fenHide+P(-1,1.4f,5),71);
            V(15,fenHide+P(-.62f,1.63f,1.593f),fenHide+P(-1.09f,1.414f,3.43f),51);
            V(16,P(-121,1.94f,-7.6f),P(-110,1.8f,-14),58);
            V(17,P(-91,2.62f,-16),P(-158,3,16),68);
            V(18,P(-69,3.62f,-49),P(-89,1.56f,-24),65);
            V(19,P(-201,2.62f,23),P(-159,2.6f,29),57);
            V(20,P(-221,40,82),P(-149,2,11),60);
            V(21,P(-133,15.62f,-135),P(-202,18,-108),73);
            V(22,P(-145,3.8f,-209),P(-173,4,-212),65);
            V(23,P(-160.32f,3.77f,-209.77f),P(-158.58f,5,-221.01f),65);
            V(24,rainStage+P(-.21f,1.62f,3.21f),rainStage+P(0,2.43f,-2),81);
            V(25,rainStage+P(.04f,1.62f,-.1f),rainStage+P(2.35f,.83f,-1),68);
            V(26,rainStage+P(-.28f,1.6f,-2.13f),P(-169,12,-170),69);
            V(27,rainStage+P(-.4f,1.61f,.22f),rainStage+P(-2.39f,1,-.9f),60);
            V(28,rainStage+P(0,1.56f,0),rainStage+P(.5f,24,.06f),87);
            V(29,P(-222,3.63f,-7),P(-169,1,-13),65);
            V(30,P(-108,2.56f,-11.1f),P(-91,2.6f,-8),66);
            V(31,P(-19,2.94f,-122),P(-18,3.1f,-142),71);
            V(32,P(-194,3.62f,-217),P(-194,6.3f,-290),65);
            V(33,P(-194,2.26f,-275),P(-194,5.63f,-303),57);
            V(34,P(-194,1.82f,-282.27f),P(-195,8,-315),62);
            V(35,P(-316,18,-35),P(-156,2,14),45);
            V(36,P(-152,2.71f,26),P(-156,1.13f,29),65);
        });
    }
    [MenuItem("Tools/Nightjar/Survey Fen")]
    static void SurveyFn(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=HhScene||s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode)return;
        Directory.CreateDirectory(FnOut);Physics.SyncTransforms();
        var report=new List<string>();
        int j=0;
        foreach(var c in new[]{reedYard,fenHide,rainStage}){
            var start=waterEnds[j++];
            for(int i=0;i<=15;i++){
                var p=Vector3.Lerp(start,c,i/15f);
                var hits=Physics.OverlapBox(p+Y*1.28f,P(i==15?4.38f:1.57f,1.17f,i==15?4.38f:1),Quaternion.identity,~0,QueryTriggerInteraction.Ignore);
                if(hits.Length>0)report.Add(j+" at "+p+" "+string.Join(" / ",hits.Select(h=>h.name)));
            }
            for(int k=-3;k<=3;k++){
                var a=c+X*k;
                report.Add(a+" overhead "+string.Join(", ",Physics.RaycastAll(a+Y, Y,60).OrderBy(hit=>hit.distance).Take(3).Select(hit=>hit.collider.name+" "+hit.point)));
            }
        }
        foreach(var a in Object.FindObjectsOfType<AudioSource>())if(Vector3.Distance(a.transform.position,wetVault)<175)
            report.Add("Near pool "+a.name+" "+a.transform.position+" range "+a.maxDistance);
        File.WriteAllLines(FnOut+"/Sites.txt",report);PhotosFn(FnOut+"/Before");
    }
 }
}
