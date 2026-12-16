using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    static readonly Color[] shards={H("D57287"),H("39B7A4"),H("A580C5"),H("6EB6C3"),H("ABCD70"),H("E89944"),H("86CCAE")};
    void Creel(Vector3 p,float r,float h,bool close,int seed){
        int n=close?40:26,rows=close?14:14;
        var weave=new[]{grassGold,strawWr,reedDark,wood,H("A97A3F")};
        Drum(p,p+Y*h*.95f,r*.682f,r*.938f,reedDark,n,false);
        Bar(p,p+Y*.038f,r*.73f,wood,n);
        Vector3 Side(int j,float t,float outwards)=>p+Y*h*t+Rad(j*2*PI/n)*r*(.718f+.262f*t+outwards);
        for(int j=0;j<n;j++){
            Beam(Side(j,0,0),Side(j,1,0),r*.024f,r*.027f,j%3==0?strawWr:grassGold);
            for(int k=0;k<rows;k++){
                float t=(k+.53f)/rows;
                float step=(k+j)%2==0?.046f:-.026f;
                var a=Side(j,t,step);var b=Side(j+1,t,-step+.02f);
                Beam(a,b,r*.031f,h/(rows*1.13f),weave[(k+seed)%4==2?1:0]);
            }
            foreach(float t in new[]{.056f,1f})Bar(Side(j,t,.004f),Side(j+1,t,.004f),r*.054f,grassGold,6);
        }
        if(close)foreach(int s in sides){
            Vector3 LoopPt(float u)=>p+X*s*r*(.99f+.126f*Sin(PI*u))+Y*(h+.37f*r*Sin(PI*u))+Z*r*.39f*(2*u-1);
            for(int i=0;i<12;i++)Bar(LoopPt(i/12f),LoopPt((i+1)/12f),.049f*r,strawWr,7);
        }
    }
    void Pebble(Vector3 c,float r,int id){
        var q=Quaternion.Euler(RollWr(-31,31),RollWr(0,180),RollWr(-34,47));
        var colour=shards[id%shards.Length];
        int n=5+id%3;
        var mid=new Vector3[n];var lower=new Vector3[n];var upper=new Vector3[n];
        for(int i=0;i<n;i++){
            var d=Rad(2*PI*i/n)*RollWr(.76f,1.22f);d.z*=.71f;
            mid[i]=c+q*d*r;
            lower[i]=c+q*(d*.74f-Y*.37f)*r;
            upper[i]=c+q*(d*.69f+Y*.33f)*r;
        }
        Join(lower,mid,Shade(colour,.78f));Join(mid,upper,colour);Cap(upper,Color.Lerp(colour,cream,.16f),true);Cap(lower,colour,false);
    }
    void Twist(Vector3 start,Vector3 end,float r,int seed){
        var f=(end-start).normalized;
        var side=Vector3.Cross(Y,f).normalized;
        var up=Vector3.Cross(f,side);
        Bar(start,end,r*.89f,reedDark,8);
        for(int i=0;i<6;i++){
            Vector3 Strand(float t){
                float angle=PI*(2*t+i/3f);
                return Vector3.Lerp(start,end,t)+(side*Cos(angle)+up*Sin(angle))*.82f*r;
            }
            for(int j=0;j<9;j++)Beam(Strand(j/9f),Strand((j+1)/9f),.37f*r,.48f*r,(i+seed)%3==1?strawWr:grassGold);
        }
        foreach(float t in new[]{.19f,.78f}){
            var p=Vector3.Lerp(start,end,t);
            Bar(p-f*.055f,p+f*.055f,r*1.16f,marine,11);
        }
    }
    void WrackYard(){
        WorkTable(Wr(99,-3.3f),2.09f,3.34f,.92f,plank);
        WorkTable(Wr(81,-15),3.62f,11,.89f,wood);
        WorkTable(Wr(92,-15.33f),2.64f,6.1f,.94f,plank);
        WorkTable(Wr(109,-19),4.01f,1.49f,.48f,wood);
        for(int j=0;j<3;j++)WorkTable(Wr(85,-12-j*3),.76f,.79f,.58f,plank);
        foreach(int s in sides){
            var a=Wr(94,16+s*1.2f);
            WorkTable(a,4,.8f,.53f,plank);
        }
        WrackPart("Sorting tables",0);
        var sample=Wr(99,-3.31f,-4.079f);
        Creel(sample,.491f,.278f,true,3);
        for(int i=0;i<5;i++)Creel(Wr(97.2f,-12-i*2),.68f,1.31f,false,i);
        for(int i=0;i<3;i++)Creel(Wr(92,-17+i*1.65f,-4.056f),.67f,.65f,false,i);
        WrackPart("Wicker",4,false);
        for(int i=0;i<5;i++)Bar(Wr(97.2f,-12-i*2),Wr(97.2f,-12-i*2,-3.79f),.576f,reedDark,12);
        WrackPart("Basket liners",4);
        for(int i=0;i<9;i++)Pebble(Wr(108.79f+RollWr(-1.1f,1.11f),-19+RollWr(-.43f,.46f),-4.464f),RollWr(.079f,.17f),i);
        for(int i=0;i<69;i++){
            float t=Sqrt((i+.62f)/69);
            var a=sample+Rad(2.4f*i)*.392f*t+Y*(.32f-.13f*t*t+RollWr(-.02f,.027f));
            Pebble(a,RollWr(.049f,.113f),i+3);
        }
        for(int i=0;i<16;i++)Pebble(Wr(99+RollWr(-.67f,.66f),-2.21f+RollWr(-.21f,.21f),-4.046f),RollWr(.04f,.094f),i);
        for(int j=0;j<3;j++)for(int i=0;i<27;i++){
            var p=Wr(92,-17+j*1.65f,-3.39f)+Rad(i*2.4f)*.522f*Sqrt(i/27f);
            Pebble(p+Y*RollWr(0,.102f),RollWr(.088f,.176f),j*2);
        }
        WrackPart("Sea glass",3,false);
        for(int i=0;i<5;i++){
            var p=Wr(97.2f,-12-i*2,-3.81f);
            for(int k=0;k<21;k++){
                var d=Rad(i+k*2.4f);
                Frond(p+d*.17f,p+d*.92f-Y*RollWr(.17f,.93f),d*.27f+Y*RollWr(.38f,.821f),RollWr(.076f,.18f),i+k);
            }
            for(int k=0;k<4;k++){
                var a=Wr(80+.627f*k,-19.98f+1.95f*i,-3.89f);
                Twist(a,a+Z*1.82f,.205f,k+i);
            }
        }
        WrackPart("Green and dried",4,false);
        foreach(int s in sides){
            float z=47+s*3.86f;
            foreach(int x in new[]{90,99,108,117,126}){
                var a=Wr(x,z,6);Beam(a,a+Y*5,.22f,.22f,marine);
                Beam(a+Y*4.88f,a+Y*4.88f-Z*s*1.26f,.21f,.29f,bronze);
            }
            foreach(float y in new[]{6.95f,8.69f,10.63f})
                Bar(Wr(90,z,y),Wr(126,z,y),.093f,wood,8);
            for(int i=0;i<35;i++){
                if(i%7==0||i==17)continue;
                var p=Wr(91+i,z,10.66f);float len=RollWr(1.45f,3.74f);
                for(int k=0;k<6;k++){
                    var leaf=p+X*(k-3)*.142f;
                    Frond(leaf,leaf-Y*(len+RollWr(-.28f,.23f))+Z*s*.61f,Z*s*.36f,.122f,k+i);
                }
                Bar(p-X*.48f,p+X*.48f,.114f,grassGold,9);
            }
        }
        WrackPart("Drying lines",4,false);
        var seat=Wr(109,-22);
        WorkTable(seat,3.05f,.63f,.49f,plank);
        Block(seat-Z*.25f+Y*.67f,3.05f,.461f,.14f,wood);
        WrackPart("Low bench",0);
        routes.Add(("Glass close up",new[]{Wr(100,1),Wr(99,-1.1f),Wr(100.88f,-1.46f),Wr(101,-4.81f)}));
        routes.Add(("Along the baskets",new[]{Wr(98,-7),Wr(99,-12),Wr(99,-20),Wr(96,-21.4f)}));
        routes.Add(("Binding table",new[]{Wr(88,-8),Wr(84,-8),Wr(83.64f,-15),Wr(83.59f,-21),Wr(88,-21)}));
        routes.Add(("Child height sill",new[]{Wr(106,-23),Wr(106,-20.53f),Wr(109,-20.53f)}));
    }
 }
}
