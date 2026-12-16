using UnityEngine;
using static UnityEngine.Mathf;

namespace Nightjar
{
    internal sealed partial class District
    {
        void Waterways()
        {
            foreach(int dir in new[]{-1,1})
            {
                float z=End(dir);
                Zone(dir<0?"South aqueduct - windward towpath":"North aqueduct - potters' cut",35,22,z);
                Deck("Aqueduct bed",stone,-98,168,z-6,z+6,22,2);
                Box("Suspended canal",pond,35,22.027f,z+dir*3.94f,265.98f,.05f,3.17f,false);
                float[] ports=dir<0?new float[]{-62.5f,-57.5f,32.5f,37.5f,127.5f,132.5f}:new float[]{-51,-45,32,38,115,121};
                Guard(-98,z+dir*5.84f,266,22,false,ports);
                Fence(-98,z-dir*5.83f,168,z-dir*5.83f,22);
                for(int i=0;i<3;i++)
                {
                    float x=(ports[2*i]+ports[2*i+1])/2;
                    Walk(P(x,22,z+dir*6),P(x,22,z+dir*(dir>0?12:13)),ports[2*i+1]-ports[2*i],tile);
                    Deck("Canal crossing",oak,x-2.8f,x+2.8f,z+(dir<0?-5.69f:2.21f),z+(dir<0?-2.21f:5.69f),22.065f,.06f);
                }
                for(int i=0;i<=10;i++)
                {
                    float x=-95+26*i;
                    if((Abs(x-87)>5 && dir>0) || (Abs(x-35)>5 && dir<0))
                    {
                        Box("Aqueduct buttress",mist,x,8,z,4.4f,23.6f,8.7f);
                        Box("Springer",slate,x,18.95f,z,7.4f,2.15f,10.4f);
                    }
                    if(i<10 && (dir<0 || i!=6 && i!=7))
                        Arc("Relieving arch",stone,P(x+13,9,z),Vector3.right,13,10.42f,1.45f,6.9f,12);
                    Box("Capstan",iron,x,22.46f,z-dir*4.62f,.84f,.92f,.84f);
                    Lamp(x,22,z-dir*5.62f,3.2f);
                    if(i%3==0) Bench(x+2.34f,22,z-dir*4.54f,3.25f,dir<0?180:0);
                }
            }
            Zone("Gate crown - wire ferry and wind harp",-68,66,10);
            Deck("Gate crown",stone,-73,-63,-96,118,66,1.23f);
            Deck("South wire bridge",iron,-138,-63,-104,-96,66);
            Guard(-138,-96,75,66,false,-73,-63);
            Fence(-138,-103.86f,-63,-103.86f,66);
            Fence(-63.2f,-104,-63.2f,118,66);
            Fence(-72.84f,-96,-72.84f,118,66);
            Deck("High conduit",tile,-138,208,118,126,66,1.03f);
            Guard(-138,118,346,66,false,-73,-63);
            Fence(-138,125.84f,208,125.84f,66);
            for(int i=0;i<8;i++)
            {
                float z=-88+i*26;
                foreach(int s in new[]{-1,1})
                {
                    float x=-68+4*s;
                    Drum("Harp bollard",pine,x,69.32f,z,.43f,6.64f,true);
                    if(i>0)
                        for(int k=0;k<4;k++)
                            Beam("Harp string",k==0?pearl:copper,P(x,69.63f+k*.7f,z-26),P(x,69.63f+k*.7f,z),.068f,.068f);
                }
                if(i%2==0) Bench(-71.4f,66,z+6,5,90);
            }
            for(int i=0;i<7;i++)
            {
                float x=-121+i*51;
                Box("Truss shoe",slate,x,62.5f,122,3,5.3f,7.92f,false);
                foreach(int sign in new[]{-1,1})
                {
                    if(i<6)
                    {
                        float z=122+3*sign;
                        Beam("Bowstring",iron,P(x,64,z),P(x+25.5f,57.4f,z),.48f,1.3f);
                        Beam("Bowstring",iron,P(x+25.5f,57.4f,z),P(x+51,64,z),.48f,1.3f);
                        Box("Hanger",iron,x+25.5f,61,z,.44f,8,.46f,false);
                    }
                }
                if(i>0 && i<6) Box("North riser",stone,x,39,125.53f,3.6f,43,1.23f,false);
            }
        }

