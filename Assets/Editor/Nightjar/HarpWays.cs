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
    const int hpN=47;
    static Vector3 HpWay(int i,bool top){
        float z=Lerp(3403.91f,3840.64f,i/(float)hpN);
        float x=i<20?SmoothStep(453.18f,509.5f,i/20f):SmoothStep(509.5f,528.31f,(i-23)/24f);
        float y=i<20?14.39f+41.61f*Sin(i*PI/40):2.42f+53.58f*Cos(Max(0,i-23)*PI/48);
        if(!top){
            x+=Lerp(3.42f,9.45f,Min(i,hpN-i)*.5f);
            y=i<3?14.39f+1.17f*i:i<17?Lerp(17.9f,12.8f,(i-3)/13f):
              i<=18?9.91f:i<=20?9.83f+(i-18)*1.94f:i<25?13.71f:i<44?Lerp(13.71f,6.27f,(i-24)/19f):Lerp(6.27f,2.42f,(i-43)/4f);
            y+=2.62f*Max(0,1-Abs(i-41)/4f);
        }
        return P(x,y,z);
    }
    static float HpWidth(int i,bool top)=>i==0||i==hpN?1.59f:top?(i>=20&&i<=23?6.55f:2.16f):1.69f;
    void HpWays(){
        var production=GameObject.Find("/"+FlName).transform;
        // Open the hand ropes where the new walk lands. Retain both versions of the grain UVs.
        foreach(bool far in new[]{false,true}){
            string key="Wash "+(far?"far ":"")+"Dune crossing wood";
            var source=AssetDatabase.LoadAssetAtPath<Mesh>(WorksDir+"/"+key+".asset");
            var filter=production.Find("Wash Dune crossing wood").GetComponentsInChildren<MeshFilter>().Single(f=>f.sharedMesh==source||AssetDatabase.GetAssetPath(f.sharedMesh)==HpDir+"/"+key+".asset");
            var vs=source.vertices;var ids=source.triangles;var keep=new List<int>();
            float mid=(HpWay(17,false).x+HpWay(18,false).x)*.5f;
            for(int i=0;i<ids.Length;i+=3){
                var a=vs[ids[i]];var b=vs[ids[i+1]];var c=vs[ids[i+2]];
                if(Max(a.y,Max(b.y,c.y))>9.94f&&Max(a.x,Max(b.x,c.x))>mid-2.04f&&Min(a.x,Min(b.x,c.x))<mid+2.04f)continue;
                keep.Add(ids[i]);keep.Add(ids[i+1]);keep.Add(ids[i+2]);
            }
            if(keep.Count==ids.Length)throw new Exception("Dune landing missing");
            var asset=HpDir+"/"+key+".asset";
            var copy=AssetDatabase.LoadAssetAtPath<Mesh>(asset);
            if(!copy){copy=Object.Instantiate(source);copy.name="Harp gap "+key;AssetDatabase.CreateAsset(copy,asset);}
            copy.triangles=keep.ToArray();filter.sharedMesh=copy;EditorUtility.SetDirty(copy);
        }
        foreach(bool top in new[]{true,false}){
            string title=top?"Harp crest":"Harp collector";
            var path=Enumerable.Range(0,hpN+1).Select(i=>HpWay(i,top)).ToArray();
            routes.Add((title,new[]{P(454.834f,14.39f,3399.532f)}.Concat(path).Concat(new[]{P(530,2.42f,3845.026f)}).ToArray()));
            for(int i=0;i<hpN;i++){
                var a=path[i];var b=path[i+1];var r=X*HpWidth(i,top);var s=X*HpWidth(i+1,top);
                Face(a-r,b-s,b+s,a+r,srDark);
                Face(a+r-Y*.26f,b+s-Y*.26f,b-s-Y*.26f,a-r-Y*.26f,srDark);
                foreach(int j in sides)Face(a+j*r,a+j*r-Y*.26f,b+j*s-Y*.26f,b+j*s,srDark);
                for(int j=0;j<5;j++)flPaths.Add(Vector3.Lerp(a,b,j*.2f));
            }
            SrPart(title+" deck",0,true);
            for(int start=0;start<hpN;start+=6)SrPair(()=>{
                for(int i=start;i<Min(hpN,start+6);i++){
                    var a=path[i];var b=path[i+1];var r=X*HpWidth(i,top);var s=X*HpWidth(i+1,top);
                    var z=Y*.027f;
                    if(srFar)Face(a-r+z,b-s+z,b+s+z,a+r+z,srPine);
                    else for(int j=0;j<30;j++){
                        float t=j/30f,u=(j+.97f)/30;
                        var c=Shade(srPine,.96f+.152f*Sin((j+7*i)*43.81f));
                        WetBoard(Vector3.Lerp(a-r,b-s,t)+z,Vector3.Lerp(a+r,b+s,t)+z,
                            Vector3.Lerp(a+r,b+s,u)+z,Vector3.Lerp(a-r,b-s,u)+z,c,.062f);
                    }
                    foreach(int side in sides){
                        var p=a+r*side;var q=b+s*side;
                        Beam(p-Y*.32f,q-Y*.32f,.32f,.49f,srDark);
                        if(!top&&i==17||top&&i>=20&&i<23)continue;
                        Beam(p+Y*1.07f,q+Y*1.07f,.127f,.103f,srPine);
                        Beam(p+Y*.48f,q+Y*.48f,.081f,.09f,srGold);
                        for(int j=0;j<=(srFar?2:4);j++){
                            var e=Vector3.Lerp(p,q,j/(srFar?2f:4f));
                            Beam(e-Y*.47f,e+Y*1.17f,.156f,.156f,srDark);
                            if(srFar)continue;
                            WetTag(0);Block(e+Y*1.16f,.21f,.085f,.21f,srTeal);
                            Block(e+Y*.23f,.174f,.195f,.174f,srTeal);WetTag(1);
                        }
                        if(!srFar&&i%4==1&&side==(top?-1:1))Lantern(p+Y*1.23f);
                    }
                }
                SrPart(title+" bannisters "+start);
            });
        }
        var m=Vector3.Lerp(HpWay(17,false),HpWay(18,false),.5f);
        routes.Add(("Dune turn west",new[]{m-X*8,m,HpWay(18,false)}));
        routes.Add(("Dune turn east",new[]{m+X*8,m,HpWay(17,false)}));
    }
 }
}
