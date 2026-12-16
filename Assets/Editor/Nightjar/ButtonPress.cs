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
    void ButtonCounter(){
        // The bench is deep enough for the press bed, the sorting tray and a visitor's elbows.
        var o=P(0,.936f,5.63f);
        PlankB(o-Y*.061f,3.78f,.122f,1.068f,oakB);
        for(int j=-9;j<=9;j++)PlankB(P(j*.184f,.422f,5.223f),.18f,.844f,.081f,j%2==0?toastB:H("97532E"));
        foreach(int s in sides){
            PlankB(P(s*1.76f,.42f,5.64f),.139f,.84f,.93f,toastB);
            PlankB(P(0,.26f,5.72f),3.42f,.065f,.823f,oakB);
            PlankB(P(-1.13f+s*.265f,.246f,4.932f),.062f,.492f,.29f,toastB);
        }
        PlankB(P(-1.13f,.476f,4.932f),.672f,.066f,.377f,oakB);
        PlankB(P(-1.13f,.193f,4.786f),.622f,.054f,.18f,oakB);
        for(int j=0;j<3;j++){
            var q=P(-1.18f+1.172f*j,.367f,5.764f);
            PlankB(q,.946f,.146f,.594f,toastB);
            foreach(int s in sides)PlankB(q+X*.465f*s,.042f,.174f,.625f,oakB);
            PlankB(q+Z*.294f,.972f,.174f,.04f,oakB);
        }
        CutPart("Cutter bench",1,true);
        for(int j=0;j<3;j++){
            var q=P(-1.18f+1.172f*j,.367f,6.087f);
            Block(q,.16f,.069f,.016f,bronze);
            Drum(q,q+Z*.036f,.022f,.031f,gilt,8);
        }
        var b=o+X*.481f+Z*.026f;
        Block(b+Y*.046f,.693f,.092f,.462f,rustB);
        Block(b+Y*.109f-X*.241f,.183f,.132f,.359f,redB);
        // Cast C-frame tapers through the arch into the ram.
        Vector3 C(float x,float y)=>b+X*x+Y*y;
        var spine=new[]{C(-.245f,.108f),C(-.258f,.25f),C(-.267f,.369f),C(-.239f,.496f),C(-.186f,.563f),C(-.091f,.603f),C(.161f,.603f)};
        for(int i=1;i<spine.Length;i++){
            var v=(spine[i]-spine[i-1]).normalized;
            Beam(spine[i-1]-v*.026f,spine[i]+v*.026f,.173f,.146f,redB);
            foreach(int sign in sides)Beam(spine[i-1]+Z*.085f*sign,spine[i]+Z*.085f*sign,.024f,.033f,rustB);
        }
        var a=C(.139f,0);
        Drum(a+Y*.064f,a+Y*.14f,.166f,.164f,nightB,36);
        Drum(a+Y*.532f,a+Y*.729f,.09f,.087f,rustB,24);
        Drum(a+Y*.263f,a+Y*.842f,.043f,.043f,gun,24);
        Drum(a+Y*.238f,a+Y*.304f,.057f,.061f,bronze,24);
        Drum(a+Y*.191f,a+Y*.25f,.033f,.033f,gun,24);
        foreach(float h in new[]{.528f,.71f,.843f})Drum(a+Y*h,a+Y*(h+.014f),.093f,.093f,goldB,24);
        var axle=C(-.163f,.592f);
        Drum(axle-Z*.142f,axle+Z*.244f,.046f,.046f,gun);
        var wheel=axle-Z*.195f;
        Drum(wheel-Z*.064f,wheel+Z*.134f,.076f,.076f,goldB);
        Vector3 Rim(int j,float r,float z)=>wheel+r*(X*Cos(j*PI/24)+Y*Sin(j*PI/24))+Z*z;
        for(int i=0;i<48;i++){
            Vector3[] Flange(int j)=>new[]{Rim(j,.282f,-.017f),Rim(j,.287f,-.024f),Rim(j,.323f,-.024f),Rim(j,.330f,-.017f),Rim(j,.330f,.017f),Rim(j,.323f,.024f),Rim(j,.287f,.024f),Rim(j,.282f,.017f)};
            Join(Flange(i),Flange(i+1),gilt,new[]{gilt,goldB,gilt,bronze,gilt,goldB,gilt,bronze});
            if(i%8==0){
                Beam(wheel,Rim(i,.306f,0),.033f,.046f,bronze);
                Drum(Rim(i,.298f,-.024f),Rim(i,.298f,-.031f),.011f,.009f,gilt,8);
            }
        }
        Drum(wheel-Z*.068f,wheel-Z*.098f,.045f,.042f,gun,6);
        Drum(wheel-Z*.098f,wheel-Z*.104f,.023f,.022f,goldB);
        for(int j=0;j<11;j++){
            var q=a+Y*(.315f+.018f*j);
            Drum(q,q+Y*.005f,.045f,.045f,j%5==0?gilt:nightB,12);
        }
        var handle=wheel+.303f*(X*.866f+Y*.5f);
        Drum(handle,handle-Z*.108f,.018f,.019f,gun);
        Drum(handle-Z*.061f,handle-Z*.178f,.023f,.031f,huskS);
        foreach(int i in sides)foreach(int j in sides){
            var t=b+X*i*.294f+Z*j*.177f+Y*.09f;
            Drum(t,t+Y*.018f,.027f,.029f,goldB,6);
            Block(o+X*i*1.827f+Z*j*.487f-Y*.06f,.139f,.131f,.126f,bronze);
        }
        CutPart("Red hand press",2,true);
        SetPearl(ReadCuts()[4],a+Y*.143f,X,Z,Y);CutPart("At the spindle",3);
        var tray=o+X*1.349f-Z*.148f;
        PlankB(tray+Y*.014f,.669f,.028f,.492f,toastB);
        foreach(int s in sides){
            PlankB(tray+Z*s*.239f+Y*.041f,.682f,.081f,.018f,oakB);
            PlankB(tray+X*s*.329f+Y*.041f,.023f,.081f,.474f,oakB);
        }
        PlankB(tray+X*.092f+Y*.039f,.014f,.077f,.472f,oakB);
        CutPart("Sorting tray",1);
        var stock=ReadCuts();
        int large=0,small=0;
        var blanks=stock.SelectMany(sh=>Enumerable.Range(2,sh.holes.Length/3-2).Select(j=>sh.holes[j*3+2])).OrderByDescending(r=>r);
        foreach(float r in blanks){
            bool big=r>=.018f;int id=big?large++:small++;
            var p=tray+(big?X*(-.278f+id%6*.064f)+Z*(-.173f+(id/6%6)*.067f)+Y*(.028f+id/36*.009f)
                           :X*(.139f+id%5*.039f)+Z*(-.18f+(id/5%9)*.045f)+Y*(.028f+id/45*.009f));
            Drum(p,p+Y*.009f,r,r*.977f,H("FFF3E3"),12);
        }
        CutPart("One cutting",3);
        var card=o-X*.963f-Z*.173f;
        var up=(Y+Z*.31f).normalized;
        Beam(card,card+up*.54f,.413f,.021f,H("EDD7AD"));
        Beam(card+Z*.285f,card+up*.395f,.295f,.023f,toastB);
        CutPart("Button card",0);
        for(int j=0;j<4;j++)for(int i=-1;i<=1;i++){
            var p=card+X*(i*.118f)+up*(.088f+j*.113f)-Z*.019f;
            FourHoles(p,X,-up,.029f+.0054f*j,j%2==0?H("FFE8D1"):milkS);
        }
        CutPart("Sewn samples",3);
        // Blue enamel with a dark ring of cold tea.
        void Tea(Vector3 t){
            Drum(t,t+Y*.019f,.142f,.148f,milkS,32);
            Drum(t+Y*.019f,t+Y*.124f,.068f,.096f,milkS,32,false);
            Drum(t+Y*.101f,t+Y*.102f,.091f,.091f,H("672F14"),32);
            Drum(t+Y*.112f,t+Y*.124f,.094f,.098f,navyB,32,false);
            Eyelet(t+Y*.079f+Z*.088f,.045f,.011f,.014f,navyB,20);
            for(int i=0;i<13;i++){
                var q=t+Rad(i*PI*2/13)*.083f;
                Drum(q+Y*.061f,q+Y*.09f,.008f,.006f,navyB,6);
            }
        }
        Tea(o-X*1.483f-Z*.202f);
        Tea(P(-4.65f,.778f,9.43f));
        CutPart("Two teas",0);
        var post=P(-2.005f,0,5.439f);
        Block(post+Y*1.988f,.143f,3.976f,.14f,nightB);
        foreach(float y in new[]{.115f,.915f,3.92f})Block(post+Y*y,.186f,.123f,.184f,bronze);
        Beam(post+Y*3.885f,P(-2.005f,3.951f,6.025f),.12f,.106f,nightB);
        var hook=post+Y*1.982f;
        Drum(hook,hook-Z*.182f,.021f,.021f,goldB);
        Drum(hook-Z*.156f,hook-Z*.156f+Y*.075f,.017f,.022f,gilt);
        CutPart("Hook",2,true);
        Vector3 Apr(float i,float j)=>hook+P((i-.5f)*(.378f+.34f*j),-.243f-1.272f*j,-.144f-.05f*j+.023f*Sin(i*24+j));
        for(int i=0;i<26;i++){
            float f=i/26f,g=(i+1)/26f;
            Face(Apr(f,0),Apr(g,0),Apr(g,1),Apr(f,1),navyB);
            Face(Apr(f,.49f)-Z*.039f,Apr(g,.49f)-Z*.039f,Apr(g,.727f)-Z*.027f,Apr(f,.727f)-Z*.027f,nightB);
        }
        foreach(int s in sides)Beam(hook-Z*.154f,Apr(s>0?1:0,0),.029f,.019f,inkS);
        CutPart("Apron",4);
    }
 }
}
