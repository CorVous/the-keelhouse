using UnityEngine;
using UnityEditor;
using static UnityEngine.Mathf;

namespace Nightjar
{
    internal sealed partial class District
    {
        void Habitat()
        {
            Zone("Basin water",0,0,0);
            Deck("Floodplain - fall through to respawn",pond,-218,288,-184,215,-.65f,.08f);
            Object.DestroyImmediate(area.GetChild(0).GetComponent<Collider>());
            Zone("Orchard - growing beds",86,0,9);
            for (int i=0;i<5;i++)
            {
                float x = 79+i*15;
                float z = 3+16*(i%3);
                Box("Cultivation crane",clay,x,15,z,1.3f,33,1.3f,true);
                Box("Jib",clay,x-6,29,z,24,.85f,1.1f,false);
                Beam("Stay",iron,new Vector3(x,31.5f,z),new Vector3(x-17,29,z),.13f,.13f);
                Box("Cable",iron,x-15,23.5f,z,.1f,11,.1f,false);
                Box("Suspension crossbar",iron,x-15,18.1f,z,6.4f,.4f,.65f,false);
                Drum("Tuning pedestal",iron,x-15,-.59f,z,1.43f,1.27f,true);
                Fork(x-15,0,z,3.5f);
                Shell(x-8,z-10,i);
            }
            OrchardPaths();
            Zone("Marsh - reed beds",0,0,10);
            // Banks narrow the boardwalk and frame the first clear view into town.
            var rng = new System.Random(311);
            for (int i=0;i<54;i++)
            {
                float z = (float)rng.NextDouble()*52-13;
                float x = (i%2==0 ? -1 : 1)*(8+(float)rng.NextDouble()*28) + Clamp(z-17,0,9);
                if((x>5 && (Abs(z)<6 || (x>29 && z<0))) || (z>34 && x>4 && x<25) || (x>6 && Abs(z-25)<7)) continue;
                float radius = 1.2f+(float)rng.NextDouble()*3;
                Drum("Reed island",reed,x,-.99f,z,radius,1);
                for(int k=0;k<5;k++)
                {
                    float h=.4f+(float)rng.NextDouble()*1.22f;
                    Box("Sedge",reed,x+Sin(k*2)*radius*.65f,h/2-.51f,z+Cos(k*2)*radius*.65f,.105f,h,.14f,false)
                        .rotation = Quaternion.Euler(0,27*k,9);
                }
            }
        }

