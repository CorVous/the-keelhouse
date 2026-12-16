using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    // The main brine run descends east. A separate lower gutter catches fresh condensate.
    static float SaltY(float x)=>993-8*Clamp01((x-486)/31)-11*Clamp01((x-527)/39)-11*Clamp01((x-579)/39);
    static Vector3 Salt(float x,float z,float lift=0)=>P(x,SaltY(x)+lift,z);
    static float ShellHeight(float x,float z){
        float t=(x-C)/(Width(z)+15);return Spring(z)+(Height(z)+15)*Sqrt(Max(0,1-t*t));
    }
    partial void UpperYard(){
        var levels=new[]{472.19f,486,517,527,566,579,618,632};
        var path=levels.Select(x=>Salt(x,1480)).ToArray();
        path[path.Length-1]=Salt(630.6f,1480);
        routes.Add(("Salt run",path));routes.Add(("Upper works join",new[]{P(461,993,1480),path[0],path[1]}));
        foreach(int s in sides){
            for(int j=1;j<levels.Length;j++){
                float x=levels[j-1],u=levels[j];
                Vector3[] Cut(float f)=>new[]{Salt(f,1477,-1.17f),Salt(f,1483,-1.17f),Salt(f,1483),Salt(f,1477)};
                if(s==1)Join(Cut(u),Cut(x),stone,new[]{slate,bone,shell,bone});
                if(j%2==0||j==1){
                    Rail(Salt(x,1480+2.88f*s),Salt(u,1480+2.88f*s));
                    Beam(Salt(x,1480+2.75f*s,-1.21f),Salt(u,1480+2.75f*s,-1.21f),.58f,.51f,iron);
                }
                Bar(Salt(x,1480+3.28f*s,-1.02f),Salt(u,1480+3.28f*s,-1.02f),.29f,copper,10);
            }
        }
        Rail(Salt(631.76f,1477),Salt(631.76f,1483));
        FinishPart("Head sluice",1);
        // Each shelf has a different catchment. Walk between the pans at the same elevation.
        void Shelf(float x,float a,float b,float width,float left,float right,int ix){
            var basePt=Salt(x,1480);
            float h=basePt.y;
            foreach(int s in sides){
                float len=s==1?b:a;
                var c=P(x,h-.48f,1480+s*(len*.5f+3));
                Block(c,width,.96f,len,bone);
                foreach(int t in sides){
                    float xx=x+t*(width*.5f-.08f);
                    Rail(P(xx,h,1480+s*3),P(xx,h,1480+s*(3+len)));
                    Beam(P(xx,h-1,1480+s*3),P(xx,h-1,1480+s*(3+len)),.51f,.84f,slate);
                }
                Rail(P(x-width*.49f,h,1480+s*(3+len)),P(x+width*.49f,h,1480+s*(3+len)));
                routes.Add(("Salt shelf "+ix+(s<0?" south":" north"),new[]{basePt,P(x,h,1480+s*(len+1.8f))}));
                int count=ix==2&&s<0?3:ix==1&&s>0?4:2;
                foreach(int dir in sides){
                    float reach=dir==1?right:left;
                    for(int i=0;i<count;i++){
                        float start=1480+s*(4+i*(len-2)/count),end=start+s*((len-2)/count-.56f);
                        float dz=Abs(start-end),q=(start+end)*.5f,w=reach*R(.6f,1);
                        var m=P(x+dir*(w+width)*.5f,h-1.06f,q);
                        Block(m-Y*.34f,w,.72f,dz,slate);
                        var pan=ix==0?H("74B7AE"):ix==1?(i%2==0?H("CF9083"):H("EFBA9D")):H("F5D7BE");
                        Block(m+Y*.13f,w-.17f,.17f,dz-.18f,pan);
                        foreach(int e in sides){
                            Block(m+Z*e*dz*.5f,w,.94f,.36f,shell);
                            Block(m+X*e*w*.5f,.32f,.94f,dz,shell);
                        }
                        for(int k=0;k<1+ix*4;k++){
                            var foot=m+P(R(-.36f,.36f)*w,.17f,R(-.39f,.39f)*dz);
                            float size=R(.34f,1.25f);
                            Drum(foot,foot+Y*size*.57f,size*.93f,size*.21f,ix==0?bone:salt,6);
                        }
                        var p=P(x+dir*width*.5f,h-1.3f,q);var eave=p+X*dir*(w-.27f);
                        Beam(p,eave,.81f,.76f,slate);Beam(p-Y*4.5f,eave,.58f,.62f,ox);
                        var f=P(p.x,ShellHeight(p.x,p.z)-2,p.z);
                        Drum(f,p,1.21f,.51f,stone,9);
                        Beam(p-X*dir*width*.5f-Y*3.51f,p,.44f,.58f,iron);
                        Bar(p+Y*.91f-X*dir*.21f,p+Y*.91f+X*dir*.87f,.111f,copper,10);
                    }
                    Bar(P(x+dir*(width*.5f-.24f),h-.42f,1480+s*3),P(x+dir*(width*.5f-.24f),h-.42f,1480+s*(len+2)),.18f,bronze,8);
                }
            }
            var stem=basePt-Y*1.53f;
            Drum(P(x,ShellHeight(x,1480)-2,1480),stem,2.89f,1.38f,slate,16);
            Block(stem,8.98f,.94f,6.56f,stone);
            foreach(int s in sides)Beam(stem-Y*9,Salt(x+10*s,1480,-1.79f),1.03f,.91f,ox);
        }
        Shelf(522,27,49,5.6f,16,22,0);
        Shelf(572,51,26,6,22,19,1);
        Shelf(625,21,32,7.2f,14,8,2);
        FinishPart("Stepped evaporation pans",1);
        // Load paths from the screen's catenary edges to the footings on the vault.
        void Catch(float x,float z,float dx,float dz,float high,float low,float bow,Color cloth){
            var u=P(x,SaltY(x),z);var v=u+P(dx,0,dz);var side=Vector3.Cross(Y,v-u).normalized;
            foreach(var p in new[]{u,v}){
                float h=p==u?high:low;
                var foot=P(p.x,ShellHeight(p.x,p.z)-2,p.z);
                Drum(foot,p+Y*h,1.16f,.34f,ox,10);
                Drum(p+Y*(h-1.1f),p+Y*(h-.63f),.54f,.56f,gilt,10);
                var anchor=foot+side*5;
                Beam(foot+Y*6.4f,anchor,.83f,.63f,slate);
                Bar(p+Y*(h-.54f),anchor,.094f,gun);
            }
            Vector3 Cloth(float t,float f){
                float sag=4*t*(1-t);var a=Vector3.Lerp(u,v,t);
                return a+Y*(Lerp(2.47f,Lerp(high-.48f,low-.48f,t),f)-sag*Lerp(.68f,4.1f,f))
                    +side*(sag*bow*Sin(f*PI)+.22f*Sin(11*t*PI)*sag*f);
            }
            for(int i=0;i<26;i++){
                float a=i/26f,b=(i+1)/26f;
                for(int j=0;j<9;j++){
                    float c=j/9f,d=(j+1)/9f;
                    Face(Cloth(a,c),Cloth(b,c),Cloth(b,d),Cloth(a,d),j==1||j==8?Shade(cloth,.78f):Shade(cloth,1+.062f*Sin(i*.88f)));
                }
                Bar(Cloth(a,1),Cloth(b,1),.093f,rope,6);
                Beam(Cloth(a,0),Cloth(b,0),.43f,.27f,glaze);
                if(i%6==0)for(int j=0;j<9;j++)Bar(Cloth(a,j/9f),Cloth(a,(j+1)/9f),.028f,rope,5);
            }
            var tap=Cloth(.5f,0);
            var fall=P(tap.x,u.y-2.2f,tap.z);
            Bar(tap,fall,.17f,glaze);
            Bar(fall,P(x,u.y-2.2f,z),.17f,glaze);
            Bar(P(x,u.y-2.2f,z),P(x,u.y-2.2f,1480),.17f,glaze);
        }
        Catch(516,1486,-2,37,32,25,-3.1f,cream);
        Catch(529,1452,-1,21,17,23,1.7f,wax);
        Catch(566,1429,-3,39,27,35,2.96f,cream);
        Catch(579,1486,0,22,19,24,-2.36f,rose);
        Catch(619,1486,2,28,19,31,-3.3f,salt);
        FinishPart("Mist sails and downpipes",0);
        // Sun compass and its shade. The needle is a physical edge above a ceramic dial.
        var footP=Salt(625,1493);
        Drum(footP,footP+Y*.86f,.91f,.68f,stone,20);
        Drum(footP+Y*.86f,footP+Y*.93f,1.05f,1.02f,bronze,36);
        PlaceTile(2,footP+.951f*Y,2.16f,Quaternion.AngleAxis(90,Z));
        Beam(footP+Y*1.1f,footP+Y*1.61f+Z*.29f,.037f,.039f,bronze);
        foreach(int dir in sides){
            var p=footP+X*dir*1.78f+Z*1.77f;
            Block(p+Y*.49f,.6f,.13f,2.2f,plank);
            foreach(int s in sides)Block(p+Y*.23f+s*Z*.77f,.52f,.51f,.096f,wood);
        }
        routes.Add(("Sun station",new[]{Salt(625,1480),Salt(625,1490.98f),Salt(623.46f,1491.64f)}));
        // Stand well clear of the compass housing on the main run.
        int r=routes.FindIndex(t=>t.Item1=="Salt shelf 2 north");
        var end=routes[r].Item2.Last();
        routes[r]=("Salt shelf 2 north",new[]{Salt(625,1480),Salt(627.61f,1485),Salt(627.61f,1498),end});
        FinishPart("Noon instrument and benches",2);
        Loop("Sail lacing","Cable strain",Salt(522,1502,8),3,41,.29f,1.51f);
        Loop("Salt fall","Runoff",Salt(573,1471),1,23,.23f,1.16f);
    }
    partial void HighShots(Action<string,Vector3,Vector3,float> shot){
        shot("10 Crown",Salt(474,1480,1.63f),Salt(570,1480,13),73);
        shot("11 Spill",Salt(522,1491,1.66f),Salt(510,1515,9),73);
        shot("12 Harvest",Salt(572,1467,1.61f),Salt(584,1440,1),72);
        shot("13 Noon",Salt(625,1491.65f,1.63f),Salt(625,1493,.92f),74);
        shot("14 High",P(673,1055,1546),P(550,976,1480),69);
    }
 }
}
