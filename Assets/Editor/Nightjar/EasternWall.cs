using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Nightjar
{
    internal sealed partial class District
    {
        // Each of the four little valleys stops short of the cross-aisles.
        // Local coordinates run uphill (+x) and along the galleries (+z).
        static readonly float[] OrchardBays = { -69.5f, -18.5f, 38.5f, 88 };
        static readonly int[] OrchardRooms = { 1, 3, 0, 2, 1, 0, 3 };
        static readonly string[] OrchardNames = {
            "Spat nursery", "Graft hospital", "Wax chandlery", "Crown household",
            "Fruit press", "Pickers' kitchen", "Dawn chimes"
        };

        internal static void EasternVisits(System.Action<string,Vector3[]> route)
        {
            for(int n=0;n<OrchardRooms.Length;n++)
            {
                var front=new Vector3(154+20*n,22*n,OrchardBays[OrchardRooms[n]]);
                Vector3 P(float d,float z) => front+new Vector3(d,0,z);
                route("East - "+OrchardNames[n],new[]{ P(2,-5),P(2,0),P(8,0),P(8,2.9f) });
            }
        }

        void EasternWall()
        {
            for(int n=0;n<OrchardRooms.Length;n++)
            {
                float x=154+20*n, y=22*n;
                Zone("East orchard "+(n+1)+" - "+OrchardNames[n],x,y,0);
                var grove=new RootGrove();
                for(int b=0;b<OrchardBays.Length;b++)
                {
                    float z=OrchardBays[b];
                    grove.Grow(z,n,b);
                    if(b==OrchardRooms[n]) OrchardRoom(x,y,z,n);
                    else OrchardYard(x,y,z,n,b);
                }
                grove.Finish(this,n);
            }
        }

        // One closed low-poly mesh per terrace. The trees fork at different
        // heights, graft together overhead, then send props back to the soil.
        sealed class RootGrove
        {
            readonly List<Vector3> vertices=new List<Vector3>();
            readonly List<Vector2> uv=new List<Vector2>();
            readonly List<int>[] faces={ new List<int>(),new List<int>(),new List<int>(),
                new List<int>(),new List<int>(),new List<int>() };
            const int Bark=0, BarkLight=1, Moss=2, Leaf=3, Fruit=4, Gill=5;

            void Tri(int m,int a,int b,int c)
            {
                faces[m].Add(a); faces[m].Add(b); faces[m].Add(c);
            }

            // Interpolate radius with the centreline. Flutes follow the bend,
            // so even a low branch has a readable underside from the lane.
            void Limb(int mat,int sides,params Vector4[] knots)
            {
                int rows=(knots.Length-1)*3;
                Vector4 Sample(int row)
                {
                    float u=Clamp(row,0,rows)/3f;
                    int i=Min(FloorToInt(u),knots.Length-2);
                    float t=u-i;
                    var a=knots[Max(0,i-1)];
                    var b=knots[i];
                    var c=knots[i+1];
                    var d=knots[Min(i+2,knots.Length-1)];
                    return b+.5f*t*(c-a+t*(2*a-5*b+4*c-d+t*(3*(b-c)+d-a)));
                }
                int first=vertices.Count;
                var across=Vector3.right;
                for(int row=0;row<=rows;row++)
                {
                    var p=Sample(row);
                    Vector3 tangent=((Vector3)(Sample(row+1)-Sample(row-1))).normalized;
                    across=Vector3.ProjectOnPlane(across,tangent).normalized;
                    var other=Vector3.Cross(tangent,across);
                    for(int j=0;j<sides;j++)
                    {
                        float angle=2*PI*j/sides;
                        float r=Max(.035f,p.w)*(1+.092f*Cos(5*angle+row*.18f));
                        vertices.Add((Vector3)p+r*(Cos(angle)*across+Sin(angle)*other));
                        uv.Add(new Vector2((float)j/sides,(float)row/rows));
                        if(row==0) continue;
                        int a=first+(row-1)*sides+j;
                        int b=first+(row-1)*sides+(j+1)%sides;
                        int m=mat==Bark && j%4==1 ? BarkLight : mat;
                        Tri(m,a,b,b+sides);
                        Tri(m,b+sides,a+sides,a);
                    }
                }
                int top=first+rows*sides;
                for(int i=1;i<sides-1;i++)
                {
                    Tri(mat,first,first+i+1,first+i);
                    Tri(mat,top,top+i,top+i+1);
                }
            }

            // Flattened seed leaves, pendant fruit and bracket fungi share a
            // ridged outline. Upper and lower faces can carry different hues.
            void Husk(Vector3 p,Vector3 along,Vector3 across,Vector3 up,int top,int bottom)
            {
                int a=vertices.Count;
                vertices.Add(p+up);
                vertices.Add(p-up*.56f);
                uv.Add(new Vector2(.5f,.5f)); uv.Add(new Vector2(.5f,.5f));
                for(int i=0;i<8;i++)
                {
                    float t=i*PI/4;
                    vertices.Add(p+along*Cos(t)+across*Sin(t)*(1-.27f*Cos(t)));
                    uv.Add(new Vector2(.5f+.5f*Cos(t),.5f+.5f*Sin(t)));
                    int j=a+2+i,k=a+2+(i+1)%8;
                    Tri(top,a,j,k); Tri(bottom,a+1,k,j);
                }
            }

            void Crown(Vector3 p,int seed)
            {
                for(int j=0;j<15;j++)
                {
                    float t=j*2.4f+seed;
                    var axis=new Vector3(.57f*Cos(t),.28f+Sin(j*4)*.48f,Sin(t));
                    var side=new Vector3(axis.z,0,-axis.x).normalized;
                    var normal=Vector3.Cross(axis,side).normalized;
                    float length=1.65f+.58f*Sin(seed+3*j);
                    Husk(p+axis*length*.82f,axis*length,side*.76f,normal*.48f,
                        j%5==0 && seed%4==0 ? Fruit : Moss,Leaf);
                }
                for(int j=-1;j<=1;j++)
                {
                    var q=p+new Vector3(.54f*j,-1.35f-.6f*Cos(seed+j),.82f*j);
                    Limb(Leaf,5,new Vector4(p.x,p.y,p.z,.095f),new Vector4(q.x,q.y,q.z,.05f));
                    Husk(q,Vector3.up*.68f,Vector3.forward*.37f,Vector3.right*.39f,Fruit,BarkLight);
                }
            }

            public void Grow(float z,int n,int bay)
            {
                int seed=n*7+bay*11;
                float h=23+19*(.5f+.5f*Sin(seed*1.63f));
                float arch=9+((seed+2)%4)*2.6f;
                float hand=seed%2==0 ? 1 : -1;
                Vector4 P(float d,float y,float s,float r) => new Vector4(d,y,z+hand*s,r);
                var top=P(8.2f,h,6+4*Cos(seed*1.2f),1.1f);
                var low=P(8.7f,arch+4+seed%7,-11,.67f);
                var spur=P(8.6f,h*.69f+4,-2+2*Sin(seed),.75f);
                Limb(Bark,14,P(8.4f,-.55f,14,3.4f),P(8.4f,4,13.8f,2.56f),
                    P(9.4f,arch*.77f,11.6f,2.32f),P(8.6f,arch+2,8.7f,2),
                    P(7.6f,Lerp(arch+2,h,.48f),9,1.68f),top);
                Limb(Bark,12,P(8.5f,-.62f,-14,3.12f),P(7.8f,4.5f,-14,2.3f),
                    P(8,arch*.69f,-10.7f,1.82f),P(9,arch,-5,1.65f),
                    P(8.5f,arch+1.7f,2,1.36f),P(8.8f,arch+2,9,1.46f));
                Limb(BarkLight,9,P(8,arch*.69f,-10.7f,1.3f),P(9,arch,-12,1.14f),low);
                Limb(Bark,9,P(8.5f,arch+1.7f,2,1),P(8.3f,(arch+2+spur.y)/2,0,.98f),spur);
                Crown(top,seed); Crown(low,seed+1); Crown(spur,seed+2);
                if(seed%3!=0)
                {
                    // Some crowns have been pollarded. Others carry a long
                    // second leader above the younger tree on the low side.
                    var leader=P(8.6f,low.y+6+seed%8,-6-seed%4,.61f);
                    Limb(Bark,8,P(9,arch,-12,1),P(8.3f,low.y-1,-9,.9f),
                        P(8.4f,low.y+2,-7,.76f),leader);
                    Crown(leader,seed+3);
                }
                for(int s=-1;s<=1;s+=2)
                {
                    // Buttress fins, damp outer ridge and a colony of edible shelves.
                    Limb(BarkLight,8,P(7.2f,4.6f,s*14,1.05f),P(6.1f,1.8f,s*13,.92f),
                        P(5.5f,.32f,s*11,.68f),P(5.4f,-.1f,s*9,.26f));
                    Limb(Moss,7,P(7.3f,4.6f,s*14,.77f),P(6.3f,2,s*15.7f,.69f),
                        P(6.1f,.25f,s*17.7f,.82f));
                    for(int j=0;j<9;j++)
                    {
                        float a=Sin(j*1.7f)*.85f;
                        float r=.54f+.24f*Cos(seed+j*2);
                        var centre=P(6.5f-.2f*Cos(a),.84f+j*.44f,s*14+1.9f*Sin(a),0);
                        Husk(centre,Vector3.forward*r,Vector3.right*1.56f,Vector3.up*.18f,
                            j%3==0 ? Fruit : BarkLight,Gill);
                    }
                }
                // Short aerial roots end just above picking height, out of the doorway.
                for(int j=0;j<6;j++)
                {
                    float s=-5.3f+j*1.92f;
                    float end=6.9f+Sin(seed+j*2)*.75f;
                    Limb(Moss,5,P(9,arch+1+s*.15f,s,.17f),
                        P(8.3f,end+1.3f,s+.4f,.09f),P(8.5f,end,s,.05f));
                }
            }

            public void Finish(District town,int level)
            {
                string path=Folder+"/Rootwood "+(level+1)+".asset";
                var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);
                bool create=mesh==null;
                if(create) mesh=new Mesh { name="Rootwood "+(level+1) };
                else mesh.Clear();
                mesh.SetVertices(vertices);
                mesh.SetUVs(0,uv);
                mesh.subMeshCount=faces.Length;
                for(int j=0;j<faces.Length;j++) mesh.SetTriangles(faces[j],j,false);
                mesh.RecalculateNormals();
                mesh.RecalculateBounds();
                if(create) AssetDatabase.CreateAsset(mesh,path);
                else EditorUtility.SetDirty(mesh);
                var trees=new GameObject("Living arches and shelf gardens",typeof(MeshFilter),typeof(MeshRenderer),typeof(MeshCollider));
                trees.transform.SetParent(town.area,false);
                trees.GetComponent<MeshFilter>().sharedMesh=mesh;
                trees.GetComponent<MeshRenderer>().sharedMaterials=new[]{
                    town.oak,town.clay,town.reed,town.pine,town.copper,town.pearl };
                trees.GetComponent<MeshRenderer>().lightProbeUsage=UnityEngine.Rendering.LightProbeUsage.Off;
                trees.GetComponent<MeshRenderer>().reflectionProbeUsage=UnityEngine.Rendering.ReflectionProbeUsage.Off;
                trees.GetComponent<MeshCollider>().sharedMesh=mesh;
                GameObjectUtility.SetStaticEditorFlags(trees,StaticEditorFlags.BatchingStatic);
            }
        }

        // Each hall has a wide lane-side entrance centred on z. The shared
        // framing uses the same mortises, but each roof follows the trade below.
        void OrchardRoom(float x,float y,float z,int n)
        {
            Vector3 P(float d,float h,float s) => new Vector3(x+d,y+h,z+s);
            Transform B(string name,Material mat,float d,float h,float s,float w,float height,float length,bool solid=true)
                => Box(name,mat,x+d,y+h,z+s,w,height,length,solid);
            Transform D(string name,Material mat,float d,float h,float s,float r,float height,bool solid=false)
                => Drum(name,mat,x+d,y+h,z+s,r,height,solid);
            float height=n==4 || n==6 ? 5.25f : n==3 ? 3.2f : 3.82f;
            Material frame=n==0 || n==4 ? pine : clay;
            foreach(int s in new[]{-1,1})
            {
                foreach(float d in new[]{4.85f,11.95f})
                    B("Load post",frame,d,height/2,7.45f*s,.26f,height,.26f);
                B("Tie",oak,8.4f,height-.14f,7.45f*s,7.58f,.28f,.28f,false);
                if(n==3 || n==5 || n==2)
                    B("End wall",n==3 ? pine : lime,8.4f,height/2,7.45f*s,6.84f,height,.18f);
                if(n==3 || n==0)
                {
                    B("Window seat",frame,4.85f,.47f,4.55f*s,.23f,.94f,5.55f);
                    for(int j=0;j<3;j++)
                        B("Sash",frame,4.85f,(height+.94f)/2,(1.83f+j*1.83f)*s,.18f,height-.94f,.13f);
                }
            }
            foreach(float d in new[]{4.85f,11.95f})
                B("Eaves",frame,d,height-.14f,0,.27f,.28f,15.46f,false);
            if(n==3 || n==5 || n==2)
                B("Plaster",n==5 ? tile : lime,11.95f,height/2,0,.22f,height,14.66f);
            else B("Half wall",frame,11.95f,.52f,0,.23f,1.04f,14.66f);
            if(n==6)
            {
                for(int s=-1;s<=1;s+=2)
                    Arc("Resonance arch",oak,P(8.4f,height,7.45f*s),Vector3.right,3.55f,1.6f,.24f,.32f,10);
                for(int j=0;j<7;j++)
                {
                    float t=(j+1)*PI/8;
                    B("Soundboard",j%2==0 ? glass : pearl,8.4f+3.55f*Cos(t),height+1.6f*Sin(t),0,.64f,.13f,15.6f,false);
                }
            }
            else if(n==1 || n==4)
            {
                B("Ridge pole",iron,8.4f,height+1.48f,0,.29f,.31f,16.3f,false);
                foreach(int s in new[]{-1,1})
                {
                    Beam("Pitch",n==4 ? slate : reed,P(8.4f,height+1.57f,0),P(8.4f+s*4.12f,height-.04f,0),16.24f,.18f,true);
                    B("King post",oak,8.4f,height+.75f,s*7.45f,.3f,1.5f,.29f,false);
                }
            }
            else
            {
                B("Rain roof",n==2 ? copper : slate,8.4f,height+.12f,0,8.24f,.24f,16);
                B("Fascia",frame,4.29f,height+.04f,0,.15f,.29f,16.08f,false);
            }
            B("Welcome mat",n==3 ? cloth : tile,4.94f,.014f,0,1.38f,.028f,3.3f,false);
            B("Pendant flex",iron,6.7f,height-.46f,7.45f,.04f,.92f,.04f,false);
            D("Milk glass",lamp,6.7f,height-.93f,7.45f,.24f,.34f);
            switch(n)
            {
                case 0:
                    // Shells start on knots, strung in descending size above a
                    // circulating tank. The second tank is being cleaned.
                    for(int s=-1;s<=1;s+=2)
                    {
                        B("Rearing vat",tile,8.5f,.46f,s*5.48f,4.28f,.92f,1.74f);
                        B("Culturing water",s>0 ? glass : pond,8.5f,.93f,s*5.48f,4.03f,.03f,1.51f,false);
                        foreach(float d in new[]{6.5f,10.5f})
                            B("Line hook",iron,d,1.8f,s*5.48f,.1f,1.76f,.12f,false);
                        B("Float bar",pine,8.5f,2.6f,s*5.48f,4.4f,.13f,.18f,false);
                    }
                    for(int j=0;j<6;j++)
                    {
                        float d=6.95f+.62f*j;
                        B("Spat line",iron,d,1.75f,5.48f,.027f,1.7f,.027f,false);
                        for(int k=0;k<3;k++)
                            D("Spat",k==2 ? pearl : glass,d,1.17f+.46f*k,5.48f,.235f-.035f*k,.12f)
                                .rotation=Quaternion.Euler(12*j,0,9*k-12);
                    }
                    B("Rinse shelf",pine,11.38f,.43f,-.44f,.96f,.86f,4);
                    for(int j=0;j<4;j++) D("Grading bowl",lime,11.22f,.96f,-1.8f+j*.84f,.31f,.2f);
                    break;
                case 1:
                    // A splinted sapling, fresh wraps by the splicing bench.
                    D("Clay pot",clay,8,.41f,5.65f,1.14f,.82f,true);
                    D("Soil",slate,8,.83f,5.65f,1,.08f);
                    D("Rootstock",oak,8,1.86f,5.65f,.24f,2.06f);
                    B("Bamboo splint",reed,8.28f,2.46f,5.65f,.09f,3,.19f,false);
                    for(int j=0;j<3;j++) D("Waxed wrap",lime,8,1.7f+j*.4f,5.65f,.35f,.21f);
                    foreach(int s in new[]{-1,1})
                    {
                        Beam("Cut scion",oak,P(8,2.8f,5.65f),P(8+s,3.73f,5.65f),.2f,.19f);
                        for(int j=0;j<3;j++)
                            Beam("New growth",j==1 ? pine : reed,P(8+s,3.71f,5.65f),P(8+s*1.67f,3.51f+.28f*j,5.02f+.66f*j),.3f,.082f);
                    }
                    B("Splicing bench",oak,8.5f,.86f,-4,4.35f,.19f,1.3f);
                    foreach(float d in new[]{6.66f,10.34f}) B("Trestle",pine,d,.41f,-4,.3f,.82f,1.18f);
                    for(int j=0;j<4;j++) D("Wax and linen",j==0 ? copper : lime,7+.59f*j,1.13f,-4,.23f,.36f);
                    Bench(x+8,y,z-6,3.5f);
                    break;
                case 2:
                    // A batch of long double-ended candles hangs beside its dipping vat.
                    D("Wax kettle",iron,8,.59f,-4.8f,1.18f,1.18f,true);
                    D("Melted wax",copper,8,1.19f,-4.8f,1.07f,.05f);
                    B("Drying rail",oak,8.4f,2.89f,5.4f,5.7f,.16f,.24f,false);
                    foreach(float d in new[]{5.65f,11.15f})
                        B("Hanger",iron,d,3.36f,5.4f,.11f,.98f,.11f,false);
                    for(int j=0;j<9;j++)
                    {
                        float d=6+j*.6f;
                        B("Dipping stick",pine,d,2.98f,5.4f,.1f,.1f,1.34f,false);
                        foreach(int s in new[]{-1,1})
                        {
                            D("Wick",iron,d,2.78f,5.4f+s*.53f,.021f,.4f);
                            float length=.55f+.09f*j;
                            D("Paired candles",j%3==0 ? copper : lime,d,2.6f-length/2,5.4f+s*.53f,.08f,length);
                        }
                    }
                    B("Drip tray",slate,8.4f,.44f,5.4f,5.7f,.88f,1.63f);
                    break;
                case 3:
                    // The short bed is on the quiet side of the loom screen.
                    for(int j=0;j<3;j++)
                    {
                        float d=6.16f+j*2.27f;
                        float length=j==2 ? 1.78f : 2.45f;
                        B("Bed",oak,d,.18f,-7+length/2,1.44f,.36f,length);
                        B("Counterpane",j==2 ? copper : cloth,d,.43f,-7+length/2,1.4f,.14f,length);
                        B("Pillow",lime,d,.58f,-6.64f,1.1f,.17f,.5f,false);
                    }
                    B("Woven screen",reed,9.46f,1.16f,-5.63f,.14f,2.32f,3.52f);
                    B("Supper table",oak,8.3f,.37f,5.18f,3.45f,.74f,1.22f);
                    Bench(x+8.3f,y,z+6.46f,3.5f,180);
                    B("Step stool",clay,10.54f,.17f,5.15f,.67f,.34f,.65f);
                    for(int j=0;j<3;j++)
                    {
                        D("Rice bowl",j==2 ? copper : lime,7.35f+j*.86f,.82f,5.24f,.21f,.16f);
                        B("Reed toy",j==1 ? pine : clay,5.6f+j*.25f,.13f,4,.22f,.26f,.23f,false);
                    }
                    B("Window desk",oak,5.52f,.42f,-2.83f,.96f,.84f,1.59f);
                    B("Copy book",lime,5.77f,.87f,-2.82f,.47f,.06f,.64f,false);
                    break;
                case 4:
                    // The long screw bears down into a stave basket. The
                    // sluice projects beyond the bed into a smaller receiver.
                    B("Press bed",stone,8,.45f,5.74f,5.6f,.9f,2.65f);
                    foreach(float d in new[]{5.6f,10.4f}) B("Press cheek",oak,d,2.78f,5.74f,.46f,3.76f,.61f);
                    B("Press head",oak,8,4.38f,5.74f,5.9f,.58f,.78f);
                    D("Screw",iron,8,3.59f,5.74f,.24f,2.82f);
                    for(int j=0;j<6;j++) D("Screw thread",slate,8,2.55f+.23f*j,5.74f,.29f,.085f);
                    B("Turning lever",pine,8,3.35f,5.74f,3.94f,.16f,.2f,false);
                    D("Staves",oak,8,1.52f,5.74f,1.16f,1.24f,true);
                    for(int j=0;j<3;j++) D("Band",iron,8,1.05f+.46f*j,5.74f,1.18f,.1f);
                    D("Follower",clay,8,2.21f,5.74f,1.05f,.25f);
                    Beam("Runoff",copper,P(9.12f,1.02f,5.29f),P(9.6f,.79f,3.53f),.29f,.1f);
                    D("Juice can",tile,9.6f,.32f,3.53f,.48f,.64f,true);
                    D("First pressing",copper,9.6f,.65f,3.53f,.4f,.03f);
                    for(int j=0;j<5;j++)
                    {
                        float d=5.8f+j*1.36f;
                        D("Cask",oak,d,.72f,-5.4f,.61f,1.44f,true);
                        for(int k=0;k<2;k++) D("Hoop",iron,d,.26f+k*.92f,-5.4f,.63f,.15f);
                    }
                    break;
                case 5:
                    B("Brick hearth",clay,10.6f,.42f,-3.8f,2.31f,.84f,4.8f);
                    D("Soup pot",iron,10.54f,1.18f,-3.48f,.85f,.68f);
                    D("Broth",copper,10.54f,1.53f,-3.48f,.77f,.045f);
                    Beam("Ladle",oak,P(10.54f,1.48f,-3.48f),P(9.84f,1.93f,-3.48f),.063f,.078f);
                    B("Hood",slate,10.55f,2.88f,-3.8f,2.42f,.45f,4.66f);
                    D("Chimney",iron,10.5f,4.23f,-3.8f,.45f,2.29f);
                    D("Spark arrester",slate,10.5f,5.45f,-3.8f,.61f,.19f);
                    B("Bread board",oak,8,.39f,5.34f,4.55f,.78f,1.38f);
                    Bench(x+8,y,z+6.69f,4.47f,180);
                    B("Linen",lime,8,.8f,5.34f,3.53f,.04f,1.12f,false);
                    for(int j=0;j<5;j++)
                    {
                        D("Plate",pearl,6.6f+j*.7f,.855f,5.55f,.28f,.07f);
                        D("Tea",tile,6.86f+j*.7f,.94f,5.07f,.13f,.24f);
                    }
                    B("Service counter",tile,5.51f,.47f,-4.89f,1.13f,.94f,4.4f);
                    for(int j=0;j<3;j++) D("Stack of bowls",lime,5.48f,1.19f,-3.6f-j,.36f,.5f);
                    break;
                case 6:
                    // The pipes are cut from descending lengths of the same
                    // shell. The ravine between the two voices is walkable.
                    for(int s=-1;s<=1;s+=2)
                    {
                        B("Suspension beam",iron,8.4f,4.74f,s*5.4f,7.28f,.24f,.3f,false);
                        foreach(float d in new[]{4.85f,11.95f}) B("Beam leg",pine,d,2.35f,s*5.4f,.21f,4.7f,.29f);
                        for(int j=0;j<7;j++)
                        {
                            float d=8.4f+s*(j-3)*.93f;
                            float length=3.45f*Pow(.83f,j);
                            D("Braid",oak,d,4.32f,s*5.4f,.048f,.83f);
                            D("Chime",s==1 ? pearl : glass,d,3.96f-length/2,s*5.4f,.29f,length,true);
                            D("Tuning collar",copper,d,4.04f-length,s*5.4f,.31f,.13f);
                        }
                    }
                    Bench(x+10.88f,y,z,4.9f,-90);
                    break;
            }
        }

        // The other bays are outdoor workplaces. Each has a clear, transverse
        // way through at s=0 and independent access from the outer lane.
        void OrchardYard(float x,float y,float z,int n,int bay)
        {
            Vector3 P(float d,float h,float s) => new Vector3(x+d,y+h,z+s);
            Transform B(string label,Material mat,float d,float h,float s,float w,float a,float length,bool solid=true)
                => Box(label,mat,x+d,y+h,z+s,w,a,length,solid);
            Transform D(string label,Material mat,float d,float h,float s,float r,float a,bool solid=false)
                => Drum(label,mat,x+d,y+h,z+s,r,a,solid);
            int index=bay>OrchardRooms[n] ? bay-1 : bay;

            void Tubs(float s,Material inside,int count)
            {
                for(int j=0;j<count;j++)
                {
                    float d=8.35f+(j-(count-1)*.5f)*2;
                    D("Stone crock",clay,d,.4f,s,.82f,.8f,true);
                    D("Glazed rim",tile,d,.8f,s,.87f,.13f);
                    D("Contents",inside,d,.87f,s,.72f,.044f);
                }
            }

            void Hurdle(float s,Material mat,float h)
            {
                foreach(float d in new[]{5.42f,11.38f})
                    B("Seasoning upright",pine,d,h/2,s,.21f,h,.22f);
                B("Cross tree",mat,8.4f,h-.09f,s,6.64f,.2f,.23f,false);
            }

            void Propagation(float s,bool young)
            {
                B("Nursery bed",oak,8.45f,.32f,s,6.83f,.64f,1.79f);
                B("Compost",slate,8.45f,.66f,s,6.55f,.07f,1.5f,false);
                for(int j=0;j<5;j++)
                {
                    float d=5.85f+1.3f*j;
                    float h=(young ? 1.46f : 2.33f)+.43f*Sin(j*2+n+bay);
                    var bud=P(d,h,s);
                    Beam("Stem",pine,P(d,.66f,s),bud,.09f,.1f);
                    foreach(int sign in new[]{-1,1})
                        Beam("Leaf",sign==1 ? reed : pine,bud,bud+new Vector3(.4f*sign,.36f,sign*.49f),.34f,.086f);
                    if(!young) D("Blossom",j==1 ? copper : pearl,d,h+.15f,s,.21f,.34f);
                }
            }

            void ClothLine(float s,bool clothes)
            {
                Hurdle(s,oak,2.8f);
                for(int j=0;j<6;j++)
                {
                    float d=5.97f+j*.97f;
                    float h=.83f+.4f*Cos(j);
                    B("Clip",copper,d,2.81f,s,.1f,.22f,.12f,false);
                    B(clothes ? "Drying smock" : "Straining bag",j%3==0 ? cloth : lime,
                        d,2.67f-h*.5f,s,.67f,h,.21f,false);
                }
            }

            void Gathering(float s)
            {
                B("Shared bench table",oak,8.4f,.4f,s,5.1f,.8f,1.34f);
                foreach(int sign in new[]{-1,1})
                    Bench(x+8.4f,y,z+s+sign*1.38f,4.6f,sign==1 ? 180 : 0);
                for(int j=0;j<5;j++)
                    D("Serving ware",j==2 ? copper : pearl,6.68f+.86f*j,.89f,s,.24f,.18f);
            }

            void BeeSkep(float d,float s,float size)
            {
                B("Dry plinth",stone,d,.32f,s,1.92f,.64f,1.93f);
                for(int j=0;j<5;j++)
                    D("Woven hive",j%2==0 ? oak : copper,d,.64f+size*(.2f+.4f*j),s,(.85f-.023f*j*j)*size,.4f*size,true);
                B("Bee landing",pine,d-.89f*size,.71f,s,.44f,.08f,.65f,false);
            }

            void Windlass(float s)
            {
                Hurdle(s,oak,4.6f);
                foreach(float d in new[]{5.42f,11.38f})
                    Beam("Gantry brace",oak,P(d,2.8f,s),P(d+(d<8 ? 1 : -1),4.45f,s),.2f,.18f);
                D("Pulley",copper,8.4f,4.23f,s,.52f,.32f).rotation=Quaternion.Euler(90,0,0);
                B("Fall",iron,7.92f,3.51f,s,.057f,1.45f,.057f,false);
                B("Return",iron,8.89f,3.51f,s,.057f,1.45f,.057f,false);
                B("Sling bar",oak,8.4f,2.8f,s,3.75f,.17f,.21f,false);
                foreach(float d in new[]{6.75f,10.05f})
                    B("Sling",iron,d,1.72f,s,.08f,2.15f,.11f,false);
                B("Harvest bin",pine,8.4f,.52f,s,3.47f,.93f,1.64f);
                for(int j=0;j<5;j++) D("Fruit",j==2 ? clay : copper,7.15f+.62f*j,1,s,.29f,.43f);
            }

            // Numbered in walking order from the southern crosswalk.
            switch(n*3+index)
            {
                case 0: Propagation(-5,true); Tubs(4,glass,3); break;
                case 1: Tubs(-5,pond,3); ClothLine(5,false); break;
                case 2: Windlass(-4); Bench(x+8,y,z+6,4,180); break;
                case 3: Propagation(5,false); Tubs(-5,reed,2); break;
                case 4:
                    Hurdle(-5,oak,3.15f);
                    for(int j=0;j<8;j++)
                        Beam("Curing pole",j%3==0 ? reed : oak,P(5.89f+.73f*j,0,-3.65f),
                            P(5.89f+.73f*j,3.32f,-5),.19f,.14f,true);
                    ClothLine(5,false);
                    break;
                case 5: Gathering(-4); Tubs(6,glass,2); break;
                case 6: BeeSkep(6,5,1); BeeSkep(10,5,.86f); Propagation(-5,true); break;
                case 7: BeeSkep(9,-5,1.16f); Tubs(5,copper,3); break;
                case 8: Propagation(-5,false); BeeSkep(6,5,.9f); break;
                case 9: ClothLine(-5,true); Tubs(5,glass,2); break;
                case 10:
                    Gathering(5);
                    B("Lesson slate",iron,8.4f,1.76f,-4.1f,5.14f,2.04f,.17f);
                    foreach(float d in new[]{6.12f,10.68f}) B("Easel",oak,d,1.41f,-4.26f,.19f,2.82f,.2f);
                    B("Chalk rail",oak,8.4f,.74f,-3.98f,5.34f,.13f,.47f,false);
                    for(int j=0;j<6;j++)
                        B("Counting marks",j==4 ? copper : lime,7.1f+.5f*j,1.96f,-4,.062f,.58f,.042f,false)
                            .rotation=Quaternion.Euler(0,0,j==4 ? -55 : 8);
                    break;
                case 11:
                    Hurdle(-5,oak,3.5f);
                    for(int j=0;j<2;j++)
                    {
                        float d=6.89f+3*j;
                        foreach(int s in new[]{-1,1})
                            B("Swing rope",oak,d+.53f*s,1.96f,-5,.05f,2.85f,.05f,false);
                        B("Swing board",j==0 ? clay : pine,d,.53f,-5,1.25f,.13f,.5f);
                    }
                    Bench(x+8.2f,y,z+4,4.7f,180);
                    break;
                case 12: Windlass(4); Tubs(-5,clay,3); break;
                case 13:
                    for(int j=0;j<3;j++)
                    {
                        float d=5.95f+2.43f*j;
                        D("Brick kiln",clay,d,1.14f,4.6f,1.06f,2.28f,true);
                        D("Hood",iron,d,2.44f,4.6f,1.17f,.36f);
                        D("Flue",slate,d,3.82f,4.6f,.38f,2.4f+j*.64f);
                    }
                    ClothLine(-4,false);
                    break;
                case 14: Tubs(-5,copper,3); Hurdle(4,oak,3); Tubs(4,glass,2); break;
                case 15: Propagation(4,true); Bench(x+8,y,z-5,4.2f); break;
                case 16: Gathering(4); ClothLine(-5,false); break;
                case 17: Gathering(-5); Tubs(4,pearl,2); break;
                case 18:
                    Fork(x+8.4f,y,z-5,2);
                    for(int j=0;j<3;j++) Bench(x+8.4f,y,z+2+j*2.36f,4.4f,180);
                    break;
                case 19: Propagation(-5,false); Bench(x+8,y,z+6,4.2f,180); break;
                case 20:
                    for(int s=-1;s<=1;s+=2)
                    {
                        Fork(x+9,y,z+s*5,s==1 ? .91f : 1.23f);
                        D("Plinth",stone,9,.3f,5*s,1.61f,.6f,true);
                    }
                    Bench(x+11.65f,y,z+5,3.94f,-90);
                    break;
            }
        }
    }
}