        // Clear spans have open undersides. Each arch carries a traversable deck,
        // with diagonal loads resolved into the abutments and the counter-arches.
        void Spines()
        {
            for(int row=0;row<4;row++)
            {
                float z=-42+52*row;
                Zone(new[]{"Wintering bridge","Meridian bridge","Freight spine","Sky rookery"}[row],35,132,z);
                float a=row==1?-198:-204, b=row==1?268:274;
                Deck("Crown walk",stone,a,b,z-4,z+4,132,2);
                foreach(int s in new[]{-1,1})
                {
                    float face=z+s*2.98f;
                    Arc("Cast rib",mist,P(35,-2,face),Vector3.right,114,129,3.18f,1.91f,56);
                    for(int j=-10;j<=10;j++)
                    {
                        float x=35+11*j;
                        float h=129*Sqrt(1-Pow(11*j/114f,2))-2;
                        Box("Spandrel",slate,x,(131+h)*.5f,face,1.46f,131-h,1.26f,false);
                        if(j%2==0) Box("Inspection lens",lamp,x,128.88f,face,.96f,1.4f,1.57f,false);
                    }
                    foreach(int sign in new[]{-1,1})
                    {
                        float x=35+sign*114;
                        Box("Spring block",stone,x,4.5f,face,6.3f,15,2.13f);
                        for(int k=0;k<5;k++)
                        {
                            float xx=x+sign*(15+20*k),floor=22*k;
                            if(row==1 && k==4) continue;
                            Box("Fly pier",mist,xx,(130+floor)*.5f,face,1.46f,130-floor,1.28f);
                            Beam("Knee",iron,P(xx,112+3*k,face),P(xx-sign*14,130,face),.9f,1.32f);
                        }
                    }
                    bool inside=(row>0&&s<0)||(row<3&&s>0);
                    if(!inside) Fence(a,z+3.86f*s,b,z+3.86f*s,132);
                    else Guard(a,z+3.86f*s,b-a,132,false,-64,-42,2,68,112,134);
                }
                for(int j=0;j<16;j++)
                {
                    float x=-186+29*j;
                    if(x>-68 && x<138) continue;
                    Lamp(x,132,z+3.56f,2.63f);
                    if(j%2==1) Bench(x,132,z-3.22f,4);
                }
            }

            Zone("Swallow walk - high gauge gallery",35,88,-42);
            Walk(P(-164,88,-42),P(234,88,-42),5.42f,oak);
            // Tie the maintenance deck to the rib in the clear between the terrace walls.
            for(int i=-9;i<=9;i++)
            {
                float x=35+20*i;
                foreach(int sign in new[]{-1,1})
                {
                    Box("Drop rod",iron,x,108.35f,-42+2.56f*sign,.14f,43.46f,.14f,false);
                    Box("Tie",pine,x,87.41f,-42,.33f,.57f,5.91f,false);
                }
            }
            // Three sheltered communities share the same bridge intersections.
            for(int j=0;j<3;j++)
            {
                float z=-16+52*j;
                Zone(new[]{"Wintering house - flyway refuge","Clock court - the calendar hearing","Above the kilns - paper birds"}[j],35,132,z);
                foreach(float x in new[]{-53,123})
                {
                    Deck("Return gallery",x<0?oak:tile,x-11,x+11,z-22,z+22,132,.61f);
                    foreach(int s in new[]{-1,1})
                    {
                        Fence(x+s*10.88f,z-22,x+s*10.88f,z+22,132);
                        Beam("Return brace",iron,P(x+s*9,120,z-25),P(x+s*9,131.52f,z-3),.74f,1.46f);
                        Beam("Return brace",iron,P(x+s*9,120,z+25),P(x+s*9,131.52f,z+3),.74f,1.46f);
                    }
                    FlightHouse(x,z,j);
                }
                Deck("Common",j==1?tile:stone,2,68,z-22,z+22,132,1.1f);
                foreach(int side in new[]{-1,1})
                {
                    float x=35+side*32.84f;
                    Fence(x,z-22,x,z+22,132);
                    for(int k=0;k<4;k++)
                    {
                        Arc("Ceiling rib",j==1?copper:pearl,P(35+side*18,136,z-16+k*10.5f),Vector3.right,9,6.5f,.59f,.8f);
                        foreach(float d in new[]{-9,9})
                            Box("Strut",pine,35+side*18+d,134,z-16+k*10.5f,.61f,4.21f,.8f);
                    }
                    Beam("Underbeam",slate,P(x,129.83f,z-22),P(x,129.83f,z+22),3,2.85f);
                    Bench(35+side*6.76f,132,z+14,4,-90*side);
                    Lamp(35+side*4.27f,132,z-13.41f,3);
                }
                if(j==1) Calendar(z);
                else Aviary(z,j==2);
            }
        }

