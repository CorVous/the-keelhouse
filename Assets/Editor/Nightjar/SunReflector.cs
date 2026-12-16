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
    static readonly Vector3 sunAcross=P(.62f,0,-.784602f),sunFace=P(-.784602f,0,-.62f);
    void Heliostat(){
        var o=LCit(69,38,5.21f);var u=sunAcross;var v=sunFace;
        // Shared transverse bearing, two triangular cheeks set out either side of the fan.
        foreach(int side in sides){
            var p=o+v*side*2.358f;
            foreach(int s in sides){
                var foot=p+u*(s*2.86f)-Y*5.22f;
                Beam(foot,p,1.55f,1.49f,inkS);
                Beam(foot-u*s*.63f+Y*.41f,foot+u*s*.63f+Y*.41f,2.26f,.796f,jBrass);
                foreach(int q in sides){
                    var pin=foot+v*q*.91f+Y*.81f;
                    Drum(pin,pin+Y*.148f,.173f,.171f,gun,6);
                }
            }
            Drum(p-v*side*.54f,p+v*side*.93f,2.24f,1.92f,jBrass,40);
            Drum(p+v*side*.91f,p+v*side*1.42f,1.8f,1.77f,inkS,40);
            Drum(p+v*side*1.39f,p+v*side*1.63f,1.37f,1.03f,turmeric,36);
            for(int j=0;j<20;j++){
                var pt=p+v*side*1.405f+(u*Cos(j*PI*.1f)+Y*Sin(j*PI*.1f))*1.57f;
                Drum(pt,pt+v*side*.19f,.117f,.111f,jBrass,6);
            }
        }
        Drum(o-v*4.32f,o+v*4.32f,.97f,.97f,huskS,28);
        Drum(o-v*1.9f,o+v*1.9f,2.83f,2.83f,bronze,44);
        for(int i=0;i<74;i++){
            var a=u*Cos(2*PI*i/74)+Y*Sin(2*PI*i/74);
            Beam(o+a*2.73f,o+a*3,.35f,3.54f,inkS);
        }
        SunPart("Twin trunnions",2,true,false);
        for(int i=-3;i<=3;i++){
            float tilt=i*17.8f*Deg2Rad;
            var axis=(Y*Cos(tilt)+u*Sin(tilt)).normalized;
            var side=(u*Cos(tilt)-Y*Sin(tilt)).normalized;
            float len=39.18f-i*i*1.08f,r=3.826f-Abs(i)*.206f;
            float a0=13.9f+.36f*Abs(i);
            // Check the bronze edge as well as the glass against each neighbouring sector.
            float half=8.9f*Deg2Rad;
            float gap=(a0+len*.5f)*Sin(half)-Sqrt(Pow(len*.5f*Sin(half),2)+Pow(r*Cos(half),2))-.25f;
            if(gap<=0)throw new Exception("Mirror rim crosses sector "+i+" by "+(-gap));
            Vector3 At(float t,float across){
                float x=Cos(t)*r*across;
                float y=a0+len*(Sin(t)+1)*.5f;
                return o+axis*y+side*x+v*(.46f*(x*x/(r*r))-.008f*(y-21));
            }
            const int cells=32,bands=12;
            void Surface(int row,int jj){
                float t=Lerp(-1.562f,1.562f,row/(float)cells),b=2f*jj/bands-1;
                var p=At(t,b);sunCoord.Add(new Vector2(Vector3.Dot(p-o,side)*1.25f+i*41,Vector3.Dot(p-o,axis)*1.29f));
                verts.Add(p);colors.Add(milkS);normals.Add((v-.92f*b*Cos(t)*side/r).normalized);
            }
            for(int j=0;j<=cells;j++)for(int k=0;k<=bands;k++){
                int id=verts.Count;Surface(j,k);
                if(j==cells||k==bands)continue;
                indices.AddRange(new[]{id,id+1,id+bands+2,id,id+bands+2,id+bands+1});
            }
            SunPart("Shell mosaic "+(i+4),6,false,false);
            Drum(o+axis*1.2f,o+axis*(a0+1),.427f,.733f,inkS,12);
            for(int t=0;t<5;t++){
                var pivot=o+axis*(4.51f+2.2f*t);
                Drum(pivot,pivot+axis*.33f,.586f+t*.07f,.611f+t*.07f,jBrass,16);
            }
            foreach(int s in sides){
                for(int n=0;n<cells;n++){
                    var a=At(Lerp(-PI*.5f,PI*.5f,n/(float)cells),s);
                    var b=At(Lerp(-PI*.5f,PI*.5f,(n+1f)/cells),s);
                    Drum(a,b,.177f,.177f,jBrass,7,false);
                    Drum(a-v*.267f,b-v*.267f,.25f,.25f,inkS,7,false);
                    if(n%2==0)Drum(a-v*.54f,a+v*.28f,.144f,.141f,turmeric,7);
                    if(n%4==0){
                        var spine=At(Lerp(-PI*.5f,PI*.5f,n/(float)cells),0)-v*.78f;
                        Beam(spine,a-v*.32f,.18f,.241f,inkS);
                    }
                }
            }
            Beam(o+axis*7-v*.69f,o+axis*(len+a0)-v*.88f,.49f,.65f,inkS);
            for(int k=0;k<6;k++){
                var b=o+axis*(a0+len*k/6)-v*.75f;
                Drum(b,b+axis*.31f,.52f,.56f,jBrass,9);
            }
            SunPart("Ribs "+(i+4),2,false,false);
        }
        // The azimuth hand and copper scale are visible from the back of the bearing.
        var centre=LCit(69,38);
        for(int i=0;i<120;i++){
            float a=i*PI/60;var r=Rad(a);
            Beam(centre+Y*.036f+r*7,centre+Y*.036f+r*(i%5==0?7.65f:7.267f),i%5==0?.073f:.032f,.044f,i%5==0?inkS:jBrass);
            Beam(centre+r*6.85f+Y*.027f,centre+Rad(a+PI/60)*6.85f+Y*.027f,.086f,.061f,inkS);
        }
        foreach(int t in sides)Beam(centre-v*7.49f+Y*.052f,centre-v*6.39f+u*t*.29f+Y*.052f,.141f,.082f,clayS);
        var bench=centre-v*8.58f;
        Drum(bench,bench+Y*1.01f,.31f,.15f,inkS,12);
        Drum(bench+Y*.99f,bench+Y*1.03f,.659f,.627f,jBrass,28);
        Drum(bench+Y*1.03f,bench+Y*1.041f,.572f,.572f,inkS,28);
        for(int j=-3;j<=3;j++){
            var ptr=Rad(.955f+j*.335f);
            var start=bench+Y*1.048f-ptr*.052f;
            Beam(start,start+ptr*.485f,.017f,.012f,milkS);
            Drum(start+ptr*.432f,start+ptr*.432f+Y*.02f,.033f,.033f,jGold,8);
        }
        Beam(bench+Y*1.053f,bench+Y*1.46f,.043f,.041f,bronze);
        SunPart("Declination",2,false,false);
    }
 }
}
