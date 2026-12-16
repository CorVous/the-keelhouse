using UnityEngine;

namespace Nightjar
{
    internal sealed partial class District
    {
        void Home()
        {
            Zone("Canal household - shared rooms and net loft",-6,5,57);
            Deck("Home",oak,-13,0,50,63.5f,5);
            foreach(float x in new[]{-12.7f,-6,.0f})
                foreach(float z in new[]{50.3f,56.4f,63.2f})
                    Box("House pile",iron,x,1.9f,z,.48f,5.75f,.48f);
            Box("West wall",lime,-12.87f,7,56.75f,.26f,4,13.5f);
            Box("Rear wall",pine,-6.5f,7,63.36f,13,4,.28f);
            Box("Court wall",clay,-.13f,7,54.5f,.26f,4,9);
            Box("Jamb",clay,-.13f,7,63,.26f,4,1);
            Box("Lintel",pine,-.13f,8.66f,60.75f,.27f,.68f,3.5f);
            Box("Threshold",tile,-.28f,5.016f,60.75f,1.12f,.032f,3.25f,false);
            Deck("Roof",slate,-13.65f,.34f,49.2f,63.89f,9.38f,.4f);
            Box("Bay sill",pine,-6.5f,5.53f,50.14f,13,1.06f,.28f);
            for (int i=0;i<=6;i++)
                Box("Window stile",pine,-12.6f+i*2.05f,7.5f,50.14f,.135f,3,.18f);
            Box("Window seat",oak,-4.6f,5.22f,50.74f,6.6f,.44f,.92f);
            Box("Window cushion",cloth,-4.6f,5.5f,50.74f,6.28f,.13f,.84f);
            Box("Old divider",lime,-8,7,53.53f,.22f,4,7);
            Box("Folding screen",pine,-8,6.29f,61.99f,.21f,2.58f,2.56f);
            foreach(float z in new[]{52.1f,54.18f,61.74f})
            {
                Box("Sleeping platform",oak,-11.25f,5.22f,z,2.76f,.44f,1.64f);
                Box("Quilt",z>60?tile:cloth,-11.26f,5.51f,z,2.65f,.14f,1.54f);
                Box("Pillow",lime,-12.2f,5.66f,z,.62f,.18f,1.25f,false);
            }
            Box("Window worktop",oak,-11.94f,5.45f,57.65f,1.59f,.9f,3);
            Box("Washing counter",tile,-3.79f,5.46f,62.57f,6.4f,.92f,1.17f);
            Box("Cupboard",oak,-3.79f,7.45f,62.8f,6.4f,1.1f,.68f);
            Box("Under cabinet light",lamp,-3.79f,6.84f,62.46f,5.89f,.12f,.16f,false);
            Box("Family table",oak,-4.48f,5.39f,55.78f,3.1f,.78f,1.5f);
            Bench(-4.48f,5,54.32f,3);
            Bench(-4.48f,5,57.18f,2.1f,180);
            Box("Low stool",copper,-2.77f,5.18f,57,.57f,.36f,.57f);
            // Low and high pegs for the people who share this front door.
            for(int i=0;i<4;i++)
            {
                float height = i<2 ? 1 : 1.78f;
                Box("Peg",copper,-.42f,5+height,55.9f+i*.8f,.46f,.1f,.1f,false);
                Box("Oilskin",i==1?copper:pine,-.5f,5+height*.68f,55.9f+i*.8f,.14f,height*.64f,.54f,false);
            }
            Glow(-4.5f,7.35f,55.7f,6.35f);
            Box("Table runner",cloth,-4.48f,5.79f,55.78f,.7f,.03f,1.52f,false);
            Drum("Vessel",pearl,-4.47f,5.97f,55.78f,.19f,.34f);
            Box("Sewing chair",tile,-1.6f,5.3f,52.21f,.75f,.6f,.75f);
            Drum("House bell",pearl,-.54f,7.36f,59.28f,.28f,.56f);
            Lamp(.42f,5,59.18f);
        }

