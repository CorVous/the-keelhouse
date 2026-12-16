using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    void Lash(Vector3 p){
        for(int i=0;i<5;i++)RingAt(p+Y*(i-.23f)*.041f,.176f,.041f,rope,14);
        for(int i=0;i<3;i++)Beam(p-X*.133f-Y*.042f+Z*(.112f+i*.016f),p+X*.136f+Y*.206f+Z*.136f,.028f,.028f,strawWr);
    }
    void FloatNet(Vector3 p,float radius){
        Vector3 Pt(float a,float u)=>p+radius*(Y*Sin(u)+Rad(a)*Cos(u));
        for(int j=-6;j<6;j++)Drum(p+Y*radius*Sin(j*PI/12),p+Y*radius*Sin((j+1)*PI/12),radius*Cos(j*PI/12),radius*Cos((j+1)*PI/12),H("E08731"),24,false);
        Bar(p+Y*radius*.93f,p+Y*radius*1.161f,.24f*radius,bronze,12);
        for(int j=0;j<8;j++)foreach(int s in sides)for(int i=-6;i<6;i++){
            Vector3 Knot(int k)=>Pt(j*PI/4+s*.19635f*k,k*PI/12);
            Bar(Knot(i),Knot(i+1),.039f*radius,rope,5);
        }
        for(int i=-4;i<=4;i+=2)RingAt(p+Y*radius*Sin(i*PI/12),radius*Cos(i*PI/12),.027f*radius,reedDark,22);
    }
    void Smock(Vector3 peg,float scale){
        // Crown, loose lower hem, face opening and two tied tails.
        Vector3 Cloth(float t,float u){
            float a=Lerp(.55f,2*PI-.55f,u);
            float r=(.034f+.204f*Sin(t*1.46f)+.092f*Sin(PI*t))*(1+.11f*Sin(7*a+t*4));
            return peg+scale*P(r*Cos(a),-t*(.677f+.044f*Cos(5*a)),r*.94f*Sin(a));
        }
        for(int j=0;j<9;j++)for(int k=0;k<27;k++){
            float t=j/9f,u=k/27f;
            Face(Cloth(t,u),Cloth(t,(k+1)/27f),Cloth((j+1)/9f,(k+1)/27f),Cloth((j+1)/9f,u),j==8?pearl:cream);
        }
        foreach(int s in sides){
            var a=Cloth(.86f,s>0?1:0);
            for(int i=0;i<7;i++){
                var b=a-Y*.079f+Z*(.044f*Sin(i*1.12f)*s)+X*(.019f*Cos(i*.93f));
                Beam(a,b,.044f,.013f,cream);a=b;
            }
        }
    }
    void DeckStrips(Vector3 p,float width,float depth,int strips){
        float dz=depth/strips;
        for(int i=0;i<strips;i++){
            float z=-depth/2+dz*(i+.5f);
            for(int k=0;k<4;k++){
                float x=width*((k+.5f)/4-.5f);
                var a=p+P(x,.004f,z);
                Block(a,width*.25f-.019f,Flake(.013f,.031f),dz-.012f,Color.Lerp(wood,strawWr,Flake(.13f,.46f)));
                if(k==0||k==3){
                    var b=a+X*(width*.125f-.18f)*(k==0?-1:1);
                    Bar(b,b+Y*.017f,.016f,iron,5);
                }
            }
        }
    }
    void Divers(){
        const float x0=-6.41f,x1=1.26f;
        foreach(float x in new[]{x0,x1}){
            foreach(float z in new[]{-1.84f,1.77f,5.69f}){
                var p=FP(x,z);
                Bar(p-Y*.67f,p+Y*4.36f,.149f,wood,9);
                Bar(p+Y*.136f,p+Y*.29f,.193f,gun,12);
                Beam(p+Y*2.73f,p+Y*4.04f+(x==x0?X:-X)*1.41f,.15f,.19f,wood);
                foreach(int s in sides){
                    if(z<0&&s<0||z>5&&s>0)continue;
                    Beam(p+Y*2.91f,p+Y*4.11f+Z*.83f*s,.179f,.163f,wood);
                }
            }
            Beam(FP(x,-2.25f,4.04f),FP(x,6.13f,4.04f),.289f,.243f,wood);
        }
        for(int j=0;j<19;j++){
            float z=-1.91f+j*.415f;
            var p=FP(x0,z);
            Beam(p,p+Y*4.11f,.113f,.379f,j%3==1?plank:wood);
        }
        for(int j=0;j<8;j++){
            var p=FP(x0+.24f+j*.438f,5.73f);
            Beam(p,p+Y*4.11f,.425f,.09f,j%3==1?plank:wood);
        }
        foreach(float z in new[]{-1.84f,.06f,1.77f,5.69f}){
            Beam(FP(-6.79f,z,4.17f),FP(1.77f,z,4.17f),.219f,.238f,wood);
            Beam(FP(-2.68f,z,4.11f),FP(-2.68f,z,5.79f),.161f,.19f,plank);
            foreach(int s in sides)Beam(FP(-2.68f,z,5.76f),FP(-2.68f+s*4.67f,z,3.94f),.225f,.21f,wood);
        }
        Beam(FP(-2.68f,-2.69f,5.78f),FP(-2.68f,6.26f,5.78f),.276f,.292f,gun);
        WorkTable(FP(-5.84f,2.21f),.937f,4.95f,.942f,wood);
        WorkTable(FP(-3.93f,5.29f),3.29f,.781f,.53f,plank);
        WorkTable(FP(3.69f,5.61f),3.65f,.97f,.94f,plank);
        // Keep the south aisle and the walk round the stove clear.
        foreach(var p in new[]{FP(-4.72f,-.92f),FP(-4.52f,1.1f),FP(-3.21f,2.28f),FP(-1.69f,2.13f),FP(-.668f,-1.38f)}){
            float h=Flake(.39f,.57f);
            Drum(p,p+Y*h,.342f,.285f,wood,11);
            Bar(p+Y*h,p+Y*(h+.047f),.284f,strawWr,13);
            RingAt(p+Y*(h+.049f),.215f,.01f,umber,14);
            RingAt(p+Y*(h+.049f),.169f,.008f,reedDark,14);
        }
        ReefPart("Lash house",0,true);
        for(int i=0;i<24;i++){
            float z=-2.47f+i*.371f;
            foreach(int s in sides){
                var a=FP(-2.68f,z,5.91f);
                var b=FP(-2.68f+s*Flake(4.42f,4.71f),z,4.11f);
                if(Abs(z)<.64f)a=Vector3.Lerp(a,b,.172f);
                Beam(a,b,.382f,.105f,i%4==0?wood:plank);
            }
        }
        foreach(float x in new[]{x0,x1})foreach(float z in new[]{-1.84f,1.77f,5.69f}){
            Lash(FP(x,z,3.71f));Lash(FP(x,z,.32f));
        }
        foreach(float x in new[]{-6.11f,-4.26f,-1.14f,1.14f})Bar(FP(x,-2.76f,4.27f),FP(x,6.42f,4.27f),.052f,bronze,8);
        // Split floor strips lift out with the four raft sections.
        DeckStrips(FP(0,0),18,14,46);
        foreach(float x in new[]{-6.22f,1.11f}){
            foreach(float z in new[]{-1.84f,1.77f}){
                var leg=FP(x,z);
                Beam(leg+X*(x<0?.53f:-.53f),leg+Y*2.96f,.146f,.139f,plank);
            }
        }
        ReefPart("Roof boards",0);
        Bar(FP(-5.89f,-1.74f,2.81f),FP(-.39f,-1.74f,2.81f),.024f,rope,7);
        Bar(FP(-6.41f,-1.74f,2.81f),FP(-5.88f,-1.74f,2.81f),.039f,bronze,7);
        Bar(FP(-.39f,-1.74f,2.81f),FP(-.39f,-1.74f,4.18f),.024f,rope,7);
        foreach(float x in new[]{-5.36f,-4.44f}){
            var p=FP(x,-1.74f,2.81f);
            Smock(p,x< -5?1.16f:.97f);
            Block(p,.071f,.16f,.044f,copper);
        }
        Smock(FP(-6.11f,2.76f,2.84f),1.29f);
        Line(FP(-6.36f,2.76f,2.84f),FP(-6.11f,2.76f,2.84f),0,.029f,wood);
        ReefPart("Diving hoods",4);
        foreach(var pos in new[]{FP(-.06f,-1.83f,2.25f),FP(-5.73f,1.24f,1.27f),FP(2.46f,5.58f,1.26f)}){
            FloatNet(pos,.312f);
            if(pos.y>5)Bar(pos+Y*.3f,pos+Y*1.84f,.027f,rope,8);
        }
        foreach(float x in new[]{-3.62f,-2.84f}){
            var p=FP(x,-1.76f,2.17f);
            for(int i=0;i<26;i++){
                Vector3 Pt(int j)=>p+X*.224f*Cos(j*PI/13)+Y*.164f*Sin(j*PI/13);
                Bar(Pt(i),Pt(i+1),.027f,brass,8);
                Face(p,Pt(i),Pt(i+1),p,H("496572"));
            }
            foreach(int s in sides)Line(p+X*s*.206f,p+Y*.682f,.042f,.021f,reedDark);
        }
        ReefPart("Masks and glass",3);
        foreach(var p in new[]{FP(-5.69f,.39f,.95f),FP(-5.68f,2.01f,.95f),FP(-3.51f,5.22f,.54f)}){
            Drum(p,p+Y*.165f,.082f,.111f,cream,18,false);
            Bar(p+Y*.13f,p+Y*.134f,.104f,umber,16);
            RingAt(p+Y*.164f,.111f,.012f,indigo,18);
            Eyelet(p+Z*.124f+Y*.079f,.059f,.014f,.022f,shell,14);
        }
        for(int j=0;j<8;j++){
            var p=FP(-5.91f,3.74f,.97f+.041f*j);
            RingAt(p,.298f,.043f,rope,26);
        }
        for(int j=0;j<4;j++){
            var p=FP(3.3f+.63f*j,5.71f,.994f);
            Bar(p,p+Y*.042f,.234f,reedDark,14);
            for(int k=0;k<6;k++)RingAt(p+Y*(.031f*k),.213f+.011f*k,.032f,strawWr,16);
            ShellCluster(p+Y*.153f,12,.169f);
        }
        // One striped drying towel, laid over the side board.
        Vector3 Fold(int i,int j){
            float x=i<6?-6.05f+i*.141f:-5.344f+.024f*Sin(j*1.94f);
            float h=i<=5?.969f:.969f-.091f*(i-5)+.032f*Cos(j*1.47f);
            return FP(x,1.012f+j*.053f,h+.011f*Sin(j*2.48f));
        }
        for(int i=0;i<13;i++)for(int j=0;j<12;j++)
            Face(Fold(i,j),Fold(i,j+1),Fold(i+1,j+1),Fold(i+1,j),i==10||i==12?indigo:cream);
        ReefPart("Divers kit",4);
        routes.Add(("Between stools",new[]{FP(2,-3.5f),FP(-2.84f,-2.37f),FP(-4.24f,-2.37f),FP(-5.36f,-2.12f)}));
        routes.Add(("Line of hoods",new[]{FP(4,-3.5f),FP(3,-.49f),FP(.61f,.63f),FP(-.81f,.56f)}));
        routes.Add(("Back of the shelter",new[]{FP(4,3),FP(0,3.62f),FP(-4.6f,3.62f),FP(-4.71f,2.14f)}));
        routes.Add(("Off watch",new[]{FP(5,-3),FP(5,4),FP(6.92f,5.71f),FP(7.31f,-4)}));
    }
 }
}
