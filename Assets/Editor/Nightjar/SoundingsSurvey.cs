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

    const string ByScene="Assets/Scenes/Keelhouse Soundings.unity",ByDir=Dir+"/Soundings",ByOut=Out+"/Soundings",ByName="The coast archive";
    static Vector3 ByRoad(float z,float side=0,float lift=0){
        Vector3 a=P(302,92,-1720),b=P(262,267,-1100),c=P(258,429,-519),d=P(285,619,90);
        a=Vector3.Lerp(a,b,16/Vector3.ProjectOnPlane(b-a,Y).magnitude);a.y=92;
        return (z<b.z?Vector3.Lerp(a,b,InverseLerp(a.z,b.z,z)):z<c.z?Vector3.Lerp(b,c,InverseLerp(b.z,c.z,z)):
            Vector3.Lerp(c,d,InverseLerp(c.z,d.z,z)))+X*side+Y*lift;
    }
    static void ByViews(string label){
        HazePhotos(label,ByOut,s=>{
            void Lens(string name,float z,float side,float tz,float offset,float h,float fov=69){
                s(name,ByRoad(z,side,1.63f),ByRoad(tz,offset,h),fov);
            }
            Lens("01 Below the grade",-1607,-6,-1455,-8,4);
            Lens("02 Rise",-1418,6,-1301,7,6);
            Lens("03 Under the well",-1290,-7,-1210,-18,3);
            Lens("04 Watch",-1111,7,-1011,19,4);
            Lens("05 Midway",-938,-7,-863,-10,3);
            Lens("06 In the shade",-761,6,-670,13,10);
            Lens("07 Roof hatch",-586,-7,-485,-22,3);
            Lens("08 The long run",-389,7,-316,26,3);
            Lens("09 Toward the coast",-216,-7,-320,-29,1);
            Lens("10 Back down",-78,5,-150,11,1);
            s("11 From the east",ByRoad(-918,571,125),ByRoad(-894,0,0),65);
            s("12 From the west",ByRoad(-778,-493,78),ByRoad(-894,0,0),68);
        },12);
    }
    [MenuItem("Tools/Nightjar/Survey Soundings")]
    static void BySite(){
        HpClean();var s=SceneManager.GetActiveScene();
        if(s.path!=UtScene&&s.path!=QuScene&&s.path!=ByScene)throw new Exception("Open clean Undertone or Trials");
        if(!File.Exists(ByScene)&&!AssetDatabase.CopyAsset(UtScene,ByScene))throw new Exception("Undertone copy");
        if(s.path!=ByScene)s=EditorSceneManager.OpenScene(ByScene);
        if(GameObject.Find("/"+ByName))throw new Exception("Existing archive");
        if(!AssetDatabase.IsValidFolder(ByDir))AssetDatabase.CreateFolder(Dir,"Soundings");
        Directory.CreateDirectory(ByOut);Physics.SyncTransforms();
        var report=new List<string>{"z\tfrom axis\tx\ty\tfloor delta\tcontact"};
        for(int z=-1616;z<=0;z+=4)foreach(int side in new[]{-1,1})foreach(int r in new[]{5,10,14,19,25,31,37,43,49,55,61,67,73,79,85,91,97,103,109,115,121,127,133,139,145,151,157,163,169,175,181}){
            var p=ByRoad(z,r*side);
            var hits=Physics.OverlapBox(p+Y*2,P(r<12?.36f:3.01f,r<12?1.71f:5,2.01f),Quaternion.identity,~0,QueryTriggerInteraction.Ignore);
            float delta=-100;
            if(r<12){
                var floor=Physics.RaycastAll(p+Y*1.3f,-Y,4,~0,QueryTriggerInteraction.Ignore).OrderBy(h=>h.distance).FirstOrDefault();
                if(floor.collider)delta=floor.point.y-p.y;
            }
            report.Add($"{z}\t{r*side}\t{p.x:F3}\t{p.y:F3}\t{delta:F3}\t"+string.Join("|",hits.Select(h=>h.name).Distinct()));
        }
        File.WriteAllLines(ByOut+"/Climb.tsv",report);
        var track=SaltLine();
        File.WriteAllLines(ByOut+"/Salt.tsv",track.nodes.Where(p=>p.z<0).Select(p=>$"{p.x:F3}\t{p.y:F3}\t{p.z:F3}"));
        ByViews("Before");
    }

 }
}
