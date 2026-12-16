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
    static Vector3 GillPressAt=>GM(-48.9f,4.49f,.95f);
    void GillSigns(){
        for(int j=0;j<5;j++){
            var p=GM(-49.27f,1.77f+j*.938f);
            var uv=new List<Vector2>();
            const int w=12,h=5;
            Vector3 Cloth(float a,float t)=>p+P(.11f*Sin(PI*a)+.036f*Cos(a*17+j+.81f*t),1.46f+1.17f*t+.086f*Sin(a*PI)*(t-1),.892f*a);
            for(int k=0;k<w;k++)for(int l=0;l<h;l++){
                Vector3 Hit(int m,int n){
                    float a=m/(float)w,b=n/(float)h;
                    uv.Add(new Vector2(.001f+.998f*a+j,b*.997f+.001f));return Cloth(a,b);
                }
                Face(Hit(k,l),Hit(k,l+1),Hit(k+1,l+1),Hit(k+1,l),shell);
            }
            GillPart("Gill print "+j,4,false,null,uv);
            foreach(float v in new[]{.09f,.47f,.88f})Beam(Cloth(v,1),p+Y*2.802f+Z*v*.88f,.043f,.035f,bronze);
            GillPart("Tab "+j,7);
        }
        var left=GM(-49.27f,1.58f,2.782f);var right=GM(-49.27f,6.58f,2.782f);
        Bar(left,right,.055f,jDark,10);
        foreach(var p in new[]{left,right}){
            Bar(p-Y*2.782f,p+Y*.317f,.076f,jGreen,10);
            Beam(p,p-X*2.42f,.104f,.128f,jDark);
            Beam(p-X*2.42f,p-X*2.42f-Y*2.782f,.203f,.158f,wood);
        }
        for(int i=0;i<4;i++){
            var p=GM(-50.7f,2.43f+i*1.063f);
            Block(p+Y*.432f,1.11f,.861f,1.011f,jDark);
            for(int j=0;j<5+i;j++){
                float offset=.022f*Cos(j+i);
                Block(p+Y*(.913f+j*.089f)+X*offset,.917f,.086f,.852f-i*.059f,j%3==0?jInk:j%3==1?plank:jWhite);
            }
        }
        GillPart("Drying stall",7);
        var lamps=new[]{GM(-48.34f,-6,2.38f),GM(-47.61f,-1.5f,2.65f),GM(-48.47f,3.92f,2.83f),GM(-47.17f,10.9f,2.48f)};
        foreach(var l in lamps){
            var start=l-X*3+Y*.462f;
            Beam(start,l+Y*.462f,.098f,.094f,jDark);
            Beam(start-Y*.875f,l+Y*.464f-X*.961f,.058f,.087f,jDark);
            Bar(start-Y*(l.y-46+.46f),start+Y*.25f,.073f,jDark,10);
            Bar(l+Y*.462f,l,.022f,bronze);
            GillLamp(l,.16f);
            for(int j=0;j<6;j++)Bar(start+X*j*.48f-Z*.077f,start+X*j*.48f+Z*.077f,.031f,gilt);
        }
        GillPart("Bracket lamps",2);
        var sales=GM(-49.67f,11.34f);
        Block(sales+Y*.891f,2.07f,.163f,5.62f,wood);
        for(int i=0;i<5;i++){
            var q=sales+Z*(i-2)*1.04f;
            Block(q+Y*.393f,1.676f,.791f,.994f,i%2==0?jGreen:slate);
            foreach(int s in sides){
                Block(q+Z*s*.465f+Y*1.143f,1.943f,.348f,.038f,plank);
                Block(q+X*s*.93f+Y*1.132f,.049f,.299f,.92f,wood);
            }
            for(int j=0;j<7;j++)for(int k=0;k<4;k++){
                var u=q+P(-.74f+j*.249f,1.01f+.061f*Sin(j*7+k),-.316f+.213f*k);
                Drum(u,u+Y*.14f,.026f,.087f,bone,6);
                Drum(u+Y*.124f,u+Y*.177f,.119f,.101f,new[]{jRed,jGreen,jGold,jWhite,jBrass}[i],8);
                Drum(u+Y*.176f,u+Y*.205f,.101f,.034f,bone,8);
            }
        }
        for(int j=0;j<3;j++){
            var a=sales+X*(-.919f+j*.919f);
            Bar(a-Z*2.84f,a+Z*2.84f,.047f,jDark);
            foreach(int t in sides)Beam(a+Z*t*2.76f,a+Z*t*2.76f+Y*2.78f,.091f,.087f,jGreen);
        }
        for(int j=0;j<15;j++){
            var a=sales+Z*(j-7)*.382f+Y*2.79f;
            Beam(a-X*1.1f,a+X*1.29f-Y*.25f,.376f,.044f,j%2==0?jRed:bone);
            Block(a+X*1.29f-Y*.355f,.064f,.237f,.373f,j%2==0?jRed:bone);
        }
        GillPart("Day catch",0);
        GillBlock("Bins",sales+Y*.55f,1.97f,1.1f,5.57f);
        routes.Add(("Sorting trays",new[]{GM(-43,15),GM(-47,15),GM(-47.47f,9),GM(-47.13f,6.51f)}));
    }
    void GillPress(){
        var rig=ChildAt(root,"Roll press",GillPressAt);
        Vector3 D(float x,float y,float z)=>P(x,y,z);
        const float r=.9f/(2*PI);
        Block(-Y*.275f,.96f,.078f,2.82f,jGreen);
        foreach(int s in sides){
            foreach(int t in sides){
                var leg=D(.421f*s,-.95f,1.264f*t);
                Beam(leg,leg+Y*.705f,.072f,.072f,jDark);
                Beam(leg+Y*.215f,leg+Y*.667f-Z*t*.526f,.04f,.036f,jBrass);
                var end=D(.386f*s,-r,1.02f*t);
                Block(end-Y*.067f,.075f,.268f,.24f,jBrass);
            }
            Block(D(.375f*s,.032f,0),.072f,.61f,.23f,jGreen);
            Block(D(.376f*s,.37f,0),.094f,.07f,.265f,jGold);
            Block(D(.375f*s,-.233f,0),.072f,.142f,2.55f,jBrass);
        }
        GillPart("Press frame",0,false,rig);
        GillBlock("Printer",GillPressAt-Y*.445f,.942f,.936f,2.8f);
        Transform Axis(string n,float y,float z,Color c,bool crank=false){
            var hub=ChildAt(rig,n,D(0,y,z));
            Bar(-X*.506f,X*.506f,.03f,jDark,12);
            Drum(-X*.339f,X*.339f,r,r,c,56);
            foreach(int s in sides){
                Drum(X*.328f*s,X*.34f*s,r+.004f,r+.004f,bronze,24);
                for(int j=0;j<6;j++){
                    var p=X*.343f*s;var v=Y*Cos(PI*j/3)+Z*Sin(PI*j/3);
                    Beam(p+v*.031f,p+v*.127f,.016f,.016f,gilt);
                }
                Bar(X*.421f*s,X*.439f*s,.071f,jGold);
            }
            if(crank){
                var a=X*.533f;
                Bar(a-X*.113f,a,.033f,jRed);
                Beam(a-Y*.091f,a+Y*.223f,.044f,.047f,jRed);
                Bar(a+Y*.223f-X*.023f,a+Y*.223f+X*.173f,.036f,bronze);
                Bar(a+Y*.223f+X*.049f,a+Y*.223f+X*.196f,.054f,jRed);
                for(int j=0;j<18;j++){
                    var y0=Cos(j*PI/9)*r;var z0=Sin(j*PI/9)*r;
                    Bar(D(-.26f,y0,z0),D(.26f,y0,z0),.004f,jBrass,5);
                }
            }
            GillPart(n,2,false,hub);return hub;
        }
        var roller=Axis("Pattern",r+.005f,0,jInk,true);
        var idler=Axis("Pad",-r,0,wood);
        var blank=Axis("Clean",-r,-1.02f,jWhite);
        var full=Axis("Printed",-r,1.02f,jInk);
        var uv=new List<Vector2>();
        foreach(int side in sides){
            var z0=side<0?-1.02f:0;var z1=side<0?0:1.02f;
            Face(D(-.314f,.002f,z0),D(-.314f,.002f,z1),D(.314f,.002f,z1),D(.314f,.002f,z0),jWhite);
            uv.AddRange(new[]{new Vector2(0,z0/.9f),new Vector2(0,z1/.9f),new Vector2(.999f,z1/.9f),new Vector2(.999f,z0/.9f)});
            GillPart(side<0?"Blank linen":"Fresh impressions",side<0?7:5,false,rig,uv);
        }
        var grip=ChildAt(rig,"Pull one length",X*.606f+Y*.166f).gameObject;
        var trigger=grip.AddComponent<BoxCollider>();trigger.size=P(.412f,.674f,.542f);trigger.isTrigger=true;
        AudioSource TrackSound(string n,string file,bool loop){
            var a=ChildAt(rig,n,Vector3.zero).gameObject.AddComponent<AudioSource>();
            a.clip=AssetDatabase.LoadAssetAtPath<AudioClip>(file+".wav");if(!a.clip)throw new Exception(file);
            a.playOnAwake=false;a.loop=loop;a.volume=.203f;a.spatialBlend=1;a.minDistance=1.62f;a.maxDistance=13;a.rolloffMode=AudioRolloffMode.Linear;
            return a;
        }
        var u=UdonSharpEditor.UdonSharpUndo.AddComponent<KeelPrint>(grip);
        u.drum=roller;u.impression=idler;u.feed=blank;u.takeup=full;u.cloth=GillFinish(5);
        u.turning=TrackSound("Bed",Assets+"/Cable strain",true);
        u.catchSound=TrackSound("Catch",LanternDir+"/Hide",false);
        UdonSharpEditor.UdonSharpEditorUtility.CopyProxyToUdon(u);
        var ud=UdonSharpEditor.UdonSharpEditorUtility.GetBackingUdonBehaviour(u);
        ud.proximity=2.4f;ud.interactText="Print a shell";EditorUtility.SetDirty(ud);
        routes.Add(("Beside the press",new[]{GM(-43,4.46f),GM(-47.5f,4.46f),GM(-47.5f,6.45f)}));
    }
 }
}