        void Court()
        {
            Zone("Between Houses - common court and wash yard",12,5,65);
            Deck("Courtyard",stone,0,24,56,78,5,.55f);
            Box("Quay foundation",slate,11.5f,2.22f,59.8f,23,4.44f,7.6f);
            Box("Bathhouse back",clay,7.9f,7.4f,56.17f,11,4.8f,.34f);
            foreach(float x in new[]{2.56f,13.22f})
                Box("Steam wall",clay,x,7.4f,58.4f,.32f,4.8f,4.56f);
            Box("Wash wall",clay,6.32f,7.4f,60.43f,7.84f,4.8f,.34f);
            Box("Door curtain",cloth,11.77f,8.93f,60.43f,3.02f,1.74f,.34f,false);
            Box("Hot plunge",tile,5.02f,5.32f,57.73f,4.34f,.64f,2.28f);
            Box("Basin",glass,5.02f,5.65f,57.73f,4.07f,.05f,2.05f,false);
            Bench(9.71f,5,57.08f,3.6f);
            Glow(9.96f,8.27f,58.65f,5.17f);
            Deck("Drying terrace",tile,2.05f,13.75f,55.6f,61.1f,9.9f);
            for(int i=0;i<3;i++)
            {
                float x=3.77f+2.6f*i;
                Box("Steam window",pearl,x,7.2f,60.62f,2.3f,1.54f,.1f,false);
                Box("Vent",iron,x,10.25f,60.62f,1.5f,.55f,.13f,false);
                Drum("Exhaust",copper,x,10.34f,57,.36f,1.7f);
                Box("Wash basin",tile,x,5.36f,61.38f,2.6f,.72f,1.3f);
                Box("Soak",pond,x,5.73f,61.38f,2.34f,.04f,1.02f,false);
            }
            foreach(float x in new[]{2.3f,11.7f})
                Beam("Line bracket",iron,new Vector3(x,9.54f,60.7f),new Vector3(x,9.08f,62.3f),.08f,.08f);
            Box("Clothesline",iron,7,9.08f,62.3f,9.4f,.045f,.045f,false);
            for(int i=0;i<7;i++)
                Box("Laundry",i%3==0?cloth:(i%2==0?lime:tile),3.36f+i*1.15f,8.53f,62.3f,.85f,1.16f,.06f,false);
            Box("Low play island",oak,9,5.13f,64.65f,4.1f,.26f,2.7f);
            for(int i=0;i<4;i++)
                Box("Play block",i%2==0?copper:pine,8+i*.66f,5.52f,64.6f,.53f,.52f,.53f);
            Bench(5.1f,5,64.5f,3,90);
            Bench(13.05f,5,64.98f,2.38f,-90);
            // Off the circulation line, within reach of someone seated.
            Box("Game board",oak,19,5.34f,69.3f,1.75f,.68f,1.55f);
            Bench(19,5,70.6f,2.54f,180);
            Bench(19,5,68,2.54f);
            for(int i=0;i<5;i++)
                Drum("Marker",i<3?pearl:iron,18.5f+.23f*i,5.76f,69.2f+(i%2)*.32f,.082f,.15f);
            for(int i=0;i<7;i++)
                Box("Welcome tiles",lime,5.1f+i*1.28f,5.018f,69.7f,.78f,.035f,.78f,false);
            UpperLane();
            Fence(.13f,62.55f,.13f,64,5);
            Fence(.13f,68,.13f,68.55f,5);
            Fence(0,56.12f,2.45f,56.12f,5);
            Fence(13.45f,56.12f,17.2f,56.12f,5);
            Fence(21.8f,56.12f,24,56.12f,5);
            Fence(23.88f,64,23.88f,72.5f,5);
            Lamp(14,5,57);
            Lamp(1,5,63.7f);
            Lamp(23.5f,5,63.6f);

            Zone("Rain Kitchen - common table",5,5,74);
            Box("Service wall",pine,5.1f,6.96f,77.84f,10.6f,3.92f,.32f);
            foreach(float x in new[]{.15f,10.12f})
                Box("Kitchen gable",pine,x,6.96f,74.55f,.32f,3.92f,6.55f);
            Box("Counter",oak,5,5.54f,76.9f,9.76f,1.08f,1.35f);
            Box("Tiled splashback",tile,5.1f,6.78f,77.6f,9.6f,1.23f,.14f);
            Box("Serving lamp",lamp,5.1f,7.6f,77.35f,8.6f,.15f,.34f,false);
            foreach(float x in new[]{2.24f,7.83f})
            {
                Box("Dining table",oak,x,5.4f,73.41f,2.55f,.8f,1.2f);
                Bench(x,5,74.67f,2.55f,180);
                Drum("Hot pot",iron,x,5.95f,73.41f,.38f,.3f);
                Box("Gutter",copper,x,8.66f,73.41f,.2f,.24f,6.8f,false);
                for(int i=0;i<4;i++)
                {
                    Drum("Rain bell",i%2==0?glass:pearl,x,8.36f-i*.22f,72+i*.87f,.16f+.05f*i,.32f);
                    Drum("Bowl",lime,x+(i%2==0?-.95f:.95f),5.87f,73.15f+i/2*.54f,.13f,.14f);
                }
            }
            Glow(2.2f,7.36f,73.55f,5);
            Glow(7.8f,7.36f,73.55f,5);
            foreach(float x in new[]{.28f,10.02f})
                Box("Hearth post",oak,x,6.85f,71.04f,.3f,3.8f,.29f);
            for (int i=0;i<7;i++)
            {
                float h=.23f+(i%3)*.08f;
                Drum("Crock",i%2==0?pine:clay,1.44f+i*1.17f,6.08f+h/2,76.85f,.21f,h);
            }
            Box("Entrance valance",cloth,5.15f,8.41f,71.1f,10.6f,.97f,.12f,false);
            Box("Watercourse",tile,15.21f,5.008f,66.8f,.38f,.02f,20.7f,false);
        }

