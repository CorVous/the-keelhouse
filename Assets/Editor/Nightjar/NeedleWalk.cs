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

    const float nkWest=391.37f,nkEast=728.86f,nkPass=557.4f,nkSide=12.83f,nkLow=-8.45f;
    static Vector3 NkLow(float s,float x=nkSide,float up=0)=>Nk(s,x,nkLow+up);
    void NkRail(Vector3 a,Vector3 b,bool major=false){
        float length=Vector3.Distance(a,b);if(length<.05f)return;
        int n=CeilToInt(length/(major?4.35f:2.86f));var side=Vector3.Cross(Y,FlatDir(b-a));
        Beam(a+Y*1.056f,b+Y*1.056f,.118f,.104f,major?nkBrass:nkLime);
        Beam(a+Y*.538f,b+Y*.538f,.062f,.068f,nkBlack);
        Beam(a+Y*.085f,b+Y*.085f,.146f,.151f,major?nkJade:nkOx);
        for(int j=0;j<=n;j++){
            var p=Vector3.Lerp(a,b,j/(float)n);
            Beam(p-Y*.05f,p+Y*1.067f,.127f,.127f,major?nkBlack:nkOx);
            if(j%3==0){
                Beam(p-side*.134f+Y*.109f,p+side*.134f+Y*.109f,.251f,.21f,nkClay);
                Beam(p-side*.099f+Y*.973f,p+side*.099f+Y*.973f,.187f,.127f,nkBrass);
            }
        }
    }
    void NkEdges(){
        foreach(int d in sides){
            float start=d==1?nkWest:nkEast;
            float t=nkTurn;
            var elbow=nkB+(NkRight(100)+NkRight(400))*(3.12f*d);
            NkRail(Nk(38,d*6.17f),Nk(t-2.1f,d*6.17f),true);
            NkRail(Nk(t-2.1f,d*6.17f),elbow,true);NkRail(elbow,Nk(t+2.1f,d*6.17f),true);
            NkRail(Nk(t+2.1f,d*6.17f),Nk(start-1.74f,d*6.17f),true);
            NkRail(Nk(start+1.74f,d*6.17f),Nk(nkEnd-25,d*6.17f),true);
            SrPart("Needle causeway rails "+d,1,true);
            // The two ends of the ramp meet the original paving between hanging rods.
            float x=d*nkSide;
            foreach(int j in sides){
                NkRail(Nk(start+j*1.74f,d*6.17f,.042f),Nk(start+j*1.74f,x-d*1.47f,.042f));
                if(j!=d)NkRail(Nk(start+j*1.74f,x-d*1.47f,.042f),Nk(start+j*1.74f,x+d*1.47f,.042f));
            }
            NkRail(Nk(start-1.74f,x+d*1.47f,.042f),Nk(start+1.74f,x+d*1.47f,.042f));
            SrPart("Needle threshold "+d,1,true);
        }
        // The bearing under the change of grade is a continuous apron across the splayed joint.
        var a=Nk(nkTurn-1.54f,0,.029f);var b=Nk(nkTurn+1.55f,0,.03f);
        var x0=NkRight(100)*6.21f;var x1=NkRight(400)*6.21f;
        var apex=Nk(nkTurn,0,.052f);var mid=(x0+x1)*.506f;
        Vector3[] CapAt(Vector3 p,Vector3 edge)=>Rect(p-Y*.134f,edge,Y*.134f);
        Join(CapAt(a,x0),CapAt(apex,mid),nkBlack);Join(CapAt(apex,mid),CapAt(b,x1),nkBlack);
        for(int j=-14;j<=14;j++){
            var r=mid*j/15;
            Beam(apex+r-Y*.009f,apex+r+Y*.014f,.194f,.213f,nkBrass);
        }
        SrPart("Needle elbow",1,true);
    }
    void NkStage(string name,float a,float b,float left,float right,float h,float y){
        Vector3 Q(float s,float x)=>Nk(s,x,Lerp(h,y,InverseLerp(a,b,s)));
        // Continuous walking surface. Boards across the line of travel share the actual tread width.
        int boards=CeilToInt((b-a)/.29f);
        for(int i=0;i<boards;i++){
            float l=Lerp(a,b,i/(float)boards),m=Lerp(a,b,(i+1f)/boards);
            WetBoard(Q(l,left),Q(l,right),Q(m,right),Q(m,left),Shade(i%31==0?wetPine:plank,.91f+.087f*Sin(i*7.41f+a)+.048f*Cos(i*.23f)),.16f);
        }
        SrPart("Needle oak "+name);
        foreach(int d in sides){
            float x=d>0?right-.19f:left+.19f;
            Beam(Q(a,x)-Y*.37f,Q(b,x)-Y*.37f,.33f,.54f,nkBlack);
            Beam(Q(a,x)-Y*.63f,Q(b,x)-Y*.63f,.41f,.094f,nkClay);
        }
        SrPart("Needle stringers "+name,1);
        var vertsA=new[]{Q(a,left),Q(a,right),Q(b,right),Q(b,left)};
        int[] faces={0,1,2,0,2,3};
        if(Vector3.Cross(vertsA[1]-vertsA[0],vertsA[2]-vertsA[0]).y<0)Array.Reverse(faces);
        string path=NkDir+"/"+name+".asset";
        var m0=AssetDatabase.LoadAssetAtPath<Mesh>(path);bool fresh=!m0;
        if(fresh)m0=new Mesh{name="Treads "+name};else m0.Clear();
        m0.vertices=vertsA;m0.triangles=faces;m0.RecalculateBounds();
        if(fresh)AssetDatabase.CreateAsset(m0,path);else EditorUtility.SetDirty(m0);
        var support=new GameObject("Board surface "+name);support.transform.SetParent(root,false);
        support.AddComponent<MeshCollider>().sharedMesh=m0;
    }
    void NkGallery(){
        var itinerary=new List<Vector3>();
        foreach(int d in new[]{1,-1}){
            float a=d>0?nkWest:nkEast,x=d*nkSide,r=a+d*1.8f,w=r+68*d;
            float u=nkPass-d*1.59f;
            NkStage("Apron "+d,a-1.8f,a+1.8f,Min(d*5.94f,x+d*1.56f),Max(d*5.94f,x+d*1.56f),.048f,.048f);
            NkStage("Grade "+d,Min(r,w),Max(r,w),x-1.56f,x+1.56f,d>0?.048f:nkLow,d>0?nkLow:.048f);
            NkStage("Lower "+d,Min(w,u),Max(w,u),x-1.56f,x+1.56f,nkLow,nkLow);
            foreach(int t in sides){
                float off=x+t*1.47f;
                NkRail(Nk(r,off,.048f),NkLow(w,off));
                if(t==d){
                    float place=d>0?524.96f:609.335f;
                    NkRail(NkLow(w,off),NkLow(place-6*d,off));
                    NkRail(NkLow(place+6*d,off),NkLow(u,off));
                }else NkRail(NkLow(w,off),NkLow(u,off));
            }
            SrPart("Needle parapet "+d,1,true);
            // Triangular outriggers at road level, then paired hangers to the fixed maintenance walk.
            for(int i=0;i<=16;i++){
                float s=Lerp(a,u,i/16f);float h=Lerp(.048f,nkLow,InverseLerp(r,w,s));
                var head=Nk(s,5.74f*d,-1.29f);var landing=Nk(s,x,h-.75f);
                Beam(landing-NkRight(s)*1.94f,landing+NkRight(s)*1.94f,.38f,.42f,nkOx);
                if(h> -6.2f){
                    Beam(head,landing,.42f,.55f,nkBlack);
                    Beam(head-Y*3.02f,landing,.47f,.57f,nkOx);
                    Beam(head,head-Y*3.25f,.58f,.62f,nkOx);
                }else{
                    var anchor=Nk(s,x+1.78f*d,-2.53f);
                    Beam(head-Y*1.24f,anchor,.46f,.57f,nkBlack);
                    Beam(head-Y*2.22f,anchor,.29f,.31f,nkOx);
                    foreach(int j in sides){
                        var q=landing+NkRight(s)*1.73f*j;
                        Bar(q,Nk(s,x+1.73f*j,-2.53f),.092f,nkClay,7);
                        Drum(q,q+Y*.5f,.17f,.17f,nkBlack,7);
                    }
                }
            }
            SrPart("Needle cradles "+d,1);
            var part=new[]{Nk(a,3.4f*d),Nk(a,6*d,.048f),Nk(a,x,.048f),Nk(r,x,.048f),NkLow(w,x),NkLow(d>0?524.96f:609.335f,x),NkLow(nkPass,x)};
            if(d==1)itinerary.AddRange(part);else itinerary.AddRange(part.Reverse());
        }
        NkStage("Underpass",nkPass-1.59f,nkPass+1.59f,-nkSide-1.56f,nkSide+1.56f,nkLow,nkLow);
        foreach(int d in sides){
            NkRail(NkLow(nkPass-1.58f,d*(nkSide+1.47f)),NkLow(nkPass+1.58f,d*(nkSide+1.47f)));
            NkRail(NkLow(nkPass+d*1.51f,d*(nkSide+1.47f)),NkLow(nkPass+d*1.51f,-d*(nkSide-1.47f)));
            var q=NkLow(nkPass+1.38f*d,0,-.68f);
            Beam(q-NkRight(515)*14.52f,q+NkRight(515)*14.52f,.41f,.47f,nkOx);
            foreach(float dx in new[]{-10.16f,-5.76f,5.76f,10.16f}){
                var anchor=q+NkRight(515)*dx;
                Beam(anchor,anchor+Y*6.77f,.235f,.196f,nkJade);
            }
            Beam(Nk(nkPass+1.38f*d,-10.39f,-2.49f),Nk(nkPass+1.38f*d,10.39f,-2.49f),.55f,.62f,nkBlack);
        }
        SrPart("Needle return",1,true);
        routes.Add(("Below the road",itinerary.ToArray()));
        var whole=new Keelhouse();whole.Paths(true);var path=whole.routes.Single(r=>r.Item1=="Inside neck").Item2;
        routes.Add(("Inside neck",path));
        foreach(float x in new[]{-4.73f,4.73f}){
            var line=new[]{Nk(36,x),Nk(295,x),Nk(nkTurn-2,x),Nk(nkTurn,0)+(NkRight(150)+NkRight(355))*x*.5f,Nk(nkTurn+2,x),Nk(nkEnd-25,x)};
            routes.Add(("Shoulder "+x,line));
        }
        routes.Add(("Dry tube",new[]{P(207,11,160),P(221.47f,11,166.83f),U(0,0,172),U(0,0,176),U(0,0,183)}));
    }
 }
}
