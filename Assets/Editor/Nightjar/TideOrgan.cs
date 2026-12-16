using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Nightjar
{
    internal sealed partial class District
    {
        // The tide pressurises an air chest below each resonator. A keeper can
        // reach the water slot, the tuning table and the throat on foot.
        void TideOrgan()
        {
            Zone("South weir - processional arcade",35,22,-119);
            Deck("Aqueduct forecourt",stone,-71,141,-124,-113,22,1.3f);
            Deck("West return",stone,-71,-53,-148,-124,22,1.3f);
            Deck("East return",stone,123,141,-148,-124,22,1.3f);
            Deck("Conductor's bridge",oak,31,39,-148,-124,22,.55f);
            Deck("Sounding gallery",stone,-71,141,-172,-148,22,1.3f);
            OrganKerb(-71,-113,-62.5f,-113,22);
            OrganKerb(-57.5f,-113,32.5f,-113,22);
            OrganKerb(37.5f,-113,127.5f,-113,22);
            OrganKerb(132.5f,-113,141,-113,22);

            foreach(int sign in new[]{-1,1})
            {
                float a=35+sign*4;
                float b=35+sign*88;
                float end=35+sign*106;
                OrganKerb(a,-124,b,-124,22);
                OrganKerb(a,-148,b,-148,22);
                OrganKerb(a,-124,a,-148,22);
                OrganKerb(b,-124,b,-133,22);
                OrganKerb(b,-138,b,-148,22);
                OrganKerb(end,-113,end,-172,22);
                float center=35+sign*52;
                Arc("Stone bow",mist,new Vector3(center,34,-123),Vector3.right,48,27,2.1f,2,22);
                Beam("Tension tie",iron,new Vector3(a,33.4f,-123),new Vector3(35+100*sign,33.4f,-123),.42f,.69f);
                for(int j=1;j<=5;j++)
                {
                    float q=(j-3)/3f;
                    float rise=Sqrt(1-q*q)*27;
                    Box("Hanger",iron,center+48*q,34+rise/2,-123,.14f,rise,.14f,false);
                }
                // Salt-proof drums carry the gallery and bow together.
                foreach(float x in new[]{a,35+100*sign})
                {
                    Drum("Arcade pier",slate,x,15,-123,1.47f,39,true);
                    Drum("Springing",copper,x,33,-123,1.71f,.47f);
                    Drum("Tide mark",glass,x,.17f,-123,1.56f,.82f);
                }
                for(int j=1;j<=4;j++)
                {
                    float x=35+sign*20*j;
                    Box("Arcade pile",mist,x,9,-118,2.86f,24,6.8f);
                    Bench(x,22,-114.6f,4.3f,180);
                    Lamp(x+sign*3,22,-114.2f);
                }
                foreach(float z in new[]{-128f,-143f})
                    Box("Abutment",mist,35+sign*100,9,z,9,24,3.6f);
                Beam("Bridge girder",iron,new Vector3(a-sign*.51f,20.93f,-149),new Vector3(a-sign*.51f,20.93f,-123),.6f,1.04f);
                Lamp(a-sign*.45f,22,-145.85f);
            }

            Zone("Eleven breaths - hollow Vesperglass ranks",35,22,-163);
            // The stone wall is the dam itself. Each buttress divides two
            // sluices, and each bell has a separate foundation in the pool.
            Box("Pressure wall",slate,35,30,-175,228,66,6);
            for(int i=-6;i<=5;i++)
            {
                float x=45+i*20;
                Box("Weir fin",mist,x,31,-170.5f,4.2f,69,5.5f);
                Beam("Battered footing",stone,new Vector3(x,-3,-158),new Vector3(x,22,-170),4.2f,5);
                Box("Bearing",stone,x,9,-149,2.6f,24,2);
                if(i==5) continue;
                Beam("Gate lintel",iron,new Vector3(x,47,-171),new Vector3(x+20,47,-171),1,2);
            }
            float[] tops={57,72,63,94,110,136,116,88,64,77,50};
            for(int i=0;i<tops.Length;i++)
            {
                float x=-65+20*i;
                Drum("Pneumatic caisson",slate,x,9,-163,5.93f,24,true);
                Drum("Filter apron",tile,x,-.5f,-163,6.39f,2);
                Drum("Upper seal",copper,x,19.75f,-163,6.15f,.79f);
                Box("Windway",iron,x,10.43f,-157.45f,3.75f,20.65f,1.26f);
                Box("Open water slot",pine,x,.23f,-156.63f,3.7f,1.81f,.45f);
                for(int j=-2;j<=2;j++)
                    Box("Debris screen",copper,x+j*.7f,.28f,-156.32f,.12f,1.8f,.22f,false);
                BellMouth(i,x,tops[i]);
                // Bench and tuned tongue inside the mouth. Families leave
                // a small terracotta vowel beside the tongue for each birth.
                Bench(x,22,-166.63f,3.53f);
                Deck("Votive ledge",oak,x+2.78f,x+4.1f,-164.57f,-161.38f,22.91f,.93f);
                int count=2+i%4;
                for(int j=0;j<count;j++)
                {
                    float length=.22f+.1f*((j+i)%4);
                    Drum("Name vessel",j%3==0?clay:lime,x+3.36f,22.91f+length*.5f,-164.18f+j*.55f,.19f,length);
                    Drum("Vessel opening",iron,x+3.36f,22.92f+length,-164.18f+j*.55f,.11f,.02f);
                }
                Box("Feed block",iron,x-3.64f,22.31f,-163,1.3f,.62f,2.56f);
                Box("Split reed",glass,x-3.54f,23.3f,-163,.29f,1.6f,1.21f);
                Box("Labium",copper,x-3.72f,24.66f,-163,.29f,.85f,1.21f);
                Beam("Labium bracket",iron,new Vector3(x-4.88f,25,-163),new Vector3(x-3.72f,25,-163),.23f,.24f);
                Box("Throat light",lamp,x,27.15f,-157.61f,3.09f,.17f,.4f,false);
                Box("Register inlay",i%2==0?tile:clay,x,22.012f,-156,2.4f,.025f,3.7f,false);
                if(i<10)
                {
                    Bench(x+10,22,-158,4.7f);
                    Lamp(x+12.65f,22,-157.84f);
                }
            }
            OrganUndercroft();
            OrganSlips();
        }

        // Copings follow the edges without long strings of repeated uprights.
        void OrganKerb(float x1,float z1,float x2,float z2,float y)
        {
            Vector3 a=new Vector3(x1,y,z1), b=new Vector3(x2,y,z2);
            Beam("Parapet",slate,a+Vector3.up*.48f,b+Vector3.up*.48f,.28f,.96f,true);
            Beam("Hand-polished coping",oak,a+Vector3.up*.995f,b+Vector3.up*.995f,.34f,.104f,false);
        }

        void OrganUndercroft()
        {
            Zone("Brine school - reed landing and tide gauges",35,0,-147);
            Deck("Listening walk",oak,32.5f,37.5f,-124,-113,0);
            Deck("School raft",pine,27,43,-148,-124,0,.53f);
            Deck("Screen inspection",stone,-70,140,-154,-148,0,.66f);
            Deck("Sluice approach",iron,29,41,-156,-154,0,.65f);
            OrganKerb(-70,-148,27,-148,0);
            OrganKerb(43,-148,140,-148,0);
            OrganKerb(-70,-154,29,-154,0);
            OrganKerb(41,-154,140,-154,0);
            OrganKerb(-70,-148,-70,-154,0);
            OrganKerb(140,-148,140,-154,0);
            OrganKerb(29,-154,29,-156,0);
            OrganKerb(41,-154,41,-156,0);
            OrganKerb(29,-156,41,-156,0);
            foreach(int sign in new[]{-1,1})
            {
                float inX=35+2.5f*sign, outX=35+8*sign;
                OrganKerb(inX,-113,inX,-124,0);
                OrganKerb(inX,-124,outX,-124,0);
                OrganKerb(outX,-124,outX,-133,0);
                OrganKerb(outX,-138,outX,-148,0);
                float x=35+sign*5;
                Box("Practice table",oak,x,.43f,-143,1.4f,.86f,5.72f);
                Bench(x-sign*1.68f,0,-143,4.75f,90*sign);
                for(int j=0;j<6;j++)
                {
                    float z=-141+j*(-.82f), h=.26f+j*.13f;
                    Drum("Sample bell",j%2==0?glass:pearl,x,.86f+h/2,z,.29f,h);
                    Drum("Bell rim",copper,x,.86f+h,z,.31f,.049f);
                    Drum("Bell aperture",iron,x,.888f+h,z,.21f,.01f);
                }
                // Wet bench under the bridge, clear of the travel lane.
                Box("School slates",slate,x,1.53f,-127,4.38f,2.97f,.34f);
                for(int j=0;j<5;j++)
                    Box("Pitch stroke",lime,x-1.68f+.8f*j,1.18f+.13f*j,-127.19f,.43f,.11f+.26f*j,.06f,false);
                Bench(x,0,-129.63f,4.13f);
                foreach(float z in new[]{-125f,-135f,-147f})
                    Drum("Quay pile",iron,x,-1.66f,z,.61f,2.42f);
                Lamp(x,0,-147);
            }
            for(int i=0;i<11;i++)
            {
                float x=-65+20*i;
                Box("Inlet sill",stone,x,-1.33f,-151,1.66f,1.61f,6);
                Lamp(x+3.2f,0,-153.54f);
                Box("Gauge staff",lime,x-3.91f,2.41f,-153.76f,.56f,5.77f,.28f);
                for(int j=0;j<5;j++)
                    Box("Gauge band",j==3?clay:iron,x-3.91f,.71f+j*.91f,-153.59f,.51f,.16f,.1f,false);
            }
        }

        void OrganSlips()
        {
            foreach(int sign in new[]{-1,1})
            {
                float x=35+48*sign;
                Zone(sign<0?"West slip - voicing bench":"East slip - lunch over the sluice",x,11,-135.5f);
                // Halfway refuge lets a handcart brake on a level surface.
                void Slip(float a,float h,float b)
                {
                    Vector3 lo=new Vector3(a,h,-135.5f), hi=new Vector3(b,h+11,-135.5f);
                    Walk(lo,hi,5,oak,false);
                    foreach(int edge in new[]{-1,1})
                    {
                        var offset=new Vector3(0,.47f,edge*2.39f);
                        Beam("Slip guard",pine,lo+offset,hi+offset,.18f,.97f,true);
                        offset.y=.99f;
                        Beam("Slip coping",copper,lo+offset,hi+offset,.24f,.12f);
                        offset.y=-.48f;
                        Beam("Carriage stringer",iron,lo+offset,hi+offset,.61f,.75f);
                    }
                    for(int k=1;k<4;k++)
                    {
                        var p=Vector3.Lerp(lo,hi,k/4f);
                        Box("Slip trestle",stone,p.x,p.y/2-1.29f,p.z,.89f,p.y+1.4f,5.2f);
                    }
                }
                Slip(35+8*sign,0,x-3*sign);
                Slip(x+3*sign,11,35+88*sign);
                Deck("Rest stage",oak,x-3,x+3,-145,-126,11,.55f);
                OrganKerb(x-3,-126,x+3,-126,11);
                OrganKerb(x-3,-145,x+3,-145,11);
                foreach(int side in new[]{-1,1})
                {
                    float u=x+2.92f*side;
                    OrganKerb(u,-126,u,-133,11);
                    OrganKerb(u,-138,u,-145,11);
                    foreach(float z in new[]{-127f,-144f})
                        Box("Workshop pile",pine,u,6.5f,z,.33f,17,.33f);
                }
                foreach(float z in new[]{-129f,-142f})
                {
                    Box("Purlin",iron,x,14.7f,z,5.95f,.3f,6.52f);
                    Box("Verandah roof",tile,x,15,z,6.8f,.42f,6.91f);
                    Box("Warm strip",lamp,x,14.49f,z,3.54f,.16f,.47f,false);
                }
                Bench(x,11,-127.15f,4,180);
                Bench(x-1.98f,11,-141.53f,3.93f,90);
                Box("Work table",oak,x+.86f,11.43f,-141.6f,1.79f,.86f,4.75f);
                for(int j=0;j<4;j++)
                {
                    float z=-143.14f+j*.92f;
                    if(sign<0)
                    {
                        Box("Felt mat",cloth,x+.86f,11.88f,z,1.52f,.04f,.75f,false);
                        Box("Tuning tongue",pearl,x+.63f,11.97f,z,.55f+j*.22f,.14f,.21f,false);
                    }
                    else
                    {
                        Drum("Plate",lime,x+.88f,11.896f,z,.33f,.07f);
                        Drum("Cup",clay,x+1.42f,11.985f,z,.13f,.25f);
                    }
                }
            }
        }

        // Sweep a hollow pipe. The first ring has a real break at the mouth
        // facing the gallery, with jambs and a soffit joining the two skins.
        void BellMouth(int index,float x,float top)
        {
            float[] levels={22,27.2f,28.5f,30,31,34,top-13,top-12,top-11,top-6,top-2,top-1,top};
            float[] radius={5.82f,5.82f,6.05f,6.05f,5.15f,4.35f,4.35f,4.72f,4.55f,5.2f,6.4f,7.31f,7.31f};
            const int sides=32;
            int rings=levels.Length, skin=rings*sides;
            var vertices=new Vector3[2*skin];
            var uv=new Vector2[2*skin];
            var body=new List<int>();
            var lining=new List<int>();
            var rim=new List<int>();
            var glaze=new List<int>();
            void Quad(List<int> tris,int a,int b,int c,int d)
            {
                tris.Add(a); tris.Add(b); tris.Add(c);
                tris.Add(a); tris.Add(c); tris.Add(d);
            }
            for(int j=0;j<rings;j++)
            {
                for(int i=0;i<sides;i++)
                {
                    int a=j*sides+i,b=j*sides+(i+1)%sides;
                    float angle=i*2*PI/sides;
                    float step=(i%4==0 && j>=4) ? .23f : 0;
                    float flare=j>=rings-3 ? Sin(3*angle+index)*.77f : 0;
                    Vector3 radial=new Vector3(Sin(angle),0,Cos(angle));
                    Vector3 spine=Vector3.up*(levels[j]-22+flare);
                    vertices[a]=spine+radial*(radius[j]+step);
                    vertices[a+skin]=spine+radial*(radius[j]-.72f);
                    uv[a]=uv[a+skin]=new Vector2((float)i/sides,(levels[j]-22)/(top-22));
                    bool opening=i<2 || i>=sides-2;
                    if(j==0)
                    {
                        if(i==2) Quad(rim,a,a+sides,a+sides+skin,a+skin);
                        if(i==sides-2) Quad(rim,a,a+skin,a+sides+skin,a+sides);
                        if(opening) continue;
                    }
                    if(j==0 || (j==1 && opening)) Quad(rim,a,a+skin,b+skin,b);
                    if(j==rings-1)
                    {
                        Quad(rim,a,b,b+skin,a+skin);
                        continue;
                    }
                    var colour=(j==2 || j==7 || j==11) ? rim : (i%4==0 && j>=4 ? glaze : body);
                    Quad(colour,a,b,b+sides,a+sides);
                    Quad(j==7 || j==10 ? rim : lining,a+skin,a+skin+sides,b+skin+sides,b+skin);
                }
            }
            string path=Folder+"/Tide pipe "+(index+1)+".asset";
            var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);
            bool first=!mesh;
            if(first) mesh=new Mesh { name="Resonator "+(index+1) };
            else mesh.Clear();
            mesh.vertices=vertices;
            mesh.uv=uv;
            mesh.subMeshCount=4;
            mesh.SetTriangles(body,0);
            mesh.SetTriangles(lining,1);
            mesh.SetTriangles(rim,2);
            mesh.SetTriangles(glaze,3);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            if(first) AssetDatabase.CreateAsset(mesh,path);
            else EditorUtility.SetDirty(mesh);
            var pipe=new GameObject("Wind chamber "+(index+1),typeof(MeshFilter),typeof(MeshRenderer),typeof(MeshCollider));
            pipe.transform.SetParent(area,false);
            pipe.transform.position=new Vector3(x,22,-163);
            pipe.GetComponent<MeshFilter>().sharedMesh=mesh;
            pipe.GetComponent<MeshRenderer>().sharedMaterials=new[]{index%2==0 ? tile : pine,pearl,copper,glass};
            pipe.GetComponent<MeshCollider>().sharedMesh=mesh;
            GameObjectUtility.SetStaticEditorFlags(pipe,StaticEditorFlags.BatchingStatic);
        }

        internal static void OrganVisits(System.Action<string,Vector3[]> route)
        {
            Vector3 High(float x,float z) => new Vector3(x,22,z);
            Vector3 Low(float x,float z) => new Vector3(x,0,z);
            Vector3 Half(float x,float z) => new Vector3(x,11,z);
            route("Organ forecourt",new[]{High(-60,-113),High(-60,-119),High(35,-119),High(130,-119),High(130,-113)});
            route("Organ bridge",new[]{High(35,-113),High(35,-119),High(35,-153)});
            route("Organ gallery",new[]{High(-60,-119),High(-60,-153),High(-65,-153),High(135,-153),High(130,-153),High(130,-119)});
            for(int i=0;i<11;i++)
            {
                float x=-65+20*i;
                route("Wind chamber "+(i+1),new[]{High(x,-153),High(x,-163),High(x,-165)});
            }
            route("Brine school",new[]{Low(35,-113),Low(35,-135.5f),Low(35,-152),Low(35,-155)});
            route("Sluice inspection",new[]{Low(-65,-152),Low(35,-152),Low(135,-152)});
            foreach(int sign in new[]{-1,1})
            {
                string side=sign<0?"West":"East";
                float x=35+48*sign, landing=35+95*sign;
                route(side+" pressure slip",new[]{Low(35,-135.5f),Low(35+8*sign,-135.5f),Half(x-3*sign,-135.5f),
                    Half(x+3*sign,-135.5f),High(35+88*sign,-135.5f),High(landing,-135.5f),High(landing,-119)});
                route(side+" rest",new[]{Half(x,-128.65f),Half(x,-135.5f),Half(x-.82f,-141.75f)});
            }
        }
    }
}