        void UpperLane()
        {
            Zone("Loom lane - family flat, dye yard and lookout",13,9.8f,75);
            Deck("Side lane",stone,-10,0,68.4f,78,5);
            Deck("Back alley",stone,-10,24,78,84,5);
            Fence(-9.85f,68.5f,-9.85f,83.85f,5);
            Fence(-9.85f,68.55f,0,68.55f,5);
            Fence(-9.85f,83.85f,23.87f,83.85f,5);
            Fence(23.87f,78,23.87f,83.85f,5);
            Walk(new Vector3(-5.6f,5,81.8f),new Vector3(10.4f,9.8f,81.8f),3.14f,oak);
            for(int i=1;i<=3;i++)
                Box("Lane trestle",iron,-5.6f+i*4,4.8f+i*.6f,81.8f,.4f,i*1.2f-.18f,3);
            Deck("Crossing",oak,10.4f,16.3f,73,83.5f,9.8f);
            Fence(10.4f,73.12f,16.3f,73.12f,9.8f);
            Fence(10.4f,83.39f,16.3f,83.39f,9.8f);
            Fence(16.2f,78,16.2f,83.4f,9.8f);
            foreach(float x in new[]{10.67f,15.96f})
                Box("Overpass support",iron,x,7.26f,79.45f,.34f,4.57f,.34f);
            Deck("Sleepers over the ovens",oak,-.2f,10.4f,71.1f,79.7f,9.8f,.91f);
            Box("North wall",lime,5.1f,12.36f,79.52f,10.6f,5.12f,.36f);
            Box("West wall",clay,-.04f,12.36f,75.4f,.32f,5.12f,8.6f);
            Box("Sill",lime,5.1f,10.37f,71.27f,10.6f,1.14f,.34f);
            Box("Transom",lime,5.1f,13.86f,71.27f,10.6f,2.12f,.34f);
            foreach(float x in new[]{.24f,3.5f,6.83f,10.18f})
                Box("Divider",tile,x,11.82f,71.27f,.46f,2.12f,.46f);
            Deck("Oven eaves",slate,-.7f,11,70.4f,80,15);
            Box("Sleep partition",pine,4,11.36f,76.96f,.2f,3.12f,4.9f);
            for(int i=0;i<2;i++)
            {
                Box("Shift bunk",oak,1.58f,10.12f,75.62f+2.6f*i,2.7f,.64f,1.81f);
                Box("Sleeping mat",i==0?cloth:clay,1.58f,10.51f,75.62f+2.6f*i,2.57f,.14f,1.7f);
            }
            Bench(6.95f,9.8f,78.33f,3.5f,180);
            Box("Writing desk",oak,6.93f,10.24f,72.12f,3.16f,.88f,1.31f);
            Glow(6.33f,12.06f,76,5.2f);
            Deck("Loom floor",oak,16.3f,24,70.72f,78,9.8f);
            Fence(16.38f,70.86f,23.94f,70.86f,9.8f);
            Fence(16.39f,70.86f,16.39f,73.1f,9.8f);
            Box("Dye room wall",clay,20.15f,10.5f,77.82f,7.7f,11,.36f);
            Box("End wall",clay,23.8f,10.5f,74.38f,.4f,11,7.24f);
            Deck("Loft eaves",slate,15.7f,24.6f,71.95f,78.55f,16.2f);
            foreach(float x in new[]{16.55f,22.98f})
            {
                Box("Porch upright",oak,x,10.47f,72.47f,.3f,10.94f,.3f);
                Drum("Dye vat",tile,x+(.5f*(x<20?1:-1)),5.54f,76.11f,.88f,1.08f,true);
            }
            Box("Warp beam",oak,20,11.22f,76.41f,4,2.84f,.35f);
            for(int i=0;i<8;i++)
                Box("Warp",i%2==0?cloth:lime,18.36f+.47f*i,11.19f,76.17f,.37f,2.63f,.09f,false);
            Bench(22.35f,9.8f,73.82f,2.6f,-90);
            Lamp(15.9f,9.8f,82.71f);
            Lamp(-7.68f,5,79.85f);
        }

