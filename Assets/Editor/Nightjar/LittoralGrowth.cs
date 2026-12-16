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
    void LitResize(){
        string[] east={"10 Pearl arcade","11 Growth bands","Keel Scalloped collection lips","Keel Grader arches","Keel Flying arches"};
        var basis=Object.FindObjectsOfType<MeshFilter>().Where(f=>east.Contains(f.name)||f.name.StartsWith("Bloom White trunks")||f.name.StartsWith("Bloom Joined branches")).ToArray();
        var report=new List<string>();
        foreach(var source in basis){
            bool west=source.name.StartsWith("Bloom");
            bool branches=source.name.StartsWith("Bloom Joined");
            foreach(var f in source.GetComponentsInChildren<MeshFilter>()){
                if(f!=source&&f.name!=FarTag)continue;
                string label=source.name+(f==source?"":" far");
                var path=LitDir+"/"+label+".asset";var link=LitOut+"/"+label+".source";
                var old=f.sharedMesh;
                if(AssetDatabase.GetAssetPath(old).StartsWith(LitDir+"/",StringComparison.Ordinal))old=AssetDatabase.LoadAssetAtPath<Mesh>(File.ReadAllText(link));
                else File.WriteAllText(link,AssetDatabase.GetAssetPath(old));
                var m=Object.Instantiate(old);
                var v=m.vertices;var c=m.colors32;var uv=m.uv;
                if(c.Length!=v.Length)c=new Color32[v.Length];
                if(uv.Length!=v.Length)uv=new Vector2[v.Length];
                float low=999,high=-999,tall=-999;
                for(int i=0;i<v.Length;i++){
                    var p=f.transform.TransformPoint(v[i]);float y=p.y;
                    low=Min(low,y);high=Max(high,y);
                    if(!branches){
                        // Hold the intertidal shelves. Shorten the existing hangers
                        // from below, keeping their sockets in the vault fixed.
                        p.y+=y*SmoothStep(0,1,Clamp01((y-6)/24))*(1-Clamp01((y-148)/263));
                        if(west){
                            // The oldest edge of the stand turns inward at the
                            // first port gallery. Keep its waterline roots fixed.
                            float drift=SmoothStep(0,1,InverseLerp(29,60,p.y))*(1-SmoothStep(0,1,InverseLerp(86,154,p.y)));
                            if(source.name=="Bloom White trunks 10")
                                p.x+=13.5f*drift*(1-SmoothStep(0,1,InverseLerp(10,26,Abs(p.z+242))));
                            uv[i].x+=(p.y-y)*.42f;
                        }
                        else{
                            Color col=c[i];
                            float val=Max(col.r,Max(col.g,col.b));
                            float pink=Clamp01((col.r-col.b)*1.62f);
                            float edge=Sin(.31f*p.x+.17f*p.z+.08f*y);
                            uv[i]=new Vector2(.42f*p.y+.14f*edge+.082f*Cos(p.z*.33f),4);
                            c[i]=new Color(Clamp(.35f+.62f*val,.27f,1),pink,.28f,1);
                        }
                    }
                    tall=Max(tall,p.y);v[i]=f.transform.InverseTransformPoint(p);
                }
                m.vertices=v;m.colors32=c;m.uv=uv;if(!branches)m.RecalculateNormals();
                m.RecalculateBounds();
                var result=LitAsset(source.name=="Bloom White trunks 10"?label+" gallery":label,m);var prior=f.sharedMesh;f.sharedMesh=result;
                foreach(var mc in f.GetComponents<MeshCollider>())if(mc.sharedMesh==prior){mc.sharedMesh=null;mc.sharedMesh=result;}
                f.GetComponent<MeshRenderer>().sharedMaterial=litSkin;
                report.Add(label+" | "+low+" | "+high+" -> "+tall);
            }
            var g=source.GetComponent<LODGroup>();if(g)g.RecalculateBounds();
        }
        File.WriteAllLines(LitOut+"/Growth.txt",report);
    }
 }
}
