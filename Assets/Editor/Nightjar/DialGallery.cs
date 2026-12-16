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
    void GateLiningT(int side){
        Vector3 A(float x,float y,float z)=>TW(42.5f*side+x,y,z);
        // Cheeks of the two sluices. Rabbets and rams frame the slots for the filter screens.
        foreach(int s in sides){
            Block(A(27.18f*s,1.6f,-122),1.38f,12.4f,127,side<0?metalT:ox);
            Block(A(26.44f*s,6.57f,-122),.37f,.74f,127,ochreT);
            Block(A(26.56f*s,-3.55f,-122),.42f,1.79f,127,gun);
            foreach(float z in new[]{-181,-149,-117,-85,-62}){
                var p=A(s*24.31f,0,z);
                Block(p+X*s*1.68f,5,45,5,gun);
                Block(p+X*s*1.53f+Y*20.5f,8,5,6.2f,metalT);
                Bar(p-Y*39,p+Y*18.9f,1.51f,bronze,18);
                Bar(p-Y*19,p+Y*4.2f,2.33f,side<0?metalT:ox,20);
                foreach(float y in new[]{-17.6f,-5,3.1f,16})Bar(p+Y*y,p+Y*(y+.66f),2.61f,ochreT,16);
                var crown=A(0,22.97f,z);
                if(z>=-149){
                    Beam(p+Y*18.2f,crown-X*s*8,2.1f,2.55f,bronze);
                    Beam(p+Y*23.1f,crown,2.7f,2.7f,gun);
                }
            }
        }
        DialPart("Ram recesses "+side,1,true);
        for(int j=0;j<10;j++){
            var p=A(0,4.48f,-208+j*14.8f);
            foreach(int s in sides){
                var q=p+Z*.18f*s;
                Bar(q-Z*.016f,q+Z*.016f,.128f,ivoryT,26);
                if(side<0){
                    Bar(q+X*.066f+Y*.032f,q+X*.066f+Y*.032f+Z*.025f*s,.126f,enamelT,22);
                }else for(int k=0;k<10;k++)Beam(q+SweepT(k*36)*.164f,q+SweepT(k*36)*.269f,.027f,.032f,ochreT);
            }
        }
        DialPart("Watch emblems "+side,0);
    }
    void GalleriesT(){
        // The narrow step is a wearing course on the existing copper lintel.
        foreach(int s in sides){
            Block(TW(302*s,83.45f,-49.4f),568,.169f,31.5f,stone);
            foreach(float z in new[]{-35,-37,-46,-60})Block(TW(302*s,83.544f,z),568,.021f,.205f,z==-35?ochreT:metalT);
            for(int j=0;j<14;j++){
                var p=TW((34+j*41)*s,83.55f,-36);
                foreach(int t in sides)Block(p+X*t*.32f,.074f,.017f,1.63f,bronze);
            }
        }
        DialPart("Crown paving",4,true);
        // Drying yard in the lee of the tenth rib.
        Vector3 A(float x,float y,float z)=>TW(-479+x,83.54f+y,-51+z);
        foreach(float x in new[]{-5f,0,5}){
            foreach(int s in sides){
                var p=A(x,0,s*2.79f);
                Block(p+Y*1.51f,.211f,3.02f,.211f,wood);
                Block(p+Y*.193f,.317f,.388f,.317f,metalT);
                Beam(p+Y*2.21f,p+Y*3-Z*s*.904f,.14f,.14f,bronze);
            }
            Beam(A(x,3,-3.3f),A(x,3,3.3f),.21f,.21f,dryOak);
        }
        for(int i=-3;i<=3;i++)Beam(A(-5.26f,3.18f,i),A(5.26f,3.18f,i),.137f,.139f,wood);
        foreach(int s in sides){
            var p=A(3.92f*s,.9f,.14f);
            Block(p,1.08f,.169f,3.6f,dryOak);
            foreach(int t in sides){
                Block(p+Z*t*1.54f-Y*.419f,.78f,.851f,.26f,wood);
                Block(p+X*.495f*t+Y*.17f,.102f,.28f,3.6f,metalT);
                Block(p+Z*1.76f*t+Y*.17f,1,.28f,.117f,metalT);
            }
            Block(p+Y*.098f,.9f,.05f,3.37f,coalT);
        }
        Block(A(0,.37f,-2.79f),10,.74f,.166f,wood);
        Block(A(0,.78f,-2.79f),10,.13f,.31f,plank);
        DialPart("Press benches",3,true);
        var indigo=H("103675");
        for(int i=-5;i<=5;i++){
            var p=A(i*.9f,3.26f,0);
            for(int j=-3;j<3;j++){
                Vector3 U(int k)=>p+Z*k+Y*(.043f*Cos(k*.51f)-.054f);
                Face(U(j)-X*.439f,U(j)+X*.439f,U(j+1)+X*.439f,U(j+1)-X*.439f,i%3==0?ivoryT:metalT);
            }
        }
        foreach(int side in sides){
            Beam(A(0,2.6f,-2.8f),A(5*side,2.6f,-2.8f),.047f,.046f,bronze);
            for(int i=0;i<4;i++){
                int variant=i+(side<0?4:0);
                var p=A(side*(.741f+i*1.173f),1.81f,-2.7f);
                Block(p,.936f,1.537f,.018f,ivoryT);
                Block(p+Z*.013f,.843f,1.421f,.015f,Shade(indigo,.81f+.25f*Sin(i+side)));
                foreach(int t in sides)Block(p+X*t*.312f+Y*.745f-Z*.04f,.055f,.151f,.181f,wood);
                Vector3 Vine(float u)=>p+P((.102f+.027f*i)*Sin(variant+u*(i+3)),1.223f*u-.626f,.027f);
                for(int j=0;j<21;j++){
                    float u=j/21f;
                    var a=Vine(u);var b=Vine(u+1f/21);
                    Beam(a,b,.004f,.013f*(1.3f-u),ivoryT);
                    if(j<2||j%3==i)continue;
                    int t=(j%2==0?1:-1);
                    var c=a+P((.18f+.079f*Cos(j*2))*t-(a.x-p.x)*.57f,.139f*(1-u)+.074f,.001f);
                    var mid=(a+c)*.5f;
                    Face(a,mid+Y*(.014f+.009f*i),c,mid-Y*(.029f+.012f*side),ivoryT);
                    if(variant%2==0)Bar(c,c+Z*.003f,.019f,ivoryT,7);
                }
                Block(p+Y*-.634f+X*.267f+Z*.021f,.169f,.029f,.005f,ivoryT);
            }
            for(int j=0;j<4;j++){
                var p=A(3.93f*side,1.04f,-.962f+j*.731f);
                Block(p,.57f,.021f,.642f,ivoryT);Block(p+Y*.014f,.526f,.011f,.606f,indigo);
                for(int k=-2;k<=2;k++)Beam(p+Y*.021f-Z*.244f,p+Y*.021f+P(.103f*k,0,.197f+.05f*Sin(k+j)),.013f,.015f,ivoryT);
            }
        }
        DialPart("Eight sea pressings",6);
        routes.Add(("Drying yard",new[]{A(9,0,9),A(2,0,9),A(2,0,0),A(-2,0,0),A(-2,0,9)}));
    }
 }
}
