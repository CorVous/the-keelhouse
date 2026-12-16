using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    void WrackDetails(){
        // A close fitting guide around each end wheel carries the links between teeth.
        foreach(int side in sides){
            var d=X*10.304f*side;
            for(int j=0;j<144;j++){
                SlatPose(j/144f,out var a,out var r);SlatPose((j+1)/144f,out var b,out var q);
                Beam(a+d,b+d,.132f,.164f,gun);
            }
        }
        WrackPart("Chain guides",1,false);
        // A hand chain hoist above the hatch can lift a bearing out of the western frame.
        foreach(int j in new[]{94,102,123}){
            foreach(int s in sides){
                var p=Wr(j,-51+5.21f*s,22);
                Beam(p,p+Y*6.76f,.29f,.35f,marine);
                Bar(p,p+Y*.71f,.295f,bronze,10);
                Beam(p+Y*4.42f,p+Y*6.61f-Z*1.89f*s,.232f,.272f,brass);
                Lantern(p+Y*3.41f-Z*s*.14f,false);
            }
            Beam(Wr(j,-56.6f,28.7f),Wr(j,-45.4f,28.7f),.337f,.4f,gun);
        }
        foreach(int j in new[]{-54,-48}){
            var a=Wr(83,j,29.27f);
            Beam(a,Wr(124,j,29.27f),.55f,.9f,marine);
            Beam(a+Y*.42f,Wr(124,j,29.69f),.84f,.15f,bronze);
            Beam(a+X*.69f,Wr(94,j,31.46f),.21f,.26f,gun);
            Beam(Wr(94,j,31.46f),Wr(102,j,29.27f),.21f,.26f,gun);
            Beam(Wr(94,j,28.41f),Wr(94,j,31.77f),.47f,.41f,marine);
        }
        var trolley=Wr(97,-54,28.6f);
        Block(trolley,1.51f,.71f,1.02f,ox);
        foreach(int s in sides){
            Bar(trolley+Z*.31f*s,trolley+Z*.31f*s-Y*4.39f,.029f,gun,7);
            Bar(trolley+X*.42f*s-Z*.62f+Y*.41f,trolley+X*.42f*s+Z*.62f+Y*.41f,.246f,brass,10);
        }
        Eyelet(trolley-Y*4.39f,.341f,.097f,.26f,gun,14);
        Eyelet(trolley-Y*4.89f,.196f,.047f,.08f,brass,12);
        for(int j=0;j<15;j++){
            var a=Wr(91+j*2.7f,-56.7f,22.008f);
            Beam(a,a+Z*11.4f,.054f,.024f,marine);
        }
        WrackPart("Travelling hoist",1);
        // Ribbed grading trays and a balance beside the standing table.
        var scale=Wr(99,-4.36f,-4.08f);
        Block(scale,.64f,.091f,.51f,marine);
        Bar(scale,scale+Y*.81f,.036f,bronze,10);
        var bar=scale+Y*.71f;
        Beam(bar-X*.57f,bar+X*.57f,.041f,.049f,brass);
        foreach(int side in sides){
            var tray=bar+X*.49f*side;
            Drum(tray-Y*.48f,tray-Y*.422f,.109f,.215f,copper,16);
            for(int j=0;j<3;j++)Bar(tray,tray-Y*.42f+Rad(j*PI*2/3)*.213f,.007f,brass,5);
            if(side==1)Bar(tray-Y*.45f,tray-Y*.34f,.066f,gun,10);
            else Pebble(tray-Y*.422f,.112f,3);
        }
        foreach(int x in new[]{80,81,82}){
            var p=Wr(x,-11.16f,-4.07f);
            Bar(p,p+Y*.294f,.14f,bronze,9);
            Bar(p+Y*.29f,p+Y*.34f,.151f,marine,10);
        }
        WrackPart("Weighing",0,false);
        // A child has built the entire shed again in a sheltered gap on its back sill.
        var shelf=Wr(76.47f,-17);
        WorkTable(shelf,1.21f,4.18f,.71f,plank);
        WorkTable(Wr(76.6f,-13.85f),.91f,1.09f,.42f,wood);
        WrackPart("Back sill",0);
        var m=shelf+Y*.735f;
        foreach(int side in sides){
            for(int j=-2;j<=2;j++)Bar(m+X*side*.337f+Z*.347f*j,m+X*side*.337f+Z*.347f*j+Y*.42f,.024f,wood,6);
            Beam(m+X*.337f*side+Y*.4f-Z*.76f,m+X*.337f*side+Y*.4f+Z*.76f,.057f,.083f,wood);
            for(int j=0;j<22;j++){
                var a=m+Y*.642f+Z*(j-10.5f)*.073f;
                var b=a+X*.426f*side-Y*.315f;
                Beam(a,b,.09f,.055f,shards[(j/3+4)%7]);
                Bar(b,b-Y*(.06f+.052f*Sin(j)),.043f,shards[(j/3+4)%7],6);
            }
        }
        for(int i=0;i<4;i++)for(int j=0;j<3;j++)Pebble(m+Z*(i* .21f-.26f)+X*(j*.131f-.134f)+Y*.026f,.075f,i+2);
        for(int j=0;j<31;j++)Pebble(m+Z*RollWr(.94f,1.88f)+X*RollWr(-.43f,.43f)+Y*.019f,.062f,j+1);
        WrackPart("Glass house",3,false);
        routes.Add(("Hidden window",new[]{Wr(75,-22),Wr(75.16f,-17),Wr(75,-11)}));
    }
 }
}
