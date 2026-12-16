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
    const string SlingsScene="Assets/Scenes/Keelhouse Slings.unity",SlingsOut=Out+"/Slings",SlingsDir=Dir+"/Slings",Slung="10  Two reef slings and outbound caisson";
    static Vector3 InclineM(float z,float side=8.9f){
        float q=(z+1720)/620;
        return RailBed(P(302-40*q+side,93+175*q,z));
    }
    [MenuItem("Tools/Nightjar/Survey Slings")]
    static void TraceCradles(){
        var scene=SceneManager.GetActiveScene();
        if(EditorApplication.isPlayingOrWillChangePlaymode||scene.path!=LanternScene||scene.isDirty)throw new Exception("Survey saved Lantern");
        Physics.SyncTransforms();
        var report=new List<string>();
        var a=GameObject.Find(Root+"/"+Slung).GetComponent<MeshFilter>();
        report.Add(AssetDatabase.GetAssetPath(a.sharedMesh)+" | "+a.sharedMesh.vertexCount+" | children "+a.transform.childCount);
        for(int z=-1555;z<=-1420;z+=5){
            var start=InclineM(z);
            var v=Physics.RaycastAll(start+Y*1.6f,X,172).OrderBy(h=>h.distance).Where(h=>h.collider.name==Slung).Select(h=>h.point.x.ToString("F2"));
            var w=Physics.RaycastAll(P(471,start.y+1.6f,z),-X,178).OrderBy(h=>h.distance).Where(h=>h.collider.name==Slung).Select(h=>h.point.x.ToString("F2"));
            var blocks=Physics.OverlapBox(start+X*38+Y*2.7f,P(38,2.55f,3)).Where(c=>c.name!=Slung&&!c.name.StartsWith("11  Walking"));
            report.Add($"{start:F3} | {string.Join(",",v)} to {string.Join(",",w)} | "+string.Join(", ",blocks.Select(c=>c.name)));
        }
        foreach(var q in new[]{P(508,133,-1309),P(527,125,-1261),P(566,113,-1185),P(590,113,-1105),P(537,132,-1220),P(594,130,-1143)}){
            report.Add("Gap "+q+" | "+string.Join(", ",Physics.OverlapBox(q,P(37,19,34)).Select(c=>c.name)));
        }
        File.WriteAllLines(SlingsOut+"/Site.txt",report);
        CaptureDistrict(SlingsOut,shot=>{
            shot("Site big",InclineM(-1460)+Y*1.62f,P(404,163,-1460),76);
            shot("Site small",InclineM(-1525)+Y*1.62f,P(409,147,-1525),76);
            shot("Site interior",P(424,161,-1510),P(471,145,-1378),81);
            shot("Site gap",P(498,142,-1316),P(632,121,-952),67);
            shot("Site outer",P(237,315,-1216),P(463,153,-1461),72);
            shot("Site high",P(562,336,-1156),P(522,130,-1197),87);
        });
    }
 }
}
