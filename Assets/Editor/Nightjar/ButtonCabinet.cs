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
    void ButtonCabinet(){
        // A tall dry cupboard separates the tea seat from the finishing line.
        foreach(float x in new[]{-2.92f,.42f,3.27f}){
            float w=x<0?1.72f:1.57f;
            PlankB(P(x,.438f,10.895f),w,.876f,.724f,toastB);
            PlankB(P(x,.902f,10.868f),w+.078f,.082f,.848f,oakB);
            for(int k=0;k<4;k++){
                PlankB(P(x,1.35f+k*.436f,11.044f),w,.048f,.409f,oakB);
                for(int j=0;j<3;j++){
                    var p=P(x+(j-1)*(w-.04f)/3,.149f+k*.192f,10.503f);
                    PlankB(p,(w-.079f)/3,.174f,.059f,k%2==0?oakB:H("A26032"));
                }
            }
            foreach(int s in sides)PlankB(P(x+s*(w-.066f)*.5f,1.951f,11.043f),.066f,2.043f,.437f,toastB);
            for(int i=0;i<9;i++)PlankB(P(x+(i-4)*(w-.112f)/9,1.954f,11.256f),(w-.12f)/9,2.048f,.064f,i%2==0?oakB:H("87532D"));
        }
        PlankB(P(-4.85f,.423f,7.73f),.673f,.117f,2.18f,oakB);
        PlankB(P(-4.721f,.721f,9.43f),.849f,.114f,.796f,oakB);
        foreach(float z in new[]{6.832f,8.65f,9.43f})PlankB(P(-4.85f,z<9?.192f:.35f,z),.57f,z<9?.38f:.7f,.12f,toastB);
        PlankB(P(-2.94f,1.54f,9.096f),.111f,3.08f,2.848f,toastB);
        for(int j=0;j<9;j++)PlankB(P(-2.843f,1.526f,7.857f+j*.309f),.09f,3.06f,.291f,j%2==0?oakB:H("A4572B"));
        foreach(float h in new[]{.344f,.677f,1.012f,1.351f,1.685f,2.019f,2.353f,2.687f,3.057f})PlankB(P(-2.595f,h,9.096f),.49f,.046f,2.866f,oakB);
        foreach(float z in new[]{7.67f,9.09f,10.51f})PlankB(P(-2.59f,1.537f,z),.491f,3.074f,.059f,toastB);
        CutPart("Dry drawers and tea nook",1,true);
        foreach(float x in new[]{-2.92f,.42f,3.27f}){
            float w=x<0?1.72f:1.57f;
            for(int k=0;k<4;k++){
                for(int j=0;j<3;j++){
                    var p=P(x+(j-1)*(w-.04f)/3,.149f+k*.192f,10.454f);
                    Block(p,.129f,.071f,.048f,goldB);
                    Drum(p,p-Z*.062f,.017f,.033f,bronze,8);
                }
                for(int j=-3;j<=3;j++){
                    if((j+k*3+4)%9==0)continue;
                    var p=P(x+j*.2f,1.374f+k*.436f,11.027f);
                    float h=.142f+.089f*(1+Sin(j*4.12f+k*6.87f+x));
                    var c=j%2==0?H("D4C38E"):k%2==0?tealS:rustB;
                    Drum(p,p+Y*h,.079f,.082f,c,10);Drum(p+Y*h,p+Y*(h+.024f),.089f,.087f,bronze,10);
                    Block(p+Y*h*.51f-Z*.08f,.097f,.056f,.008f,milkS);
                }
            }
        }
        CutPart("Jars of dye",2);
        for(int i=0;i<8;i++)for(int j=0;j<2;j++){
            if(i==3&&j==0)continue;
            float z=8.367f+1.407f*j;float x=-2.568f+.048f*Sin(i);
            var p=P(x,.368f+i*.334f,z);
            Block(p+Y*.11f,.441f,.22f,1.275f,i%3==0?navyB:tealS);
            Block(p+X*.222f+Y*.11f,.018f,.102f,.279f,goldB);
            Block(p+X*.235f+Y*.11f,.014f,.045f,.174f,huskS);
        }
        Block(P(-4.85f,.529f,7.728f),.674f,.096f,2.158f,tealS);
        CutPart("Blue linen",0,true);
        // One half-empty cubby, with a tiny pearl model of the orchard fan.
        var centre=P(-2.54f,1.392f,8.364f);
        Block(centre,.232f,.05f,.56f,navyB);
        Drum(centre,centre+Y*.068f,.067f,.039f,goldB);
        CutPart("Miniature base",2);
        for(int i=-3;i<=3;i++){
            var q=centre+Y*.052f;
            var d=Y*Cos(i*.392f)+Z*Sin(i*.392f);
            Drum(q,q+d*.134f,.005f,.028f,milkS,9);
            Drum(q+d*.134f,q+d*.207f,.028f,.004f,milkS,9);
        }
        CutPart("Seven little mirrors",3);
    }
 }
}
