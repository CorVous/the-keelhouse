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
    static readonly Vector3 crankM=P(421.517f,156.81f,-1491);
    void DrawTackle(){
        var start=P(417.5f,165.14f,-1491);
        var pair=ChildAt(root,"Tension pair",start);
        Beam(-Z*2.36f,Z*2.36f,.33f,.328f,gun);
        Bar(-Y*.34f,Y*.28f,.25f,bronze);
        foreach(int s in sides){
            var p=Z*s*2.08f;
            Bar(p+Y*.214f,p-Y*.77f,.126f,bronze);
            Beam(p*1.1f,Y*.42f,.105f,.11f,bronze);
            WeightM(p-Y*.73f,1,0);
        }
        MendPart("First pair",0,false,pair);
        var c=crankM;
        var near=P(421.36f,169.4f,c.z);var far=P(417.852f,169.4f,c.z);
        Vector3 Circle(float a)=>P(Cos(a),Sin(a),0);
        Transform Wheel(string name,Vector3 p,float r,bool handle){
            var t=ChildAt(root,name,p);
            var v=handle?Z*.419f:Vector3.zero;
            foreach(int s in sides){
                var w=Z*s*(handle?.245f:.062f);
                Bar(w,w+Z*s*.046f,handle?.305f:.387f,bronze,24);
                Bar(w,w+Z*s*.086f,.129f,gun);
            }
            Bar(-Z*.31f,Z*.49f,.076f,bronze);
            Bar(-Z*.231f,Z*.231f,handle?.195f:.352f,gun,24);
            if(handle)for(int j=0;j<8;j++)Bar(Z*(-.24f+j*.03f),Z*(-.214f+j*.03f),.212f,goldM,16);
            for(int j=0;j<24;j++){
                var a=Circle(j*PI/12);var b=Circle((j+1)*PI/12);
                if(handle)Bar(v+a*r,v+b*r,.044f,umberM);
                if(j%4==0)Bar(v,v+a*r,handle?.035f:.028f,bronze);
                if(!handle&&j%4==0)Bar(-Z*.14f+a*.25f,Z*.14f+a*.25f,.049f,goldM,6);
                if(j==0&&handle)Bar(v+a*r-Z*.047f,v+a*r+Z*.223f,.044f,goldM);
            }
            MendPart(name,1,false,t);
            return t;
        }
        var winch=Wheel("Turn the rim",c,.562f,true);
        var guide=Wheel("Leading sheave",near,.352f,false);
        var crown=Wheel("Head sheave",far,.352f,false);
        foreach(int s in sides){
            var q=c+Z*s*.336f;
            foreach(int d in sides)Beam(q,q-Y*1.21f+X*d*.443f,.111f,.132f,gun);
            Block(q-Y*1.167f,1.21f,.118f,.16f,bronze);
            Bar(q-Z*.041f,q+Z*.041f,.147f,bronze);
            foreach(var p in new[]{near,far}){
                var bearing=p+Z*s*.174f;
                Beam(bearing,bearing+Y*.545f,.13f,.091f,gun);
                Bar(bearing-Z*.039f,bearing+Z*.039f,.126f,bronze);
            }
        }
        Bar(c+X*.195f,near+X*.352f,.028f,goldM);
        Bar(near+Y*.352f,far+Y*.352f,.028f,goldM);
        for(int i=0;i<20;i++){
            var p=i>=10?far:near;
            Bar(p+Circle(i*PI/20)*.352f,p+Circle((i+1)*PI/20)*.352f,.028f,goldM);
        }
        MendPart("Foot and fast line",1,true);
        var line=ChildAt(root,"Fall",far-X*.352f);
        Bar(Vector3.zero,-Y,.031f,goldM);
        MendPart("Running line",2,false,line);line.localScale=P(1,4.26f,1);
        AudioSource Sound(string title,string path,bool loop){
            var a=ChildAt(root,title,c).gameObject.AddComponent<AudioSource>();
            a.clip=AssetDatabase.LoadAssetAtPath<AudioClip>(path+".wav");if(!a.clip)throw new Exception(path);
            a.loop=loop;a.playOnAwake=false;a.spatialBlend=1;a.volume=.25f;a.minDistance=1.48f;a.maxDistance=16;a.rolloffMode=AudioRolloffMode.Linear;
            return a;
        }
        var key=ChildAt(root,"Draw the first pair",c+Z*.438f).gameObject;
        var box=key.AddComponent<BoxCollider>();box.isTrigger=true;box.size=P(1.26f,1.28f,.423f);
        var act=UdonSharpEditor.UdonSharpUndo.AddComponent<KeelLace>(key);
        act.pair=pair;act.fall=line;act.flywheel=winch;act.guide=guide;act.crown=crown;
        act.wind=Sound("Wind",Assets+"/Cable strain",true);
        act.pawl=Sound("Pawl",LanternDir+"/Hide",false);
        UdonSharpEditor.UdonSharpEditorUtility.CopyProxyToUdon(act);
        var u=UdonSharpEditor.UdonSharpEditorUtility.GetBackingUdonBehaviour(act);
        u.proximity=2.48f;u.interactText="Raise or lower the first pair";EditorUtility.SetDirty(u);
    }
 }
}
