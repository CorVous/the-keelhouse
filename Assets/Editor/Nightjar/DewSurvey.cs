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
    const string DwScene="Assets/Scenes/Keelhouse Dew.unity",DwDir=Dir+"/Dew",DwOut=Out+"/Dew",DwRoot="The dew line";
    static Duct cachedDw;
    static Duct bellowsDw=>cachedDw??=Passages()[10];
    static Vector3 Dew(float t,float z=0,float h=0)=>bellowsDw.At(t)+Z*z+Y*h;
    static void PhotosDw(string dir){
        Directory.CreateDirectory(dir);
        CaptureDistrict(dir,shot=>{
            void V(string id,float t,float z,float h,float u,float w,float y,float angle=68)=>shot(id,Dew(t,z,h),Dew(u,w,y),angle);
            V("01 Lung",3,0,1.65f,69,0,2);
            V("02 Vault",84,0,1.65f,138,0,2);
            V("03 Mouth",124,0,1.65f,181,0,4);
            V("04 First light",134,0,1.65f,171,10,4);
            V("05 Rims",151,0,1.65f,172,14,-1);
            V("06 Down",163,1,1.65f,166,16,-9);
            V("07 Understory",184,1,1.65f,171,18,-7);
            V("08 West",200,0,1.65f,161,10,2);
            V("09 Sound",220,0,1.65f,255,-6,1);
            V("10 Crop",260,0,1.65f,305,-8,2);
            V("11 Midpoint",279,0,1.65f,179,3,4,52);
            V("12 Baskets",301,-1,1.65f,312,-11,1);
            V("13 Above",340,0,1.65f,292,-4,3);
            V("14 Gap",371,0,1.65f,430,6,2);
            V("15 Far bank",416,0,1.65f,440,8,3);
            V("16 Return",455,0,1.65f,421,3,3);
            V("17 Along the deck",505,0,1.65f,258,5,0,38);
            V("18 Road",530,0,1.65f,352,0,2,60);
            V("19 Vault profile",155,102,17,168,0,-2,58);
            V("20 Low wall",167,46,-16,181,0,-4,69);
            V("21 Arches",80,-112,-2,193,0,2,51);
            V("22 From above",177,32,61,178,9,-3,63);
            V("23 Middle distance",274,-85,19,308,0,-2);
            V("24 From the sea",329,105,-41,272,0,0);
            V("25 Terrace",440,87,29,431,0,1,56);
            V("26 Whole crossing",264,338,63,264,0,3,55);
            V("27 Looking back",512,-95,63,181,0,-1,49);
            V("28 At the edge",147,1,1.65f,151,12,-2);
        });
    }
    static void WalkDw(Keelhouse k){
        var d=bellowsDw;
        k.routes.Add(("Bellows crossing",new[]{Well(5),d.a,d.b,d.road}));
        foreach(int s in sides)k.routes.Add(("Bellows shoulder "+s,new[]{d.a+Z*s*1.21f,d.b+Z*s*1.21f}));
    }
    [MenuItem("Tools/Nightjar/Survey Dew")]
    static void SurveyDw(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=FnScene||s.isDirty||EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Saved Fen required");
        Directory.CreateDirectory(DwOut);Physics.SyncTransforms();
        var list=new List<string>();
        foreach(string tag in new[]{"wind deck","wind vault","station boards"}){
            var f=GameObject.Find("Bellows feeder "+tag).GetComponent<MeshFilter>();
            list.Add(f.name+" | "+f.transform.position+" | "+AssetDatabase.GetAssetPath(f.sharedMesh)+" | "+f.GetComponent<LODGroup>());
        }
        for(int j=110;j<=520;j+=10){
            foreach(int sign in sides){
                var p=Dew(j,sign*17,-5);
                var hits=Physics.OverlapBox(p,P(5,24,14.42f),Quaternion.identity,~0,QueryTriggerInteraction.Ignore);
                var ids=hits.Select(h=>h.name).Distinct().ToList();
                if(ids.Count>0)list.Add(j+" "+sign+" "+string.Join(" | ",ids));
            }
        }
        File.WriteAllLines(DwOut+"/Site.txt",list);
        var k=new Keelhouse{seaLine=GaleLine()};WalkDw(k);k.GaleChecks(DwOut);
        PhotosDw(DwOut+"/Before");
    }
 }
}
