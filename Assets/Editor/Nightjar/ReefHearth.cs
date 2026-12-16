using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    void BlackKettle(){
        var centre=FP(-2.68f,.06f);
        Loop("Reed brazier","Lower air",centre+Y*.55f,1.52f,11.41f,.32f,1);
        var flame=root.Find("Reed brazier").GetComponent<AudioSource>();
        flame.clip=AssetDatabase.LoadAssetAtPath<AudioClip>(ReefDir+"/Reed coals.wav");
        if(!flame.clip)throw new Exception("Missing coals");
        Block(centre+Y*.109f,2.47f,.238f,2.46f,iron);
        Block(centre+Y*.244f,2.26f,.128f,2.21f,slate);
        foreach(int s in sides){
            Beam(centre+Y*.249f+Z*s*1.09f-X*1.22f,centre+Y*.249f+Z*s*1.09f+X*1.22f,.239f,.312f,gun);
            Beam(centre+Y*.249f+X*s*1.09f-Z,centre+Y*.249f+X*s*1.09f+Z,.21f,.321f,gun);
            foreach(int k in sides){
                var a=centre+P(s*1.08f,.416f,k*1.09f);
                Bar(a-Y*.08f,a+Y*.04f,.064f,bronze,10);
            }
        }
        for(int i=0;i<7;i++){
            var a=centre+Rad(i*2.39f)*.8f+Y*.416f;
            Bar(a,centre+Y*.49f,.091f,black,8);
        }
        ReefPart("Iron brazier",2,true);
        for(int i=0;i<74;i++){
            var a=centre+Rad(i*2.39f)*Flake(.08f,.612f)+Y*Flake(.34f,.492f);
            Drum(a,a+Y*Flake(.082f,.177f),.102f,.073f,i%3==0?copper:ox,5);
        }
        ReefPart("Ember bed",6);
        for(int i=0;i<32;i++){
            var a=centre+Rad(i*2.39f)*Flake(.096f,.51f)+Y*.45f;var b=a+Y*Flake(.081f,.264f);
            int first=colors.Count;
            Drum(a,b,.086f,.012f,ochre,5,false);
            for(int j=first;j<colors.Count;j++){
                var c=colors[j];c.a=(byte)(verts[j].y>a.y+.05f?255:0);colors[j]=c;
            }
        }
        ReefPart("Hearth light",9);
        var at=centre+Y*.783f;var pot=ChildAt(root,"Kettle",at);
        float[] heights={0,.052f,.13f,.28f,.356f,.422f,.448f,.476f,.497f};
        float[] sizes={.205f,.297f,.34f,.333f,.301f,.254f,.254f,.195f,.09f};
        for(int i=1;i<heights.Length;i++)Drum(Y*heights[i-1],Y*heights[i],sizes[i-1],sizes[i],i==6?bronze:black,26,false);
        Bar(Vector3.zero,Y*.016f,.21f,black,24);
        Bar(Y*.49f,Y*.54f,.091f,gun,14);Bar(Y*.533f,Y*.57f,.056f,bronze,16);
        foreach(int s in sides)Bar(X*.283f*s+Y*.283f,X*.37f*s+Y*.283f,.063f,gun,10);
        Vector3 Handle(float u)=>P(.36f*Cos(u),.282f+.498f*Sin(u),0);
        for(int i=0;i<24;i++)Bar(Handle(PI*i/24),Handle(PI*(i+1)/24),.023f,gun,7);
        var lip=Y*.411f-Z*.477f;
        Drum(Y*.188f-Z*.254f,lip,.103f,.057f,black,14);
        Bar(lip,lip-Z*.039f+Y*.029f,.061f,bronze,12);
        for(int i=0;i<6;i++){
            Vector3 Ring(float a)=>Y*(.816f+i*.101f+.072f*Cos(a))+(i%2==0?X:Z)*.044f*Sin(a);
            for(int j=0;j<10;j++)Bar(Ring(j*PI*.2f),Ring((j+1)*PI*.2f),.011f,gun,6);
        }
        ReefPart("Cast iron tea kettle",2,false,pot);
        var pivot=centre+Y*3.51f;
        var weightTop=FP(.11f,.06f,3.51f);
        var left=pivot+X*.153f;var right=weightTop-X*.153f;
        // A horizontal stretch links equal sheaves. The chain stays rigid below the first cord.
        Bar(left+Y*.153f,right+Y*.153f,.019f,rope,7);
        foreach(var p in new[]{left,right}){
            Bar(p-Z*.17f,p+Z*.17f,.032f,bronze,9);
            foreach(int s in sides)Beam(p+Z*s*.133f,p+Z*s*.133f+Y*.607f,.062f,.061f,gun);
        }
        Bar(right,FP(-.043f,1.77f,3.51f),.039f,iron,9);
        // Twin equal sprockets on a taut belt turn the overhead shaft at crank speed.
        var head=FP(-.04f,1.77f,3.51f);
        foreach(int s in sides){
            var offset=X*s*.153f-Z*.095f;
            Bar(head+offset,FireControl+offset,.019f,reedDark,7);
        }
        Bar(FireControl-Z*.21f,FireControl,.039f,bronze,10);
        foreach(var axle in new[]{head,FireControl}){
            Bar(axle-Z*.222f,axle-Z*.143f,.082f,iron,12);
            Beam(axle-Z*.185f,axle-Z*.185f+X*1.31f,.12f,.106f,wood);
        }
        Beam(FP(-.043f,1.77f,3.51f),FP(-.043f,1.77f,4.21f),.121f,.17f,wood);
        Beam(FP(1.26f,1.57f,1.19f),FP(1.26f,1.77f,1.19f),.17f,.17f,wood);
        ReefPart("Beam tackle",1);
        Transform Wheel(string label,Vector3 p,float r){
            var g=ChildAt(root,label,p);
            for(int i=0;i<18;i++){
                Vector3 D(int j)=>X*Cos(j*PI/9)+Y*Sin(j*PI/9);
                Beam(D(i)*r,D(i+1)*r,.033f,.032f,bronze);
                if(i%3==0)Bar(D(i)*r,Vector3.zero,.017f,gun,6);
            }
            Bar(-Z*.06f,Z*.06f,.049f,bronze,10);
            if(r>.2f){
                Bar(X*r,X*r+Z*.148f,.038f,wood,9);
                Bar(-Z*.118f,-Z*.07f,.152f,gun,18);
            }
            if(label=="Return sheave") {
                var end=Z*1.615f;
                Bar(end,end+Z*.059f,.152f,gun,18);
                for(int i=0;i<5;i++){
                    var a=end+Z*.061f+P(Cos(i*1.257f),Sin(i*1.257f),0)*.101f;
                    Bar(a,a+Z*.022f,.02f,bronze,7);
                }
            }
            ReefPart(label+" spokes",1,false,g);return g;
        }
        Transform Cord(string label,Vector3 p,float length){
            var g=ChildAt(root,label,p);
            Bar(Vector3.zero,-Y,.019f,rope,8);ReefPart(label+" rope",4,false,g);
            g.localScale=P(1,length,1);return g;
        }
        var lead=ChildAt(root,"Kettle weight",weightTop-Y*.94f);
        Bar(-Y*.46f,Y*.014f,.119f,gun,10);
        foreach(float h in new[]{-.06f,-.38f})Bar(Y*h,Y*(h+.036f),.129f,brass,12);
        ReefPart("Lead bob",1,false,lead);
        var l=Wheel("Hook sheave",left,.153f);var r=Wheel("Return sheave",right,.153f);
        var crank=Wheel("Handwheel",FireControl,.252f);
        var cord=Cord("Hook cord",pivot,1.37f);
        var pull=Cord("Weight cord",weightTop,.94f);
        var key=ChildAt(root,"Tend the fire",FireControl).gameObject;
        var box=key.AddComponent<BoxCollider>();box.isTrigger=true;box.size=P(.72f,.72f,.448f);
        var audio=ChildAt(root,"Kettle chain",FireControl).gameObject.AddComponent<AudioSource>();
        audio.clip=AssetDatabase.LoadAssetAtPath<AudioClip>(Assets+"/Cable strain.wav");
        audio.loop=true;audio.playOnAwake=false;audio.spatialBlend=1;audio.minDistance=.91f;audio.maxDistance=9.3f;audio.rolloffMode=AudioRolloffMode.Linear;
        var a1=UdonSharpEditor.UdonSharpUndo.AddComponent<KeelKettle>(key);
        a1.pot=pot;a1.lead=lead;a1.bail=crank;a1.left=l;a1.right=r;a1.cord=cord;a1.pull=pull;a1.pulley=audio;
        UdonSharpEditor.UdonSharpEditorUtility.CopyProxyToUdon(a1);
        var udon=UdonSharpEditor.UdonSharpEditorUtility.GetBackingUdonBehaviour(a1);
        udon.proximity=2.28f;udon.interactText="Hoist or lower kettle";EditorUtility.SetDirty(udon);
        routes.Add(("Kettle tackle",new[]{FP(.18f,4.17f),FP(0,2.95f),FP(-1,2.7f)}));
    }
 }
}