        void OrchardPaths()
        {
            Zone("Orchard - cultivation walk",86,0,16);
            Walk(new Vector3(68,5,45.5f),new Vector3(84,0,45.5f),4,stone);
            for(int i=1;i<5;i++)
                Box("Trestle",iron,84-3*i,.47f*i-.8f,45.5f,.7f,.94f*i+.74f,3.8f);

            Deck("Crane wharf",stone,84,90,41,49,0);
            Walk(new Vector3(87,0,41),new Vector3(87,0,27),3.8f,oak);
            Deck("Cultivation crossroad",stone,83,91,23,27,0);
            Walk(new Vector3(11.5f,0,25),new Vector3(83,0,25),3.4f,oak);
            for(int i=0;i<8;i++)
            {
                float x=14+i*9;
                Lamp(x,0,26.46f,1.22f);
                Box("Causeway footing",iron,x,-.96f,25,.6f,1.55f,3.4f);
            }
            for(int i=0;i<4;i++)
                Box("Lower conduit",tile,21+i*18,-.55f,25,17.98f,.64f,1.75f,false);
            Walk(new Vector3(86,0,23),new Vector3(86,0,15),3.4f,oak);
            Deck("Shell walk",stone,82.5f,89.5f,3,15,0);
            Walk(new Vector3(86,0,3),new Vector3(86,0,-5),3.4f,oak);
            Deck("South landing",stone,82.5f,89.5f,-9,-5,0);
            Walk(new Vector3(82.5f,0,-7),new Vector3(75,0,-7),3.4f,oak);
            Deck("Seed nursery",stone,67,75,-13,-1,0);
            Bench(71,0,-11.84f,3.4f);
            Walk(new Vector3(91,0,25),new Vector3(97,0,25),3.4f,oak);
            Deck("Shell three",stone,97,105,20,30,0);
            Walk(new Vector3(101,0,20),new Vector3(101,0,9),3.4f,oak);
            Deck("East turn",stone,97,105,5,9,0);
            Walk(new Vector3(89.5f,0,7),new Vector3(97,0,7),3.4f,oak);
            Walk(new Vector3(105,0,7),new Vector3(112,0,7),3.4f,oak);
            Deck("Grafting wharf",stone,112,120,4,10,0);
            Walk(new Vector3(116,0,4),new Vector3(116,0,-2),3.4f,oak);
            Deck("Fourth cultivation bed",stone,112,120,-12,-2,0);
            Walk(new Vector3(120,0,7),new Vector3(127,0,7),3.4f,oak);
            Deck("Last cultivation bed",stone,127,135,4,14,0);
            Bench(131,0,12.98f,4,180);
            for (int i=0;i<5;i++)
            {
                float x=71+i*15;
                float z=-7+16*(i%3);
                Lamp(x-2.65f,0,z-3.71f,1.5f);
                foreach(int side in new[]{-1,1})
                {
                    if ((i<=1 && side==1) || ((i==2 || i==4) && side==-1)) continue;
                    float row=x+side*3.12f;
                    Box("Growing bed",glass,row,.34f,z,.71f,.68f,6.2f);
                    foreach(float end in new[]{z-2.91f,z+2.91f})
                        Box("Rack upright",pine,row,1.68f,end,.14f,2.38f,.14f);
                    Box("Drying frame",oak,row,2.82f,z,.2f,.18f,5.96f);
                    // The empty starter shells hang above their own trough after harvest.
                    for(int j=0;j<6;j++)
                    {
                        float rackZ=z-2.24f+j*.89f;
                        float low=.91f+((j+2*i)%3)*.19f;
                        Box("Culture line",iron,row,(low+2.8f)*.5f,rackZ,.026f,2.8f-low,.026f,false);
                        for(int n=0;n<4;n++)
                            Drum("Starter shell",(n+j)%3==0?glass:pearl,row,low+.07f+n*.39f,rackZ,.28f-n*.032f,.092f)
                                .rotation=Quaternion.Euler(11*j%33,0,13*(n%3)-13);
                    }
                }
            }
            Lamp(84.52f,0,42.12f);
            Lamp(89.37f,0,26.34f);
        }

        void InstallReceiver(float x)
        {
            var source=AssetDatabase.LoadAssetAtPath<GameObject>(Folder+"/Reedphone.fbx");
            var radio=(GameObject)PrefabUtility.InstantiatePrefab(source,area);
            radio.transform.position=new Vector3(x,.94f,-4.64f);
            var renderer=radio.GetComponentInChildren<MeshRenderer>();
            // The controls project farther out than the back of the case.
            if (renderer.bounds.center.z>radio.transform.position.z)
                radio.transform.Rotate(Vector3.up,180,Space.World);
            var materials=renderer.sharedMaterials;
            for(int i=0;i<materials.Length;i++)
                materials[i]=AssetDatabase.LoadAssetAtPath<Material>(Folder+"/"+materials[i].name+".mat") ?? materials[i];
            renderer.sharedMaterials=materials;
            var collider=renderer.gameObject.AddComponent<BoxCollider>();
            var bounds=renderer.GetComponent<MeshFilter>().sharedMesh.bounds;
            collider.center=bounds.center;
            collider.size=bounds.size;
            PrefabUtility.RecordPrefabInstancePropertyModifications(radio.transform);
            PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);
        }

