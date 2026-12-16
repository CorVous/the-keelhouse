using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    void Arcade(){
        // Shared rooms face the basin. Slatted lower doors let the spray drain out.
        float d=poolLevel;
        Vector3 B(float x,float h,float z)=>Bath(x,d+h,z);
        var iris=H("22557B");var lagoon=H("299295");
        Block(B(2.25f,1.89f,-27),.58f,3.78f,29,cream);
        Block(B(6.4f,3.77f,-27),9.57f,.47f,30.77f,cream);
        Block(B(6.4f,4.06f,-27),10,.19f,31,lagoon);
        foreach(int s in sides){
            var p=B(4.39f,0,-27+14.39f*s);
            Block(p+Y*1.83f,4.68f,3.66f,.46f,shell);
            Block(p+Y*3.39f+X*4.17f,4.31f,.57f,.44f,iris);
            Block(p+Y*1.51f+Z*.27f*s,4.78f,1.81f,.12f,iris);
            Lettering(s==1?"TOWELS":"WASH",p+Y*1.58f+Z*.35f*s,-s*X,.77f,cream);
        }
        for(int j=0;j<=8;j++){
            float z=-39.82f+3.21f*j;
            Block(B(4.42f,1.62f,z),4.35f,3.27f,.18f,cream);
            Block(B(6.65f,1.64f,z),.27f,3.29f,.44f,iris);
            if(j==8)continue;
            float mid=z+1.605f;
            Block(B(6.48f,1.21f,z+.61f),.146f,2.38f,1.04f,j%2==0?lagoon:iris);
            Block(B(6.55f,2.94f,mid),.27f,.46f,3.24f,lagoon);
            for(int i=0;i<=j;i++)Block(B(6.704f,2.93f,mid+(i-.5f*j)*.218f),.076f,.25f,.094f,salt);
            for(int i=0;i<7;i++)Block(B(6.57f,.45f+i*.212f,z+.61f),.04f,.055f,.91f,glaze);
            var a=B(6.63f,1.28f,z+1.06f);
            Bar(a,a+X*.11f,.065f,brass);
            WorkTable(B(3.39f,0,mid),.72f,2.54f,.44f,wood);
            Bar(B(3.04f,2.2f,mid-1.46f),B(3.04f,2.2f,mid+1.47f),.044f,bronze);
            foreach(int t in sides){
                var k=B(3.04f,2.19f,mid+.56f*t);
                Bar(k,k-Y*.17f,.022f,brass);Bar(k-Y*.17f,k-Y*.106f+X*.11f,.018f,brass);
            }
            if(j==2||j==5||j==7){
                var tie=B(3.16f,2.15f,mid+.51f);
                for(int k=0;k<9;k++){
                    Vector3 Cloth(int i,float h)=>tie+P(.042f*Sin(i*2.6f)+.021f*h,-h,(i-4.5f)*.091f);
                    Face(Cloth(k,0),Cloth(k,1.23f),Cloth(k+1,1.23f),Cloth(k+1,0),j==2?ochre:jade);
                    Face(Cloth(k,.99f)+X*.009f,Cloth(k,1.06f)+X*.009f,Cloth(k+1,1.06f)+X*.009f,Cloth(k+1,.99f)+X*.009f,cream);
                }
                foreach(int t in sides){
                    var shoe=B(3.97f,0,mid+.14f*t);
                    Block(shoe+Y*.044f,.34f,.07f,.148f,ox);
                    Block(shoe+Y*.101f+X*.045f,.085f,.05f,.151f,bone);
                }
            }
            routes.Add(("Changing room "+(j+1),new[]{B(8.72f,0,mid+.32f),B(5.25f,0,mid+.32f)}));
        }
        routes.Add(("Pool arcade",new[]{B(8.7f,0,-39),B(8.7f,0,-14),B(8.7f,0,-9),B(0,0,-9)}));
        LidoPart("Eight dressing bays",0);
        for(int i=0;i<6;i++){
            var a=B(10.69f,0,-39+i*4.86f);
            Bar(a,a+Y*3.67f,.129f,iron,8);
            Bar(a+Y*.25f,a+Y*.64f,.181f,bronze,8);
            if(i%2==1)continue;
            var pos=a+Y*3.27f+Z*1.91f;
            Bar(pos,pos+Y*.37f,.048f,bronze);
            Bar(pos-Y*.194f,pos,.297f,lamp,14);
            Bar(pos,pos+Y*.08f,.341f,gun,14);
        }
        LidoPart("Dressing lamps",2);
        // A dry path to the roof carries the hose reels and gives an extra viewing spot.
        Span("Sun apron incline",new[]{B(-4,0,-12),B(-4,0,-16),B(-4,4.15f,-31),B(-4,4.15f,-34),B(-2,4.15f,-36),B(1.69f,4.15f,-36)},2.63f,.61f,0);
        routes.Add(("Apron turn",new[]{B(0,0,-8),B(-4,0,-8),B(-4,0,-13)}));
        routes.Add(("Roof of the bays",new[]{B(1.06f,4.15f,-36),B(6,4.15f,-36),B(6,4.15f,-14)}));
        Rail(B(1.55f,4.15f,-42.4f),B(1.55f,4.15f,-37.4f));
        Rail(B(1.55f,4.15f,-34.6f),B(1.55f,4.15f,-11.6f));
        foreach(int s in sides)Rail(B(1.55f,4.15f,-27+s*15.4f),B(11.19f,4.15f,-27+s*15.4f));
        Rail(B(11.19f,4.15f,-42.4f),B(11.19f,4.15f,-11.6f));
        foreach(float z in new[]{-26,-31,-34.6f}){
            var a=B(-4,0,z);
            Bar(a,a+Y*(z==-26?1.99f:3.67f),.34f,gun);
        }
        for(int j=0;j<5;j++){
            var p=B(8.22f,4.15f,-37.32f+j*4.97f);
            WorkTable(p,2.29f,.9f,.42f,plank);
            Beam(p-X*1.02f+Y*.44f,p-X*1.49f+Y*1.12f,.92f,.16f,plank);
            Block(p+Y*.51f,1.86f,.146f,.81f,j%2==0?jade:ox);
            Block(p+P(-.65f,.615f,0),.41f,.169f,.75f,bone);
        }
        LidoPart("Sun apron",5);
    }
 }
}
