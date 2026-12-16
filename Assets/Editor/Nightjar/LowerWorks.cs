using UnityEngine;

namespace Nightjar
{
    internal sealed partial class District
    {
        void Undertide()
        {
            Zone("Undertide - pipe walk and angler's garden",40,0,46);
            Deck("Inspection walk",oak,24,37,44,48,0);
            Deck("Angler's ledge",stone,37,45,41,50,0);
            Deck("North walk",oak,37,41,50,65,0);
            Deck("Ramp landing",stone,45,46,43,48,0);
            foreach(int i in new[]{1,2,3,4})
                Box("Ramp pier",pine,46+3*i,.47f*i-.8f,45.5f,.7f,.94f*i+.74f,3.8f);
            Walk(new Vector3(46,0,45.5f),new Vector3(62,5,45.5f),4.38f,stone);
            for(int x=25;x<68;x+=6)
            {
                foreach(int z in new[]{40,49,56,63})
                {
                    if(x>36 && x<42) continue;
                    Box("Tide footing",stone,x,.03f,z,1.22f,1.8f,1.22f);
                    Box("Pile",iron,x,2.62f,z,.55f,4.09f,.55f);
                    Box("Salt line",pearl,x,.48f,z,1.26f,.14f,1.26f,false);
                }
            }
            foreach(int z in new[]{40,49,56,63})
                Box("Floor girder",pine,46,4.24f,z,44,.56f,.64f);
            for(int i=0;i<3;i++)
            {
                float height=3.7f-i*.26f;
                Beam("Water supply",i==1?copper:iron,new Vector3(21,height,43-i*.55f),new Vector3(38,height,43-i*.55f),.28f,.3f);
            }
            for(int i=0;i<5;i++)
            {
                float z=51+3*i;
                Box("Runoff duct",tile,42,2,z,.65f,5.16f,.65f);
                Drum("Glass growth",pearl,42,.02f,z,.75f,.23f);
            }
            Fence(24,44.1f,36,44.1f);
            Fence(24,47.9f,35,47.9f);
            Fence(37.1f,50,37.1f,64);
            Fence(40.9f,50,40.9f,64);
            Bench(41,0,43.74f,2.04f,180);
            Deck("Rod rest",oak,40.21f,41.79f,38.8f,41,.02f);
            Beam("Fishing pole",copper,new Vector3(39.9f,.19f,42.6f),new Vector3(40.48f,1.57f,38.5f),.048f,.048f);
            Box("Line",lime,40.48f,.52f,38.5f,.015f,2.1f,.015f,false);
            for (int i=0;i<3;i++)
            {
                Box("Planter",clay,43.64f,.23f,42.22f+i,1.7f,.46f,.81f);
                Box("Greens",reed,43.64f,.55f,42.22f+i,1.56f,.26f,.68f,false);
            }
            Glow(38.54f,2.17f,45.1f,5.1f);
            Lamp(23.7f,0,44.4f);
            Lamp(35.65f,0,44.45f);
            Lamp(44.65f,0,47.72f);
            Lamp(37.22f,0,57);
            Lamp(40.6f,0,63.67f);
        }