        void Market()
        {
            Zone("Quiet Market - cloth hall",39,5,57);
            Deck("North aisle",oak,24,62,48,64,5,.48f);
            Deck("South stalls",oak,24,62,38,43,5,.48f);
            Deck("West passage",oak,24,39,43,48,5,.48f);
            Deck("Bridge between light and ramp",oak,43,45,43,48,5,.48f);
            Deck("East quay",stone,62,68,38,64,5,.48f);
            Fence(24.12f,38,24.12f,56,5);
            Fence(24,38.12f,67.9f,38.12f,5);
            Fence(67.86f,38,67.86f,43.5f,5);
            Fence(67.86f,47.5f,67.86f,64,5);
            Fence(24,63.86f,68,63.86f,5);
            Fence(38.9f,43,38.9f,48,5);
            Fence(43.1f,43,43.1f,48,5);
            Fence(39,42.9f,43,42.9f,5);
            Fence(39,48.1f,43,48.1f,5);
            Fence(45,42.9f,62,42.9f,5);
            Fence(45,48.1f,62,48.1f,5);
            Fence(45,43,45,48,5);
            for (int i=0;i<6;i++)
            {
                float x = 25+5.7f*i;
                Arc("Vesperglass vault",i%2==0?glass:pearl,new Vector3(x,8.8f,56),Vector3.forward,7.55f,6.25f,.54f,.82f);
                foreach (float z in new[]{48.45f,63.55f})
                    Box("Vault foot",tile,x,6.84f,z,.66f,3.93f,.65f);
            }
            for(int i=0;i<4;i++)
            {
                float x=28.75f+i*6.08f;
                Stall(x,61.28f,-1,i);
                if(i!=2) Stall(x,51,1,3-i);
            }
            for(int i=0;i<3;i++) Stall(29.5f+10*i,39.48f,1,i);
            foreach(float z in new[]{48.45f,63.55f})
                Box("Arcade beam",pine,39.25f,8.84f,z,29.3f,.52f,.74f);
            for(int i=0;i<5;i++)
            {
                float x=27.85f+5.7f*i;
                Box("Woven shade",i%2==0?lime:clay,x,12.03f,61.42f,5.38f,.12f,6.68f,false)
                    .rotation=Quaternion.Euler(38,0,0);
                Box("Vault crest",pearl,x,15,56,5.78f,.29f,.49f,false);
                Drum("Bell",lamp,x,10.44f,56,.28f,.73f);
                Drum("Drop cord",iron,x,12.89f,56,.038f,4.14f);
            }
            // Vent between stalls opens straight onto the angler's ledge.
            Fork(41,5,50.95f,.96f);
            Bench(36,5,45.5f,3.52f,-90);
            Lamp(38.7f,5,48.44f);
            Lamp(62.34f,5,48.5f);
            Zone("Household instrument maker",59,5,56);
            Deck("Sawtooth roof",pine,53.5f,64.45f,50.6f,63.48f,10.4f);
            Box("Parts wall",oak,63.8f,7.57f,57,.45f,5.14f,12);
            Box("Kiln wall",clay,59,7.57f,62.82f,10,5.14f,.4f);
            Box("Display window",tile,58.9f,5.62f,51.25f,9.65f,1.24f,.61f);
            for(int i=0;i<4;i++)
            {
                Box("Parts shelf",lime,63.14f,5.72f+i*.72f,57.24f,1,.11f,10);
                Fork(55.1f+i*2.1f,6.24f,51.25f,.25f+i*.083f);
            }
            foreach(int z in new[]{52,61})
                Box("Shop post",pine,54.1f,7.65f,z,.34f,5.3f,.34f);
            Box("Testing bench",oak,59,5.49f,56.9f,2.1f,.98f,4.1f);
            Box("Felt",cloth,59,6,56.9f,1.85f,.06f,3.94f,false);
            for(int i=0;i<5;i++) Drum("Chime",pearl,59,6.31f,55.55f+i*.67f,.22f,.19f+i*.11f);
            foreach(float z in new[]{55.28f,58.52f})
                Box("Pendant",iron,59,9.21f,z,.055f,1.83f,.055f,false);
            Box("Lamp bar",lamp,59,8.3f,56.9f,.37f,.19f,4,false);
        }

