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
    static Vector3 KeyT=>CabinT(-1.188f,1.49f,.668f);
    void TideMachine(){
        Vector3 A(float x,float y,float z)=>CabinT(x,y,z);
        var act=ChildAt(root,"Advance half an hour",KeyT).gameObject;
        Transform At(string title,Vector3 p)=>ChildAt(root,title,p);
        var drive=At("Winding handle",KeyT);
        var fast=At("Twice daily",A(-.25f,1.54f,-.199f));
        var slow=At("Daily",A(.41f,1.54f,-.199f));
        var roll=At("Next watch",A(1.227f,1.518f,.531f));
        var head=At("Sounding needle",A(0,2.133f,.029f));
        var arms=new[]{fast,slow};var frames=new Transform[2];
        void Wheel(float r,int n,float phase,Color tint){
            SectorT(Vector3.zero,r,.033f,.068f,tint,-180,180,n*2);
            for(int k=0;k<n;k++){
                var d=SweepT((k+phase)*360/n);
                Beam(d*(r-.014f),d*(r+.024f),.027f,.027f,bronze);
                if(k%(n/6)==0)Beam(Vector3.zero,d*(r-.014f),.038f,.035f,tint);
            }
            Bar(-Z*.24f,.057f*Z,.057f,gun,12);
            Bar(.045f*Z,.066f*Z,.041f,gilt,10);
        }
        for(int j=0;j<2;j++){
            float r=j==0?.209f:.429f,travel=j==0?.148f:.052f;
            Wheel(r,j==0?24:48,j==0?0:.5f,j==0?bronze:metalT);
            Bar(Y*travel,Y*travel+Z*.2f,.024f,ochreT,12);
            Bar(Y*travel+Z*.183f,Y*travel+Z*.23f,.041f,redT,14);
            DialPart("Eccentric "+j,0,false,arms[j]);
            // Opposite rotation makes the 24 and 48 tooth gears mesh, leaving the cosine unchanged.
            arms[j].localRotation=Quaternion.AngleAxis(j==0?30:-60,Z);
            var yoke=At("Follower "+j,arms[j].position);frames[j]=yoke;
            foreach(int side in sides){
                Block(P(0,.04f*side,.141f),travel*2+.103f,.019f,.039f,ivoryT);
                Block(P((travel+.04f)*side,0,.141f),.019f,.07f,.039f,bronze);
            }
            Block(P(-.06f,.247f,.141f),.019f,.436f,.033f,brass);
            DialPart("Slotted link "+j,0,false,yoke);
            yoke.position+=Y*travel*Cos((30+j*30)*Deg2Rad);
        }
        foreach(var ax in new[]{drive.position,roll.position}){
            Bar(P(ax.x,ax.y,3121.56f),ax,.053f,gun);
            Bar(P(ax.x,ax.y,3121.56f),P(ax.x,ax.y,3121.72f),.241f,metalT,30);
            Block(P(ax.x,1.26f+150,3122.29f),.084f,.44f,.166f,bronze);
        }
        Bar(A(0,2.133f,-.48f),A(0,2.133f,-.008f),.072f,metalT);
        var marker=head.position-Z*.051f;
        for(int i=-30;i<30;i++)Face(marker,marker+.526f*SweepT(i*2.4f),marker+.526f*SweepT((i+1)*2.4f),marker,ivoryT);
        SectorT(marker,.536f,.029f,.039f,gilt,-72,72,52);
        for(int j=-15;j<=15;j++){
            var d=SweepT(j*4.2f);
            Beam(marker+Z*.013f+d*(j%3==0?.406f:.464f),marker+Z*.013f+d*.506f,.011f,.011f,j<0?redT:enamelT);
        }
        Block(roll.position+P(0,.305f,-.153f),.061f,.04f,.779f,bronze);
        Drum(roll.position+Y*.246f+Z*.108f,roll.position+Y*.34f+Z*.108f,.001f,.041f,redT);
        // Mechanical repeater line passes through the deck and returns to the bearing.
        Bar(A(-1.535f,1.58f,-.25f),A(-1.535f,-1.56f,-.25f),.068f,bronze);
        Bar(A(-1.535f,-1.56f,-.25f),TW(0,-1.56f,-42),.105f,metalT);
        Bar(TW(0,-1.56f,-42),TW(0,88,-42),.58f,metalT);
        DialPart("Reverser and scale",0);
        Bar(Z*-.031f,Z*.064f,.044f,gilt,18);
        Drum(Y*-.115f,Y*.519f,.026f,.004f,redT,10);
        DialPart("Repeater",0,false,head);
        head.localRotation=Quaternion.AngleAxis(ReadingT(0),Z);
        SectorT(Vector3.zero,.291f,.043f,.066f,redT,-180,180,40);
        foreach(int k in new[]{0,60,120})Beam(-SweepT(k)*.27f,SweepT(k)*.27f,.033f,.029f,gilt);
        Bar(Z*-.052f,Z*.068f,.081f,bronze,12);
        Bar(Y*.268f,Y*.268f+Z*.19f,.032f,wood,14);
        Bar(Y*.268f+Z*.176f,Y*.268f+Z*.204f,.039f,gilt,10);
        DialPart("Crank",0,false,drive);
        Bar(-Z*.12f,Z*.076f,.259f,coalT,48);
        for(int k=0;k<48;k++){
            var d=SweepT(k*7.5f);
            Beam(d*(k%6==0?.119f:.194f)+Z*.091f,d*.254f+Z*.091f,.014f,.014f,k%6==0?ochreT:ivoryT);
        }
        Bar(Z*.071f,Z*.113f,.079f,bronze,18);
        Bar(Y*.146f+Z*.086f,Y*.146f+Z*.1f,.044f,redT,16);
        DialPart("Day wheel",0,false,roll);
        var box=act.AddComponent<BoxCollider>();box.isTrigger=true;box.size=P(.74f,.76f,.56f);
        AudioSource Note(string name,string path,bool loop){
            var a=At(name,KeyT).gameObject.AddComponent<AudioSource>();
            a.clip=AssetDatabase.LoadAssetAtPath<AudioClip>(path+".wav");if(!a.clip)throw new Exception(path);
            a.playOnAwake=false;a.loop=loop;a.volume=.26f;a.spatialBlend=1;a.minDistance=1.6f;a.maxDistance=23;a.rolloffMode=AudioRolloffMode.Linear;
            return a;
        }
        var u=UdonSharpEditor.UdonSharpUndo.AddComponent<KeelAlmanac>(act);
        u.crank=drive;u.fast=fast;u.slow=slow;u.fastYoke=frames[0];u.slowYoke=frames[1];u.indicator=head;u.signal=root.Find("Tide signal");u.register=roll;
        u.rewind=Note("Predictor chain",Assets+"/Cable strain",true);u.latch=Note("Detent",LanternDir+"/Hide",false);
        UdonSharpEditor.UdonSharpEditorUtility.CopyProxyToUdon(u);
        var ud=UdonSharpEditor.UdonSharpEditorUtility.GetBackingUdonBehaviour(u);
        ud.proximity=2.31f;ud.interactText="Wind ahead half an hour";EditorUtility.SetDirty(ud);
    }
 }
}
