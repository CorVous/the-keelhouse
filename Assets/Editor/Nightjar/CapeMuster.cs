using System;
using UnityEditor;
using UnityEngine;
using UdonSharpEditor;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    static Vector3 CallHub=>CP(-7.94f,20,1.24f);
    void Halyard(){
        var a=CallHub;
        var top=a+Y*12.93f;
        var pole=a-X*.648f;
        Bar(pole-Y*1.24f,pole+Y*13.56f,.151f,gun,12);
        Bar(pole-Y*1.24f,pole+Y*.37f,.273f,bronze,12);
        Beam(top,top-X*.64f,.223f,.209f,bronze);
        Beam(top-X*.619f,CP(-7.94f,21.71f,14.47f),.29f,.312f,gun);
        Bar(a-X*.71f,a+X*.427f,.132f,bronze,14);
        foreach(int s in sides)Bar(a+Z*.54f*s,top+Z*.54f*s,.018f,rope,6);
        var plate=CP(-8.64f,18.17f,1.425f);
        foreach(int s in sides)Beam(plate+Y*s*.45f,plate+Y*s*.45f-Z*1.83f,.1f,.1f,wood);
        Block(plate,.069f,1.18f,2.08f,marine);
        Lettering("THREE OUT",plate+X*.043f+Y*.286f,Z,.207f,cream);
        Lettering("ALL HOME",plate+X*.043f-Y*.29f,Z,.207f,cream);
        foreach(int s in sides)for(int j=-1;j<=1;j++)Bar(plate+X*.039f+Z*.171f*j+Y*.463f*s,plate+X*.053f+Z*.171f*j+Y*.463f*s,.052f,s<0?cream:peel,8);
        CapePart("Roll call",1);
        var pull=ChildAt(root,"Three out",a);
        var lower=ChildAt(pull,"Halyard crank",Vector3.zero);
        var above=ChildAt(root,"Head block",top);
        foreach(var wheel in new[]{lower,above}){
            Eyelet(Vector3.zero,.559f,.098f,.148f,brass,32);
            for(int j=0;j<6;j++)Beam(Vector3.zero,DialDir(PI*j/3)*.497f,.068f,.061f,bronze);
            Bar(-X*.112f,X*.133f,.116f,bronze,12);
            if(wheel==lower){
                Beam(X*.189f,X*.189f+Y*.438f,.094f,.097f,peel);
                Bar(X*.17f+Y*.424f,X*.493f+Y*.424f,.052f,wood,10);
            }
            CapePart(wheel==lower?"Signal crank":"Signal return",4,false,wheel);
        }
        var balls=ChildAt(root,"Outward crew",a-Z*.54f+Y*.969f);
        for(int j=0;j<3;j++){
            var center=Y*.67f*j;
            for(int i=0;i<10;i++){
                float u=PI*i/10,v=PI*(i+1)/10;
                Drum(center-Y*.307f*Cos(u),center-Y*.307f*Cos(v),.301f*Sin(u),.301f*Sin(v),i==5||i==4?cream:peel,16,false);
            }
        }
        CapePart("Three cork floats",3,false,balls);
        var lead=ChildAt(root,"Return weight",top+Z*.54f-Y*.866f);
        Bar(-Y*.38f,Y*.38f,.165f,gun,12);
        foreach(int s in sides)Bar(Y*.373f*s,Y*.41f*s,.19f,brass,12);
        CapePart("Lead",4,false,lead);
        routes.Add(("Three away",new[]{CP(-5.5f,18.8f),CP(-6.49f,19.91f),CP(-6.49f,20.78f)}));
        var box=pull.gameObject.AddComponent<BoxCollider>();box.isTrigger=true;box.center=X*.18f;box.size=P(.63f,1.23f,1.22f);
        var sound=pull.gameObject.AddComponent<AudioSource>();
        sound.clip=AssetDatabase.LoadAssetAtPath<AudioClip>(Assets+"/Cable strain.wav");
        sound.spatialBlend=1;sound.loop=true;sound.playOnAwake=false;
        sound.rolloffMode=AudioRolloffMode.Linear;sound.minDistance=2;sound.maxDistance=21;
        var script=UdonSharpUndo.AddComponent<CapeCall>(pull.gameObject);
        script.handle=lower;script.block=above;script.hoist=balls;script.weight=lead;script.strain=sound;
        UdonSharpEditorUtility.CopyProxyToUdon(script);
        var udon=UdonSharpEditorUtility.GetBackingUdonBehaviour(script);udon.proximity=2.48f;
        udon.interactText="Raise or lower the crew signal";EditorUtility.SetDirty(udon);
    }
 }
}
