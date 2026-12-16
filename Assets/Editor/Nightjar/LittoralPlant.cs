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
    static Mesh LitAsset(string label,Mesh value){
        string path=LitDir+"/"+label+".asset";
        var dst=AssetDatabase.LoadAssetAtPath<Mesh>(path);
        value.name=label;
        if(!dst){AssetDatabase.CreateAsset(value,path);return value;}
        dst.Clear();EditorUtility.CopySerialized(value,dst);dst.RecalculateBounds();dst.UploadMeshData(false);EditorUtility.SetDirty(dst);Object.DestroyImmediate(value);return dst;
    }
    Material litSkin;
    void LitPlant(){
        var families=new[]{"Spray","Pipes","Catchments","Split lips"};
        var trees=new Mesh[4,3,4];
        for(int a=0;a<4;a++)for(int b=0;b<3;b++)for(int c=0;c<4;c++)
            trees[a,b,c]=LitAsset(families[a]+" "+b+" "+c,LitTree(a,b,c));
        var stands=new Dictionary<string,Transform>();int count=0;
        foreach(var line in File.ReadAllLines(LitOut+"/Plan.tsv").Skip(1)){
            var ss=line.Split('\t');
            float V(int k)=>float.Parse(ss[k],System.Globalization.CultureInfo.InvariantCulture);
            int zone=(int)V(5),family=(int)V(6);
            string key=ss[0]+" "+FloorToInt(V(2)/250);
            if(!stands.TryGetValue(key,out var stand)){
                stand=new GameObject(key).transform;stand.SetParent(root,false);stands.Add(key,stand);
            }
            var tree=new GameObject(families[zone]+" "+(++count));var t=tree.transform;t.SetParent(stand,false);
            t.position=P(V(1),0,V(2));t.localScale=P(V(4),V(3)*.1f,V(4));t.rotation=Quaternion.Euler(0,V(7),0);
            var lod=tree.AddComponent<LODGroup>();var levels=new LOD[3];
            for(int k=0;k<3;k++){
                var part=new GameObject(new[]{"Living shell","Whorls","Crown"}[k]);part.transform.SetParent(t,false);
                part.AddComponent<MeshFilter>().sharedMesh=trees[zone,family,k];
                var r=part.AddComponent<MeshRenderer>();r.sharedMaterial=litSkin;
                r.lightProbeUsage=LightProbeUsage.Off;r.reflectionProbeUsage=ReflectionProbeUsage.Off;
                r.shadowCastingMode=ShadowCastingMode.Off;
                levels[k]=new LOD(k==0?.56f:k==1?.18f:0f,new Renderer[]{r});
            }
            lod.SetLODs(levels);lod.RecalculateBounds();
            tree.AddComponent<MeshCollider>().sharedMesh=trees[zone,family,3];
        }
        File.WriteAllLines(LitOut+"/Planting.txt",new[]{count+" rooted trees",stands.Count+" reaches",
            "Triangles per tree near / middle / distant / physics"}.Concat(Enumerable.Range(0,4).Select(i=>families[i]+" "+string.Join(" / ",Enumerable.Range(0,4).Select(j=>trees[i,0,j].triangles.Length/3)))));
    }
 }
}
