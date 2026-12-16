using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    void SaltCatch(){
        // Water shed at the low point of the rotating collar enters a fixed
        // gutter. Its open end is over the sample basin, with a separate overflow.
        Vector3 At(float x,float z,float h=0)=>Air(x,z,deckH+h);
        var basin=At(162.25f,57.4f);
        var path=new[]{At(158.8f,49,8.78f),At(158.8f,49,6.68f),At(158.8f,54,6.09f),At(161.2f,56.6f,5.28f),At(161.83f,57.4f,5.11f),basin+Y*4.31f};
        for(int i=1;i<path.Length;i++){
            var p=path[i-1];var q=path[i];
            Bar(p,q,.379f,seaCopper,16);
            Bar(Vector3.Lerp(p,q,.07f),Vector3.Lerp(p,q,.12f),.432f,bronze,16);
            if(i>1){
                var d=(p-path[i-2]).normalized;
                Bar(p-.28f*d,p+.23f*d,.433f,seaBlack,16);
            }
        }
        Block(path[0]+Y*.12f,1.52f,.76f,2.45f,gun);
        foreach(int side in sides){
            var p=path[0]+Z*side*1.41f;
            Beam(p,p+Z*side*3.43f+Y*1.04f,1.43f,.46f,bronze);
        }
        for(int i=0;i<3;i++){
            var q=basin+Y*(1.91f+i*.61f);
            Beam(q,q+X*.52f,.21f,.231f,brass);
            Beam(q,q-X*.6f,.21f,.231f,brass);
            Eyelet(q,.416f,.075f,.11f,seaCopper,24);
        }
        foreach(int s in sides)Bar(basin+X*.58f*s,basin+X*.58f*s+Y*4.69f,.089f,gun);
        Beam(basin+X*.64f+Y*4.3f,basin-X*.64f+Y*4.3f,.24f,.28f,gun);
        Bar(basin+Y*4.18f,basin+Y*4.4f,.47f,brass,20);
        Bar(basin+Y*4.11f,basin+Y*4.19f,.23f,seaBlack,20);
        Bar(basin,basin+Y*.21f,1.19f,slate,32);
        Drum(basin+Y*.18f,basin+Y*1.13f,1.07f,1.32f,glaze,40,false);
        Drum(basin+Y*1.13f,basin+Y*1.09f,1.32f,1.2f,brass,40,false);
        Drum(basin+Y*1.09f,basin+Y*.26f,1.2f,.82f,wetTeal,40,false);
        for(int i=0;i<2;i++)RingAt(basin+Y*(.38f+.47f*i),1.13f+.12f*i,.073f,bronze,32);
        var outfall=basin-X*3.07f;
        Bar(basin+Y*.89f,outfall+Y*.61f,.162f,gun,14);
        Bar(outfall+Y*.64f,outfall-Y*79,.154f,seaCopper,12);
        for(int j=0;j<9;j++){
            var foot=outfall-Y*(.51f+j*8.7f);
            Bar(foot,foot+Y*.32f,.193f,bronze,12);
            Beam(foot,foot-X*(63-6.34f*j),.196f,.27f,gun);
        }
        DraftPart("Salt separator",1);
        Bar(basin+Y*.976f,basin+Y*.994f,1.18f,tide,48);
        for(int i=0;i<4;i++)RingAt(basin+Y*1.003f,.14f+i*.177f,.026f,pearl,36);
        for(int i=0;i<5;i++){
            var a=basin+Rad(i*PI*.4f)*.069f;
            Drum(a+Y*.98f,a+Y*4.16f,.02f,.051f,i%2==0?jade:milk,7);
        }
        DraftPart("Spray return",7,false);
        Loop("Cup of rain","Runoff",basin+Y*1.13f,1.5f,13,.33f,1.32f);
        routes.Add(("Salt sampling",new[]{At(175.7f,56.33f),At(166,56.33f),At(164.07f,57.4f)}));
    }
    // Rolls of clean cloth come from Loom. Retired ones stay with the paper charts.
    void StripKeepers(){
        Vector3 B(float x,float z,float h=0)=>Air(x,z,deckH+h);
        var p=B(163.42f,60.83f);
        WorkTable(p,4.76f,1.17f,.946f,wood);
        foreach(int side in sides){
            var a=p+X*2.46f*side+Z*.62f;
            Block(a+Y*1.87f,.163f,3.74f,.16f,seaBlack);
            Beam(a+Y*2.03f,a+Y*3.25f-Z*2.73f,.132f,.14f,wetTeal);
            Beam(a+Y*3.49f+Z*.84f,a+Y*3.25f-Z*2.83f,.18f,.14f,seaBlack);
            Lantern(a+Y*2.32f-Z*.44f,false);
            Bar(a+Y*2.51f-Z*.44f,a+Y*2.51f,.043f,brass);
        }
        for(int j=0;j<19;j++){
            var a=p+X*(j*.297f-2.67f)+Y*3.49f+Z*.84f;
            Beam(a,a-Z*3.67f-Y*.24f,.292f,.094f,j%3==1?seaCopper:wetTeal);
        }
        Block(p+Z*.59f+Y*1.94f,4.91f,2.74f,.106f,indigo);
        Block(p+Z*.5f+Y*2.79f,4.8f,.46f,.09f,gun);
        Lettering("LOOM   RENT",p+Z*.446f+Y*2.79f,X,.289f,cream);
        for(int j=0;j<3;j++){
            var a=p+Y*(1.25f+.41f*j)+Z*.29f-X*1.94f;
            Bar(a-X*.25f,a+X*4.17f,.023f,brass);
            foreach(float x in new[]{-.25f,4.17f})Beam(a+X*x,a+X*x+Z*.38f,.055f,.07f,brass);
            for(int i=0;i<9;i++){
                if(j==0&&i==2||j==1&&i==7)continue;
                var knot=a+X*(i*.49f);
                foreach(int s in sides)Bar(knot+X*.154f*s,knot+X*.175f*s,.162f,bronze,12);
            }
        }
        for(int i=0;i<5;i++){
            var a=p+X*(.76f*i-1.41f)-Z*.73f+Y*.698f;
            Block(a,.73f,.21f,.084f,umber);
            Block(a+Y*.01f-Z*.075f,.162f,.05f,.076f,brass);
            Block(a+Z*.5f,.66f,.183f,.982f,wood);
        }
        DraftPart("Strip desk",2);
        for(int j=0;j<3;j++)for(int i=0;i<9;i++){
            if(j==0&&i==2||j==1&&i==7)continue;
            var a=p+Y*(1.25f+.41f*j)+Z*.29f+X*(i*.49f-1.94f);
            var col=Color.Lerp(j==2?pearl:salt,j==0?deep:j==1?ox:glaze,i*.114f);
            Bar(a-X*.151f,a+X*.151f,.137f,col,16);
            var f=a-Z*.131f;
            Block(f-Y*.126f,.284f,.252f,.017f,col);
            Block(f-Y*.208f-Z*.01f,.282f,.022f,.009f,j==2?ochre:jade);
        }
        for(int i=0;i<5;i++){
            var a=p-X*1.72f+Y*.95f-Z*(.13f+i*.096f);
            Block(a+X*.421f,.842f,.012f,.086f,i%2==0?cream:tide);
        }
        Stoneware(p+X*1.693f+Y*.948f-Z*.16f,.16f,glaze);
        DraftPart("Season offcuts",6,false);
        routes.Add(("Loom rent",new[]{B(166,56.4f),B(166,59.29f),B(163.4f,59.56f)}));
    }
 }
}
