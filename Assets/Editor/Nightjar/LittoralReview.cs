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
    static void CheckLittoralTree(LODGroup group,LOD[] levels){
        var col=group.GetComponent<MeshCollider>();var steps=new[]{.56f,.18f,0f};
        if(!group.enabled||levels.Length!=3||!col||!col.enabled||!col.sharedMesh||col.sharedMesh.triangles.Length==0)
            throw new Exception("Tree support "+group.name);
        Material skin=null;int count=int.MaxValue;
        for(int i=0;i<3;i++){
            var part=levels[i].renderers.Single();var m=part.GetComponent<MeshFilter>().sharedMesh;
            if(i==0)skin=part.sharedMaterial;
            if(!skin||!skin.enableInstancing||part.sharedMaterial!=skin||!part.enabled||steps[i]!=levels[i].screenRelativeTransitionHeight||
                part.transform.parent!=group.transform||part.transform.localPosition!=Vector3.zero||part.transform.localRotation!=Quaternion.identity||
                part.transform.localScale!=Vector3.one||part.GetComponent<Collider>()||ReachCount(m)>=count||ReachCount(m)==0||
                !(part.bounds.size.y>1&&part.bounds.size.y<380)||!(part.bounds.size.x>0&&part.bounds.size.x<180))
                    throw new Exception("Tree view "+i+" "+group.name);
            count=ReachCount(m);
        }
    }
    [MenuItem("Tools/Nightjar/Review Littoral")]
    static void LitReview(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=LitScene||EditorApplication.isPlayingOrWillChangePlaymode)return;
        CheckReachModels(s);Physics.SyncTransforms();
        var k=new Keelhouse{seaLine=GaleLine()};k.WetLayout();k.WetRows();
        foreach(var line in File.ReadAllLines(BlOut+"/Bearings.tsv")){
            var pair=line.Split('\t');
            var pts=pair[1].Split(' ').Select(t=>{
                var a=t.Split(',').Select(v=>float.Parse(v,System.Globalization.CultureInfo.InvariantCulture)).ToArray();
                return P(a[0],a[1],a[2]);
            }).ToArray();k.routes.Add((pair[0],pts));
        }
        k.routes.Add(("Menders",new[]{P(486,130,-1332),P(491,128,-1327),P(491,128,-1316)}));
        k.routes.Add(("Nursery",new[]{P(621,115,-1061),P(621,115,-1054)}));
        k.GalleryHh(false);
        for(int i=0;i<10;i++){
            Vector3 At(float x,float z)=>HhBase(i)+P(x,.035f,HhSign(i)*z);
            k.routes.Add(("Window "+i,new[]{At(0,4),At(0,8),At(0,11.07f)}));
            k.routes.Add(("Work "+i,new[]{At(0,7.99f),At(1.04f,8.2f)}));
            k.routes.Add(("Rest "+i,new[]{At(0,7.92f),At(-1.23f,8.14f)}));
        }
        for(int i=0;i<8;i++){
            Vector3 At(float x,float z)=>HhCounter(i)+P(x,.035f,(i<4?1:-1)*z);
            k.routes.Add(("Shop "+i,new[]{At(0,3),At(.99f,5.83f),At(.99f,9.31f),At(-1,9.31f),At(-1,5.83f),At(0,3)}));
        }
        k.JettiesFn(false);k.PathsDw(false);k.SoilWalk(false);k.MudVisit();k.WetTrials(LitOut);


        LitShots(LitOut+"/After");
    }
    static void LitShots(string dir){
        Directory.CreateDirectory(dir);
        CaptureDistrict(dir,shot=>{
            shot("01 Both groves",P(-81,153,88),P(-103,17,-155),76);
            shot("02 East",P(267,258,-23),P(74,92,-90),78);
            shot("03 West",P(-28,98,-95),P(-119,29,-139),78);
            shot("04 Across the gap",P(8,98,-343),P(4,22,-118),54);
            shot("05 Pearl Arcade",P(73.64f,1.64f,-17),P(68,12,-78),74);
            shot("06 Listening path",P(-133,15.62f,-135),P(-202,18,-108),73);
            shot("07 Crossing",P(28,5.24f,-198),P(-43,16,-215),73);
            shot("08 Low tide",P(-49,4.6f,-214),P(-1,20,-196),79);
            shot("21 Five strings",P(18.22f,4.20f,-200.08f),P(18.28f,3.71f,-200.88f),63);
            shot("22 Water samples",P(19.83f,3.14f,-202.91f),P(18.3f,2.53f,-201.25f),65);
            shot("23 Gallery",P(-320.55f,70.23f,-257),P(-320.6f,72,-227),75);
            shot("09 Canopy",P(-105,294,170),P(-76,44,-123),73);
            shot("10 The two shores",P(530,385,603),P(530,34,-541),94);
            foreach(int side in sides)for(int j=0;j<5;j++){
                float z=new[]{-2870,-1580,-78,1530,2660}[j];
                float x=C+side*(Width(z)-270);
                if(j==3&&side==-1){shot("14 West 1530",P(-41,84,2009),P(-299,33,1782),76);continue;}
                shot((11+j+(side>0?5:0))+" "+(side>0?"East":"West")+" "+z,P(x-245*side,105,z-215),P(x,50,z),72);
            }
        });
    }
 }
}
