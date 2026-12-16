using System;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    static readonly string[] calls={"First Voice","Reed beds","Coral hammers","Sounding room","Bone loft","The lung","Sail hospital","Flight room","Rain balance","The archive","Breaker"};
    static readonly string[] reflected={"70A49F","67C990","E08A57","559DC7","9FB2CE","6DC6C6","E7AE76","73BAB8","7697B6","DE9453","6EBECD"};
    static Vector3 Balcony(int i)=>i==5?-Z:i%2==1?X:-X;
    static Vector3 Pier(int i)=>Well(i)+Balcony(i)*(i==2?39:i==4?27:i==7?41:i==10?38:34);
    Material HallMaterial(int i,int map,Duct link=null){
        string name=(link==null?calls[i]:link.title)+" "+Finish[map];
        if(stock.TryGetValue(name,out var mat))return mat;
        var shader=Shader.Find("Nightjar/Chorus");
        if(!shader||ShaderUtil.ShaderHasError(shader))throw new Exception("Check Chorus shader");
        string path=ChoirDir+"/"+name+".mat";
        mat=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!mat){mat=new Material(shader);AssetDatabase.CreateAsset(mat,path);}
        var scale=Scale[map];scale.w=map==2?.81f:.18f;
        mat.SetTexture("_MainTex",SurfaceMap(map));mat.SetVector("_Map",scale);
        var center=link==null?Well(i):link.a;
        mat.SetVector("_Center",new Vector4(center.x,center.y,center.z,(Pier(i)-Well(i)).x));
        mat.SetColor("_Tint",H(reflected[i]));
        mat.SetVector("_Tunnel",link==null?Vector4.zero:new Vector4(link.u.x,(link.b.y-link.a.y)/link.length,link.u.z,link.length));
        EditorUtility.SetDirty(mat);stock.Add(name,mat);return mat;
    }
    void HallPart(int j,string id,int map,bool solid=true,Duct duct=null){
        Mount(root,WorksMesh((duct==null?calls[j]:duct.title)+" "+id),HallMaterial(j,map,duct),Vector3.zero,solid);
    }
    void PassageTo(Duct d){
        int j=d.from;
        float len=d.length;
        var a=d.a;var b=d.b;var w=d.v;
        Vector3 At(float t,float x,float y)=>d.At(t)+w*x+Y*y;
        Vector3[] Deck(float t)=>new[]{At(t,-2.31f,-.66f),At(t,2.31f,-.66f),At(t,2.31f,0),At(t,-2.31f,0)};
        Join(Deck(0),Deck(len),stone,new[]{slate,iron,bone,iron});
        Cap(Deck(0),iron,false);Cap(Deck(len),iron,true);
        if(d.to<0){
            Beam(b-Y*.335f,d.road-Y*.335f,4.62f,.67f,bone);
            foreach(int sign in sides)Rail(b+w*sign*2.16f-d.u*2,d.road+w*sign*2.16f-d.u*.71f);
        }
        foreach(int s in sides){
            Rail(At(2,s*2.16f,0),At(len-2,s*2.16f,0));
            Bar(At(1,s*1.85f,-.79f),At(len-1,s*1.85f,-.79f),.422f,s<0?glaze:copper,10);
        }
        for(float z=7;z<len-3;z+=14){
            foreach(int s in sides){
                var p=At(z,2.02f*s,0);
                Bar(p,p+Y*1.59f,.073f,bronze,6);
                Lantern(p+Y*1.74f,false,j%3==0);
            }
        }
        HallPart(j,"wind deck",0,true,d);
        float start=j==0?17:42;
        float end=d.to<0?(j==5?128:Min(len-26,262)):len-42;
        for(int section=0;section<2;section++){
            float first=section==0?start:end-46;
            float last=section==0?Min(end,start+(d.to<0?105:52)):end;
            if(section==1)first=Max(start+(d.to<0?105:52),first);
            if(last<=first)continue;
            int n=CeilToInt((last-first)/9);
            for(int k=0;k<=n;k++){
                float t=Lerp(first,last,k/(float)n),next=Lerp(first,last,(k+1f)/n);
                Vector3 Edge(int h,float z)=>At(z,5.36f*Cos(PI*h/12),3+5.34f*Sin(PI*h/12));
                for(int h=0;h<12;h++){
                    Beam(Edge(h,t),Edge(h+1,t),.43f,.45f,h==6?bronze:stone);
                    if(k<n)Face(Edge(h,t),Edge(h,next),Edge(h+1,next),Edge(h+1,t),h%4==0?slate:gun);
                }
                foreach(int s in sides){
                    Beam(At(t,5.36f*s,-3.44f),At(t,5.36f*s,3),.57f,.55f,stone);
                    Beam(At(t,5.36f*s,-2.91f),At(t,2*s,-.58f),.45f,.41f,iron);
                    if(k<n)Face(At(t,s*5.4f,-3.41f),At(t,s*5.4f,3),At(next,s*5.4f,3),At(next,s*5.4f,-3.41f),j%2==0?glaze:slate);
                }
            }
        }
        for(float t=23;t<len-16;t+=29){
            var p=d.At(t)-Y*1.43f;
            Drum(P(p.x,-9,p.z),p,1.37f,.75f,slate,9);
            Beam(p-w*2.47f,p+w*2.47f,.52f,1.37f,gun);
            foreach(int s in sides)Beam(p-Y*3,p+w*s*2.2f,.31f,.45f,copper);
        }
        HallPart(j,"wind vault",1,true,d);
        foreach(int s in sides){
            float t=s==1?start-1.1f:end+1.1f;
            if(t<3||t>len-3)continue;
            int dest=s==1?d.to:j;
            var sign=d.At(t)+Y*3.92f;
            Beam(sign-w*3.11f,sign+w*3.11f,.151f,1.04f,deep);
            string title=dest>=0?calls[dest].ToUpper():j==5?"BELLOWS":"INTAKE";
            Lettering(title,sign-d.u*s*.081f,w*s,.461f,gilt);
            foreach(int r in sides)Beam(sign+w*r*2.84f,sign+w*r*2.84f+d.u*s*1.24f+Y*3.47f,.089f,.091f,bronze);
        }
        HallPart(j,"station boards",2,false,d);
        routes.Add((d.title,new[]{j==0?a:Well(j),a+d.u*.01f,b,d.to<0?b-d.u*.01f:Well(d.to)}));
    }
    void Stage(int i,Duct[] ducts){
        var c=Well(i);var facing=Balcony(i);var w=Vector3.Cross(Y,facing);var q=Pier(i);
        var arms=new List<Vector3>{facing};
        foreach(var d in ducts){
            if(d.from==i)arms.Add(d.u);
            if(d.to==i)arms.Add(-d.u);
        }
        var radius=9.31f;
        int n=i%3==1?12:i%3==2?24:8;
        Drum(c-Y*1.11f,c,radius,radius,plank,n);
        for(int j=0;j<72;j++){
            float a=j*PI/36,b=(j+1)*PI/36;
            Vector3 r=Rad((a+b)*.5f);
            if(!arms.Any(v=>Vector3.Dot(r,v)>.945f))Rail(c+Rad(a)*8.57f,c+Rad(b)*8.57f,false);
            if(j%12==0){
                var f=c+r*6.2f;
                Drum(P(f.x,-10,f.z),f-Y,1.53f,.79f,slate,10);
                Beam(f-Y*4,c-Y*1.22f,.56f,.76f,bronze);
            }
        }
        RingAt(c-Y*1.04f,8.58f,.39f,bronze,32);
        RingAt(c+Y*.012f,4.25f,.038f,brass,40);
        float span=i%3==0?5.3f:i%2==0?2.47f:3.32f;
        var start=c+facing*8.43f;var end=q-facing*4.74f;
        Beam(start-Y*.245f,end-Y*.245f,span,.49f,bone);
        Beam(q-facing*5.04f-Y*.38f,q+facing*5.04f-Y*.38f,12,.76f,plank);
        foreach(int s in sides){
            var edge=w*s*(span*.5f-.073f);
            Rail(start+edge,end+edge);
            Rail(q-facing*4.92f+edge,q-facing*4.92f+w*s*5.89f);
            var edgePoint=q+w*s*5.89f;
            if(s==-1&&SideVisit(i)){
                Rail(edgePoint-facing*4.92f,edgePoint-facing*1.34f);
                Rail(edgePoint+facing*1.34f,edgePoint+facing*4.9f);
            }else Rail(edgePoint-facing*4.92f,edgePoint+facing*4.9f);
            var foot=q+w*s*4.93f;
            for(int k=-1;k<=1;k+=2){
                var p=foot+facing*k*3.99f;
                Drum(P(p.x,-7,p.z),p-Y*.71f,.972f,.492f,gun,10);
            }
            Beam(start+edge-Y*.62f,end+edge-Y*.62f,.27f,.45f,bronze);
        }
        Rail(q+facing*4.9f-w*5.89f,q+facing*4.9f+w*5.89f);
        HallPart(i,"landing",0);
        routes.Add((calls[i]+" dock",new[]{c,q,q+facing*2.48f}));
        routes.Add((calls[i]+" edge",new[]{q-w*4.92f,q+w*4.92f}));
        // Cast-in-place throat, with spaces for the service openings.
        for(int j=0;j<48;j++){
            float a=PI*j/24,b=PI*(j+1)/24;
            var r=Rad((a+b)*.5f);var p=c+r*54.1f;
            bool door=arms.Skip(1).Any(v=>Vector3.Dot(v,r)>.983f);
            if(!door){
                var bottom=P(c.x,-7,c.z);
                Beam(bottom+r*54,p+Y*17,7.36f,1.65f,j%6==0?glaze:slate);
                Face(bottom+Rad(a)*54,bottom+Rad(b)*54,c+Rad(b)*54+Y*17,c+Rad(a)*54+Y*17,j%4==0?gun:slate);
            }
            if(j%3==0&&!door){
                Bar(P(p.x,-9,p.z),p+Y*94,1.14f,stone,9);
                Beam(p+Y*94,p+r*8+Y*104,1.21f,1.6f,iron);
                Bar(p+Y*9,p+Y*12,1.4f,bronze,9);
            }
        }
        foreach(float h in new[]{24,41,94})RingAt(c+Y*h,54.3f,h==24?1.6f:.74f,bronze,48);
        HallPart(i,"casing",1);
        if(SideVisit(i))MaintenanceWalk(i);
    }
 }
}
