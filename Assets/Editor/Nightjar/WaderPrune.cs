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
    void WaPrune(){
        var production=GameObject.Find("/"+FlName).transform;
        var report=new List<string>{"Verge\tTrimmed vertices"};
        for(int i=6;i<12;i++){
            string tag="Sea fan "+(i-5);
            var group=production.Find("Stairs "+tag+" seed heads").GetComponent<LODGroup>().GetLODs();
            var near=waStops.Where(r=>r.bay==i).ToArray();
            for(int n=0;n<2;n++){
                string title=n==0?"Stairs "+tag+" seed heads":"Rain far "+tag;
                var src=AssetDatabase.LoadAssetAtPath<Mesh>(WorksDir+"/"+title+".asset");
                var filter=group[n].renderers[0].GetComponent<MeshFilter>();
                var v=src.vertices;int count=0;
                for(int j=0;j<v.Length;j++){
                    foreach(var r in near){
                        var delta=v[j]-r.toe;
                        if(Abs(delta.x)>11||Abs(delta.z)>11)continue;
                        float x=Abs(Vector3.Dot(delta,r.across)),u=Vector3.Dot(delta,r.front);
                        if(x>2.2f||u< -6.65f||u>3.49f)continue;
                        float scale=Max(.056f,SmoothStep(0,1,Max((x-1.37f)*1.21f,u-2.49f)));
                        v[j].y=r.toe.y+Max(0,delta.y)*scale;count++;break;
                    }
                }
                if(count==0){filter.sharedMesh=src;continue;}
                string file=WaDir+"/"+title+".asset";
                var dst=AssetDatabase.LoadAssetAtPath<Mesh>(file);
                if(!dst){dst=Object.Instantiate(src);AssetDatabase.CreateAsset(dst,file);}
                dst.vertices=v;dst.RecalculateBounds();
                EditorUtility.SetDirty(dst);filter.sharedMesh=dst;
                report.Add(title+"\t"+count);
            }
        }
        File.WriteAllLines(WaOut+"/Growth.tsv",report);
    }
 }
}