        void Station()
        {
            Zone("Listening station - watch room and tide gauge",0,0,-7);
            Deck("Station deck",oak,-6,6,-13,4,0);
            foreach (int sign in new[]{-1,1})
            {
                float x = sign*4.7f;
                for(int z=-12;z<=3;z+=5)
                    Box("Pier",iron,x,-1,z,.42f,2,.42f,false);
                Box("Windbreak",pine,x,1.96f,-8,.26f,3.92f,8);
                Box("Window sill",pine,sign*3.35f,.51f,-4,2.76f,1.02f,.22f);
                Box("Window head",pine,sign*3.35f,3.37f,-4,2.76f,1.05f,.22f);
                Box("Door jamb",iron,sign*2,1.95f,-4,.18f,3.9f,.3f);
                Box("Glazing bar",iron,sign*3.4f,1.97f,-4,.07f,2,.14f,false);
                Box("Gabled roof",slate,sign*2.65f,4.54f,-7.95f,5.65f,.24f,9.6f)
                    .rotation = Quaternion.Euler(0,0,-sign*15);
                if(sign<0) Fence(-5.85f,-12.8f,-5.85f,3.8f);
                else Guard(5.85f,-12.8f,16.6f,0,true,-2.5f,2.5f);
                Fence(sign*5.85f,3.8f,sign*1.86f,3.8f);
            }
            Fence(-5.85f,-12.8f,5.85f,-12.8f);
            Box("Ceiling",oak,0,3.94f,-8,9.43f,.18f,8.4f);
            Box("Porch lintel",pine,0,3.51f,-4,4.1f,.86f,.3f);
            for(int i=0;i<5;i++)
            {
                float span = 8.9f-i*1.71f;
                Box("Weatherboard",pine,0,4.04f+i*.27f,-4,span,.29f,.26f);
                Box("Weatherboard",pine,0,4.04f+i*.27f,-12,span,.29f,.26f);
            }
            Box("Porch light",lamp,0,3.34f,-3.8f,1.45f,.16f,.25f,false);
            Glow(-2.35f,2.3f,-6.5f,5.7f);
            Box("Chart wall",pine,0,2,-12,9.5f,4,.2f);
            Box("Chart",oak,0,2.24f,-11.85f,3.72f,2.98f,.17f,false);
            Deck("Hydrophone console",oak,-4.55f,-2.05f,-5.45f,-4.15f,.94f,.92f);
            for(int i=0;i<3;i++)
            {
                float x=-4.1f+i*.77f;
                if (i==1)
                {
                    InstallReceiver(x);
                    continue;
                }
                Box("Receiver",iron,x,1.21f,-4.64f,.73f,.63f,.45f);
                Drum("Station dial",pearl,x,1.22f,-4.9f,.21f,.09f).rotation=Quaternion.Euler(90,0,0);
            }
            Bench(3.9f,0,-8.4f,4,-90);
            Bench(2.88f,0,-11.26f,2.41f);
            Box("Chart hood",pine,0,3.65f,-11.26f,3.92f,.16f,.95f);
            Box("Chart light",lamp,0,3.55f,-10.88f,3.68f,.07f,.14f,false);
            Glow(-.82f,3.14f,-10.54f,4.12f);
            Glow(.82f,3.14f,-10.54f,4.12f);
            Box("Watch table",oak,2.2f,.39f,-9,1.6f,.78f,1.2f);
            Lamp(-2.24f,0,-3.75f);
            Lamp(2.24f,0,-3.75f);
            Fork(-4,0,1.8f,1.45f);
            Bench(4.5f,0,2.17f,1.97f,-90);
            Drum("Mooring buoy",copper,-2.8f,.52f,2,.28f,1.04f,true);

            Zone("Wetland - causeway and passing place",0,0,17);
            void Piles(float x,float z,float reach,float yaw=0)
            {
                var dir = Quaternion.Euler(0,yaw,0)*Vector3.right;
                var center = new Vector3(x,-.46f,z);
                Beam("Sleeper",iron,center-dir*reach,center+dir*reach,.42f,.29f);
                foreach(int sign in new[]{-1,1})
                {
                    var p = center + sign*(reach-.24f)*dir;
                    Drum("Driven pile",oak,p.x,-1.43f,p.z,.22f,1.86f);
                }
            }
            foreach(int z in new[]{5,10,14}) Piles(0,z,1.8f);
            Piles(0,16,3.75f);
            Piles(0,19,3.75f);
            Piles(5.5f,21.5f,1.8f,45);
            Piles(9,24,2.45f);
            Piles(9,26,2.45f);
            Piles(9,30,1.8f);
            Piles(9,35,1.8f);
            Walk(new Vector3(0,0,4),new Vector3(0,0,15),3.6f,oak);
            Deck("Passing place",oak,-3.8f,3.8f,15,20,0);
            Fence(-3.66f,15.1f,-1.68f,15.1f);
            Fence(1.68f,15.1f,3.66f,15.1f);
            Fence(3.66f,15.1f,3.66f,17.26f);
            Fence(-3.66f,15,-3.66f,19.86f);
            Fence(-3.66f,19.86f,1.46f,19.86f);
            Bench(-2.9f,0,17.5f,3,90);
            Walk(new Vector3(2,.014f,18),new Vector3(9,.014f,25),3.6f,oak,false);
            Fence(1.46f,19.86f,7.32f,25.72f);
            Fence(7.32f,25.72f,7.32f,27);
            Fence(3.66f,17.26f,9.82f,23.42f);
            Fence(9.82f,23.42f,11.5f,23.42f);
            Fence(10.68f,26.58f,11.5f,26.58f);
            Deck("Turnout",oak,6.5f,11.5f,23,27,0);
            Walk(new Vector3(9,0,27),new Vector3(9,0,36),3.6f,oak);
            for(int i=0;i<4;i++)
            {
                Lamp(i%2==0?-1.72f:1.72f,0,5+i*3,.84f);
                Lamp(i%2==0?7.28f:10.72f,0,27+i*2.8f,.84f);
            }
            Lamp(-3.4f,0,19.48f);
            Lamp(11.2f,0,23.45f);
        }

