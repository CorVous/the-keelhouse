using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    void PortRoom(){
        // The dry room, open toward the capstan, with long windows over all three ways.
        foreach(float x in new[]{9.3f,14.1f,18.9f}){
            foreach(float d in new[]{10.75f,19.55f}){
                var p=CP(x,d);
                Block(p+Y*1.62f,.22f,3.24f,.22f,marine);
                Beam(p+Y*3.17f,CP(x,15.15f,4.99f),.17f,.19f,wood);
                Beam(p+Y*1.97f,CP(x,15.15f,4.99f),.133f,.14f,wood);
            }
        }
        foreach(float d in new[]{10.75f,19.55f}){
            Block(CP(14.1f,d,.557f),9.6f,1.114f,.19f,shell);
            Block(CP(14.1f,d,2.85f),9.6f,.698f,.194f,shell);
            Block(CP(14.1f,d,1.097f),9.6f,.107f,.334f,cork);
            for(int j=0;j<15;j++)Block(CP(9.62f+j*.64f,d,1.826f),.062f,1.474f,.139f,marine);
            Block(CP(14.1f,d,2.347f),9.6f,.057f,.112f,wood);
        }
        Block(CP(18.92f,15.15f,1.61f),.194f,8.85f*.364f,8.89f,shell);
        Block(CP(9.3f,12.325f,1.61f),.194f,3.22f,3.155f,shell);
        Block(CP(9.3f,18.19f,1.61f),.194f,3.22f,2.77f,shell);
        Block(CP(9.3f,15.34f,2.89f),.194f,.66f,3.06f,shell);
        foreach(float x in new[]{9.3f,18.9f}){
            var c=CP(x,15.15f,4.91f);var a=CP(x,10.64f,3.12f);var b=CP(x,19.66f,3.12f);
            Face(c,a,b,c,wood);
            for(int j=0;j<=18;j++){
                float d=10.75f+j*8.8f/18;
                if(x<10&&d>13.97f&&d<16.78f)continue;
                Block(CP(x,d,1.6f),.264f,3.2f,.056f,wood);
            }
        }
        foreach(float d in new[]{13.91f,16.8f})Block(CP(9.3f,d,1.567f),.348f,3.134f,.173f,ivy);
        CapePart("Spare berth",0);
        foreach(int s in sides){
            var a=CP(13.96f,15.15f,5.09f);
            var b=CP(13.96f,15.15f+5.17f*s,3);
            Beam(a,b,11.51f,.199f,marine);
            for(int j=0;j<=28;j++){
                var step=X*(j-14)*.408f;
                Beam(a+step,b+step,.047f,.27f,gun);
            }
            Bar(b-X*5.86f,b+X*5.86f,.139f,bronze,10);
        }
        var apex=CP(14,15.15f,5.12f);
        Bar(apex-X*5.89f,apex+X*5.86f,.159f,gun,12);
        CapePart("Storm roof",1);
        foreach(float d in new[]{12.42f,15.15f,17.88f}){
            var p=CP(18.126f,d);
            foreach(int s in sides){
                Block(p+Z*s*1.19f+Y*1.25f,1.39f,2.5f,.111f,wood);
                Block(p+Z*s*1.19f+Y*.33f,1.4f,.66f,.144f,marine);
            }
            for(int j=0;j<2;j++){
                var bed=p+Y*(.39f+1.21f*j);
                Block(bed,1.34f,.139f,2.33f,cork);
                Block(bed-X*.65f+Y*.119f,.12f,.17f,2.33f,wood);
                if(j==1)Block(bed-X*.66f+Y*.296f,.089f,.387f,1.28f,ivy);
            }
            Block(p+Y*.21f,1.33f,.32f,2.27f,umber);
            Bar(p-X*.678f+Y*.19f,p-X*.73f+Y*.19f,.079f,brass);
        }
        WorkTable(CP(13,18.74f),4.25f,1.27f,.85f,plank);
        WorkTable(CP(12.75f,17.45f),3.36f,.46f,.441f,wood);
        WorkTable(CP(13.64f,11.44f),5.67f,1,.88f,wood);
        WorkTable(CP(8.58f,12.57f),1.11f,2.13f,.844f,wood);
        foreach(float h in new[]{.14f,.67f})Block(CP(13.6f,11.47f,h),5.55f,.062f,.931f,umber);
        CapePart("Bunk timbers",0);
        foreach(float d in new[]{12.42f,15.15f,17.88f})for(int j=0;j<2;j++){
            var p=CP(18.126f,d,.562f+1.21f*j);
            Block(p,1.21f,.196f,2.265f,canvasWhite);
            Block(p+Z*.834f+Y*.161f,1.01f,.164f,.427f,shell);
            var quilt=j==1?ivy:d==15.15f?ox:indigo;
            for(int i=0;i<19;i++){
                Vector3 Fold(int k)=>p+Y*(.139f+.021f*Sin(k*1.73f+d*3)+.013f*Cos(k*3)) +Z*(-1.12f+k*.086f);
                var a=Fold(i);var b=Fold(i+1);
                Face(a-X*.634f,b-X*.634f,b+X*.612f,a+X*.612f,i==14||i==16?cream:quilt);
                Face(a-X*.634f,b-X*.634f,b-X*.642f-Y*.169f,a-X*.642f-Y*.169f,quilt);
            }
        }
        // Three spaces at the boot rack belong to the outgoing crew.
        for(int i=0;i<6;i++)foreach(int s in sides){
            var p=CP(11.37f+i*.895f+.112f*s,11.61f,.181f);
            if(i==0||i==2||i==5)continue;
            Block(p+Y*.064f,.174f,.117f,.411f,marine);
            Drum(p+Z*.083f+Y*.086f,p+Z*.083f+Y*.443f,.077f,.094f,i==3?ox:gun,9);
            Bar(p+Z*.083f+Y*.43f,p+Z*.083f+Y*.463f,.1f,dory,9);
        }
        for(int j=0;j<6;j++){
            var q=CP(11.37f+j*.895f,11.946f,.763f);
            Block(q,.503f,.134f,.041f,marine);
            Lettering(new[]{"TERN","COD","FIN","SKATE","GULL","RAY"}[j],q-Z*.026f,X,.086f,cream);
        }
        var peg=CP(9.04f,18.03f,2.41f);
        Bar(peg-X*.149f,peg+X*.26f,.038f,gun);
        Bar(peg,peg-Y*.169f,.026f,bronze,8);
        for(int j=0;j<6;j++)Bar(peg-Y*(.463f+j*.191f)-X*.206f,peg-Y*(.463f+j*.191f)-X*.074f,.027f,brass,7);
        Vector3 Draped(int k,int row){
            float a=k*PI/12;float t=row/13f;
            return peg-Y*(t*1.69f+.096f)+Z*Sin(a)*(.26f+.19f*Sin(t*PI*.83f)+.12f*t)
                +X*(Cos(a)*(.083f+.041f*t)+.033f*Sin(7*a+2*t)-.074f*t);
        }
        for(int j=0;j<13;j++)for(int k=0;k<24;k++)Face(Draped(k,j),Draped(k+1,j),Draped(k+1,j+1),Draped(k,j+1),j==11?cream:dory);
        foreach(int s in sides){
            var elbow=peg+Z*.528f*s-Y*.575f-X*.113f;
            var cuff=peg+Z*.39f*s-Y*1.28f-X*.19f;
            Drum(peg-Y*.286f+Z*.272f*s,elbow,.178f,.122f,dory,12);
            Drum(elbow,cuff,.122f,.111f,dory,12);
            Bar(cuff,cuff-Y*.079f,.112f,marine,12);
        }
        Drum(peg-Y*.32f,peg-Y*.09f,.223f,.094f,ochre,14);
        var desk=CP(8.58f,12.57f,.846f);
        Block(desk,.849f,.018f,1.39f,cream);
        Block(desk-X*.443f-Y*.21f,.021f,.429f,1.39f,cream);
        foreach(int s in sides)Block(desk-X*.457f-Y*.21f+Z*.518f*s,.016f,.429f,.059f,ox);
        CapePart("Returning crew",3,false);
        var flask=desk+Z*.32f;
        Bar(flask,flask+Y*.366f,.092f,gun,18);Bar(flask+Y*.34f,flask+Y*.402f,.097f,brass,18);
        Stoneware(desk-Z*.167f+Y*.024f,.141f,shell);
        var log=CP(13.4f,18.73f,.869f);
        Block(log,1.46f,.037f,.93f,bone);
        for(int i=0;i<12;i++)Block(log+Y*.021f+Z*(i*.065f-.364f),1.36f,.004f,.009f,tide);
        for(int i=0;i<7;i++)Block(log+Y*.022f+X*(i*.209f-.62f),.007f,.005f,.833f,ox);
        Bar(log+Y*.044f-X*.54f,log+Y*.044f-X*.81f+Z*.29f,.022f,ochre);
        foreach(float x in new[]{11.44f,12.17f,14.84f})Stoneware(CP(x,18.71f,.859f),.161f,x>14?ox:glaze);
        foreach(var a in new[]{CP(13.4f,14.3f,2.41f),CP(8.31f,18.9f,2.36f)}){
            Bar(a+Y*.24f,a+Y*(a.x>1170?2.21f:.76f),.026f,brass);
            Lantern(a,false);
        }
        foreach(float d in new[]{11.33f,14.04f,16.79f}){
            foreach(int s in sides)Bar(CP(17.17f,d+s*.216f),CP(17.47f,d+s*.216f,2.45f),.034f,brass,8);
            for(int i=0;i<6;i++){
                var q=CP(17.17f+.037f*i,d,.177f+i*.342f);
                Bar(q-Z*.24f,q+Z*.24f,.029f,bronze,8);
            }
        }
        for(int i=0;i<8;i++){
            var p=log-Y*.001f+X*(-.58f+i*.165f);
            for(int j=0;j<7;j++)if((i+j+2*i*j)%7<3){
                var q=p+Z*(j*.065f-.091f)+Y*.028f;
                Beam(q,q+Z*.031f+X*.053f,.012f,.005f,indigo);
                Beam(q+Z*.031f+X*.053f,q-Z*.015f+X*.094f,.011f,.005f,indigo);
            }
        }
        CapePart("Watch log",4,false);
        routes.Add(("Spare berth",new[]{CP(5.5f,15.3f),CP(10.27f,15.3f),CP(16.58f,15.3f),CP(16.58f,18.33f),CP(16.58f,12.14f)}));
        routes.Add(("Boot rack",new[]{CP(14,15.31f),CP(14,12.68f),CP(10,12.68f),CP(10.15f,15)}));
        routes.Add(("Shift book",new[]{CP(15,15.33f),CP(15.94f,17.5f),CP(15.97f,18.88f),CP(15.97f,15.43f)}));
        routes.Add(("Tea before dawn",new[]{CP(5.5f,12),CP(7.33f,12.51f),CP(7.32f,18.06f)}));
    }
 }
}
