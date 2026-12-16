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
    void ButtonDistance(){
        var log=new List<string>();
        foreach(var f in root.GetComponentsInChildren<MeshFilter>()){
            var high=f.sharedMesh;int n=ReachCount(high);if(n<950)continue;
            Mesh far=null;float distance=64;
            if(high.name=="Buttons Spent pearl"){
                // At 200 m the tool marks are subpixel. Keep every suspended piece,
                // with its own two curved faces, thick rim and pierced centre.
                var shells=ReadCuts();
                for(int row=0;row<4;row++)for(int j=0;j<9;j++){
                    var shell=shells[(j+row*5)%12];
                    float angle=.31f*Sin(j*7.2f+row*.87f);
                    var u=Z*Cos(angle)+X*Sin(angle);var w=X*Cos(angle)-Z*Sin(angle);
                    var p=P(5.088f,2.615f-row*.467f,5.76f+j*.534f);
                    Vector3 Point(int k,float r,float thickness){
                        var q=shell.Pt((k*4)%64);
                        return p+(u*q.x*1.45f-Y*q.y*1.37f)*r+w*(q.z*1.38f*r*r+thickness);
                    }
                    Vector3[] Edge(int k)=>new[]{Point(k,1,0),Point(k,.4f,0),Point(k,.4f,-.007f),Point(k,1,-.007f)};
                    for(int i=0;i<16;i++)Join(Edge(i),Edge(i+1),H("F7E5D9"));
                }
                far=WorksMesh("Buttons far cut stock");distance=148;
            }else if(OffshoreMesh.Supported(high)){
                var data=new OffshoreMesh(high,true);
                if(data.Count>=n*.93f)continue;
                var temp=data.Finish(high);
                string path=ButtonDir+"/"+high.name+" distant.asset";
                far=AssetDatabase.LoadAssetAtPath<Mesh>(path);
                if(!far){far=temp;AssetDatabase.CreateAsset(far,path);}
                else{EditorUtility.CopySerialized(temp,far);EditorUtility.SetDirty(far);Object.DestroyImmediate(temp);}
            }
            if(!far)continue;
            var group=AddDistant(f,far);
            var levels=group.GetLODs();
            levels[0].screenRelativeTransitionHeight=group.size/(2.5f*distance);
            group.SetLODs(levels);
            log.Add($"{high.name}\t{n}\t{ReachCount(far)}");
        }
        File.WriteAllLines(ButtonOut+"/Distance.tsv",log);
    }
 }
}
