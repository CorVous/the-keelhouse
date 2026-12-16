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
    void ReefGarden(){
        var rnd=new System.Random(812397);
        float R()=> (float)rnd.NextDouble();
        // The intake's stone surge arcade stands on the seabed beyond the cleaning rock.
        for(int i=-4;i<=4;i++){
            float x=i*18,z=47;
            Block(Atoll(x,z,-19.23f),4.11f,27.62f,5.49f,slate);
            Block(Atoll(x,z,-8.72f),5.47f,1.18f,6.02f,verdSea);
            if(i==4)break;
            for(int j=0;j<18;j++){
                Vector3[] Stone(int k){
                    float u=k*PI/18;
                    float a=x+9-7*Cos(u);
                    return new[]{Atoll(a,z-2.71f,-8.76f+7*Sin(u)),Atoll(a,z+2.71f,-8.76f+7*Sin(u)),Atoll(a,z+2.71f,1.38f),Atoll(a,z-2.71f,1.38f)};
                }
                Join(Stone(j),Stone(j+1),j%2==0?H("596C64"):H("657871"));
            }
            Block(Atoll(x+1,z,-4.27f),2.08f,11.42f,5.43f,slate);
            Block(Atoll(x+17,z,-4.27f),2.08f,11.42f,5.43f,slate);
        }
        foreach(int s in sides){
            for(int j=0;j<3;j++){
                float z=6+j*16;
                Drum(Atoll(s*72,z,-32),Atoll(s*72,z,1.42f),2.71f,1.92f,slate,10);
            }
        }
        ShorePart("Sea arcade",3,true);
        Block(Atoll(0,47,1.64f),150,.72f,6,stone);
        foreach(int s in sides)Block(Atoll(72*s,23.59f,1.64f),5.4f,.72f,40.88f,stone);
        ShorePart("Crest of the outer comb",8,true);
        foreach(int s in sides){
            var a=Atoll(72*s,0,2);
            foreach(int side in sides)Rail(a+X*side*2.62f+Z*3.22f,a+X*side*2.62f+Z*44);
            Rail(Atoll(75*s,44,2),Atoll(75*s,50,2));
            routes.Add(("Gauging walk "+s,new[]{a,a+Z*7,a+Z*47,Atoll(0,47,2)}));
        }
        Rail(Atoll(-75,50,2),Atoll(75,50,2));Rail(Atoll(-69,44,2),Atoll(69,44,2));
        for(int i=-4;i<=4;i++){
            var c=Atoll(i*18,49.61f,2);
            Drum(c,c+Y*1.41f,.279f,.177f,verdSea,12);
            Bar(c+Y*1.36f,c+Y*1.77f,.18f,new Color(1,.51f,.12f,.02f),12);
            Drum(c+Y*1.77f,c+Y*1.94f,.28f,.081f,gun,12);
        }
        ShorePart("Sounding line",1,true);
        // A real seabed slopes away beneath the footing. Corals are rooted on carbonate ledges.
        float Bed(float x,float z)=>-18.33f-.062f*Abs(x)-.071f*Abs(z)+1.7f*Sin(.24f*x+.037f*z)+.8f*Cos(x-z);
        Vector3 Sand(float x,float z)=>Atoll(x,z,Bed(x,z));
        for(int i=-36;i<36;i++)for(int j=-15;j<=48;j++){
            float x=i*4,z=j*4;
            Face(Sand(x,z),Sand(x,z+4),Sand(x+4,z+4),Sand(x+4,z),H("9A9782"));
        }
        ShorePart("Shoal bed",3,true);
        void Bommie(float x,float z,float y,float r,int seed){
            Vector3[] Ring(int k){
                float h=k/11f;var row=new Vector3[17];
                for(int j=0;j<17;j++){
                    float a=j*PI*2/17;
                    float w=r*(1.41f-.76f*h+.17f*Sin(h*15+seed)+.127f*Sin(a*3+seed+h*2)+.093f*Cos(a*8+h*13));
                    row[j]=Atoll(x,z,Lerp(-24,y,h))+Rad(a)*w+Y*.12f*r*Sin(5*a+seed);
                }
                return row;
            }
            for(int k=0;k<11;k++)Join(Ring(k+1),Ring(k),k<9?H("52504B"):H("766552"));
            Cap(Ring(11),H("878053"),false);
        }
        Bommie(-3.39f,11.7f,-7.55f,1.94f,1);Bommie(1.18f,12.88f,-8.12f,2.1f,6);
        Bommie(4.41f,10.31f,-8.57f,1.44f,2);Bommie(-.61f,9.44f,-8.94f,1.26f,5);
        for(int i=0;i<30;i++){
            float x=-60+120*R();float z=18+22*R();
            if(Abs(x)<8)z+=11;
            Bommie(x,z,-5.3f-7*R(),2.1f+3.12f*R(),i);
        }
        var bank=ShorePart("Limestone stacks",3);SmoothStone(bank.GetComponent<MeshFilter>().sharedMesh);
        void Fan(Vector3 p,float r,float theta){
            var u=Rad(theta);var v=Rad(theta+1.571f);
            void Twig(Vector3 a,float yaw,float size,int depth){
                var b=a+size*(u*Sin(yaw)+Y*Cos(yaw)+v*(.31f*R()-.15f));
                var color=depth<2?H("FA7144"):depth==2?H("DF4025"):H("95251E");
                Drum(a,b,.053f*size,.041f*size,color,4,false);
                if(depth==0)return;
                Twig(b,yaw*.89f-.21f-R()*.36f,size*(.79f+.11f*R()),depth-1);
                Twig(b,yaw*.89f+.2f+R()*.34f,size*(.79f+.11f*R()),depth-1);
            }
            Twig(p,.039f,r*.29f,6);
        }
        void Plate(Vector3 p,float w){
            var c=R()>.53f?H("CF8130"):H("F39C41");
            Vector3 Ring(int i,float k){
                float a=i*PI/8;
                return p+w*(Rad(a)*k*(1+.09f*Sin(7*a+p.x)) +Y*k*(.08f+.132f*k+.072f*Cos(4*a+4*p.z)));
            }
            for(int i=0;i<16;i++){
                Face(p,Ring(i+1,.9f),Ring(i,.9f),p,c);
                Face(Ring(i,.9f),Ring(i+1,.9f),Ring(i+1,1),Ring(i,1),H("FCD895"));
                Face(Ring(i,1),Ring(i+1,1),p-.07f*Y,p-.07f*Y,wineSea);
            }
        }
        foreach(var p in new[]{Atoll(-3.39f,11.7f,-7.62f),Atoll(1.18f,12.88f,-8.18f),Atoll(4.41f,10.31f,-8.62f),Atoll(-.61f,9.44f,-9.05f)}){
            for(int i=0;i<32;i++){
                float a=i*2.399f;var q=p+Rad(a)*(.25f+R()*1.13f)+Y*(.31f*R()-.13f);
                if(i%6==0)Fan(q-Y*.24f,.63f+R()*.84f,1.34f*R()-.7f);
                else Plate(q,.26f+R()*.45f);
            }
        }
        ShorePart("Fans and table corals",3);
    }
 }
}
