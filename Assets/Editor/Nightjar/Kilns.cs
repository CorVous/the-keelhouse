using UnityEngine;
using static UnityEngine.Mathf;

namespace Nightjar
{
    internal sealed partial class District
    {
        void Kilns()
        {
            Zone("Red Harbour - silters' quay",35,0,142);
            Deck("Clay quay",stone,-72,142,134,144,0,.84f);
            Guard(-72,134.18f,214,0,false,84.6f,89.4f);
            Deck("Pack balcony",clay,-72,142,134,144,22,1.18f);
            Guard(-72,134.18f,214,22,false,-51,-45,32,38,115,121);
            Guard(-72,143.85f,214,22,false,-71,-59,129,141);
            foreach(float x in new[]{-71.86f,141.86f})
            {
                Fence(x,134,x,203,0);
                Fence(x,134,x,155,22);
            }
            for(int i=0;i<11;i++)
            {
                float x=-66+20*i;
                foreach(float z in new[]{135.18f,142.91f})
                    Box("Gantry",pine,x,10,z,.82f,22,.84f);
                Box("Transom",oak,x,20.41f,139,1.3f,1,10);
                Box("Crane rail",iron,x,18.3f,134,.39f,.68f,16);
                Box("Sling",iron,x,12.36f,127,.1f,12,.12f,false);
                Box("Silt basket",copper,x,6.63f,127,2.61f,1.68f,2.67f);
                Lamp(x,22,134.52f,3.5f);
            }
            Deck("Yard",clay,-72,142,144,203,0,1.44f);
            Guard(-72,202.81f,214,0,false,20.5f,26.5f);
            foreach(int s in new[]{-1,1})
            {
                float x=35+100*s;
                Deck("Top yard",stone,x-7,x+7,144,155,22,.72f);
                Fence(x-7,154.83f,x+7,154.83f,22);
                Walk(P(35+93*s,22,149.5f),P(35+13*s,0,149.5f),8,stone);
                foreach(float z in new[]{146.3f,152.7f})
                    for(int j=1;j<=7;j++)
                    {
                        float h=2.75f*j-.58f;
                        Box("Kiln trestle",pine,35+s*(13+j*10),h*.5f,z,.92f,h,.9f);
                    }
                Box("Loading house",pine,x,10.67f,149.5f,13.66f,21.34f,10.85f);
                for(int i=0;i<4;i++)
                {
                    float xx=35+(18+i*5)*s;
                    float h=(5+5*i)*.275f-.6f;
                    Box("Sagger stacks",slate,xx,h*.5f,149.5f,5,h,7.71f);
                }
            }
            Zone("Nine Firing - public kiln gardens",35,0,181);
            for(int i=0;i<9;i++)
            {
                float x=-57+23*i,z=187+3*Sin(2*i);
                float height=24+8*(i%3)+11*Cos(.74f*i);
                // Open loading end, hearth in section and stepped chimneys.
                foreach(int s in new[]{-1,1})
                {
                    Box("Firebrick",clay,x+5.24f*s,4.4f,z,1.48f,8.8f,17);
                    Box("Firing shelf",slate,x+3.54f*s,.56f,z,1.93f,1.12f,14);
                    for(int j=0;j<6;j++)
                    {
                        float h=.22f+.22f*((i+j)%4);
                        Drum("Unfired crock",j==2?lime:tile,x+3.54f*s,1.12f+h/2,z-6+j*2,.61f,h);
                    }
                }
                Box("Flue wall",clay,x,4.4f,z+8,9.12f,8.8f,1);
                Arc("Masonry vault",clay,P(x,8.56f,z),Vector3.right,5.3f,4.39f,1.36f,16.93f,12);
                Arc("Slip arch",lime,P(x,8.56f,z-8.52f),Vector3.right,5.3f,4.39f,1.48f,.48f,12);
                Box("Stoke door",iron,x,1.24f,z+7.34f,4.7f,2.48f,.42f);
                for(int k=0;k<6;k++)
                    Box("Vent",i%3==1?lamp:copper,x-1.85f+.74f*k,1.54f,z+7.06f,.29f,.96f,.18f,false);
                Drum("Flue",slate,x,8+height/2,z+9.46f,3.12f,height);
                Drum("Cowl",clay,x,8+height,z+9.46f,3.55f,2.44f);
                Drum("Kiln mouth",iron,x,9.25f+height,z+9.46f,2.85f,.11f);
                for(int k=0;k<3;k++)
                    Drum("Number band",k==i%3?pearl:tile,x,6+height-1.4f*k,z+9.46f,3.16f,.78f);
                Box("Smoke chamber",slate,x,4,z+10.5f,6.47f,8,5.1f);
                Lamp(x-6.8f,0,z-8.9f,3.23f);
            }
            Zone("The Mould Exchange - potters and apprentices",35,0,163);
            for(int i=0;i<8;i++)
            {
                float x=-57+26*i;
                if(i==3||i==4) continue;
                Material shade=i%2==0?pine:cloth;
                Box("Shade",shade,x,5.84f,162,17,.32f,10.9f).rotation=Quaternion.Euler(-9,0,0);
                foreach(int sign in new[]{-1,1})
                {
                    Box("Column",oak,x+sign*7.72f,2.92f,162,.44f,5.84f,.44f);
                    Box("Packing bench",oak,x+sign*4.27f,.48f,162,3.87f,.96f,5.84f);
                    for(int k=0;k<4;k++)
                    {
                        float z=160+k*1.35f;
                        if(i%3==0)
                        {
                            Drum("Slip bowl",lime,x+4.27f*sign,1.21f,z,.54f,.5f);
                            Drum("Glaze",k==1?pond:tile,x+4.27f*sign,1.47f,z,.47f,.05f);
                        }
                        else if(i%3==1) Fork(x+4.27f*sign,.96f,z,.25f+k*.04f);
                        else Box("Fish tile",k==2?pearl:glass,x+4.27f*sign,1.24f,z,2,.56f,1.08f);
                    }
                    Bench(x+7*sign,0,165,4,-90*sign);
                }
            }
            // A sheltered play kiln has no firebox, just loops of hoops that
            // let children build their own impressions of the ranks above.
            for(int i=0;i<6;i++)
            {
                float x=22+5*i;
                Arc("Practice mould",i%2==0?copper:tile,P(x,0,163),Vector3.forward,4,3.25f+i*.53f,.56f,1.32f,13);
            }
            Bench(35,0,157,6);
            Bench(35,0,169,6,180);
        }
    }
}
