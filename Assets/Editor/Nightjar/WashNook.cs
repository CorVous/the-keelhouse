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
    void SrRoom(bool make){
        var p=P(1085,1.31f,-1428.15f);
        routes.Add(("Back of the wash",new[]{P(1055,1.94f,-1428.15f),P(1071.89f,1.94f,-1428.15f),p-X*3.8f,p,p+X*2+Z}));
        if(!make)return;
        var b=P(1071.88f,1.951f,-1428.15f);var a=p-X*3.8f;
        Beam(b-Y*.169f,a-Y*.169f,2.52f,.339f,srDark);
        for(int i=0;i<32;i++){
            var c=Vector3.Lerp(b,a,i/32f);var e=Vector3.Lerp(b,a,(i+.974f)/32);
            WetBoard(c-Z*1.24f,c+Z*1.24f,e+Z*1.24f,e-Z*1.24f,srPine);
        }
        foreach(int s in sides){
            var l=b+s*Z*1.18f;var r=a+s*Z*1.18f;
            for(int j=0;j<4;j++){
                var t=Vector3.Lerp(l,r,j/3f);
                Bar(P(t.x,-5,t.z),t+Y*.83f,.072f,srDark,7);
            }
            Beam(l+Y*.786f,r+Y*.786f,.077f,.076f,srGold);
        }
        Drum(p-Y*.57f,p,4.4f,4.32f,srSalt,32);
        for(int i=0;i<8;i++){
            var u=p+Rad(i*.7854f)*3.71f;
            Bar(u-Y*7,u-Y*.38f,.208f,srTeal,9);
        }
        SrPart("Back ferry",2,true);
        // Two facing benches and a fixed kettle. Leave the east side
        // open towards the sound and the adjacent white trunk.
        foreach(int s in sides){
            var c=p+Z*2.65f*s;
            foreach(int i in sides){
                Block(c+X*1.72f*i+Y*.217f,.21f,.437f,.54f,srTeal);
                Beam(c+X*1.72f*i+Z*.251f*s,c+X*1.72f*i+Z*.39f*s+Y*.91f,.106f,.106f,srTeal);
            }
            for(int i=-1;i<=1;i++){
                var d=c+Z*i*.184f+Y*.457f;
                WetBoard(d-X*2-Z*.088f,d+X*2-Z*.088f,d+X*2+Z*.088f,d-X*2+Z*.088f,srPine);
            }
            Beam(c-X*2+Y*.81f+Z*.36f*s,c+X*2+Y*.81f+Z*.36f*s,.073f,.21f,srPine);
        }
        var table=p+X*2.59f-Z*.74f;
        Bar(table,table+Y*.64f,.141f,srDark,10);
        Drum(table+Y*.64f,table+Y*.713f,.59f,.59f,srPine,24);
        SrPart("Two benches",0,true);
        var tea=table+Y*.714f;
        Drum(tea,tea+Y*.152f,.136f,.169f,srTeal,19);
        Drum(tea+Y*.152f,tea+Y*.205f,.169f,.108f,srTeal,19);
        Drum(tea+Y*.205f,tea+Y*.227f,.129f,.079f,bronze,19);
        Bar(tea+Y*.21f,tea+Y*.265f,.036f,srDark,8);
        for(int i=0;i<14;i++){
            Vector3 L(int j)=>tea+X*(.153f*Cos(PI*j/14))+Y*(.146f+.213f*Sin(PI*j/14));
            Bar(L(i),L(i+1),.013f,srDark,7);
        }
        Drum(tea+Y*.079f-Z*.133f,tea+Y*.216f-Z*.267f,.056f,.032f,srTeal,10);
        foreach(int s in sides)SrBowl(tea+X*.344f*s,.097f,s==1?srRed:srCloth);
        SrPart("Tea for two",7);
    }
 }
}