        void Calendar(float z)
        {
            // A low relief basin model and removable tide heights, accessible
            // from every bench. Black, nacre and kiln clay are the three votes.
            Drum("Tide table",iron,35,132.5f,z,4.8f,1,true);
            Drum("Basin",pond,35,133.01f,z,4.51f,.044f);
            foreach(int sign in new[]{-1,1})
            {
                for(int k=0;k<7;k++)
                {
                    float h=.06f+.06f*k;
                    Box("Bank",sign==1?reed:mist,35+sign*(1.5f+.29f*k),133+h/2,z,.29f,h,3.84f,false);
                }
                if(sign<0) for(int k=0;k<11;k++) Drum("Southern pipe",pearl,33.9f+k*.22f,133.19f,z-2.52f,.092f,.35f+.13f*Cos(k*1.2f));
                for(int k=0;k<3;k++)
                {
                    float x=35+sign*(13+k*5);
                    for(int t=-1;t<=1;t++) Bench(x,132,z+t*5,4.65f,-90*sign);
                    Box("Delegation desk",oak,x-sign*1.6f,132.46f,z,.96f,.92f,14.75f);
                    for(int m=-3;m<=3;m++) Drum("Vote weight",new[]{iron,pearl,clay}[(m+k+3)%3],x-sign*1.6f,133.1f,z+m*1.86f,.21f,.36f);
                }
                foreach(float x in new[]{26,44}) Box("Gnomen",iron,x,147,z+sign*8,.62f,30,.63f);
            }
            for(int k=0;k<28;k++)
            {
                float a=k*PI/14;
                float x=35+10*Cos(a),d=z+10*Sin(a);
                float y=150+3*Cos(2*a);
                Drum("Lunar bead",k%7==0?lamp:pearl,x,y,d,.86f,1.26f);
                Drum("Suspension",iron,x,(y+164)*.5f,d,.055f,164-y);
                float b=(k+1)*PI/14;
                Beam("Ephemeris",copper,P(x,164,d),P(35+10*Cos(b),164,z+10*Sin(b)),.65f,.66f);
            }
            foreach(float x in new[]{26,44})
            {
                Box("Lintel",iron,x,162,z,1,1,18);
                foreach(int dir in new[]{-1,1})
                    Beam("Bail",iron,P(x,162,z+dir*8),P(35+(x-35)*.81f,164,z+dir*6.8f),.43f,.43f);
            }
        }

