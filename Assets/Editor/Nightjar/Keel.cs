using System;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Nightjar
{
    internal sealed partial class District
    {
        // The rectangular rim is the boundary of the reservoir. Two dry sills
        // under each bank carry the weight of the terraces to the outer caisson.
        // Retain the closed-rim variant for the original harbour scene.
        internal void Keel(bool open=false)
        {
            foreach(int side in new[]{-1,1})
            {
                float X(float d) => Shore(side,0,d);
                Zone(side<0?"Soundings - the night ferry":"Underwood - galleries below the forest",X(90),0,10);
                Deck("Rim walk",slate,Min(X(128),X(134)),Max(X(128),X(134)),-178,209,0,1);
                float door=side<0?-42:62;
                if(open)
                {
                    Guard(X(133.78f),-178,387,0,true,door-3,door+3);
                    Box("Retaining rim",mist,X(134),-3.46f,(door-3-178)/2,1.46f,9,door-3+178);
                    Box("Retaining rim",mist,X(134),-3.46f,(209+door+3)/2,1.46f,9,209-door-3);
                }
                else
                {
                    Box("Retaining rim",mist,X(134),-3.46f,15.5f,1.46f,9,387);
                    Fence(X(133.78f),-178,X(133.78f),209);
                }
                Guard(X(128.13f),-178,387,0,true,-45,-39,59,65);
                for(int i=0;i<5;i++)
                {
                    float d=45+i*20;
                    float h=22*(i+1);
                    float x=X(d);
                    for(int j=0;j<10;j++)
                    {
                        float z=-98.5f+j*24;
                        Box("Caisson",mist,x,h/2-3,z,4.83f,h+4,4.5f);
                        Box("Shadow line",iron,x,h-4.72f,z,6.11f,1.21f,5.91f,false);
                        Box("Scour protection",stone,x,1,z,5.75f,6,5.77f);
                        Box("Survey enamel",j%2==1?tile:pearl,x,.74f,z,5.87f,.43f,5.87f,false);
                        if(i>0)
                        {
                            Beam("Raker",pine,P(x,h-1.8f,z),P(X(d-20),h-23,z),1.67f,1.27f);
                            Box("Truss bearing",iron,x,h-1.87f,z,14.28f,2.38f,4.1f,false);
                        }
                        if(j<9) Arc("Arched brace",stone,P(x,h-12,z+12),Vector3.forward,12,10.82f,1.72f,3.3f,10);
                    }
                    // The two half-tide crosscuts stay clear of the water at high stand.
                    foreach(float z in new[]{-42,62})
                    {
                        Box("Footing",iron,x,-1.25f,z,1.9f,1.62f,5.88f);
                        Lamp(x,0,z-2.78f,3);
                        for(int q=0;q<3;q++)
                        {
                            float offset=(q-1)*3;
                            float drop=8+4*Sin(.03f*x+q+z);
                            float u=x+offset;
                            float dZ=z+(side<0?8:-8);
                            Box("Suspension point",pine,u,h-1.44f,dZ,2.54f,1.12f,2.64f,false);
                            Drum("Mineral thread",iron,u,(drop+h-1.35f)/2,dZ,.092f,h-1.35f-drop);
                            for(int k=0;k<4;k++)
                                Drum("Sounding bladder",k==2?lamp:(side<0?pearl:reed),u,drop+.74f*k,dZ,.49f+.47f*Sin((k+1)*.68f),.83f);
                        }
                    }
                }
                foreach(float z in new[]{-42,62})
                {
                    Walk(P(X(34),0,z),P(X(84),0,z),6,oak);
                    Walk(P(X(96),0,z),P(X(128),0,z),6,oak);
                    Deck("Night ferry",pine,Min(X(84),X(96)),Max(X(84),X(96)),z-6,z+6,0,.72f);
                    foreach(int s in new[]{-1,1})
                    {
                        Bench(X(90),0,z+4.7f*s,6,s==1?180:0);
                        Fence(X(84),z+5.87f*s,X(96),z+5.87f*s);
                        foreach(float d in new[]{84.3f,95.7f})
                            Box("Ferry pile",iron,X(d),.64f,z+5.6f*s,.53f,5.25f,.53f);
                    }
                    // The entire crew can read the same resonating note here.
                    for(int k=-2;k<=2;k++)
                        Drum("Tuning bowl",k==0?lamp:copper,X(90+k),1.01f,z-3.19f,.39f,.22f);
                    Box("Soundboard",oak,X(90),.47f,z-3.19f,5.71f,.94f,1.26f);
                }
                for(int j=0;j<15;j++)
                {
                    float z=-166+j*25.61f;
                    if(z< -108||z>129) Box("Stone dolphin",stone,X(131),-2,z,5.93f,3,3.75f);
                    Lamp(X(133),0,z,4.56f);
                }
            }
            foreach(int sign in new[]{-1,1})
            {
                float z=sign<0?-181:212;
                Zone(sign<0?"Back of the pipes - the salt road":"Porcelain shore - the long breakwater",35,0,z);
                Deck("Breakwater",stone,-218,288,z-3,z+3,0,1.1f);
                if(open)
                {
                    float door=sign<0?35:9.5f;
                    Guard(-217.84f,z+2.85f*sign,505.68f,0,false,door-3,door+3);
                    Box("Wave return",slate,(-218+door-3)/2,-3.49f,z+3*sign,door-3+218,9,1.46f);
                    Box("Wave return",slate,(288+door+3)/2,-3.49f,z+3*sign,288-door-3,9,1.46f);
                }
                else
                {
                    Box("Wave return",slate,35,-3.49f,z+3*sign,506,9,1.46f);
                    Fence(-217.84f,z+2.85f*sign,287.84f,z+2.85f*sign);
                }
                foreach(int s in new[]{-1,1})
                {
                    float x=s<0?-217.86f:287.86f;
                    Fence(x,z-3,x,z+3);
                }
                if(sign>0)
                {
                    Guard(-212,209.16f,494,0,false,20.5f,26.5f);
                    Walk(P(23.5f,0,203),P(23.5f,0,209),6,stone);
                }
                else Fence(-212,-178.14f,282,-178.14f);
                for(int j=0;j<20;j++)
                {
                    float x=-202+25*j;
                    Box("Breakwater tooth",stone,x,-1.56f,z,3,2.31f,5.7f);
                    Lamp(x,0,z+sign*1.96f,3.32f);
                    if(j%3==0)
                    {
                        Box("Watch canopy",sign<0?pine:clay,x,5,z,13,.47f,7.54f);
                        foreach(int s in new[]{-1,1})
                            foreach(int t in new[]{-1,1})
                                Box("Canopy post",iron,x+5.82f*s,2.4f,z+2.12f*t,.31f,4.89f,.32f);
                        Bench(x,0,z+1.83f*sign,6,sign<0?0:180);
                    }
                }
            }
        }
        internal static void KeelVisits(Action<string,Vector3[]> route)
        {
            foreach(int sign in new[]{-1,1})
            {
                Vector3 K(float d,float z)=>W(sign,0,d,z);
                foreach(float z in new[]{-42,62})
                    route("Crosscut "+sign+" / "+z,new[]{K(24,z),K(131,z)});
                route("Dry sill "+sign,new[]{K(131,-181),K(131,212)});
                float end=sign<0?-181:212;
                route("Rim "+sign,new[]{P(-215,0,end),P(285,0,end)});
            }
            route("Potters' back door",new[]{P(23.5f,0,212),P(23.5f,0,200),P(23.5f,0,172)});
        }
    }
}
