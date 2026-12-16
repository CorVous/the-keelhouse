using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    readonly System.Random tidesRng=new System.Random(8820);
    float RollWr(float min,float max)=>Lerp(min,max,(float)tidesRng.NextDouble());
    static readonly Color[] wrackGreen={H("588631"),H("879933"),H("337354"),H("497627"),H("ACAA48")};
    // Broad folded blades with fixed holdfasts. Only the suspended tips carry a high flex value.
    void Frond(Vector3 start,Vector3 end,Vector3 bow,float wide,int i,bool afloat=false){
        float phi=RollWr(0,6.28f);
        var c=wrackGreen[i%5];
        int steps=afloat?16:8;
        Vector3[] Row(int j){
            float t=j/(float)steps;
            var d=end-start;
            float w=wide*(.08f+.92f*Pow(Sin(PI*t),.54f));
            var u=Rad(phi+t*1.34f);
            var mid=start+d*t+bow*Sin(t*PI)+u*w*.51f*Sin(14*t+phi);
            var across=Vector3.Cross((d+PI*bow*Cos(t*PI)).normalized,u).normalized;
            return new[]{mid-across*w,mid+u*w*.47f,mid+across*w};
        }
        var last=Row(0);
        for(int j=1;j<=steps;j++){
            var row=Row(j);int from=colors.Count;
            for(int k=0;k<2;k++)Face(last[k],row[k],row[k+1],last[k+1],k==0?c:Shade(c,.76f));
            if(afloat)for(int k=from;k<colors.Count;k++){
                int corner=(k-from)%4;
                var tint=colors[k];
                tint.a=(byte)(255*(j-(corner==0||corner==3?1:0))/steps);
                colors[k]=tint;
            }
            last=row;
        }
    }
    void WrackForest(){
        // A run of paired battered piles takes lateral thrust from the intake end of the spiral.
        for(int i=0;i<11;i++){
            float z=-36+i*7;
            var foot=Wr(CoveX(z)+5.4f,z,-18);
            var low=foot+P(.79f,16,0);
            var high=Wr(149.28f,z,11.49f-(z-12)*.17f-2);
            Drum(foot,low,1.59f,.968f,slate,12);
            Beam(low,high,1.12f,1.39f,marine);
            Beam(low,Wr(150,z,-16),.79f,.89f,bronze);
            foreach(int j in new[]{2,7,11,14}){
                float f=j/16f;
                var a=Vector3.Lerp(foot,low,f);
                Bar(a,a+Y*.32f,Lerp(1.59f,.968f,f)+.155f,copper,12);
            }
            if(i%2==0)for(int k=0;k<24;k++){
                var at=low+Rad(k*2.399f)*1.03f-Y*RollWr(.18f,4.61f);
                var outwards=(at-low);outwards.y=0;
                Drum(at-outwards*.21f,at+outwards*.19f,.25f,.12f,k%3==0?shell:stone,6);
            }
        }
        WrackPart("Encrusted piles",1,false);
        for(int j=0;j<68;j++){
            float z=RollWr(-42,39);
            float x=CoveX(z)+RollWr(1.54f,17.1f);
            var origin=Wr(x,z,RollWr(-14,-9));
            var crown=Wr(x+RollWr(-1,1.5f),z+RollWr(-1.42f,1.76f),RollWr(-4.04f,-.97f));
            Bar(origin-Y*11,origin,.105f,glaze,5);
            for(int k=0;k<5;k++){
                var start=Vector3.Lerp(origin,crown,k*.168f);
                Frond(start,crown+Rad(k*2.43f+j)*RollWr(.47f,1.63f),Rad(k*2.43f+j)*RollWr(.26f,.85f),RollWr(.12f,.42f),k+j,true);
            }
        }
        WrackPart("Kelp bed",10,false);
        // The bed slopes away from the glazing. The holdfasts break through the surface of the rock.
        for(int i=0;i<4;i++)for(int j=-7;j<7;j++){
            float z=j*6,x=128+i*13;
            Vector3 V(int a,int b)=>Wr(x+13*a,z+6*b,-17.13f+.91f*Sin((i+a)*4.21f+(j+b)*3.41f)+1.2f*(1-i-a));
            Face(V(0,0),V(0,1),V(1,1),V(1,0),slate);
            if(i==0)Face(V(0,1),V(0,0),V(0,0)-X*63,V(0,1)-X*63,slate);
        }
        WrackPart("Reef apron",7,false);
    }
 }
}
