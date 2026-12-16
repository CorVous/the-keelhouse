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
    void PlayhouseWings(){
        PlayhouseRelief();
        // The archive opens on the players' walk. A gap at the east end leads to the observation shelf behind it.
        Block(LC(-.57f,-6.87f,1.514f),10.63f,3.03f,.135f,tarSalt);
        foreach(float x in new[]{-5.81f,-3.2f,-.33f,2.37f,4.64f}){
            Block(LC(x,-6.83f,1.69f),.171f,3.38f,.214f,dryOak);
            Beam(LC(x,-6.82f,2.27f),LC(x,-6.17f,3.09f),.098f,.119f,copper);
        }
        foreach(float h in new[]{.616f,1.372f,2.232f,3.081f})Block(LC(-.57f,-6.602f,h),10.84f,.089f,.563f,wood);
        WorkTable(LC(-3.79f,-4.639f),2.575f,.852f,.873f,dryOak);
        WorkTable(LC(3.763f,-4.639f),2.32f,.854f,.876f,wood);
        WorkTable(LC(8.43f,-6.927f),.71f,2.862f,1.03f,dryOak);
        StagePart("Archive",0,true);
        for(int j=0;j<10;j++){
            var p=LC(-5.85f+.984f*j,-6.426f,1.798f);
            int start=verts.Count;
            CutIsland((j+2)%7);
            // All archived links are fixed. Batch them with the hooks and tables.
            for(int k=start;k<verts.Count;k++)verts[k]+=p;
            Bar(p+Y*.451f,p-Y*.037f,.009f,bronze);
            Bar(p+Y*.451f,p+Y*.451f-Z*.397f,.015f,gun);
            Block(p-Y*.36f,.208f,.088f,.021f,slipBlue);
            for(int n=0;n<1+j%5;n++)Block(p+P(-.077f+n*.036f,-.36f,.015f),.014f,.059f,.007f,cream);

        }
        // A child's perforated tin boat. The old reel is now its mast.
        var boat=LC(8.44f,-6.78f,1.061f);
        Beam(boat-Z*.562f,boat+Z*.562f,.291f,.099f,ox);
        foreach(int s in sides){
            Beam(boat+Z*s*.561f,boat+Z*s*.717f+Y*.11f,.254f,.081f,tileL);
            Block(boat+X*.112f*s+Y*.16f,.018f,.191f,.276f,cream);
            Line(boat+Z*s*.518f+Y*.084f,boat+Y*.541f,.041f,.006f,rope);
        }
        Block(boat+Y*.256f,.292f,.047f,.324f,glaze);
        Bar(boat+Y*.28f,boat+Y*.596f,.014f,gun);
        Face(boat+Y*.582f,boat+Y*.489f,boat+Y*.49f+Z*.184f,boat+Y*.572f+Z*.184f,ox);
        for(int j=0;j<7;j++){
            var p=LC(-4.83f+.134f*j,-4.612f,.891f);
            Bar(p-Z*.253f,p+Z*.277f,.014f,brass,6);
            Bar(p-Z*.331f,p-Z*.179f,.037f,j%2==0?glaze:ox);
        }
        foreach(int s in sides)for(int j=0;j<8;j++){
            var p=LC(s*3.11f,-4.63f,.893f);
            RingAt(p+Y*.018f*j,.225f,.016f,rope,24);
        }
        for(int j=0;j<48;j++){
            var p=LC(-5.72f+j*.211f,-6.5f,.671f);
            float height=Flake(.26f,.611f);
            Bar(p,p+Y*height,.091f,j%4==0?indigo:j%3==0?ox:cream,9);
            Bar(p+Y*.128f,p+Y*.166f,.097f,bronze,9);
        }
        StagePart("Players work",1);
        // Three folded box kites hung by the entrance. Bent diamond sections with open ends.
        for(int i=0;i<3;i++){
            var head=LC(-6.34f,-2.02f+i*1.24f,3.34f);
            for(int j=0;j<6;j++){
                Vector3 A(int q,int n)=>head+Rad(PI*q/3)*new[]{.061f,.541f,.201f,.062f}[n]-Y*new[]{0,.634f,1.89f,2.182f}[n];
                for(int n=0;n<3;n++){
                    var col=j%2==0?clothL:i==0?glaze:i==1?tileL:cushionL;
                    Face(A(j,n),A(j,n+1),A(j+1,n+1),A(j+1,n),col);
                    Bar(A(j,n),A(j,n+1),.019f,wood,6);
                    Bar(A(j,n),A(j+1,n),.021f,bronze,6);
                }
            }
            Bar(head,head+Y*.563f,.014f,rope);
            var end=head-Y*2.179f;
            Bar(end,end-Y*.279f,.025f,bronze);
            for(int j=0;j<9;j++)Bar(end-Y*.25f,end+Rad(j*PI/4.5f)*.069f-Y*.554f,.008f,ox,5);
        }
        Beam(LC(-6.34f,-2.91f,3.89f),LC(-6.34f,1.29f,3.89f),.173f,.169f,wood);
        foreach(float z in new[]{-2.84f,1.192f}){
            Block(LC(-6.34f,z,1.96f),.17f,3.92f,.19f,gun);
            Beam(LC(-6.34f,z,3.89f),LC(-3.54f,z>0?.31f:-1.72f,3.64f),.13f,.12f,copper);
        }
        StagePart("Retired kites",2);
        // One low rail-side reading shelf. Glide past the audience, then duck behind the archive.
        for(int k=0;k<4;k++){
            var p=LC(9.55f,-3.92f+k*.47f,1.04f);
            Bar(p,p-Y*1.04f,.034f,brass);Block(p,.61f,.078f,.469f,wood);
            var cup=p+Y*.05f;
            Drum(cup,cup+Y*.133f,.059f,.083f,k%2==0?glaze:cream,14,false);
            Bar(cup+Y*.09f,cup+Y*.093f,.071f,wood,14);
            Bar(cup+Y*.113f,cup+Y*.12f,.082f,bronze,14);
        }
        StagePart("Tea at the edge",3);
        routes.Add(("Toy boat",new[]{LC(7.4f,-2.96f),LC(7.4f,-6.78f),LC(6.27f,-7.88f)}));
        routes.Add(("Behind the archive",new[]{LC(6.27f,-7.88f),LC(-7.31f,-7.88f),LC(-7.31f,-7)}));
        routes.Add(("From the boat to the light",new[]{LC(7.4f,-6.78f),LC(5.62f,-5.59f),LC(2,-5.59f)}));
    }
 }
}
