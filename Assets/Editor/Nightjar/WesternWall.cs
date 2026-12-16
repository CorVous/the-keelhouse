using UnityEngine;
using static UnityEngine.Mathf;

namespace Nightjar
{
    internal sealed partial class District
    {
        // d measures the distance inland from the rail. The two public walks
        // and the landings between the four long bays belong to the wall.
        static Vector3 WestPoint(int level, float d, float h, float z)
            => new Vector3(-84 - 20*level - d, 22*level + h, z);

        internal static void WesternVisits(System.Action<string,Vector3[]> route)
        {
            void Visit(int n, string label, float door, float end)
            {
                route("West - "+label, new[] { WestPoint(n,2,0,door), WestPoint(n,8,0,door),
                    WestPoint(n,8,0,end) });
            }
            Visit(0,"Inlet governor",-18,-12);
            Visit(1,"Tide recorder",38,44);
            Visit(2,"Off shift",88,79);
            Visit(3,"Wash court",-18,-10);
            Visit(4,"Reference manual",-18,-22);
            Visit(5,"Rigging loft",-18,-26);
            Visit(6,"Transit room",38,46);
        }

        void WesternWall()
        {
            int tier = 0;
            Vector3 P(float d,float h,float z) => WestPoint(tier,d,h,z);
            void Begin(int n,string name)
            {
                tier=n;
                Zone("West "+n+" - "+name,P(8,0,10).x,n*22,10);
            }
            Transform B(string name,Material mat,float d,float h,float z,
                float width,float height,float length,bool solid=true)
                => Box(name,mat,P(d,h,z).x,h+22*tier,z,width,height,length,solid);
            Transform C(string name,Material mat,float d,float h,float z,
                float radius,float height,bool solid=false)
                => Drum(name,mat,P(d,h,z).x,h+22*tier,z,radius,height,solid);
            void Seat(float d,float z,float length)
                => Bench(P(d,0,z).x,22*tier,z,length,90);
            void Disc(string name,Material mat,float d,float h,float z,float radius,float depth)
                => C(name,mat,d,h,z,radius,depth).rotation=Quaternion.Euler(0,0,90);

            // Faces look back down the basin. Pendants and trim inherit the
            // collision of their cases, leaving smooth edges at hand height.
            void Dial(float d,float h,float z,float r,float angle)
            {
                Disc("Brass bezel",copper,d,h,z,r,.13f);
                Disc("Porcelain scale",lime,d-.068f,h,z,.88f*r,.03f);
                Beam("Needle",iron,P(d-.1f,h,z),
                    P(d-.1f,h+.74f*r*Cos(angle),z+.74f*r*Sin(angle)),r*.07f,r*.09f);
                Disc("Pin",iron,d-.11f,h,z,.1f*r,.06f);
            }

            // A timber bent around a 7 m clear span. Use a pitched roof for
            // wet trades and a full vault for the listening rooms.
            void Shed(float z,float half,float eave,float rise,Material roof,bool vaulted)
            {
                foreach(int s in new[]{-1,1})
                {
                    float end=z+s*half;
                    foreach(float d in new[]{4.8f,12f})
                        B("Foot post",pine,d,eave/2,end,.34f,eave,.36f);
                    B("Tie",oak,8.4f,eave,end,7.7f,.35f,.42f);
                    B("Eaves",pine,8.4f+s*3.6f,eave,z,.35f,.38f,half*2+.6f);
                    if(!vaulted)
                        Beam("Folded roof",roof,P(8.4f+s*4,eave,z),P(8.4f,eave+rise,z),
                            half*2+1,.26f,true);
                }
                if(vaulted) Arc("Vault",roof,P(8.4f,eave,z),Vector3.right,3.75f,rise,.27f,2*half+.75f,12);
                B("Ridge",oak,8.4f,eave+rise,z,.22f,.32f,2*half+1,false);
                B("Ridge light",lamp,8.4f,eave+rise-.2f,z,.12f,.11f,half,false);
            }

            // The same tide that sounds the south pipes shifts the pressure
            // on these two deeply seated inlet wheels.
            Begin(0,"The throats - sluice house and fry channels");
            foreach(float z in new[]{-80,-59})
            {
                B("Intake chest",mist,11,9,z,3.2f,18,17.6f);
                Disc("Gate seat",slate,9.25f,9,z,8.25f,.5f);
                Disc("Head",pine,8.86f,9,z,7.56f,.4f);
                Disc("Key",copper,8.18f,9,z,1.7f,1.5f);
                B("Bearing",iron,7.7f,4.5f,z,1.04f,9,2.1f);
                for(int j=0;j<12;j++)
                {
                    Vector3 Rim(int k) => P(7.1f,9+7*Sin(k*PI/6),z+7*Cos(k*PI/6));
                    Beam("Wheel rim",copper,Rim(j),Rim(j+1),.47f,.54f);
                    if(j%2==0) Beam("Spoke",iron,P(7.1f,9,z),Rim(j),.43f,.42f);
                }
                Disc("Axle",iron,7.2f,9,z,.85f,1.4f);
                B("Wheel curb",stone,7.5f,.43f,z,1.8f,.86f,15);
                B("Spindle",iron,11,23,z,.77f,10,.77f);
                C("Thrust cap",clay,11,28,z,1.44f,1.3f);
            }
            Shed(-18,13,4,1.4f,tile,false);
            B("Governor wall",slate,12,2,-18,.42f,4,26);
            B("Gate desk",pine,10.9f,.5f,-18,1.88f,1,19);
            for(int j=0;j<5;j++)
            {
                float z=-26+4*j;
                B("Pressure case",iron,11.16f,1.55f,z,1.3f,1.12f,1.42f);
                Dial(10.45f,1.56f,z,.49f,-1.2f+.54f*j);
                C("Handle",copper,10.18f,1.12f,z,.082f,.25f);
            }
            Seat(5.2f,-26,5);
            Seat(5.2f,-10,5);
            foreach(float d in new[]{5.54f,11.23f})
                for(int j=0;j<6;j++)
                {
                    float h=.45f+.34f*j,z=23+6*j;
                    B("Fish step",clay,d,h/2,z,2.6f,h,6);
                    B("Brackish pool",pond,d,h+.014f,z,2.17f,.04f,5.7f,false);
                    B("Notched weir",stone,d+(j%2==0?.42f:-.42f),h+.17f,z-2.81f,1.74f,.34f,.34f,false);
                }
            B("Return manifold",slate,10.9f,1.2f,88,3,2.4f,40);
            for(int i=0;i<5;i++)
            {
                float z=72+i*8,h=7+3*(i%3);
                C("Return riser",tile,10.8f,h/2+2.4f,z,1.51f,h);
                C("Flange",copper,10.8f,h+2.38f,z,1.82f,.56f);
                C("Vent",iron,10.8f,h+3,z,1.12f,1);
                Disc("Cleanout",iron,9.28f,1.2f,z,.9f,.32f);
                Dial(9.08f,1.2f,z,.58f,1.2f-i*.48f);
            }

            Begin(1,"The water school - float clocks and tide annals");
            B("Stilling well",pine,9,1.1f,-69,5,2.2f,42);
            B("Upper sheave bed",iron,9,19,-69,2,.6f,42);
            for(int i=0;i<6;i++)
            {
                float z=-87+i*7,h=9+5*Sin(i*.89f);
                B("Staff",lime,10,10,z,.72f,20,.71f);
                Disc("Sheave",clay,8.1f,19,z,1.25f,.94f);
                B("Float line",iron,7.94f,10.6f,z-1.18f,.12f,16.8f,.13f,false);
                B("Return",iron,7.94f,(19+h)/2,z+1.18f,.12f,19-h,.13f,false);
                C("Counterweight",copper,7.94f,h-.92f,z+1.18f,.67f,2);
                B("Water mark",pearl,7.94f,h-1.85f,z+1.18f,1.5f,.19f,1.5f,false);
            }
            Shed(-18,15,4.3f,2.65f,clay,false);
            B("Chalkboard",pine,11.95f,1.76f,-18,.28f,3.52f,24);
            B("Chalk tray",oak,11.58f,.74f,-18,.6f,.1f,23);
            for(int i=0;i<7;i++)
            {
                float z=-28+3*i;
                Vector3 Height(float t)=>P(11.77f,1.96f+.8f*Sin(t),-28+3*t);
                Beam("Spring tide",pearl,Height(i),Height(i+1),.06f,.073f);
                if(i%2!=0) continue;
                B("Drawing table",oak,8,.34f,z,1.1f,.68f,2.46f);
                B("Exercise slate",slate,7.9f,.706f,z,.72f,.045f,1.15f,false);
                Seat(6.6f,z,2.12f);
            }
            Shed(38,14,4,3.2f,slate,true);
            B("Recorder back",pine,12,2,38,.27f,4,28);
            B("Rolling desk",oak,11,.49f,38,1.75f,.98f,24);
            for(int j=0;j<3;j++)
            {
                float z=30+8*j;
                B("Continuous chart",lime,11.36f,1.83f,z,.18f,1.7f,6,false);
                foreach(int s in new[]{-1,1}) C("Paper spool",clay,11.24f,1.94f,z+3*s,.31f,1.93f);
                B("Pen carriage",iron,11,2.55f,z,.16f,.16f,6,false);
                B("Scriber",copper,11,2.1f,z-1+j,.12f,.98f,.12f,false);
                for(int i=0;i<7;i++)
                {
                    Vector3 Mark(int k)=>P(11.24f,1.7f+.47f*Sin(k+j),z-2.52f+.72f*k);
                    Beam("Ink trace",cloth,Mark(i),Mark(i+1),.04f,.045f);
                }
            }
            Seat(5,49,4);
            for(int i=0;i<9;i++)
            {
                float z=69+4.8f*i,h=2.5f+1.87f*(1+Sin(i*1.61f));
                B("Flood annal",stone,11,h/2,z,1.65f,h,4.66f);
                B("Flood crest",glass,11,h,z,1.85f,.26f,4.66f,false);
                B("Name tile",i%3==0?copper:pine,10.13f,1.28f,z,.11f,.48f,2,false);
            }

            Begin(2,"The seal makers - boiling house and shift beds");
            for(int i=0;i<3;i++)
            {
                float z=-84+i*15,h=14+5*i;
                C("Pitch kettle",iron,8.4f,3.2f,z,3.32f,6.4f,true);
                C("Riveted belt",clay,8.4f,5.66f,z,3.5f,.58f);
                C("Lid",copper,8.4f,6.57f,z,2.85f,.36f);
                C("Stack",slate,8.4f,6.7f+h/2,z,1.15f,h);
                C("Cowl",tile,8.4f,6.7f+h,z,1.75f,1.3f);
                Disc("Sight glass",lamp,5.09f,1.45f,z,.5f,.14f);
            }
            B("Condensate race",stone,11,.52f,-18,2.55f,1.04f,36);
            B("Collected water",glass,11,1.045f,-18,2.18f,.03f,35.4f,false);
            C("Condenser",pine,11,6,-18,1.02f,36).rotation=Quaternion.Euler(90,0,0);
            for(int i=0;i<5;i++)
            {
                float z=-34+8*i;
                B("Saddle",clay,12.26f,3,z,.63f,6,.62f);
                C("Band",copper,11,6,z,1.17f,.69f).rotation=Quaternion.Euler(90,0,0);
                C("Draw pipe",iron,11,3,z,.27f,4);
            }
            Shed(38,15,5,1.1f,pine,false);
            B("Gasket rack",iron,11,2.16f,38,1.2f,4.32f,28);
            B("Rolling bench",oak,9.75f,.46f,38,1.52f,.92f,27);
            for(int i=0;i<8;i++)
            {
                float z=26+3.4f*i,r=1+i%3*.2f;
                Disc("Seal",clay,10.34f,2.65f,z,r,.21f);
                Disc("Hub recess",iron,10.22f,2.65f,z,r*.78f,.07f);
                C("Offcut",clay,9.66f,1.016f,z,.42f,.19f);
            }
            Shed(88,17,3.6f,2.2f,clay,true);
            B("Wind wall",lime,12,1.8f,88,.28f,3.6f,34);
            foreach(int s in new[]{-1,1})
            {
                B("End screen",pine,8.4f,1.8f,88+s*17,7.2f,3.6f,.25f);
                B("Low sill",oak,4.8f,.55f,88+s*10,.3f,1.1f,14);
                B("Woven blind",reed,4.8f,2.97f,88+s*10,.18f,1.28f,14,false);
                B("Changing screen",cloth,10.42f,1.31f,88+s*3,3,2.62f,.24f);
                Seat(6,88+s*10,5);
                for(int i=0;i<3;i++)
                {
                    float z=88+s*(5.4f+4.22f*i);
                    B("Cot",oak,10.56f,.2f,z,2.48f,.4f,1.67f);
                    B("Quilt",i==1?tile:cloth,10.32f,.46f,z,2,.13f,1.56f,false);
                    B("Pillow",lime,11.46f,.51f,z,.46f,.23f,1.29f,false);
                    B("Reading lamp",lamp,11.78f,1.18f,z,.22f,.24f,.5f,false);
                }
            }

            // The warm return water is useful a second time. A sheltered
            // cutting bed, the laundry, a break for tea, then settling pools.
            Begin(3,"Warm gardens - laundry court and tea pavilion");
            B("Hot water main",tile,11,.56f,-69,1.7f,1.12f,43);
            for(int i=0;i<7;i++)
            {
                float z=-87+6*i;
                B("Glazed bed",i%2==0?pine:clay,8.32f,.4f,z,5.16f,.8f,2.64f);
                B("Wet moss",reed,8.32f,.82f,z,4.85f,.1f,2.28f,false);
                for(int j=-1;j<=1;j++)
                {
                    float h=1.21f+.65f*Cos(2*i+j);
                    Vector3 bud=P(8.42f+j*1.53f,1.1f+h,z+j*.74f+.17f);
                    Beam("Reed",pine,P(8.42f+j*1.32f,.74f,z),bud,.14f,.21f);
                    C("Reed head",i%3==0?pearl:copper,8.42f+j*1.53f,1.1f+h,z+j*.74f+.17f,.19f,.54f);
                }
            }
            Shed(-18,17,4.1f,2.85f,glass,true);
            B("Wash tiles",tile,12,2,-18,.36f,4,34);
            B("Washing trough",lime,10.86f,.42f,-18,1.98f,.84f,31);
            for(int i=0;i<5;i++)
            {
                float z=-30+i*6;
                B("Basin",pond,10.8f,.841f,z,1.58f,.045f,5.45f,false);
                B("Tap",copper,11.53f,1.34f,z,.82f,.12f,.12f,false);
                B("Spout",copper,11.16f,1.23f,z,.13f,.27f,.13f,false);
                B("Cake of soap",pearl,10.18f,.91f,z-2.84f,.34f,.13f,.2f,false);
            }
            foreach(int s in new[]{-1,1})
            {
                float z=-18+s*10;
                Seat(5.7f,z,9);
                B("Drying bar",iron,4.8f,2.72f,z,.08f,.09f,14,false);
                B("Drying post",pine,4.8f,1.37f,z-s*7,.17f,2.74f,.17f);
                for(int j=0;j<4;j++)
                    B("Bath sheet",j==1?cloth:(j%2==0?tile:lime),4.8f,2.09f,z-5.1f+3.4f*j,
                        .1f,1.39f,2.2f,false);
            }
            Shed(38,12,3.65f,3.74f,pine,false);
            foreach(int s in new[]{-1,1})
            {
                float z=38+7*s;
                B("Tea table",oak,8.6f,.36f,z,1.63f,.72f,7);
                Seat(10.2f,z,6.6f);
                Bench(P(6.94f,0,z).x,66,z,6.6f,-90);
                C("Kettle",iron,8.58f,.98f,z,.37f,.51f);
                Arc("Kettle handle",copper,P(8.58f,1.12f,z),Vector3.forward,.32f,.43f,.063f,.07f,6);
                for(int j=0;j<4;j++) C("Cup",pearl,8.12f+j%2,.83f,z-1.8f+3.6f*(j/2),.126f,.22f);
                C("Drop",iron,8.4f,5.19f,z,.04f,4.37f);
                C("Paper lantern",lamp,8.4f,3,z,.47f,.82f);
            }
            for(int i=0;i<4;i++)
            {
                float z=73+10*i;
                C("Clarifier",clay,8.4f,.57f,z,3.19f,1.14f,true);
                C("Settling pool",i<2?pond:glass,8.4f,1.14f,z,2.93f,.052f);
                B("Rake bridge",oak,8.4f,1.23f,z,.39f,.17f,6.38f,false);
                C("Pivot",copper,8.4f,1.42f,z,.27f,.31f);
                if(i<3) B("Siphon",tile,8.4f,.36f,z+5,.48f,.72f,4.3f);
            }

            // One closed reference column per voice of the south organ.
            // The same sequence of eleven is repeated at hand scale indoors.
            Begin(4,"Eleven measures - tuning house and listening gallery");
            B("Pressure chest",pine,9,1.2f,-69,5,2.4f,44);
            for(int i=0;i<11;i++)
            {
                float z=-89+i*4,h=8+28*Pow(2,-.32f*Abs(i-4));
                C("Reference column",i%3==0?pearl:glass,9,h/2+2.4f,z,1.65f,h);
                C("Socket",iron,9,3.31f,z,1.83f,1.61f);
                C("Pitch collar",copper,9,2.4f+.73f*h,z,1.79f,.47f);
                C("Pressure cap",pine,9,2.4f+h,z,1.86f,.63f);
                B("Datum strip",copper,6.45f,1.25f,z,.18f,1.84f,.29f,false);
                Disc("Witness pin",pearl,6.3f,.74f+1.07f*h/36,z,.22f,.19f);
            }
            Shed(-18,13,5.4f,4.45f,cloth,true);
            B("Soundboard",pine,12,2.7f,-18,.41f,5.4f,26);
            B("Air box",oak,10.96f,.43f,-18,1.78f,.86f,12);
            for(int i=0;i<11;i++)
            {
                float z=-23+i,h=.92f+2.47f*Pow(2,-.32f*Abs(i-4));
                C("Pipe",i%3==0?pearl:glass,11.39f,1.05f+h/2,z,.33f,h);
                C("Reed seat",copper,11.39f,1.02f,z,.39f,.32f);
                B("Paddle",i%3==1?iron:lime,10.5f,.95f,z,1.1f,.18f,.78f,false);
            }
            foreach(int s in new[]{-1,1})
            {
                Seat(5.46f,-18+8*s,6);
                Dial(11.7f,2,-18+8*s,.85f,.63f*s);
            }
            // A ringer may walk right down the aisle between the hanging
            // tongues. Their ends stay above the heads of a standing crowd.
            foreach(float d in new[]{5,11.8f})
            {
                foreach(float z in new[]{21,38,55})
                    B("Bell frame",clay,d,8.4f,z,.73f,16.8f,.77f);
                B("Suspension beam",iron,d,16.8f,38,1,1.23f,36);
                for(int i=0;i<6;i++)
                {
                    float z=24+5.6f*i,h=4.6f+.8f*Sin(i+d);
                    C("Suspension",iron,d,15.2f,z,.09f,2.56f);
                    B("Glass tongue",i%2==0?glass:pearl,d,14-h,z,.36f,2*h,2.43f,false);
                    B("Tuning weight",copper,d,14.26f-2*h,z,.56f,.66f,2.71f,false);
                }
            }
            for(int j=0;j<4;j++)
            {
                float z=71+11*j;
                Arc("Listener hood",j%2==0?tile:slate,P(9.44f,.65f,z),Vector3.forward,3.68f,4.18f,.35f,6,8);
                foreach(int s in new[]{-1,1})
                    B("Footing",stone,9.44f,.81f,z+s*3.44f,6,1.62f,.89f);
                Seat(10.81f,z,3.58f);
            }

            Begin(5,"Riggers' walk - wind sails and model pond");
            // Paired vanes meet at a mast. Hinges are at the high
            // edge, so each section hangs down to its own lower spar.
            for(int i=0;i<5;i++)
            {
                float z=-87+9*i,h=17+6*Sin(i*.95f);
                C("Sail mast",iron,8.4f,h/2,z,.38f,h,true);
                C("Cap",copper,8.4f,h,z,.63f,.68f);
                foreach(int s in new[]{-1,1})
                {
                    float tip=h-3+s*1.9f;
                    Beam("Spar",oak,P(8.4f,h-1,z),P(8.4f,tip,z+s*4),.27f,.25f);
                    Beam("Vane",s<0?cloth:lime,P(8.4f,tip,z+s*2.5f),P(8.4f+s*2.8f,3,z+s*2.5f),
                        3,.16f);
                    Beam("Hinge bar",oak,P(8.4f,tip,z+s),P(8.4f,tip,z+s*4),.23f,.24f);
                    Beam("Stay",iron,P(8.4f,1,z),P(8.4f+s*2.8f,3,z+s),.13f,.13f);
                    B("Foot spar",oak,8.4f+s*2.8f,3,z+s*2.5f,.19f,.22f,3,false);
                }
            }
            Shed(-18,16,4.77f,2.24f,slate,false);
            B("Rigging bench",pine,10.8f,.47f,-18,2.28f,.94f,26);
            B("Bolt rail",iron,11.96f,3.74f,-18,.27f,.31f,32,false);
            B("Reedcloth",reed,11.92f,2.42f,-18,.09f,2.64f,22,false);
            for(int j=0;j<8;j++)
            {
                float z=-29+3.16f*j;
                C("Spool",oak,10.73f,1.36f,z,.24f,.84f);
                C("Wound thread",j%2==0?cloth:lime,10.73f,1.35f,z,.43f,.64f);
                B("Reed tie",copper,11.79f,3.71f,z,.22f,.46f,.23f,false);
            }
            Seat(5.28f,-8,7);
            Seat(5.28f,-28,7);
            foreach(float z in new[]{26,38,50})
            {
                foreach(int s in new[]{-1,1})
                    B("Drying frame",iron,10,4,z+4.93f*s,.41f,8,.43f);
                for(int i=0;i<6;i++)
                    B("Louvre",i%2==0?pine:tile,10,1.12f+1.27f*i,z,2.1f,.17f,9.72f,i<2)
                        .rotation=Quaternion.Euler(0,0,29);
            }
            B("Practice pond",tile,8.4f,.36f,88,4.6f,.72f,32);
            B("Water",pond,8.4f,.73f,88,4.2f,.05f,31.58f,false);
            for(int j=0;j<5;j++)
            {
                float z=76+6*j,d=8.42f+Sin(j*2);
                B("Hull",oak,d,.81f,z,.53f,.25f,1.5f,false);
                C("Mast",iron,d,1.48f,z,.034f,1.16f);
                B("Model sail",j%2==0?lime:clay,d,1.58f,z+.34f,.043f,.82f,.73f,false);
            }

            Begin(6,"High water - the meridian house and crown");
            B("High reservoir",slate,8.4f,1,-69,6.63f,2,42);
            B("Headwater",glass,8.4f,2.01f,-69,5.93f,.034f,41,false);
            foreach(float z in new[]{-84,-69,-54})
            {
                foreach(int s in new[]{-1,1})
                {
                    B("Intake pier",mist,8.4f,7,z+s*6,4.1f,14,1.85f);
                    B("Salt line",lime,8.4f,3.1f,z+s*6,4.36f,.63f,2.06f,false);
                }
                Arc("Collecting arch",pearl,P(8.4f,14,z),Vector3.forward,6,9.42f,1.56f,4.21f,10);
                B("Condensing fin",glass,8.4f,13.2f,z,1.67f,19.6f,.93f,false);
                B("Drip edge",copper,8.4f,3.6f,z,2.08f,.51f,1.36f,false);
            }
            Shed(-18,13,3.84f,3.65f,clay,false);
            B("Hearth wall",slate,11.92f,1.93f,-18,.42f,3.86f,26);
            B("Oven",clay,10.65f,1.12f,-18,2.4f,2.24f,4);
            C("Flue",iron,10.9f,5.6f,-18,.56f,7);
            C("Rain hat",copper,10.9f,9.2f,-18,.81f,.34f);
            B("Coals",lamp,9.41f,.66f,-18,.13f,.39f,2.65f,false);
            Seat(6,-18,5.5f);
            foreach(int s in new[]{-1,1})
            {
                float z=-18+s*8;
                B("Daybed",oak,10.44f,.21f,z,2.64f,.42f,6.25f);
                B("Coverlet",cloth,10.44f,.47f,z,2.52f,.1f,6.13f,false);
                for(int i=0;i<3;i++)
                    B("Pad",lime,11.36f,.59f,z+2*i-2,.58f,.23f,1.3f,false);
            }
            Shed(38,15,4.26f,4.62f,slate,true);
            B("Ephemeris wall",cloth,11.95f,2.13f,38,.27f,4.26f,30);
            B("Brass meridian",copper,8.4f,.006f,38,.16f,.012f,29,false);
            for(int i=0;i<3;i++)
            {
                float z=28+10*i;
                Dial(11.76f,2.18f,z,1.71f,-.82f+i*.65f);
                C("Tripod head",iron,6,1.31f,z+2,.34f,.48f);
                C("Pier",stone,6,.63f,z+2,.52f,1.26f,true);
                C("Transit scope",copper,6,1.69f,z+2,.19f,3).rotation=Quaternion.Euler(0,0,114);
                Disc("Glass",glass,4.62f,2.29f,z+2,.23f,.09f);
            }
            // A walk inside a giant split shell. The two halves of the
            // crown lean inwards from the plinths and meet along the ridge.
            for(int i=0;i<9;i++)
            {
                float z=70+4.5f*i,h=9+23*Sin(PI*i/8);
                foreach(int s in new[]{-1,1})
                {
                    float d=8.4f+3.57f*s;
                    B("Root",slate,d,1.62f,z,1.16f,3.24f,2.98f);
                    B("Root band",copper,d,3.1f,z,1.23f,.44f,3.09f,false);
                    Beam("Crown vane",i%3==0?glass:pearl,P(d,3.15f,z),P(8.4f,h,z),2.89f,.64f,true);
                }
                B("Keystone",copper,8.4f,h,z,1.18f,.85f,3.3f,false);
            }
        }
    }
}
