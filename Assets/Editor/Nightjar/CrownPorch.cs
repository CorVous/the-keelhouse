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
    void CrownPorch(){
        var p=TableOrigin;
        Vector3 V(float x,float y,float z)=>p+P(x,y,z);
        var jade=H("155550");var goldMetal=H("CA8642");var clayRed=H("BD4D2E");
        // A single folded roof carried by four branching columns. The open centre lights the model.
        Vector3 Rim(int k,float u,float dy=0){
            float a=k*PI/20,fold=(k%2==0?.235f:0)*(.4f+.6f*u);
            return V(Cos(a)*Lerp(1.8f,6.81f,u),Lerp(5.16f,3.54f,u)+fold+dy,Sin(a)*Lerp(3,5.29f,u));
        }
        for(int j=0;j<40;j++){
            var a=Rim(j,0);var b=Rim(j,1);var c=Rim(j+1,1);var d=Rim(j+1,0);
            var color=j%4<2?H("FFE1A4"):H("C37539");
            Face(a,b,c,d,color);Face(d+Y*.033f,c+Y*.033f,b+Y*.033f,a+Y*.033f,color);
            Beam(a-Y*.051f,b-Y*.051f,.067f,.125f,j%2==0?jade:bronze);
            Beam(a,d,.157f,.196f,goldMetal);
            Beam(a+Y*.221f,d+Y*.221f,.087f,.091f,gilt);
            Beam(b,c,.186f,.195f,jade);
            Beam(b-Y*.138f,c-Y*.138f,.176f,.087f,bronze);
            if((j&1)==0)Beam(a,a+Y*.224f,.056f,.061f,gun);
        }
        foreach(int s in sides)foreach(int t in sides){
            var o=V(s*4.63f,0,t*3.67f);int k=s==1?(t==1?5:35):(t==1?15:25);
            Drum(o,o+Y*.198f,.235f,.216f,gun,12);
            Drum(o+Y*.198f,o+Y*.59f,.177f,.111f,bronze,12);
            Drum(o+Y*.59f,o+Y*3.45f,.11f,.09f,jade,12);
            foreach(float y in new[]{.62f,2.58f,2.72f,3.36f})
                Drum(o+Y*y,o+Y*(y+.065f),.14f,.141f,gilt,12);
            for(int j=-3;j<=3;j++){
                Vector3 outer=Rim(k+j,1);
                Beam(o+Y*(2.51f+.111f*Abs(j)),outer,.078f,.087f,bronze);
            }
            Beam(o+Y*2.78f,Rim(k,0),.129f,.183f,jade);
            var bulb=o+Y*2.385f-X*s*.375f;
            Beam(o+Y*2.69f,bulb+Y*.24f,.036f,.04f,gun);
            Drum(bulb+Y*.24f,bulb+Y*.147f,.068f,.192f,goldMetal,10);
            Drum(bulb+Y*.146f,bulb-Y*.136f,.113f,.076f,new Color(1,.8f,.4f,0),10);
            Drum(bulb-Y*.139f,bulb-Y*.165f,.108f,.091f,bronze,10);
            foreach(int h in sides)Beam(bulb+Y*.147f+Z*h*.107f,bulb-Y*.145f+Z*h*.074f,.012f,.018f,gun);
        }
        FinishPart("Crown lantern roof",2);
        foreach(int s in sides){
            // Two benches face the miniature. Leave both ends open for the crossing route.
            var seat=V(4.94f*s,0,0);
            foreach(int t in sides){
                var leg=seat+Z*t*1.22f;
                Beam(leg-X*.268f+Y*.052f,leg+X*.268f+Y*.052f,.106f,.104f,gun);
                Beam(leg,leg+Y*.423f,.133f,.129f,bronze);
                Beam(leg+Y*.408f-X*.289f,leg+Y*.408f+X*.29f,.089f,.076f,gun);
                Beam(leg+X*s*.217f+Y*.415f,leg+X*s*.367f+Y*.95f,.066f,.077f,bronze);
            }
            for(int j=-2;j<=2;j++)Block(seat+X*j*.112f+Y*.473f,.104f,.064f,3.19f,j==0?wood:plank);
            for(int j=0;j<3;j++)Block(seat+X*s*(.237f+j*.031f)+Y*(.68f+.109f*j),.067f,.094f,3.19f,wood);
            // Roundel on the outside of each end. Seen from the road, west is left.
            var plac=V(s*2.48f,2.846f,-4.47f);
            Block(plac,3.36f,.719f,.142f,s<0?jade:clayRed);
            foreach(int t in sides){
                var a=plac+X*t*1.39f;
                Beam(a,Rim(s>0?(t>0?34:31):(t>0?29:26),1),.042f,.063f,gun);
                Block(plac+Y*t*.342f,3.39f,.039f,.16f,gilt);
                var at=plac+Z*t*.08f;
                Lettering(s<0?"SOUND":"SALT",at-X*s*.23f,-X*t,.304f,cream);
                var end=at+X*s*1.415f;
                Beam(end-X*s*.588f,end,.013f,.062f,cream);
                foreach(int q in sides)Beam(end,end-X*s*.211f+Y*q*.178f,.014f,.057f,cream);
            }
        }
        // Rail along the open edge of the interchange behind the intake.
        var left=V(-8.8f,0,5.36f);var right=V(8.8f,0,5.36f);Rail(left,right);
        Beam(left+Y*1.062f,right+Y*1.062f,.13f,.089f,wood);
        FinishPart("Crown direction boards and seats",1);
        // Inlaid brass compass rose and the dark contact strip below the casting.
        for(int j=0;j<64;j++){
            Vector3 Q(int i,float r,float y)=>V(Cos(PI*i/32)*r,y,-Sin(PI*i/32)*r);
            Face(Q(j,4.29f,.012f),Q(j+1,4.29f,.012f),Q(j+1,4.19f,.012f),Q(j,4.19f,.012f),j%2==0?bronze:cream);
            Face(Q(j,4.17f,.009f),Q(j+1,4.17f,.009f),Q(j+1,3.97f,.009f),Q(j,3.97f,.009f),jade);
            if(j%4==0)Beam(Q(j,3.95f,.013f),Q(j,j%16==0?3.33f:3.8f,.013f),.038f,.014f,bronze);
        }
        Block(p+Y*.007f,2.77f,.014f,5.74f,bronze);Block(p+Y*.016f,2.69f,.007f,5.66f,deep);
        FinishPart("Crown compass",2,0,false);
        // Trace the route around the low end of each sloping platform access.
        Vector3 Bed(float x,float y,float z)=>RailBed(P(x,y,z))+Y*.028f;
        var s0=SoundLine().stops[1];var s1=SaltLine().stops[0];
        var arc=new[]{s0.platform,s0.platform+Z*9,Bed(205.38f,89.19f,-1676),Bed(205.38f,89,-1673),
            Bed(207.67f,89,-1673),Bed(209.17f,92,-1704),V(-44.83f,0,-5.4f),V(0,0,-5.4f),
            V(43,0,-5.4f),Bed(297,92,-1704),Bed(296.1f,112.4f,-1633),Bed(299.63f,112.4f,-1633),
            Bed(299.63f,111.67f,-1636),s1.platform+Z*9,s1.platform};
        routes.Add(("Sound to Salt",arc));
        // The direction of travel changes at both ramp ends. Two sets of brass chevrons
        // lead to the platform sharing their colour. Measure the road under each plate.
        for(int j=3;j<=11;j++){
            var a=arc[j-1];var b=arc[j];
            var u=Vector3.ProjectOnPlane(b-a,Y).normalized;var v=Vector3.Cross(Y,u);
            int steps=Max(1,RoundToInt(Vector3.Distance(a,b)/5.6f));
            for(int k=0;k<steps;k++){
                var pos=Vector3.Lerp(a,b,(k+.5f)/steps);
                foreach(int s in sides){
                    var q=pos+v*s*.254f;
                    var t=q+u*s*.228f;
                    var end=RailBed(t+Y*.5f)+Y*.018f;
                    foreach(int h in sides){
                        var w=q-u*s*.178f+v*h*.167f;
                        var r=RailBed(w+Y*.5f)+Y*.018f;
                        Beam(r,end,.139f,.02f,gilt);
                        Beam(r+Y*.011f,end+Y*.011f,.096f,.014f,s<0?jade:clayRed);
                    }
                }
            }
        }
        FinishPart("Crown inlaid crossing",2,0,false);
        foreach(int s in sides)routes.Add(("Bench "+s,new[]{V(0,0,-5.4f),V(3.32f*s,0,-4.51f),V(3.32f*s,0,0),V(4.24f*s,0,0)}));
    }
 }
}