        void Workshop()
        {
            Zone("Mender's house - boat well and freight landing",12,0,46);
            Deck("Freight apron",stone,7,22,36,40,0);
            Deck("West quay",stone,1,3,40,56,0);
            Deck("Mooring wall",stone,3,7,51,56,0);
            Deck("Repair hall",oak,7,17,40,56,0);
            Deck("Lower exit",stone,21.8f,24,44,46,0);
            // Route to the canal goes below the inclined loading way at its high end.
            Deck("Rear quay",stone,17,24,51,56,0);
            Deck("Alongside",stone,21.8f,24,46,51,0);
            Box("Workshop wall",pine,1,2.8f,48,.25f,5.6f,16);
            Box("Tool storage",pine,9,2.65f,55.8f,16,5.3f,.4f);
            Deck("Hoist loft",slate,.6f,16.9f,39.4f,56,5.85f,.42f);
            foreach(int z in new[]{40,47,54})
            {
                foreach(int x in new[]{2,16}) Box("Post",iron,x,2.78f,z,.34f,5.56f,.34f);
                Box("Gantry",iron,9,5.25f,z,14.5f,.38f,.36f);
                Beam("Knee brace",oak,new Vector3(2,3.11f,z),new Vector3(4.25f,5.22f,z),.32f,.32f);
                Beam("Knee brace",oak,new Vector3(16,3.11f,z),new Vector3(13.75f,5.22f,z),.32f,.32f);
            }
            Box("Winch track",copper,5,4.98f,45.5f,.3f,.36f,10,false);
            foreach (int z in new[]{44,47})
            {
                Box("Sling",iron,5,4,z,.07f,1.9f,.08f,false);
                Arc("Shell in repair",pearl,new Vector3(5,1.4f,z),Vector3.right,1.55f,1.85f,.32f,2.7f,9);
            }
            Box("Punt",pine,5,.02f,45.5f,3.25f,.56f,8);
            Box("Loading lip",clay,5,.42f,49.38f,3.25f,.24f,.22f);
            Box("Trestle",oak,12.76f,.47f,45.2f,2.2f,.94f,5.25f);
            for(int i=0;i<5;i++)
                Drum("Test blank",i%2==0?pearl:glass,12.65f,1.12f,43.6f+i*.77f,.27f,.26f+.1f*i);
            for(int x=3;x<16;x+=3)
            {
                Box("Parts drawer",oak,x,1,55,2.75f,2,1);
                Box("Tool strip",copper,x,1.28f,54.46f,2.5f,.1f,.08f,false);
            }
            Glow(8.5f,3.91f,45,7.5f);
            Glow(16,2.6f,52.7f,5.3f);
            for(int i=0;i<3;i++)
            {
                Box("Fender",copper,7.15f,.22f,41+4.6f*i,.24f,.44f,1.1f,false);
                Box("Loft vent",glass,4+i*4.2f,3.72f,55.5f,3.23f,1.2f,.14f,false);
            }
            Lamp(7.3f,0,40.3f);
            Lamp(16.3f,0,51.5f);
            Fence(11,36.15f,21.8f,36.15f);
            Fence(21.85f,36.15f,21.85f,40);
            Walk(new Vector3(19.5f,0,40),new Vector3(19.5f,5,56),4.6f,stone);
            for(int i=1;i<=3;i++)
            {
                float h= i*.9375f-.39f;
                Box("Ramp trestle",iron,19.5f,h/2-.33f,40+3*i,4.35f,h+.66f,.38f);
            }
            Fence(21.86f,44.1f,24,44.1f);
            Fence(23.91f,48,23.91f,56);
            Deck("Underpass",stone,17,21.8f,50,51,0);
            Lamp(17.5f,0,39.8f);
            Lamp(21.5f,5,56.2f);
        }
    }
}