        void Platform()
        {
            Zone("Forgotten Platform - lending library and night shift window",1,0,69);
            Deck("West landing",stone,-23,-16,62,72,0);
            Deck("Island platform",stone,-16,24,64,72,0);
            Walk(new Vector3(-16,0,66),new Vector3(0,5,66),4,stone);
            for(int i=0;i<6;i++)
            {
                float height=.19f+i*.48f;
                float x=-14.35f+i*1.54f;
                Box("Baggage store",pine,x,height/2,66,1.53f,height,3.93f);
                Box("Locker latch",copper,x,height*.59f,67.99f,.35f,.1f,.07f,false);
            }
            Fence(-16,64.09f,-5.6f,64.09f);
            Fence(-16,67.91f,-5.6f,67.91f);
            Guard(-22.86f,62,10,0,true,65.5f,70.5f);
            Fence(-23,62.13f,-16,62.13f);
            Fence(-15.9f,64,-15.9f,62);
            Deck("Track bed",slate,-31,24,72,78,-.2f,.6f);
            foreach(int z in new[]{74,76})
                Box("Rail",iron,-3.5f,-.13f,z,54,.14f,.13f,false);
            for(int i=0;i<53;i++)
                Box("Sleeper",oak,-30+i,-.18f,75,.27f,.11f,3.6f,false);
            Box("Platform edge",copper,.55f,.007f,71.59f,46.7f,.014f,.28f,false);
            Box("Rear wall",slate,-3.5f,1.89f,78,55,5.38f,.66f);
            Box("Sealed end wall",slate,-30.6f,2.35f,74.96f,.56f,6,6);
            Box("Tunnel portal",iron,-26.8f,2,72,.33f,5.1f,.24f);
            Deck("Covered approach",slate,-31,-10,71.8f,78,5,.56f);
            Box("Track stop",clay,23.63f,.42f,75,.58f,1.2f,5.6f);
            Box("Platform end",slate,24.16f,2.25f,75,.5f,5,6);
            Fence(-30.5f,72.1f,-23,72.1f);
            for(int i=0;i<5;i++)
            {
                float x=1+5.49f*i;
                Box("Column",iron,x,2.24f,72.36f,.39f,4.56f,.38f);
                Box("Light band",lamp,x,3.52f,72.36f,.46f,.22f,.46f,false);
                Box("Awning rib",pine,x,4.19f,70.94f,.44f,.48f,13.72f);
            }
            // The old ticket office faces arrivals. Its long counter now serves hot food.
            Box("Canteen tiles",tile,5.5f,1.98f,63.72f,9,3.96f,.24f);
            Box("Griddle",iron,5.5f,.44f,64.05f,6.5f,.88f,.61f);
            foreach(float x in new[]{1.58f,9.42f})
                Box("Window frame",pine,x,1.97f,66,.16f,3.94f,.16f);
            Box("Header",pine,5.5f,2.61f,66,7.74f,.38f,.36f);
            Box("Night window",lamp,5.5f,2.6f,66.21f,6.6f,.24f,.12f,false);
            Box("Counter",oak,5.5f,.96f,66,8.35f,.18f,1.14f);
            for(int i=0;i<4;i++) Drum("Stool",clay,2.48f+i*1.61f,.3f,67,.34f,.6f,true);
            Box("Stacks",pine,16,1.68f,64.6f,9,3.36f,1.75f);
            for(int i=0;i<5;i++)
            {
                Box("Shelf",oak,16,.42f+i*.56f,65.6f,9.08f,.06f,.61f,false);
                for(int j=0;j<8;j++)
                    Box("Book run",new[]{clay,copper,cloth,lime}[(j+3*i)%4],12.27f+j*1.04f,.67f+i*.56f,65.58f,.89f,.41f,.47f,false);
            }
            Bench(15,0,66.64f,4);
            Glow(4.84f,2.47f,67.91f,6);
            Glow(16,2.92f,67.39f,5.7f);
            Lamp(-19,0,63.7f);
            Lamp(-9,0,71.1f);
            Lamp(22.3f,0,65);
            Zone("West ramp - weather canopy",-9,1,66);
            for(int i=0;i<4;i++)
            {
                float x=-19+i*5.5f;
                Box("Colonnade",pine,x,3.95f,71.68f,.34f,8.9f,.34f);
                Box("Canopy strut",iron,x,8.17f,67.78f,.31f,.36f,9.14f);
            }
            Deck("Canopy",tile,-21.3f,0,63.5f,72.43f,8.65f);
        }

