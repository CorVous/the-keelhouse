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
    Mesh HpColony(int kind,bool far){
        // The fans face the stream. Thick mats of detached floaters settle downstream of their roots.
        var rng=new System.Random(1431+kind);
        float F(float a,float b)=>Lerp(a,b,(float)rng.NextDouble());
        var froth=new[]{H("7ACAB0"),H("B6D5A1"),H("C9DB8D"),H("F39B63"),H("FB807A"),H("D8516A")};
        var red=new[]{H("45796B"),H("567748"),H("BC7232"),H("D56240"),H("CD4954"),H("9D2946")};
        for(int j=0;j<5;j++){
            float a=F(-.83f,.83f);
            var d=Horiz(a);var n=Vector3.Cross(d,Y);
            var p=P((j-2)*1.62f,-.36f,F(-1.9f,1.9f));
            float h=j==2?F(5.41f,7.29f):F(1.84f,4.56f);
            var c=j==2?froth[kind]:Color.Lerp(red[kind],froth[kind],F(.12f,.69f));
            if(!far)FlFan(p,d,n,h,c,false);
            else if(j%2==0){
                Vector3 Lip(int k){
                    float a=(k-4)*.31f;
                    return p+h*(d*(Sin(a)*.68f)+Y*(.27f+.61f*Cos(a)+(k%2)*.075f)+n*(.24f+.13f*Abs(a)));
                }
                for(int k=0;k<8;k++)Face(p,Lip(k),Lip(k+1),p,Shade(c,k%2==0?.79f:1.06f));
            }
        }
        for(int j=0;j<54;j++){
            var p=P(F(-6.47f,6.47f),F(.04f,.129f),F(-3.61f,5.77f));
            var u=Horiz(F(0,6.28f));
            float r=F(.41f,1.47f);var c=Shade(j%4==0?froth[kind]:red[kind],F(.63f,1.17f));
            if(far){
                if(j%3==0)Face(p-u*r*1.85f,p-Vector3.Cross(Y,u)*r,p+u*r*1.58f,p+Vector3.Cross(Y,u)*r,c);
                continue;
            }
            for(int k=0;k<6;k++){
                var d=Horiz(k*PI/3+j*1.87f);
                var n=Vector3.Cross(Y,d);var b=p+(d*.63f+Y*.15f)*r;
                var tip=p+d*r+Y*(r*(.08f+.05f*Sin(8*k)));
                Face(p,b+n*.32f*r,tip,b-n*.32f*r,Shade(c,.78f+.24f*(k%2)));
                Face(b+n*.32f*r,tip,tip+Y*.057f,b+n*.34f*r+Y*.053f,froth[kind]);
            }
        }
        return WorksMesh("Harp colony "+kind+(far?" bank":" fan"));
    }
    void HpPlant(Vector3 p,int kind,float width,float height,float angle){
        if(!wickClumps.TryGetValue(kind,out var m)){
            m=new[]{HpColony(kind,false),HpColony(kind,true)};wickClumps.Add(kind,m);
        }
        var a=Mount(root,m[0],wickLeaf,p);var b=Mount(a.transform,m[1],wickLeaf,Vector3.zero);
        var t=a.transform;t.localScale=P(width,height,width);t.localRotation=Quaternion.Euler(0,angle,0);
        var group=a.AddComponent<LODGroup>();
        var r=a.GetComponent<MeshRenderer>();var s=b.GetComponent<MeshRenderer>();
        foreach(var renderer in new[]{r,s}){
            renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.lightProbeUsage=UnityEngine.Rendering.LightProbeUsage.Off;
            renderer.reflectionProbeUsage=UnityEngine.Rendering.ReflectionProbeUsage.Off;
        }
        group.SetLODs(new[]{new LOD(.163f,new Renderer[]{r}),new LOD(0,new Renderer[]{s})});group.RecalculateBounds();
        hpPlants.Add($"{kind}\t{p:F3}\t{width:F3}\t{height:F3}\t{angle:F2}");
    }
    readonly List<string> hpPlants=new List<string>();

    void HpBeds(){
        var prod=GameObject.Find("/"+FlName).transform;
        wickLeaf=AssetDatabase.LoadAssetAtPath<Material>(WkDir+"/Wick rush.mat");
        var report=new List<string>{"Pool\tIslands\tColonies\tLevel"};
        for(int i=0;i<6;i++){
            string tag="Stairs Sea fan "+(i+1);
            var islands=prod.Find(tag+" islands").GetComponent<MeshFilter>().sharedMesh.vertices;
            const int stride=224;int prev=hpPlants.Count;
            if(islands.Length%stride!=0)throw new Exception("Check cap "+tag);
            for(int j=0;j<islands.Length;j+=stride){
                var p=Vector3.zero;
                for(int k=0;k<7;k++)p+=islands[j+k*4]/7;
                p.y=flLevel[i];float r=0;
                for(int k=0;k<7;k++)r+=Vector3.Distance(islands[j+k*4],p)/7;
                float a=R(0,6.28f);
                for(int k=0;k<5;k++){
                    var b=p+Horiz(a+2.4f*k)*r*(k==0?.11f:k==1?.68f:1.04f);
                    float w=R(.71f,1.17f);
                    if(FlNear(b,w*7.93f+3))continue;
                    if(b.z>FlRim(i+1,Clamp01((b.x-530)/((FlRim(i+1,1,0).x-530)*2)+.5f),0).z-6)continue;
                    HpPlant(b,k==4?Max(i-2,0):i,w,R(.52f,1.16f)*(k==0?1.48f:.84f),R(-56,56));
                }
            }
            var old=prod.Find(tag+" feather beds");
            if(!old||old.GetComponentInChildren<Collider>())throw new Exception("Check fringe "+tag);
            old.gameObject.SetActive(false);
            report.Add($"{i+1}\t{islands.Length/stride}\t{hpPlants.Count-prev}\t{flLevel[i]:F2}");
        }
        File.WriteAllLines(HpOut+"/Beds.tsv",report);
        File.WriteAllLines(HpOut+"/Planting.tsv",hpPlants);
    }
 }
}
