using UnityEngine;
using System;
using System.Linq;
using System.IO;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEditor.SceneManagement;
using static UnityEngine.Mathf;
using System.Collections.Generic;
using Object=UnityEngine.Object;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    const string TownDir=Dir+"/Spindle";
    static Vector3 FlatDir(Vector3 d)=>Vector3.ProjectOnPlane(d,Y).normalized;
    static void CrossingEnds(int i,out Vector3 a,out Vector3 b){
        var p=HalfWay(i);var q=HalfWay(i+1);var f=FlatDir(q-p);
        a=p+f*10.45f;b=q-f*10.45f;
    }
    void HighCuts(){
        var holes=new List<VoidSpace>();
        for(int i=0;i<10;i++){
            CrossingEnds(i,out var a,out var b);
            holes.Add(new VoidSpace(a,b,5.12f,3.17f,8.34f));
        }
        var town=HalfWay(5);
        holes.Add(new VoidSpace(town-X*40,town-X*135,6.42f,3.1f,9.5f));
        foreach(var f in GameObject.Find(Root).GetComponentsInChildren<MeshFilter>()){
            if(!new[]{"01 ","03 ","05 ","06 ","08 "}.Any(prefix=>f.name.StartsWith(prefix)))continue;
            var original=AssetDatabase.LoadAssetAtPath<Mesh>(WorksDir+"/Bored "+f.name+".asset");
            BoreBatch(f,original,holes,"High "+f.name);
        }
        for(int i=0;i<11;i++){
            var name=i==0?"Gallery substructure":calls[i]+" landing";
            var go=GameObject.Find(i==0?VoiceRoot+"/"+name:ChoirRoot+"/"+calls[i]+"/"+name);
            var old=AssetDatabase.LoadAssetAtPath<Mesh>(WorksDir+"/"+(i==0?"Bored ":"")+name+".asset");
            float at=i==0?36:8.57f;var p=Well(i)+Ax(i)*at;
            BoreBatch(go.GetComponent<MeshFilter>(),old,new List<VoidSpace>{new VoidSpace(p-Ax(i)*1.16f,p+Ax(i)*1.34f,1.75f,-.012f,2.44f)},"Threshold "+i);
        }
    }
    void LiftDock(int i,int level){
        var c=level==0?Well(i):level==1?HalfWay(i):LipCenter(i);
        var x=Ax(i);var z=Vector3.Cross(x,Y);
        var p=c+axisRadius[i]*x;
        var start=c+x*(level==0?(i==0?35.67f:8.37f):10.48f);
        var edge=p-x*6.94f;
        var label=calls[i]+" "+new[]{"bore","crossing","rim"}[level];
        Beam(start-Y*.29f,edge-Y*.29f,3.58f,.58f,bone);
        Beam(edge-x*.1f-Y*.36f,p-x*1.827f-Y*.36f,9.13f,.72f,plank);
        foreach(int s in sides){
            var e=z*s*1.69f;
            Rail(start+e,edge+e);
            Rail(edge+e,edge+z*s*4.48f);
            Rail(edge+z*s*4.48f,p-x*1.985f+z*s*4.48f);
            Beam(start+e-Y*.68f,edge+e-Y*.68f,.192f,.332f,iron);
            var q=p+z*(2.08f*s)-x*1.937f;
            foreach(int r in sides)Rail(q+z*r*1.04f,q+z*r*2.05f);
            var pillar=p-x*2.237f+z*(3.72f*s);
            Beam(pillar,pillar+Y*4.73f,.22f,.24f,gun);
            Beam(pillar+Y*.48f,pillar+Y*2.18f,.24f,.257f,deep);
            for(int k=0;k<3;k++){
                var notch=pillar+Y*(.56f+k*.77f);
                Beam(notch-z*.262f,notch+z*.262f,.18f,.041f,gilt);
            }
            var strut=p+z*4.45f*s;
            Beam(strut-Y*3.11f,edge+z*s*4.32f-Y*.62f,.3f,.46f,slate);
            Beam(strut-Y*.69f,edge+z*s*4.32f-Y*.69f,.42f,.41f,slate);
            var lampStand=edge+z*4.24f*s;
            Bar(lampStand,lampStand+Y*1.74f,.071f,gun,7);
            Lantern(lampStand+Y*1.93f,false,level==2);
        }
        var sign=p-x*2.24f+Y*3.36f;
        Beam(sign-z*4,sign+z*4,.16f,.971f,level==1?ox:deep);
        Lettering(level==0?"UP TO CROSSING":level==1&&i==5?"SPINDLE":level==1?"CROSSING":"DOWN TO CROSSING",sign-x*.107f,-z,.384f,salt);
        Beam(sign-Y*3.4f,sign-Y*.42f,.227f,.229f,gun);
        for(int k=-1;k<=1;k++)Beam(p+z*3.74f*k-x*2.235f+Y*4.46f,p+z*3.74f*k+Y*4.46f-x*6.82f,.135f,.18f,iron);
        Beam(p-x*2.2f+Y*4.63f,p-x*6.93f+Y*4.63f,8.02f,.12f,glaze);
        FinishPart(label+" lifts",2);
        foreach(int s in sides){
            var first=level==0&&i==0?c+x*33:c;
            routes.Add((label+" "+(s<0?"tern":"oyster"),new[]{first,start,edge,p-x*4.49f,p-x*4.49f+z*s*2.08f,p-x*2.78f+z*s*2.08f}));
        }
    }
    void Crossing(int i){
        CrossingEnds(i,out var a,out var b);
        string label="Whistling road "+(i+1).ToString("00");
        var f=FlatDir(b-a);var w=Vector3.Cross(Y,f);
        float len=Vector3.Dot(f,b-a);
        float grade=Abs((b.y-a.y)/len);
        var profile=new[]{a,b};
        if(grade>.46f){
            var transition=f*1.4f+Y*((b.y-a.y)/len*.76f);
            profile=new[]{a,a+transition,b-transition,b};
        }
        Span(label,profile,4.8f,.7f,1);
        Vector3 Pt(float t,float l,float h){
            var point=Vector3.Lerp(a,b,t);
            if(profile.Length==4){
                var mid=Clamp01((t*len-1.4f)/(len-2.8f));
                point=t*len<1.4f?Vector3.Lerp(a,profile[1],t*len/1.4f):
                    (1-t)*len<1.4f?Vector3.Lerp(b,profile[2],(1-t)*len/1.4f):Vector3.Lerp(profile[1],profile[2],mid);
            }
            return point+w*l+Y*h;
        }
        int n=CeilToInt(len/8);
        for(int k=0;k<=n;k++){
            float t=(float)k/n;var here=Pt(t,0,0);
            float near=Min(t,1-t)*len+10.45f;
            bool inside=near>46&&near<115;
            foreach(int s in sides){
                var side=here+w*4.77f*s;
                if(k>0&&k<n){
                    Beam(side-Y*2.37f,side+Y*(inside?5.97f:.12f),.34f,.31f,gun);
                    Beam(side-Y*2.29f,here-Y*.74f,.282f,.242f,bronze);
                    Beam(here-Y*.55f,side-Y*.55f,.27f,.33f,slate);
                }
                if(k==n)continue;
                float next=(k+1f)/n;
                Beam(here+w*2.2f*s-Y*1.66f,Pt(next,2.2f*s,-1.66f),.65f,1.87f,slate);
                if(!inside&&Min(next,1-next)*len+10.45f<42)continue;
                if(near>117&&Min(next,1-next)*len+10.45f>117)continue;
                float z=4.98f*s;
                Face(Pt(t,z,-3.2f),Pt(next,z,-3.2f),Pt(next,z,5.9f),Pt(t,z,5.9f),k%2==1?slate:deep);
                Face(Pt(t,z,5.9f),Pt(next,z,5.9f),Pt(next,0,8.22f),Pt(t,0,8.22f),i%2==0?glaze:gun);
                Beam(side+Y*5.83f,here+Y*8.05f,.242f,.242f,bronze);
                if(k%2==0){
                    var p=here+w*2.26f*s;Bar(p,p+Y*1.56f,.057f,iron);Lantern(p+Y*1.76f,false);
                }
            }
        }
        FinishPart(label+" braces",2);
        routes.Add((label+" threshold",new[]{HalfWay(i)}.Concat(profile).Concat(new[]{HalfWay(i+1)}).ToArray()));
    }
    void HighHub(int i,bool upper){
        var c=upper?LipCenter(i):HalfWay(i);
        var arms=new List<Vector3>{Ax(i)};
        if(!upper){
            if(i>0)arms.Add(FlatDir(HalfWay(i-1)-c));
            if(i<10)arms.Add(FlatDir(HalfWay(i+1)-c));
            if(i==5)arms.Add(-X);
        }
        var radial=-Ax(i);
        if(upper)arms.Add(radial);
        Drum(c-Y*1.1f,c,10.59f,10.57f,stone,48);
        RingAt(c+Y*.014f,7.91f,.065f,brass,48);
        for(int k=0;k<72;k++){
            float a=k*PI/36,b=(k+1)*PI/36;
            if(!arms.Any(u=>Vector3.Dot(u,Rad((a+b)*.5f))>.948f))Rail(c+Rad(a)*10.42f,c+Rad(b)*10.42f,false);
        }
        foreach(float a in new[]{.28f,1.87f,3.47f,5.06f}){
            var d=Rad(a);
            for(int j=1;j<=12&&arms.Any(u=>Vector3.Angle(d,u)<21);j++)d=Rad(a+j*.19f);
            Beam(c+d*6-Y,c+d*(upper?78:63)-Y*(upper?8:12),.949f,1.28f,gun);
            Beam(c+d*6-Y*3.42f,c+d*(upper?78:63)-Y*(upper?8:1.26f),.79f,.85f,copper);
        }
        var label=calls[i]+(upper?" lip":" heart");
        FinishPart(label+" hub",1);
        if(!upper)return;
        float radius=67;
        Span(label+" spoke",new[]{c+radial*10.43f,c+radial*64.7f},3.41f,.61f,0);
        var walk=new List<Vector3>();float angle=Atan2(radial.z,radial.x);
        for(int j=0;j<80;j++){
            float a=angle+j*PI/40,b=angle+(j+1)*PI/40;
            Vector3 At(float t,float r)=>c+Rad(t)*r;
            Vector3[] Cross(float t)=>new[]{At(t,64.53f)-Y*.72f,At(t,69.46f)-Y*.72f,At(t,69.46f),At(t,64.53f)};
            Join(Cross(a),Cross(b),stone,new[]{slate,copper,j%8==0?ochre:bone,gun});
            Rail(At(a,69.23f),At(b,69.23f));
            if(j!=0&&j!=79)Rail(At(a,64.69f),At(b,64.69f),false);
            if(j%4==0){
                var foot=At(a,80)-Y*2.11f;
                Beam(At(a,64.82f)-Y*.74f,foot,.89f,.84f,iron);
                Beam(At(a,65)-Y*.76f,foot-Y*8.1f,.43f,.42f,copper);
            }
            walk.Add(At(a,radius));
        }
        walk.Add(walk.First());FinishPart(label+" rim",1);
        routes.Add((label+" circuit",walk.ToArray()));routes.Add((label+" connection",new[]{c,walk[0]}));
    }
 }
}