        void Lift()
        {
            Zone("Counterweight - fly loft and operator's booth",34,0,74);
            Deck("Crossing",slate,24,47,64,71,0);
            Deck("West gallery",iron,25,30,71,83,0);
            Deck("East gallery",iron,39,47,71,83,0);
            Deck("Back gallery",iron,30,39,80,83,0);
            Box("Back wall",slate,36,11.5f,83.15f,22.75f,29,.52f);
            Box("Shaft wall",iron,46.75f,11.5f,73.55f,.55f,29,19.6f);
            Box("West return",slate,25.13f,11.5f,77,.62f,29,12);
            Box("Southern return",iron,35.42f,15.25f,64.48f,22.5f,20,.45f);
            // Through-rungs connect all four service landings to the lower gallery.
            foreach(float x in new[]{26.7f,27.48f})
                Box("Ladder stile",copper,x,11.47f,80.32f,.084f,22.94f,.08f);
            for(int i=1;i<=68;i++)
                Box("Rung",iron,27.09f,i*.33f,80.32f,.86f,.054f,.085f,false);
            for(int i=0;i<4;i++)
            {
                float y=5.5f+5.37f*i;
                Box("Service balcony",stone,35.8f,y,81.7f,21,.44f,2.5f);
                for(int j=0;j<8;j++)
                    Box("Baluster",iron,28+j*2.58f,y+.57f,80.5f,.074f,1.14f,.08f,false);
                Box("Rim",copper,37.06f,y+1,80.5f,18.25f,.09f,.09f,false);
                Box("Gauge",i==1?lamp:copper,46.4f,y,75.5f,.22f,.38f,11,false);
            }
            for(int side=-1;side<=1;side+=2)
            {
                float x=34.5f+side*3.4f;
                Box("Guide",iron,x,11,75.5f,.47f,28,.68f);
                Box("Brass guide strip",copper,x,11,75.12f,.13f,28,.09f,false);
                Drum("Suspension",iron,34.5f+side*1.92f,17.4f,75.5f,.11f,16.5f);
                Box("Overhead brake beam",slate,34.5f,25,75.5f+side*2,22.4f,1.33f,1.6f);
            }
            Box("Hanger",iron,34.5f,24.78f,75.5f,6.3f,.64f,5.6f);
            for(int i=0;i<11;i++)
                Drum("Ballast plate",i==1||i==9?copper:iron,34.5f,1.3f+i*.79f,75.5f,3.25f,.76f);
            Fence(29.92f,70.91f,39.1f,70.91f);
            Fence(29.92f,70.91f,29.92f,80.08f);
            Fence(39.1f,70.91f,39.1f,80.08f);
            Fence(29.92f,80.08f,39.1f,80.08f);
            Fence(24,64.12f,37,64.12f);
            Fence(41,64.12f,46.66f,64.12f);
            Box("Shift wall",pine,44.5f,1.77f,79.58f,4,3.54f,.24f);
            Box("Sill",pine,42.55f,.54f,76.7f,.24f,1.08f,6);
            Box("Lintel",pine,42.55f,3.03f,76.7f,.24f,1.05f,6);
            Box("Desk",oak,43.16f,.54f,76.95f,1.17f,1.08f,3.44f);
            Box("Ledger",lime,43.36f,1.126f,76.05f,.5f,.09f,.69f,false);
            Box("Hatch",pine,44.54f,3.17f,73.84f,4,.72f,.28f);
            foreach(float z in new[]{73.87f,76.7f,79.38f})
                Box("Post",oak,42.55f,1.8f,z,.24f,3.6f,.24f);
            Bench(45.85f,0,77.12f,3,-90);
            foreach(float z in new[]{75.14f,78.26f})
                Box("Drop wire",iron,43.21f,3.03f,z,.04f,1.11f,.04f,false);
            Box("Task lamp",lamp,43.21f,2.5f,76.7f,.36f,.12f,3.9f,false);
            Deck("Watch roof",slate,41.95f,46.6f,73.2f,80.21f,3.88f);
            Glow(40.82f,3.12f,73.22f,6.54f);
            Glow(30.52f,4.89f,71.38f,10.2f);
            Glow(39.33f,10.68f,76.8f,12.5f);
            Glow(34.6f,24.48f,76.5f,21);
            foreach(var s in new[]{new Vector3(30.52f,5.16f,71.38f),new Vector3(39.33f,11,76.8f)})
            {
                float beamZ= s.x<35 ? 71.25f : 76.5f;
                Beam("Light chain",iron,s,new Vector3(s.x,25.61f,beamZ),.041f,.041f);
                Drum("Lift light",lamp,s.x,s.y,s.z,.37f,.52f);
                Drum("Reflector",pine,s.x,s.y+.25f,s.z,.58f,.12f);
            }
            for(int i=0;i<4;i++)
            {
                Box("Brake truss",iron,35.6f,26,66+i*5.25f,22.25f,.68f,.74f);
                Box("Headlight",lamp,35.6f,25.47f,66+i*5.25f,8,.38f,.45f,false);
            }
            Bench(27.13f,0,77,3,90);
            Lamp(29.44f,0,70.53f);
            Lamp(39.54f,0,70.53f);
        }
    }
}
