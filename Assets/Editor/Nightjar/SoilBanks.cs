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
    const float floorSoil=-1.41f;
    static Vector3 Sc(float x,float z)=>MW(x,z,floorSoil);
    // A group of current-shaped bars. The quiet landward side shoals steeply at the fences.
    static readonly (float x,float z,float len,float width,float yaw,float bend,float y)[] barsMud={
        (-41,-29,10,4.6f,.16f,2.7f,.09f),(-56,-30,8,3.1f,-.42f,-1,-.14f),
        (-46,2,22,6.9f,1.56f,4.7f,.02f),(-61,24,14,5.1f,-.74f,3.2f,-.12f),
        (-74,6,15,6.64f,1.36f,-5,.14f),(-78,-12,13,5.5f,1.73f,3,-.03f),
        (-75,-30,13,7.1f,-.37f,4.7f,.07f),(-77,-48,17,3.94f,.023f,1.4f,.12f),
        (-104,-29,19,7.8f,1.1f,-4.5f,.25f),(-103,-4,12,4.1f,-.44f,-2.4f,-.09f),
        (-94,11,10,3.65f,-1.1f,1.5f,-.16f),(-113,14,22,6.1f,1.26f,5.28f,.13f),
        (-88,39,22,6.91f,.02f,3.61f,.03f),(-50,39,13,5.14f,.42f,-3.8f,.08f),
        (-86,32,6,2.23f,.22f,-.65f,-.21f),(-83,-4,4,2,1.6f,.31f,-.14f)
    };
    static float MudNoise(float x,float z)=>Sin(.56f*x+.19f*z)*.058f+.049f*Cos(.97f*z-.421f*x)+.029f*Sin(1.26f*x-2.1f*z);
    static float MudZ(float u,float bend)=>bend*(u*u-.4f)+Sin(u*5)*.48f;
    static Vector3 BedPoint(int i,float u,float v){
        var b=barsMud[i];float x=u*b.len,z=MudZ(u,b.bend)+b.width*v*Sqrt(Max(.01f,1-u*u));
        return MudTop(b.x+x*Cos(b.yaw)-z*Sin(b.yaw),b.z+x*Sin(b.yaw)+z*Cos(b.yaw));
    }
    static float GradeMud(float x,float z){
        float ht=floorSoil;
        foreach(var b in barsMud){
            float dx=x-b.x,dz=z-b.z;
            if(Abs(dx)>b.len+b.width+6||Abs(dz)>b.len+b.width+6)continue;
            float u=(dx*Cos(b.yaw)+dz*Sin(b.yaw))/b.len;
            if(Abs(u)>1.14f)continue;
            float v=(dz*Cos(b.yaw)-dx*Sin(b.yaw)-MudZ(u,b.bend))/b.width;
            float twist=.073f*Sin(.84f*z+.33f*x)+.068f*Cos(.91f*x-.26f*z)+.024f*Sin(1.83f*z);
            float r=u*u+v*v+twist*Clamp01(u*u+v*v);
            // A few narrow runnels penetrate deeply from the seaward edge.
            float cut=Sin(7.54f*u+1.47f*v+.35f*Sin(14*u)+.83f*b.yaw);
            if(b.len>9&&b.x< -50)r+=.71f*SmoothStep(0,1,InverseLerp(.861f,1,cut))*SmoothStep(0,1,InverseLerp(.079f,.731f,v));
            ht=Max(ht,Lerp(b.y,floorSoil,SmoothStep(0,1,Clamp01((r-.09f)*.88f)))+MudNoise(x,z));
        }
        // Keep the wet end of each hauling slip and its turning place clear.
        foreach(var slip in slipsMud){
            float tx=774+x-slip.pos.x,tz=-550+z-slip.pos.z;
            float f=tx*slip.dir.x+tz*slip.dir.z,l=tz*slip.dir.x-tx*slip.dir.z;
            if(f>-.55f&&f<11)ht=Lerp(floorSoil,ht,Clamp01(Max(Abs(l)-1.7f,Abs(f-4)-4)*.52f));
        }
        return Max(floorSoil,ht);
    }
    const float gxMud=-127,gzMud=-55,stepMud=.5f;
    // Interpolate the same two triangles the controller and the water maps see.
    static Vector3 MudTop(float x,float z){
        float x0=Floor(x/stepMud)*stepMud,z0=Floor(z/stepMud)*stepMud;
        float u=(x-x0)/stepMud,v=(z-z0)/stepMud;
        var a=GradeMud(x0,z0);var b=GradeMud(x0,z0+stepMud);var c=GradeMud(x0+stepMud,z0+stepMud);var d=GradeMud(x0+stepMud,z0);
        return MW(x,z,u>v?a*(1-u)+d*(u-v)+c*v:a*(1-v)+b*(v-u)+c*u);
    }
    static (Vector3 pos,Vector3 dir,string title)[] slipsCache;
    static (Vector3 pos,Vector3 dir,string title)[] slipsMud=>slipsCache??=new (Vector3 pos,Vector3 dir,string title)[]{
        (mudFork+Vector3.forward*2.94f,Vector3.forward,"East slip"),
        (mudBird-Vector3.forward*2.94f,Vector3.back,"Bird slip"),
        (mudBend-Vector3.right*2.94f,Vector3.left,"Creek slip"),
        (mudCrab+Vector3.forward*2.94f,Vector3.forward,"Crab slip")
    };
    void TrayMud(){
        // Interconnected buoyancy tanks and saddles beneath the planting trays.
        for(int i=0;i<12;i++){
            var p=MW(-123+8*i,0,-3.45f);
            Block(p,7.82f,2.28f,109.7f,oldM);
            foreach(int s in sides){
                var end=p+s*Z*54.89f;
                Block(end,7.93f,2.64f,.246f,ironW);
                for(int u=-1;u<=1;u++)Bar(end+X*u*2.19f,end+X*u*2.19f+s*Z*.23f,.52f,bronze,12);
            }
        }
        for(int i=0;i<=10;i++){
            var p=MW(-79,-54.5f+10.9f*i,-2.41f);
            Beam(p-X*48.2f,p+X*48.2f,.387f,.644f,ironW);
        }
        foreach(int s in sides){
            var p=MW(-31,-24+s*2.49f,-2.18f);
            Beam(p-X*6.3f,p+X*4.67f,.63f,.81f,oldM);
            Beam(p-X*5.79f,p+X*4.53f-Y*2,.54f,.61f,ironW);
        }
        WetTag(1);
        Block(MW(-79,0,-1.944f),96,1.014f,110,slate);
        WetTag(5);MudPiece("Pontoons",1,true);
        int nx=192,nz=220;
        for(int j=0;j<=nz;j++)for(int i=0;i<=nx;i++){
            float x=gxMud+i*stepMud,z=gzMud+j*stepMud;
            float y=GradeMud(x,z);
            float mix=Clamp01(.5f+.23f*Sin(.26f*x+.18f*z)+.22f*Sin(.72f*z-x*.15f)+MudNoise(x,z));
            var h=Color.Lerp(H("805447"),H("DA9B5A"),mix);
            verts.Add(MW(x,z,y));normals.Add(P(GradeMud(x-.27f,z)-GradeMud(x+.27f,z),.54f,GradeMud(x,z-.27f)-GradeMud(x,z+.27f)).normalized);
            colors.Add(Color.Lerp(H("555056"),h,InverseLerp(-1.04f,-.18f,y)));
            if(i==0||j==0)continue;
            int c=verts.Count-1,b=c-1,d=c-nx-1,a=d-1;
            indices.Add(a);indices.Add(b);indices.Add(c);indices.Add(a);indices.Add(c);indices.Add(d);
        }
        MudPiece("Settling beds",2,true);
        foreach(int s in sides)foreach(int k in sides){
            var p=MW(-79+48*s,k*55,floorSoil);var q=MW(-79+48*s,-55*k,floorSoil);var r=MW(-79-48*s,k*55,floorSoil);
            if(k==1)Face(p,q,q-Y*.44f,p-Y*.44f,ironW);
            if(s==1)Face(p,r,r-Y*.44f,p-Y*.44f,ironW);
        }
        MudPiece("Lip",1);
    }
    void LaunchMud(bool make){
        foreach(var (p,f,title) in slipsMud){
            Vector3 side=Vector3.Cross(Y,f);
            Vector3 Ramp(float u)=>p+f*u+Y*(floorSoil-p.y)*InverseLerp(.45f,5.55f,u);
            foreach(int s in new[]{0,-1,1})routes.Add((title+" "+s,new[]{p-f*2,Ramp(.45f),Ramp(5.55f),Ramp(7)}.Select(q=>q+side*(.62f*s)).ToArray()));
            if(!make)continue;
            for(int j=0;j<2;j++){
                var l=Ramp(j==0?0:.45f);var r=Ramp(j==0?.45f:5.55f);
                var d=side*1.29f;
                Face(l-d,r-d,r+d,l+d,sootM);
                foreach(int s in sides){
                    var a=l+d*s;var b=r+d*s;
                    Beam(a-Y*.163f,b-Y*.163f,.128f,.39f,oldM);
                    Beam(a+Y*.826f,b+Y*.826f,.077f,.079f,H("E9AE50"));
                    int cnt=j==0?1:4;
                    for(int i=0;i<=cnt;i++){
                        if(i==0&&j>0)continue;
                        var pt=Vector3.Lerp(a,b,i/(float)cnt);
                        Bar(pt-Y*.11f,pt+Y*.881f,.052f,oldM,8);
                        Bar(pt+Y*.827f,pt+Y*.92f,.069f,cream,8);
                    }
                }
                WetTag(1);
                int n=j==0?2:23;
                for(int i=0;i<n;i++){
                    var a=Vector3.Lerp(l,r,i/(float)n)+Y*.023f;var b=Vector3.Lerp(l,r,(i+.968f)/n)+Y*.023f;
                    WetBoard(a-d,a+d,b+d,b-d,H("A57854"));
                }
            }
        }
        if(make)MudPiece("Slipways",1,true);
    }
    partial void MudWorks(){
        TrayMud();LaunchMud(true);RaisedMud();FarmMud();FaunaMud();
    }
    partial void MudVisit(){LaunchMud(false);ShedWalkMud();}
    partial void RaisedMud();
    partial void FarmMud();
    partial void FaunaMud();
    partial void ShedWalkMud();
 }
}
