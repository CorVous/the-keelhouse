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
    static Vector3 driveD=>PostPt(1.96f,0,.767f);
    void PostEngine(){
        var arm=ChildAt(root,"Revolving ladder",PostPt(0,0));
        var drive=ChildAt(root,"Hand gear",driveD);
        var brake=ChildAt(root,"Brake",PostPt(2.044f,.519f,.924f));
        var axis=OutD(194);var w=OutD(284);
        Vector3 L(float r,float h,float s=0)=>axis*r+Y*h+w*s;
        Bar(Y*.146f,Y*11.44f,.683f,darkD,16);
        foreach(float h in new[]{.311f,1.14f,4.26f,6.14f,9.77f,10.44f}){
            Bar(Y*h,Y*(h+.404f),.846f,h<4?bronze:patinaD,18);
            foreach(float d in new[]{0,.327f})Bar(Y*(h+d),Y*(h+d+.077f),.9f,goldD,18);
        }
        Beam(L(-2.44f,10.37f),L(12.46f,10.37f),.427f,.52f,wood);
        Beam(L(.33f,6.32f),L(6.6f,10.34f),.326f,.372f,wood);
        Beam(L(.36f,4.53f),L(5.31f,10.33f),.212f,.274f,bronze);
        Bar(L(.62f,10.95f),L(11.82f,10.44f),.051f,gun);
        Block(L(-2.13f,10.34f),1.03f,1.58f,.97f,patinaD);
        foreach(int s in sides){
            Beam(L(12.03f,3.28f,s*.498f),L(12.03f,10.79f,s*.498f),.14f,.149f,wood);
            foreach(float h in new[]{3.38f,6.34f,9.69f,10.46f})Bar(L(12.03f,h,s*.498f),L(12.03f,h+.135f,s*.498f),.128f,bronze);
            Beam(L(12.03f,9.02f,s*.498f),L(10.14f,10.34f),.114f,.137f,gun);
        }
        for(int i=0;i<21;i++){
            float h=3.52f+i*.318f;
            Bar(L(12.03f,h,-.577f),L(12.03f,h,.577f),.066f,i%5==0?goldD:dryOak);
        }
        Bar(L(12.03f,10.41f,-.71f),L(12.03f,10.41f,.71f),.168f,bronze,12);
        PostPart("Potence",0,false,arm);
        void Gear(float r,int teeth,float h,float offset){
            Bar(Y*(h-.087f),Y*(h+.087f),r-.029f,gun,teeth);
            for(int j=0;j<teeth;j++){
                var a=OutD((j+offset)*360/teeth);var p=Y*h;
                Beam(p+a*(r-.071f),p+a*(r+.023f),.045f,.166f,bronze);
                if(j%4==0)Bar(p+a*(r*.823f),p+a*(r*.823f)+Y*.113f,.022f,goldD,6);
            }
        }
        Gear(1.68f,96,.767f,0);
        for(int i=0;i<12;i++){
            var d=OutD(i*30);
            Beam(Y*.887f+d*.79f,Y*.887f+d*1.612f,.094f,.094f,patinaD);
        }
        PostPart("Ring gear",1,false,arm);
        Gear(.28f,16,0,.5f);
        Bar(-Y*.331f,Y*.408f,.083f,bronze);
        RingAt(Y*.371f,.309f,.051f,darkD,30);
        foreach(float a in new[]{0,60,120})Beam(Y*.371f-OutD(a)*.312f,Y*.371f+OutD(a)*.312f,.056f,.043f,copper);
        Bar(Y*.364f+X*.301f,Y*.608f+X*.301f,.038f,goldD);
        PostPart("Winder",1,false,drive);
        Beam(-X*.48f,X*.344f,.082f,.077f,bronze);
        Bar(X*.238f,X*.396f,.083f,ox,9);
        Block(-X*.44f,.111f,.17f,.166f,gun);
        PostPart("Shoe",1,false,brake);
        var c=PostPt(0,0);
        Bar(c-Y*.14f,c+Y*.499f,1.854f,gun,32);
        Bar(c+Y*.47f,c+Y*.596f,1.79f,bronze,32);
        Bar(driveD-Y*.77f,driveD-Y*.166f,.167f,gun);
        Bar(brake.position-Y*.93f,brake.position,.072f,gun);
        Bar(brake.position-Z*.141f,brake.position+Z*.112f,.058f,bronze);
        PostPart("Axle bed",1,true);
        AudioSource Sound(string title,string path,bool loop){
            var a=ChildAt(root,title,driveD).gameObject.AddComponent<AudioSource>();
            a.clip=AssetDatabase.LoadAssetAtPath<AudioClip>(path+".wav");if(!a.clip)throw new Exception(path);
            a.loop=loop;a.playOnAwake=false;a.spatialBlend=1;a.volume=.35f;a.minDistance=1.41f;a.maxDistance=20;a.rolloffMode=AudioRolloffMode.Linear;
            return a;
        }
        var key=ChildAt(root,"Wind the potence",driveD+Y*.38f).gameObject;
        var trigger=key.AddComponent<BoxCollider>();trigger.isTrigger=true;trigger.size=P(.87f,.68f,1.31f);
        var act=UdonSharpEditor.UdonSharpUndo.AddComponent<KeelPotence>(key);
        act.arm=arm;act.drive=drive;act.brake=brake;
        act.running=Sound("Bearings",Assets+"/Cable strain",true);
        act.stop=Sound("Catch",LanternDir+"/Hide",false);
        UdonSharpEditor.UdonSharpEditorUtility.CopyProxyToUdon(act);
        var u=UdonSharpEditor.UdonSharpEditorUtility.GetBackingUdonBehaviour(act);
        u.proximity=2.43f;u.interactText="Turn the ladder one bay";EditorUtility.SetDirty(u);
    }
 }
}
