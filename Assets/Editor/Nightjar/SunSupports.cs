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
    void SunTrestles(Vector3[] walk){
        var pale=H("CFAE78");var shade=H("665143");
        // Vaulted retaining galleries are open on the seaward side.
        for(int row=0;row<3;row++){
            float x=row==0?0:row==1?13:23;
            float y=-StepSun*row;
            var p=LCit(x,0,y);
            float w=row==0?16:10;
            Block(p-Y*4.26f,w,7.19f,63.9f,pale);
            for(int side=0;side<2;side++){
                var a=p+X*(side-.5f)*w;
                Beam(a-Z*32-Y*2.1f,a+Z*32-Y*2.1f,.57f,.49f,limewash);
                Beam(a-Z*32-Y*.78f,a+Z*32-Y*.78f,.85f,.45f,clayS);
            }
            foreach(int s in sides)Block(p+Z*32*s-Y*6.43f,w+.42f,11.72f,1.03f,pale);
        }
        SunPart("Retaining courses",0,false,false);
        void Arch(Vector3 a,Vector3 b,float depth,float h){
            float r=(b-a).magnitude*.5f;var mid=(a+b)*.5f;
            var u=(b-a).normalized;var v=Vector3.Cross(Y,u);
            Vector3[] Profile(float t){
                float angle=t*PI;
                var pt=mid+u*(r*Cos(angle))+Y*(h*Sin(angle)-h-.41f);
                var top=mid+u*(r*Cos(angle));
                return new[]{pt-v*depth,pt+v*depth,top+v*depth,top-v*depth};
            }
            for(int n=0;n<14;n++)Join(Profile(n/14f),Profile((n+1)/14f),n%2==0?pale:limewash);
        }
        for(int k=0;k<=8;k++){
            int z=k*8-32;
            foreach(float x in new[]{-6f,6f,16,26}){
                var top=LCit(x,z,x<10?-6:x<20?-10:-14);
                var foot=top;foot.y=-12;
                Block((top+foot)*.5f,2.15f,top.y-foot.y,2.15f,shade);
                foreach(float h in new[]{-56,-36,-21})Block(LCit(x,z,h),2.64f,.88f,2.64f,pale);
                if(k<8)Arch(top,top+Z*8,1.4f,4);
                if(x==26||k==0||k==8){
                    Beam(top-Y*19,top-X*8-Y*31,1.3f,1.28f,shade);
                    Beam(top-Y*31,top-X*8-Y*19,1.3f,1.28f,shade);
                }
            }
        }
        var pylon=LCit(69,38);
        Drum(pylon-Y*82,pylon-Y*2,15.5f,10.98f,pale,24);
        for(int i=0;i<8;i++){
            float d=i*9+2;
            Drum(pylon-Y*(d+1),pylon-Y*d,11.57f+d*.056f,11.57f+d*.056f,i==0?clayS:pale,24);
        }
        Drum(pylon-Y*3,pylon-Y*.63f,11.12f,14.96f,pale,24);
        for(int j=0;j<3;j++){
            float x=29+j*20;
            var p=LCit(x,4);
            Drum(p-Y*83,p-Y*.88f,3.34f,1.36f,shade,12);
            if(j<2)Arch(p-Y*.66f,p-Y*.66f+X*20,1.98f,7.5f);
        }
        Arch(LCit(69,4,-.66f),LCit(69,27,-.66f),2,8);
        SunPart("Arcades",0,false,false);
        for(int j=2;j<walk.Length-1;j++){
            var p=walk[j];
            var b=p-Y*1.04f;
            var delta=walk[j+1]-p;
            var r=Vector3.Cross(Y,delta).normalized;
            foreach(int s in sides){
                var u=b+r*1.54f*s;
                Beam(u,u+delta,.48f,.53f,inkS);
                Beam(u-Y*2.45f,u+delta-Y*2.45f,.28f,.31f,jBrass);
                int count=Max(2,CeilToInt(delta.magnitude/4));
                for(int k=0;k<count;k++){
                    var w=u+delta*(k/(float)count);
                    Beam(w,w-Y*2.45f,.129f,.13f,inkS);
                    Beam(w+(k%2==0?Vector3.zero:-Y*2.45f),w+delta/count-(k%2==0?Y*2.45f:Vector3.zero),.135f,.132f,jBrass);
                }
            }
            Beam(b-r*2,b+r*2,.53f,.49f,jDark);
            if(j==2||j==3){
                var foot=LCit(j==2?-7.5f:5.98f,-28.6f,0);
                Beam(foot,b,1.17f,1.14f,inkS);
                for(int i=1;i<7;i++)Drum(Vector3.Lerp(foot,b,i/7f),Vector3.Lerp(foot,b,i/7f)+Y*.73f,.995f,.958f,jBrass,8);
            }else if(j%2==0&&j<17){
                var toe=b;toe.y=-10;
                Drum(toe,b,2.24f,1.04f,inkS,10);
                Drum(b-Y*4,b-Y*3,1.89f,1.51f,jBrass,12);
                foreach(int s in sides)Beam(b-Y*9,b+delta.normalized*4*s,.94f,.91f,jBrass);
            }
        }
        SunPart("Iron pier",2,false,false);
        // A covered grafting bench below the north lip, reached from the lowest terrace.
        StageM(LCit(13.9f,35,-8.5f),24,6.26f,new[]{(2,9.1f,3.18f)},H("AB865D"));
        SunPart("Stone bench floor",3,true,false);
        routes.Add(("Last graft",new[]{LCit(25.8f,26,-8.5f),LCit(24.02f,29,-8.5f),LCit(24.02f,33,-8.5f),LCit(23,35,-8.5f),LCit(3,35,-8.5f)}));
        for(int i=0;i<5;i++){
            var p=LCit(2.43f+i*5.56f,37.81f,-8.5f);
            Beam(p-Y*.97f,p+Y*3.68f,.39f,.402f,inkS);
            Beam(p+Y*3.36f,p+Y*3.36f-Z*6.4f,.31f,.344f,caneS);
            Beam(p-Y*1.01f,p-Z*6-Y*7,.66f,.65f,jBrass);
        }
        for(int j=0;j<27;j++){
            var p=LCit(13.7f,32.41f+j*.211f,-4.86f);
            Beam(p-X*12,p+X*12,.134f,.17f,caneS);
        }
        SunPart("Low arbour",1,false,false);
    }
 }
}
