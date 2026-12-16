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
    void HeadRelief(){
        // Stiffening collars, breathing slots and inspection ribs on each of the eleven pipes.
        for(int j=0;j<11;j++){
            int row=j%2;
            float z=990+151*j, x=C-Width(z)+114+row*164;
            float top=new[]{889,1025,1220,1150,1335,1428,1265,1185,1060,982,794}[j];
            float radius=79+row*8;
            Vector3 At(float a,float y,float r)=>P(x+Cos(a)*r,y,z+Sin(a)*r);
            for(int n=0;n<32;n++){
                float a=n*PI/16,b=(n+1)*PI/16;
                foreach(float y in new[]{.35f*top,.66f*top,top-54}){
                    float r=y>top-90?1.09f*radius:radius+6;
                    Beam(At(a,y-2,r),At(b,y-2,r),3,3.44f,deep);
                    Beam(At(a,y+13,r),At(b,y+13,r),2.2f,2,ochre);
                }
                Beam(At(a,top-78,radius*.989f),At(a,top-18,radius*1.174f),3.27f,5,slate);
                if(n%2==0){
                    var t=At(a,top-5,radius*1.17f);
                    Drum(t-Y*7,t+Y*4,3.2f,2.34f,ochre,7);
                    Beam(At(a,183,radius),At(a,top-157,radius),3.7f,3.4f,stone);
                }
            }
        }
        HousePart("Pipe shoes");
        // Set the arcade above the inhabited corbels, with open spandrels below the spring line.
        foreach(int side in sides){
            for(int i=0;i<60;i++){
                float z=-1790+i*65;
                float spring=Spring(z);
                if(spring<205||side<0&&z>940)continue;
                float span=Min(55,(spring-159)*.65f);
                Vector3 Arc(float t,float rise,float dx){
                    float w=z+32.5f-32.5f*Cos(t);
                    return P(C+side*(Width(w)-88+dx),165+span*Sin(t)+rise,w);
                }
                var end=Arc(0,0,0);
                Beam(end-Y*21,end+Y*6,14,18,stone);
                Beam(end+X*side*34+Y*25,end-Y*16,12,14,copper);
                for(int h=0;h<12;h++){
                    float a=h*PI/12,b=(h+1)*PI/12;
                    var p=Arc(a,0,0);var q=Arc(b,0,0);
                    Beam(p,q,14,8,h==5||h==6?copper:shell);
                    Beam(Arc(a,-3,-7),Arc(b,-3,-7),2.1f,2.5f,ochre);
                    if(h%3==1)Beam(p,p+X*side*38+Y*7,5,6,slate);
                }
                var crown=Arc(PI*.5f,0,0);
                Beam(crown,crown+X*side*34+Y*19,11,12,slate);
            }
            HousePart(side==1?"Morning arcade":"Evening arcade");
        }
    }
    void MarketRetest(){
        var r=GillWalk(-558,0);
        routes.Add(("Along the open palms",new[]{GM(-43,17.91f),GM(-43,25,.6f),GM(-46,34,1.5f),GM(-57,52,4),GM(-77,90,8),GM(-96,121,10),GM(-119,146,11),GM(-151,159,14),GM(-190,159,17),GM(-231,154,19),GM(-266,144,20.81f),GM(-311,127,22.588f),r+X*6,r+X*1.88f}));
        routes.Add(("Through the toe",new[]{GM(-43,-1.22f),GM(-46.61f,-1.25f),GM(-51,0),GM(-107.51f,0),GM(-108,-3),GM(-112,-3),GM(-112,6.8f),GM(-109,6.8f)}));
        var lo=new SortedSet<int>();for(int z=-1956;z<400;z+=6)lo.Add(z);
        foreach(int z in new[]{-1956,-1670,-558,110,379,400})foreach(int d in new[]{-5,0,5})if(z+d>=-1956&&z+d<=400)lo.Add(z+d);
        for(int l=0;l<=1;l++)routes.Add(("Port gallery "+l,lo.Select(z=>GillWalk(z,l)).ToArray()));
    }
 }
}
