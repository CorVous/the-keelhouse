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
    void ButtonLandings(){
        var frame=GameObject.Find("/"+CitrusRoot+"/From West Lock frames");
        var cuts=new List<VoidSpace>();
        foreach(int s in sides){
            float x=s*3.8f;
            cuts.Add(new VoidSpace(BW(x,1.73f),BW(x,2.48f),1.24f,.19f,1.55f));
        }
        var hi=frame.GetComponent<MeshFilter>();
        var far=frame.GetComponent<LODGroup>().GetLODs()[1].renderers.Single().GetComponent<MeshFilter>();
        var src=AssetDatabase.LoadAssetAtPath<Mesh>(WorksDir+"/From West Lock frames.asset");
        var low=AssetDatabase.LoadAssetAtPath<Mesh>(ReachFolder+"/"+AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(src))+".asset");
        if(!src||!low||!hi.GetComponent<MeshCollider>()||far.GetComponent<Collider>())throw new Exception("West Lock rail source");
        BoreBatch(hi,src,cuts,"Buttons twin gates");BoreBatch(far,low,cuts,"Buttons distant twin gates");
        // Each ramp eases the crossfall down to level at the outer sill.
        foreach(int sign in sides){
            float x=3.8f*sign;
            Vector3 Lip(float xx,float t)=>P(xx,(1-t)*BGrade(xx),Lerp(2.09f,4.49f,t));
            Vector3[] Step(float t){
                var a=Lip(x-1.29f,t);var b=Lip(x+1.29f,t);
                return new[]{a-Y*.18f,b-Y*.18f,b,a};
            }
            for(int i=0;i<8;i++)Join(Step(i/8f),Step((i+1)/8f),nightB,new[]{nightB,gun,H("DEB784"),navyB});
            foreach(int s in sides){
                var l=Lip(x+1.24f*s,0);var r=Lip(x+1.24f*s,1);
                Rail(l,r);Beam(r-Y*.14f,r+Y*1.12f,.09f,.09f,navyB);
                Beam(l-Y*.13f,r-Y*.13f,.124f,.238f,nightB);
                Drum(r+Y*1.09f,r+Y*1.17f,.084f,.046f,gilt,10);
            }
        }
        Rail(P(-2.56f,0,4.54f),P(2.56f,0,4.54f));
        Rail(P(-5.28f,0,4.54f),P(-5.28f,0,11.38f));
        Rail(P(5.28f,0,4.54f),P(5.28f,0,11.38f));
        Rail(P(-5.28f,0,11.38f),P(5.28f,0,11.38f));
        CutPart("Gate rails",2,true);
        // The floor is a continuous collider beneath individual boards.
        Block(P(0,-.162f,7.98f),10.8f,.288f,7.02f,toastB);
        CutPart("Subfloor",0,true,false);
        for(int i=0;i<36;i++){
            float z=4.47f+(i+.5f)*.195f;float seam=(i%3-1)*2.49f;
            foreach(int s in sides){
                var col=Color.Lerp(oakB,H("D59758"),.45f+.34f*Sin(i*12.3f+s*2.9f));
                PlankB(P((seam+s*5.4f)*.5f,-.018f,z),5.4f-s*seam-.004f,.036f,.192f,col);
            }
        }
        CutPart("Tangential cut floor",1,false,false);
        foreach(float y in new[]{-1.4f,-5.2f,-9.72f})Drum(Y*(y-.31f),Y*y,1.07f,1.07f,bronze,24);
        foreach(float x in new[]{-5.18f,-2.49f,0,2.49f,5.18f}){
            var p=P(x,-.42f,11.45f);
            Beam(P(x,-.42f,4.48f),p,.271f,.347f,nightB);
            Beam(P(x,-.64f,4.51f),p-Y*.22f,.316f,.097f,navyB);
            var q=P(x,-.63f,10.57f);
            Beam(-Y*9.92f,q,.38f,.42f,nightB);
            Beam(-Y*5.41f,P(x,-.58f,4.66f),.261f,.31f,navyB);
            Beam(P(x*.52f,-5.12f,5.5f),P(x,-.57f,6.48f),.195f,.215f,gun);
            Block(q,.58f,.45f,.55f,bronze);
        }
        foreach(float z in new[]{4.55f,7.44f,10.57f,11.37f}){
            Beam(P(-5.43f,-.49f,z),P(5.43f,-.49f,z),.263f,.441f,navyB);
            for(int j=-10;j<=10;j++)Drum(P(j*.511f,-.5f,z+.12f),P(j*.511f,-.5f,z+.164f),.044f,.041f,goldB,6);
        }
        CutPart("Cantilever",2,true,false);
    }
    void ButtonRoof(){
        // The centreline ridge stands above two lower returns. Ribs divide the cloth into catenary bays.
        float Rise(float x)=>4.53f-.207f*Abs(x+.43f);
        const float bay=1.96f;
        Vector3 Can(float x,float z){
            float a=Repeat((z-4.06f)/bay,1);
            float b=Abs(x+.43f)/(x<-.43f?5.29f:6.15f);
            return P(x,Rise(x)-a*(1-a)*(.36f+.44f*b)-.172f*Sin(b*PI)+.014f*Cos(z*21+x*.9f)*b,z);
        }
        for(int k=0;k<=4;k++){
            float z=4.06f+bay*k;
            foreach(int s in sides){
                float x=5.22f*s;
                if(k%2==0){
                    float zz=Clamp(z,4.6f,11.33f);
                    var p=P(x,0,zz);float y=Can(x,zz).y-.096f;
                    Block(p+Y*(y*.5f),.153f,y,.153f,nightB);
                    foreach(float b in new[]{.19f,1.01f,y-.57f,y-.14f})Block(p+Y*b,.223f,.123f,.223f,navyB);
                    var prev=p+Y*(y-1.06f);
                    for(int i=1;i<=8;i++){
                        float a=i*PI/16;
                        var next=p-X*s*.79f*(1-Cos(a))+Y*(y-1.06f+.93f*Sin(a));
                        Beam(prev,next,.084f,.108f,navyB);prev=next;
                    }
                    Eyelet(p-X*s*.234f+Y*(y-.413f),.143f,.037f,.076f,bronze,14);
                }
                for(int j=0;j<8;j++){
                    Vector3 Bow(int i)=>Can(Lerp(-.43f,s*5.69f,i/8f),z)-Y*.072f;
                    Beam(Bow(j),Bow(j+1),.115f,.14f,nightB);
                }
            }
        }
        foreach(float x in new[]{-5.22f,-.43f,5.22f})for(int i=0;i<32;i++){
            Vector3 Eave(int j)=>Can(x,4.06f+j*bay/8)-Y*.113f;
            Beam(Eave(i),Eave(i+1),.14f,.171f,navyB);
        }
        CutPart("Blue knees",2,true);
        for(int k=0;k<4;k++)foreach(int sign in sides){
            Vector3 W(int i,int j)=>Can(Lerp(-.43f,sign*5.72f,i/22f),4.06f+bay*(k+j/16f));
            for(int i=0;i<22;i++)for(int j=0;j<16;j++){
                var c=Color.Lerp(H("E9A144"),H("FBC05E"),.38f+.29f*Sin(i*.79f+k*2.1f));
                Face(W(i,j),W(i+1,j),W(i+1,j+1),W(i,j+1),c);
            }
        }
        CutPart("Amber sail",4,true);
        for(int k=0;k<4;k++)foreach(int sign in sides){
            Vector3 W(int i,int j)=>Can(Lerp(-.43f,sign*5.72f,i/22f),4.06f+bay*(k+j/16f));
            for(int i=0;i<22;i++){
                Beam(W(i,0),W(i+1,0),.071f,.052f,rustB);
                if(k==3)Beam(W(i,16),W(i+1,16),.078f,.071f,rustB);
            }
            for(int j=0;j<16;j++)Beam(W(22,j),W(22,j+1),.071f,.065f,rustB);
            var g=W(22,0);
            Drum(g-Y*.034f,g+Y*.048f,.066f,.041f,goldB,10);
        }
        CutPart("Reef seams",0,false,false);
    }
 }
}
