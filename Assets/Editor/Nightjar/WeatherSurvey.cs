using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;
namespace Nightjar {
 internal sealed partial class Keelhouse {

    const string WsScene="Assets/Scenes/Keelhouse Weather.unity",WsDir=Dir+"/Weather",WsOut=Out+"/Weather",WsName="Weather kites";
    static Vector3 WsBed(float z,float x=0,float h=0)=>ByRoad(z,x,h+x*(27f*190/(609*609+27*27))-.008f);
    static void WsScenes(string label){
        HazePhotos(label,WsOut,s=>{
            void Look(string n,float z,float x,float at,float side,float up,float fov=73)=>s(n,WsBed(z,x,1.62f),WsBed(at,side,up),fov);
            Look("01 From the last chart",-427,-40,-325,-19,8);
            Look("02 First bend",-389,-7,-316,-26,8);
            Look("03 High wire",-337,-8,-302,-27,9);
            Look("04 Out of the vault",-270,-7,-196,-21,6);
            Look("05 Westward",-218,-6,-172,-16,3);
            Look("06 To the sky",-162,-8,-168,-57,50,85);
            Look("07 The windward road",-114,-7,-46,-28,8);
            Look("08 Above the sea",-56,-7,-39,-26,3);
            Look("09 Down from Lantern",39,-6,-62,-29,13);
            Look("10 Return",-126,-7,-201,-38,13);
            s("11 Along the ridge",WsBed(-192,-350,79),WsBed(-184,-23,20),73);
            s("12 The upper air",WsBed(-407,-102,62),WsBed(-109,-67,61),76);
        },12);
    }
    [MenuItem("Tools/Nightjar/Survey Weather")]
    static void WsSite(){
        HpClean();var s=SceneManager.GetActiveScene();
        if(s.path!=QuScene&&s.path!=ByScene&&s.path!=WsScene)throw new Exception("Start from saved Trials or Soundings");
        if(!File.Exists(WsScene)&&!AssetDatabase.CopyAsset(ByScene,WsScene))throw new Exception("Copy");
        if(s.path!=WsScene)s=EditorSceneManager.OpenScene(WsScene);
        if(GameObject.Find("/"+WsName))throw new Exception("Weather exists");
        if(!AssetDatabase.IsValidFolder(WsDir))AssetDatabase.CreateFolder(Dir,"Weather");
        Directory.CreateDirectory(WsOut);Physics.SyncTransforms();
        var rows=new List<string>{"z\toffset\ty\tground\tcontact\tceiling\tname"};
        for(int z=-402;z<=56;z+=2){
            for(int x=-8;x>=-224;x-=x>-88?2:8){
                var p=WsBed(z,x);var mask=QueryTriggerInteraction.Ignore;
                var d=Physics.RaycastAll(p+Y*2,-Y,12,~0,mask).OrderBy(a=>a.distance).FirstOrDefault();
                var u=Physics.RaycastAll(p+Y*560,-Y,558,~0,mask).OrderByDescending(a=>a.distance).FirstOrDefault();
                var g=Physics.OverlapBox(p+Y*2,P(1.04f,2.26f,1.04f),Quaternion.identity,~0,mask);
                rows.Add($"{z}\t{x}\t{p.y:F3}\t{(d.collider?d.point.y-p.y:-99):F3}\t"+string.Join("|",g.Select(a=>a.name).Distinct())+$"\t{(u.collider?u.point.y-p.y:999):F2}\t{(u.collider?u.collider.name:"")}");
            }
        }
        File.WriteAllLines(WsOut+"/Roof.tsv",rows);
        WsScenes("Before");
    }
 }
}