        void Stall(float x,float z,int face,int type)
        {
            Material shade = new[]{clay,cloth,reed,copper}[type];
            Box("Canvas",shade,x,8.06f,z,4.68f,.16f,3.8f,false).rotation=Quaternion.Euler(face*9,0,0);
            Box("Apron",shade,x,7.54f,z+face*1.84f,4.68f,.49f,.1f,false);
            Box("Counter",oak,x,5.47f,z+face*.93f,4.05f,.94f,1.04f);
            foreach(int i in new[]{-1,1})
                Box("Booth frame",iron,x+i*2,6.52f,z,.13f,3.04f,.13f);
            for(int i=0;i<4;i++)
            {
                float cx=x-1.5f+i;
                float front=z+face*.93f;
                switch(type)
                {
                    case 0: Drum("Stacked pottery",lime,cx,6.15f,front,.32f,.42f); break;
                    case 1: Box("Folded cloth",i%2==0?tile:clay,cx,6.09f,front,.84f,.3f,.73f,false); break;
                    case 2: Drum("Grow pot",clay,cx,6.14f,front,.28f,.4f);
                            Box("Herbs",reed,cx,6.49f,front,.47f,.31f,.47f,false); break;
                    case 3: Fork(cx,5.94f,front,.17f+.026f*i); break;
                }
            }
        }
    }
}