        void FlightHouse(float x,float z,int level)
        {
            // Roost keepers on the west side. Map press and kitemakers to the east.
            bool west=x<0;
            Material hue=west?pine:clay;
            Box("Spine wall",hue,x-7,135,z,.51f,6,24);
            foreach(int sign in new[]{-1,1})
            {
                Box("Gable",hue,x,135,z+sign*12,14.3f,6,.37f);
                Box("Half screen",hue,x+6.98f,135,z+sign*8,.44f,6,8);
                Box("Shed roof",slate,x+sign*3.92f,139,z,8.44f,.41f,26.2f).rotation=Quaternion.Euler(0,0,-sign*15);
                for(int i=0;i<3;i++)
                {
                    float d=z+sign*(5+i*2.45f);
                    if(west)
                    {
                        Box("Cot",oak,x-4.84f,132.28f,d,3,.56f,1.89f);
                        Box("Quilt",i==level?cloth:tile,x-4.84f,132.62f,d,2.88f,.14f,1.78f);
                        Box("Headrest",lime,x-5.84f,132.8f,d,.7f,.22f,1.54f,false);
                    }
                    else
                    {
                        Drum("Roll",i==level?cloth:lime,x-5,133.47f,d,.73f,2.94f,true);
                        Drum("Spindle",oak,x-5,135,d,.2f,.5f);
                    }
                }
                Box("Long bench",oak,x+1,132.49f,z+sign*6,4,.98f,1.73f);
                for(int k=0;k<5;k++)
                {
                    if(west) Drum("Cup",lime,x-.44f+.72f*k,133.12f,z+sign*6,.18f,.28f);
                    else Box("Stencil",k==level?tile:lime,x-.5f+k*.7f,133.04f,z+sign*6,.61f,.12f,1.1f,false);
                }
                Bench(x+1,132,z+sign*8,4,sign>0?180:0);
                if(sign==1) Box("Door rail",iron,x+6.9f,137.16f,z,1,.49f,8.32f);
            }
            Box("Chart",lime,x-6.66f,135,z,.32f,3.24f,6.21f,false);
            for(int k=0;k<7;k++)
                Box("Flight trace",cloth,x-6.43f,135+Sin(k)*.64f,z-2.51f+k*.82f,.09f,.92f,.24f,false);
        }

        void Aviary(float z,bool north)
        {
            for(int side=-1;side<=1;side+=2)
            {
                float x=35+side*18;
                for(int k=0;k<3;k++)
                {
                    float d=z-11+k*10.5f;
                    foreach(int t in new[]{-1,1})
                    {
                        float u=x+t*5.5f;
                        if(!north)
                        {
                            Box("Reed bed",reed,u,132.4f,d,4.14f,.8f,7);
                            for(int f=0;f<5;f++)
                            {
                                float h=2.5f+.93f*Sin(f*6.7f+k);
                                float a=u+.85f*Cos(f*3);
                                Drum("Nesting standard",oak,a,132.8f+h/2,d+f-2,.12f,h);
                                Drum("Nest tray",lime,a,132.8f+h,d+f-2,.73f,.28f);
                                Drum("Lining",reed,a,132.94f+h,d+f-2,.51f,.09f);
                            }
                        }
                        else
                        {
                            Drum("Pulp vat",tile,u,132.6f,d,2,1.2f,true);
                            Drum("Pulp",lime,u,133.2f,d,1.85f,.06f);
                            for(int f=0;f<4;f++)
                            {
                                Box("Drying slat",oak,u,136.43f+f*.87f,d,4.85f,.19f,.23f);
                                Box("Leaf",f==k?cloth:lime,u,136.02f+f*.87f,d,4.4f,.8f,.06f,false);
                            }
                            foreach(int sign in new[]{-1,1}) Box("Frame",pine,u+sign*2.34f,135.63f,d,.17f,7.26f,.2f);
                        }
                    }
                }
            }
        }
    }
}
