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
    static Vector3 flyerLay=>LP(776,1.527f,1.853f);
    static Vector3 keyLay=>flyerLay-X*.273f;
    void LayDevice(){
        Vector3 A(float x,float y,float z)=>flyerLay+P(x,y,z);
        Block(A(2.31f,-.721f,0),5.46f,.122f,1.263f,dryOak);
        foreach(int s in sides){
            foreach(float x in new[]{-.234f,2.272f,4.711f}){
                Block(A(x,-1.163f,.53f*s),.139f,.742f,.122f,wood);
                Beam(A(x,-1.378f,.54f*s),A(x,-.8f,0),.116f,.1f,bronze);
            }
            Beam(A(.01f,-.596f,s*.268f),A(4.57f,-.596f,s*.268f),.075f,.153f,gun);
            Beam(A(.01f,-.511f,s*.268f),A(4.57f,-.511f,s*.268f),.085f,.042f,gilt);
            Beam(A(-.124f,0,0),A(-.124f,-.678f,s*.409f),.109f,.097f,metalT);
            Beam(A(5.168f,-.221f,.151f*s),A(4.78f,-.691f,.25f*s),.098f,.092f,spruceL);
            Beam(A(5.158f,-.221f,.151f*s),A(5.184f,-1.526f,.16f*s),.057f,.062f,gun);
        }
        Block(A(-.129f,-.32f,0),.127f,.703f,.099f,spruceL);
        Block(A(-.12f,-.024f,0),.178f,.274f,.29f,bronze);
        Bar(A(5.175f,-.216f,-.247f),A(5.175f,-.216f,.246f),.042f,gun);
        // The full length and the three shortened measurements are punched into the rail.
        for(int j=0;j<=42;j++){
            var p=A(.1f*j,-.65f,-.504f);
            Block(p,.013f,.024f,j%10==0?.204f:.096f,j%10==0?redT:hempL);
        }
        Lettering("LAY",A(.42f,-.713f,-.638f),X,.079f,salt);
        LayPart("Rule and carriage bed",1,true);
        var parent=ChildAt(root,"Sample winder",flyerLay);
        Transform Part(string n,Vector3 p)=>ChildAt(parent,n,p);
        var wheel=Part("Flyer",Vector3.zero);
        void Tyre(float r,float w,float x,Color c,int n){
            for(int i=0;i<n;i++){
                Vector3 Pt(int j)=>P(x,r*Sin(j*2*PI/n),r*Cos(j*2*PI/n));
                Bar(Pt(i),Pt(i+1),w,c,7);
                if(i%(n/6)==0)Beam(X*x,Pt(i),w*1.21f,w*1.19f,bronze);
            }
        }
        Tyre(.273f,.031f,-.274f,madderL,36);
        Bar(-X*.362f,-X*.021f,.061f,gilt,20);
        Bar(-X*.046f,Vector3.zero,.106f,spruceL,24);
        Bar(-X*.289f+Y*.272f,-X*.433f+Y*.272f,.029f,dryOak,12);
        for(int k=0;k<3;k++){
            var q=P(0,.042f*Cos(k*2*PI/3),.042f*Sin(k*2*PI/3));
            Bar(q-X*.037f,q+X*.038f,.037f,bronze);
        }
        LayPart("Flyer",2,false,wheel);
        var truck=Part("Tailstock",X*4.2f);
        Block(P(.124f,-.386f,0),.333f,.087f,.689f,gun);
        Bar(Vector3.zero,X*.124f,.102f,honeyL,20);
        foreach(int s in sides){
            Beam(P(.086f,0,0),P(.12f,-.38f,s*.223f),.08f,.066f,metalT);
            foreach(int t in sides){
                var axle=P(.124f+.119f*t,-.426f,s*.267f);
                Bar(axle-Z*.041f,axle+Z*.041f,.065f,bronze,12);
            }
        }
        Block(P(.133f,-.103f,0),.076f,.171f,.084f,gun);
        LayPart("Tailstock",2,false,truck);
        var sheave=Part("Lead block",P(5.175f,-.216f,0));
        SectorT(Vector3.zero,.122f,.028f,.057f,bronze,-180,180,32);
        Bar(-Z*.06f,Z*.06f,.032f,gilt);
        for(int k=0;k<6;k++)Beam(Vector3.zero,SweepT(60*k)*.104f,.021f,.022f,honeyL);
        LayPart("Lead block",2,false,sheave);
        var head=Part("Lead",P(5.291f,-.216f,0));
        var weight=ChildAt(head,"Deadweight",-Y*1.31f);
        Drum(Vector3.zero,Y*.225f,.089f,.115f,inkLay,16);
        Bar(Y*.141f,Y*.17f,.122f,honeyL,16);
        Bar(Y*.242f,Y*.301f,.034f,gun);
        LayPart("Deadweight",2,false,weight);
        var fall=ChildAt(head,"Drop",Vector3.zero);
        Bar(Vector3.zero,-Y,.013f,hempL);
        LayPart("Drop",4,false,fall);fall.localScale=P(1,1.31f,1);
        var pull=Part("Pull",P(5.175f,-.1f,0));
        Bar(Vector3.zero,-X,.013f,hempL);
        LayPart("Pull",4,false,pull);pull.localScale=P(.84f,1,1);
        var sample=Part("Three yarns",Vector3.zero);
        var uv=new List<Vector2>();
        for(int k=0;k<3;k++){
            float a=k*2*PI/3;
            for(int j=0;j<192;j++)for(int t=0;t<8;t++){
                Vector3 Point(int i,int m){
                    float phase=m*PI/4;
                    uv.Add(new Vector2(a,phase));
                    return P(4.2f*i/192,.042f*Cos(a)+.034f*Cos(a+phase),.042f*Sin(a)+.034f*Sin(a+phase));
                }
                Face(Point(j,t),Point(j,t+1),Point(j+1,t+1),Point(j+1,t),k==0?ivoryT:k==1?madderL:blueL);
            }
        }
        var obj=LayPart("Training rope",5,false,sample);
        var mesh=obj.GetComponent<MeshFilter>().sharedMesh;mesh.SetUVs(0,uv);
        mesh.bounds=new Bounds(X*2.1f,P(4.4f,.25f,.25f));EditorUtility.SetDirty(mesh);
        var grip=Part("Lay and unlay",keyLay-flyerLay).gameObject;
        var hit=grip.AddComponent<BoxCollider>();hit.size=P(.437f,.737f,.76f);hit.isTrigger=true;
        AudioSource Audio(string n,string file,bool loop){
            var a=Part(n,Vector3.zero).gameObject.AddComponent<AudioSource>();
            a.clip=AssetDatabase.LoadAssetAtPath<AudioClip>(file+".wav");if(!a.clip)throw new Exception(file);
            a.playOnAwake=false;a.loop=loop;a.volume=.268f;a.spatialBlend=1;a.minDistance=1.5f;a.maxDistance=21;a.rolloffMode=AudioRolloffMode.Linear;
            return a;
        }
        var u=UdonSharpEditor.UdonSharpUndo.AddComponent<KeelLay>(grip);
        u.flyer=wheel;u.truck=truck;u.fall=fall;u.pull=pull;u.weight=weight;u.pulley=sheave;u.cords=LayFinish(5);
        u.chain=Audio("Chain",Assets+"/Cable strain",true);u.click=Audio("Clutch",LanternDir+"/Hide",false);
        UdonSharpEditor.UdonSharpEditorUtility.CopyProxyToUdon(u);
        var ud=UdonSharpEditor.UdonSharpEditorUtility.GetBackingUdonBehaviour(u);
        ud.proximity=2.62f;ud.interactText="Twist or untwist the sample";EditorUtility.SetDirty(ud);
        routes.Add(("Winding bench",new[]{LP(783),LP(776),LP(774.92f,0,1.86f),LP(775,0,.263f),LP(782,0,.263f)}));
    }
 }
}
