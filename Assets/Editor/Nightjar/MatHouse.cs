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
    void MatHouse(bool build){
        var centre=OnMat(-226,-44);
        routes.Add(("At the loom",new[]{centre,OnMat(-227.39f,-44),OnMat(-227.65f,-43.63f)}));
        routes.Add(("The apprentice",new[]{centre,OnMat(-227.16f,-45.34f),OnMat(-228.17f,-45.42f)}));
        routes.Add(("Rolled blind",new[]{centre,OnMat(-227.26f,-43),OnMat(-228.36f,-42.34f)}));
        if(!build)return;
        SrPair(MatAwning);SrPair(MatBlind);SrPair(MatFinishing);
        // The bench and the sorting shelf remain below the sightline to the water.
        foreach(int s in sides){
            var a=OnMat(-228.78f+s*.704f,-41.70f);
            Block(a+Y*.187f,.124f,.374f,.426f,srDark);
            foreach(int d in sides){
                var leg=OnMat(-229.16f+.295f*s,-45.39f+d*.721f);
                Bar(leg,leg+Y*.814f,.053f,matWood,7);
                Bar(leg,leg+Y*.11f,.062f,srTeal,7);
            }
        }
        Block(OnMat(-228.78f,-41.7f,.407f),1.91f,.095f,.469f,srPine);
        Block(OnMat(-229.16f,-45.39f,.824f),.804f,.11f,1.741f,srDark);
        // The frame's splayed feet are protected by a low timber plinth.
        Block(OnMat(-229.189f,-43.52f,.067f),1.066f,.132f,1.824f,matWood);
        Block(OnMat(-229.91f,-44,.951f),.085f,1.91f,5.58f,matShade);
        foreach(int d in sides) {
            var b=OnMat(-229.73f,-44+2.88f*d);
            Beam(b+Y*.931f,b+X*2.236f+Y*.931f,.061f,.082f,matWood);
            var a=OnMat(-224.51f,-44+2.90f*d);
            Beam(a+Y*.911f,a+X*1.44f+Y*.911f,.064f,.076f,matWood);
            Bar(a+X*1.44f,a+X*1.44f+Y*.981f,.06f,srTeal,7);
            Bar(a,a+Y*.972f,.056f,srTeal,7);
        }
        WetTag(0);
        // Individual boards follow the grain of each work surface.
        for(int j=0;j<4;j++){
            var q=OnMat(-229.56f+.20f*j,-45.39f,.893f);
            WetBoard(q-Z*.891f,q+Z*.891f,q+Z*.891f+X*.196f,q-Z*.891f+X*.196f,srPine,.028f);
        }
        // A low rest supports the frame just behind its lower bar.
        Block(OnMat(-229.45f,-43.52f,.466f),.116f,.821f,1.36f,matWood);
        SrPart("Mat benches",0,true);
        EggObject("Loom/Loom",OnMat(-229.19f,-43.52f,.134f),90,12,32,MatDir);
        EggObject("Lunch/Lunch",OnMat(-229.06f,-45.42f,.895f),86,12,15,MatDir);
        SrPair(()=>{
            SrBasket(OnMat(-229.05f,-45.4f),.271f,.416f);SrBasket(OnMat(-229.68f,-42.36f),.173f,.247f);
            var mug=OnMat(-229.19f,-44.85f,.896f);SrBowl(mug,.108f,srTeal);
            // Tea-coloured ends, neatly tied in two places, await the next repair.
            for(int j=0;j<3;j++){
                var u=OnMat(-229.47f+.185f*j,-46.60f);
                var v=u+P(-.071f*j,1.28f+.084f*Sin(3.8f*j),-.166f);
                Bar(u,v,.094f,matStraw,8);
                if(!srFar)for(int t=0;t<31;t++){
                    var a=Rad(2.4f*t)*.096f;
                    Bar(u+a,v+a*1.35f+Y*(.17f+.149f*Sin(j*3.55f+t)),.011f,Shade(matStraw,.763f+.297f*Cos(t*21)),4);
                }
                foreach(float h in new[]{.246f,.697f}){
                    var q=Vector3.Lerp(u,v,h);Bar(q,q+Y*.055f,.122f+h*.038f,matBlue,10);
                }
            }
            WetTag(7);
            // A loose stool is set aside, leaving the loom open.
            var p=OnMat(-227.9f,-44.48f);
            Drum(p+Y*.412f,p+Y*.482f,.231f,.226f,srPine,14);
            for(int j=0;j<3;j++){
                var v=Rad(2.0944f*j);
                Bar(p+v*.196f,p+v*.12f+Y*.421f,.033f,srDark,7);
                Bar(p+v*.198f,p+v*.181f+Y*.084f,.039f,matTie,7);
            }
            WetTag(0);
            for(int j=0;j<30;j++){
                var q=OnMat(-229.73f+j*.062f,-43.61f,.014f);
                var u=Z*(1.007f+.014f*Sin(2*j));
                MatWoven(q-u,q+u,q+u+X*.062f,q-u+X*.062f,j==2||j==4||j==26||j==28?matBlue:matStraw,0,j*.062f,2.02f,.062f);
            }
            SrPart("Mat weavers things");
        });
    }
 }
}
