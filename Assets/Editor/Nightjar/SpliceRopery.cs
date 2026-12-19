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
    // The training bench uses a short live sample. Out on the long bed the work is parked in mid-lay.
    void LongBed(){
        const float end=902,head=158,top=766;
        Vector3 A(float x,float y,float z)=>LP(x,y,z-1.774f);
        for(int k=0;k<3;k++){
            var p=A(head+248*k,0,0);
            foreach(int t in sides){
                Beam(p+Z*.358f*t+Y*.063f,p+Z*.358f*t+Y*.063f+X*248,.088f,.131f,gun);
                Beam(p+Z*.358f*t+Y*.136f,p+Z*.358f*t+Y*.136f+X*248,.066f,.024f,bronze);
            }
            for(int j=0;j<31;j++){
                var u=p+X*(3.13f+j*8);
                if(Abs(u.x-top)<2||Abs(u.x-530)<26)continue;
                foreach(int t in sides){
                    var v=u+Z*(t*.4f);Block(v+Y*.598f,.08f,1.188f,.086f,dryOak);
                    Beam(u+P(0,.226f,.438f*t),u+P(0,.683f,0),.061f,.052f,bronze);
                }
                bool laid=u.x>top;
                float sill=laid?.961f:.992f;
                Block(u+Y*(sill-.061f),.099f,.122f,.953f,plank);
                // Before the laying top the reeds sit in the gaps between
                // strands. After it, the finished rope runs in a single saddle.
                for(int i=-2;i<=2;i++){
                    if(i==0){Block(u+Y*(sill-.1505f),.054f,.111f,.100f,hempL);continue;}
                    float z=Abs(i)==1?(laid?.122f:.059f):(laid?.241f:.192f);
                    Block(u+P(0,sill+.0755f,Sign(i)*z),.054f,.181f,!laid&&Abs(i)==1?.012f:.034f,hempL);
                }
            }
            LayPart("Strand combs "+k,1,true);
        }
        foreach(float x in new[]{head,end}){
            var u=A(x,0,0);
            Block(u+Y*.158f,1.81f,.31f,1.568f,inkLay);
            foreach(int t in sides){
                Beam(u+P(.722f*t,.29f,0),u+Y*1.100f,.27f,.242f,bronze);
                Bar(u+P(0,.91f,.351f*t),u+P(0,1.282f,.351f*t),.094f,gun);
            }
            Bar(u+Y*1.03f-X*.245f,u+Y*1.03f+X*.245f,.369f,spruceL,20);
        }
        LayPart("Hawser anchors",0,true);
        // Three taut lines fan out on the feed side. A variegated laid hawser continues aft.
        Color[] yarn={ivoryT,madderL,blueL};
        for(int j=0;j<3;j++){
            var a=A(head,1.042f,(j-1)*.118f);var b=A(top-2.21f,1.042f,(j-1)*.118f);
            var stops=new[]{a,A(505,1.042f,(j-1)*.118f),A(521,3.405f,(j-1)*.118f),A(539,3.405f,(j-1)*.118f),A(555,1.042f,(j-1)*.118f),b};
            for(int m=1;m<stops.Length;m++)Bar(stops[m-1],stops[m],.05f,yarn[j],10);
            Bar(b,A(top,1.042f,(j-1)*.063f),.049f,yarn[j],10);
        }
        for(int j=0;j<3;j++){
            Vector3 Strand(int k)=>A(top+k*.074f,1.054f+.045f*Sin(k*PI/4+j*2*PI/3),.045f*Cos(k*PI/4+j*2*PI/3));
            // Maintain a continuous section at every bend.
            Vector3[] Ring(int k)=>Enumerable.Range(0,6).Select(t=>Strand(k)+P(0,.047f*Sin(t*PI/3),.047f*Cos(t*PI/3))).ToArray();
            var last=Ring(0);
            for(int k=1;k<=1836;k++){
                var next=Ring(k);Join(last,next,yarn[j]);last=next;
            }
        }
        LayPart("The long splice",4);
        var p0=A(top,0,0);
        Block(p0+Y*.366f,2.172f,.214f,1.226f,honeyL);
        foreach(int t in sides){
            foreach(int j in sides){
                var u=p0+P(.863f*j,.237f,t*.358f);
                Bar(u-Z*.066f,u+Z*.066f,.115f,bronze,16);
                Beam(u+Z*t*.041f,u+Y*.228f+Z*t*.041f,.088f,.079f,gun);
                Beam(u+Y*.21f,p0+P(.19f*j,1.039f,t*.331f),.132f,.117f,dryOak);
            }
            var q=p0+Y*1.048f+Z*t*.43f;
            SectorT(q,.383f,.053f,.061f,bronze,-180,180,36);
            Bar(q-Z*.092f,q+Z*.092f,.097f,honeyL);
            for(int i=0;i<36;i++){
                var d=SweepT(i*10);
                Beam(q+d*.37f,q+d*.418f,.035f,.065f,gilt);
                if(i%6==0)Beam(q,q+d*.333f,.042f,.042f,bronze);
            }
            var handle=q+Y*.288f;
            Bar(handle,handle+Z*t*.22f,.036f,wood);
        }
        var cone=p0+Y*1.05f;
        Drum(cone-X*.82f,cone+X*.407f,.233f,.093f,bronze,18);
        for(int i=0;i<12;i++){
            var d=P(0,Sin(i*PI/6),Cos(i*PI/6));
            Bar(cone-X*.82f+d*.231f,cone+X*.409f+d*.093f,.011f,ochreT,6);
        }
        Bar(cone-Z*.423f,cone+Z*.423f,.092f,bronze);
        LayPart("Laying top",2,true);
        foreach(int t in sides){
            float x=530+t*9;
            foreach(int r in sides){
                var u=A(x,0,r*.408f);Block(u+Y*1.723f,.174f,3.46f,.152f,spruceL);
                Beam(u+Y*1.97f,u+Y*3.246f+X*t*1.46f,.104f,.13f,gun);
            }
            var p=A(x,3.126f,0);
            // Keep a vertex at the crown where the tensioned yarn turns.
            Bar(p-Z*.5f,p+Z*.5f,.231f,bronze,16);
            foreach(float dz in new[]{-.21f,.21f})Bar(p+Z*(dz-.032f),p+Z*(dz+.032f),.333f,redT,16);
            foreach(int side in sides)
                Block(p+X*t*.742f+Y*.149f+Z*.408f*side,1.718f,.14f,.124f,gun);
            var q=A(530+t*25,1.281f,0);
            Bar(q-Z*.34f,q+Z*.34f,.191f,gun,16);
            foreach(int r in sides)Beam(q+Z*.274f*r,q+Z*.274f*r-Y*1.21f,.18f,.141f,bronze);
        }
        LayPart("Crossing guide rolls",0,true);
        StoreLay(764,1);
        StoreLay(157,-1);
    }
    void HankLay(Vector3 p,float r,Color c,int count=3){
        for(int i=0;i<count;i++){
            var u=p+P(.018f*i,0,.021f*i);
            Vector3 Pt(float a)=>u+P(Sin(a)*r,(Cos(a)-1)*r*1.75f,0);
            for(int k=0;k<20;k++)Bar(Pt(k*PI*.1f),Pt((k+1)*PI*.1f),r*.103f,c,6);
        }
        Block(p+P(.02f,-r*.477f,.023f),r*1.97f,.074f,.123f,wood);
    }
    void StoreLay(float x,int side){
        Vector3 A(float dx,float h,float z)=>LP(x+dx*side,h,z);
        var desk=A(0,.985f,2.19f);
        Block(desk,3.31f,.171f,1.15f,dryOak);
        foreach(int j in sides){
            foreach(int t in sides)Block(desk+P(1.47f*j,-.51f,.474f*t),.153f,1.02f,.135f,wood);
            Block(A(1.47f*j,1.82f,2.742f),.13f,1.72f,.122f,inkLay);
        }
        Block(A(0,1.77f,2.668f),2.96f,1.53f,.096f,spruceL);
        for(int j=0;j<14;j++)Block(A(-1.31f+.201f*j,1.79f,2.607f),.014f,1.49f,.027f,gun);
        Block(A(0,1.116f,2.58f),2.96f,.084f,.053f,bronze);
        Block(A(.766f,1.316f,2.43f),1.12f,.423f,.314f,wood);
        for(int j=0;j<4;j++){
            var pull=A(.367f+.264f*j,1.306f,2.269f);
            Block(pull,.219f,.356f,.036f,plank);Bar(pull,pull-Z*.064f,.033f,gilt);
        }
        Block(A(0,2.619f,2.674f),3.277f,.161f,.419f,plank);
        Block(A(.799f,1.544f,2.47f),1.066f,.071f,.266f,dryOak);
        var stool=A(-.843f,0,1.188f);
        Bar(stool+Y*.485f,stool+Y*.56f,.263f,wood,16);
        for(int k=0;k<3;k++)Beam(stool+Rad(k*2*PI/3)*.224f,stool+Y*.52f+Rad(k*2*PI/3)*.141f,.066f,.065f,dryOak);
        LayPart("Knot locker "+side,1,true);
        for(int j=0;j<4;j++){
            var p=A(-1.201f+.419f*j,2.41f,2.447f);
            Bar(p+Z*.226f,p-Z*.074f,.027f,bronze);
            HankLay(p,.123f+.018f*j,new[]{madderL,hempL,blueL,ivoryT}[j]);
        }
        for(int k=0;k<5;k++){
            var p=A(.39f+k*.185f,1.581f,2.462f);
            Bar(p,p+Y*.224f,.042f,wood);
            Bar(p,p+Y*.187f,.072f,k%2==1?madderL:hempL,12);
            foreach(float h in new[]{.001f,.181f})Bar(p+Y*h,p+Y*(h+.016f),.083f,bronze,12);
            var peg=A(.396f+.182f*k,2.173f,2.514f);
            Bar(peg,peg+Z*.17f,.021f,gilt);
            Drum(peg-Y*(.357f-.024f*k),peg,.002f,.032f,iron);
            Bar(peg-Y*.04f,peg+Y*.154f,.04f,dryOak);
        }
        // Kettle, a cup and a folded cloth.
        var kettle=A(-1.132f,1.073f,1.99f);
        Drum(kettle,kettle+Y*.202f,.182f,.145f,bronze,24);
        Drum(kettle+Y*.202f,kettle+Y*.247f,.137f,.061f,gilt,24);
        Bar(kettle+Y*.241f,kettle+Y*.289f,.047f,gun);
        SectorT(kettle+Y*.156f,.18f,.018f,.022f,gun,-90,90,18);
        Drum(kettle+Y*.083f+X*.12f,kettle+Y*.276f+X*.278f,.066f,.029f,bronze);
        var cup=A(-.718f,1.073f,2.113f);
        Bar(cup,cup+Y*.169f,.082f,ivoryT,14);Bar(cup+Y*.166f,cup+Y*.172f,.074f,wood,16);
        SectorT(cup+Y*.091f-X*.071f,.058f,.014f,.021f,ivoryT,0,180,10);
        Block(A(.143f,1.092f,1.922f),.622f,.047f,.661f,ivoryT);
        Block(A(.143f,.942f,1.587f),.622f,.342f,.034f,ivoryT);
        foreach(float y in new[]{.823f,.866f})Block(A(.143f,y,1.565f),.622f,.017f,.012f,madderL);
        var pail=A(.978f,.025f,1.348f);
        Drum(pail,pail+Y*.51f,.227f,.254f,wood,18);
        Bar(pail+Y*.509f,pail+Y*.52f,.232f,inkLay,18);
        foreach(float h in new[]{.071f,.406f})Bar(pail+Y*h,pail+Y*(h+.03f),.232f+.058f*h,bronze,18);
        for(int j=0;j<5;j++){
            var q=pail+Rad(j*PI*.4f)*.137f;
            Bar(q+Y*.48f,q+Y*(.628f+.142f*Sin(j*2)),.034f,j%2==0?honeyL:dryOak);
        }
        LayPart("Marlinspikes "+side,2);
    }
 }
}
