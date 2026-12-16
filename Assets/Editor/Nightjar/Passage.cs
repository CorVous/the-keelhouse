using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using VRCLightVolumes;
using UdonSharpEditor;
using Object=UnityEngine.Object;
using static UnityEngine.Mathf;
namespace Nightjar
{
    internal sealed partial class Keelhouse
    {
        const string Study="Assets/Scenes/Keelhouse Passage.unity", Hub="The shell passage";
        const string Files=Out+"/Development", Assets=Dir+"/Passage";
        static readonly Color wax=H("F4E6C1"),rose=H("DB9179"),frost=H("E9D8CA"),brass=H("BE8144"),
            iron=H("34434B"),ox=H("AC5634"),indigo=H("2C4567"),rope=H("AD916E"),moss=H("687E42"),
            plank=H("976749"),wood=H("644238"),reed=H("B75A31"),jade=H("62ABA0"),milk=H("9ACEBD"),
            lamp=new Color(1,.79f,.36f,.02f),blueLamp=new Color(.39f,.97f,.99f,.025f);
        static Vector3 S(float x,float t,float y=0)=>P(73+x,y,-13-t);
        static Color Shade(Color c,float v)=>new Color(c.r*v,c.g*v,c.b*v,c.a);
        readonly System.Random seed=new System.Random(5513);
        float R(float a,float b)=>Lerp(a,b,(float)seed.NextDouble());
        Vector3 Horiz(float a)=>P(Cos(a),0,Sin(a));
        void Block(Vector3 c,float w,float h,float l,Color col)=>Box(c.x,c.y,c.z,w,h,l,col);
        void Bar(Vector3 a,Vector3 b,float r,Color col,int n=8)=>Drum(a,b,r,r,col,n);
        void RingAt(Vector3 p,float rad,float depth,Color col,int n=28){
            for(int i=0;i<n;i++)Beam(p+rad*Horiz(2*PI*i/n),p+rad*Horiz(2*PI*(i+1)/n),depth,depth,col);
        }
        void StorePart(string name,int mode=0,bool solid=false){
            var meshPath=Assets+"/"+name+".asset";
            var m=AssetDatabase.LoadAssetAtPath<Mesh>(meshPath);
            bool fresh=!m;
            var occlusion=!fresh&&m.vertexCount==verts.Count&&m.vertices.SequenceEqual(verts)?m.uv3:null;
            if(fresh)m=new Mesh{name=name};else m.Clear();
            m.indexFormat=verts.Count>65000?IndexFormat.UInt32:IndexFormat.UInt16;
            m.SetVertices(verts);m.SetNormals(normals);m.SetColors(colors);m.SetTriangles(indices,0);
            if(occlusion!=null&&occlusion.Length==verts.Count)m.uv3=occlusion;
            if(fresh)AssetDatabase.CreateAsset(m,meshPath);else EditorUtility.SetDirty(m);
            var obj=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer));
            obj.transform.SetParent(root,false);
            obj.GetComponent<MeshFilter>().sharedMesh=m;
            var render=obj.GetComponent<MeshRenderer>();render.sharedMaterial=surfaces[mode];
            render.lightProbeUsage=LightProbeUsage.Off;render.reflectionProbeUsage=ReflectionProbeUsage.Off;
            if(solid)obj.AddComponent<MeshCollider>().sharedMesh=m;
            verts.Clear();colors.Clear();normals.Clear();indices.Clear();
        }
        readonly Material[] surfaces=new Material[4];
        readonly List<Vector3> lights=new List<Vector3>();
        void Lantern(Vector3 p,bool active=true,bool cool=false){
            Bar(p-Y*.13f,p+Y*.13f,.096f,cool?blueLamp:lamp,10);
            Drum(p+Y*.128f,p+Y*.213f,.163f,.047f,ox,10);
            Bar(p-Y*.176f,p-Y*.132f,.125f,iron,10);
            Bar(p+Y*.21f,p+Y*.26f,.036f,brass);
            for(int j=0;j<4;j++){var w=p+Horiz(j*PI*.5f)*.107f;Bar(w-Y*.15f,w+Y*.15f,.008f,iron,4);}
            if(active)lights.Add(p);
        }
        void Line(Vector3 p,Vector3 q,float drop,float radius,Color c){
            var prev=p;
            for(int i=1;i<=8;i++){float f=i/8f;var cur=Vector3.Lerp(p,q,f)-Y*(drop*4*f*(1-f));Bar(prev,cur,radius,c,5);prev=cur;}
        }
        Vector3[] Curve(params Vector3[] keys){
            var v=new List<Vector3>();
            for(int j=0;j<keys.Length-1;j++){
                var b=keys[j];var c=keys[j+1];var a=j>0?keys[j-1]:2*b-c;var d=j+2<keys.Length?keys[j+2]:2*c-b;
                var n=CeilToInt((b-c).magnitude/2.05f);
                for(int i=0;i<n;i++){float t=(float)i/n;
                    v.Add(.5f*(2*b+(-a+c)*t+(2*a-5*b+4*c-d)*t*t+(-a+3*b-3*c+d)*t*t*t));}
            }
            v.Add(keys.Last());return v.ToArray();
        }
        void Walkway(string label,Vector3[] p,float w,bool metal=false){
            routes.Add((label,p));
            var axes=new Vector3[p.Length];var len=p.Length;
            for(int j=0;j<len;j++)axes[j]=Vector3.Cross(Y,p[Min(len-1,j+1)]-p[Max(0,j-1)]).normalized;
            float width=w*.5f;
            // The walk collider has continuous joints. Individual boards have chamfer-shadow gaps.
            for(int j=1;j<len;j++){
                var u=p[j-1];var v=p[j];var a=axes[j-1]*width;var b=axes[j]*width;
                Face(u-a,v-b,v+b,u+a,wood);
                foreach(int s in sides)Beam(u+a*s-.15f*Y,v+b*s-.15f*Y,.14f,.3f,metal?ox:wood);
            }
            StorePart(label+" walk",0,true);
            for(int j=1;j<len;j++){
                var u=p[j-1];var v=p[j];var a=axes[j-1]*width;var b=axes[j]*width;
                int boards=CeilToInt((v-u).magnitude/(metal?.72f:.263f));
                for(int k=0;k<boards;k++){
                    float f=k/(float)boards,g=(k+.969f)/boards;
                    var h=Y*R(.018f,.024f);
                    Face(Vector3.Lerp(u-a,v-b,f)+h,Vector3.Lerp(u+a,v+b,f)+h,Vector3.Lerp(u+a,v+b,g)+h,Vector3.Lerp(u-a,v-b,g)+h,Shade(metal?slate:plank,R(.78f,1.23f)));
                }
                foreach(int s in sides){
                    var m=u+s*a*.93f;var n=v+s*b*.93f;
                    if(j%3==1){
                        Bar(P(m.x,-3,m.z),m,.134f,metal?slate:wood);
                        Beam(m-Y*.54f,m-s*a*.72f-Y*.14f,.11f,.12f,ox);
                    }
                    Bar(m-Y*.2f,n-Y*.2f,.108f,iron);
                }
            }
            StorePart(label+" planks",2);
            for(int j=1;j<len;j++){
                if(label=="09 West return" && p[j].x>195.7f)continue;
                foreach(int s in sides){
                    var m=p[j-1]+s*axes[j-1]*(width-.075f);var n=p[j]+s*axes[j]*(width-.075f);
                    Bar(m-Y*.14f,m+Y*1.05f,.047f,metal?ox:iron);
                    Bar(m+Y*.88f,m+Y*.959f,.065f,brass);
                    Bar(m+Y*1.02f,n+Y*1.02f,.047f,metal?ox:umber);
                    Bar(m+Y*.44f,n+Y*.44f,.023f,iron,5);
                    if(j==len-1)Bar(n-Y*.12f,n+Y*1.06f,.047f,iron);
                }
            }
            StorePart(label+" rails",0,true);
            for(int i=4;i<len;i+=9){
                var m=p[i]+(i%2==0?1:-1)*axes[i]*(width-.08f);
                Bar(m+Y,m+Y*1.28f,.066f,iron);
                Lantern(m+Y*1.42f,false);
            }
            StorePart(label+" lights");
        }
        void Deck(Vector3 p,float w,float len){
            Block(p-Y*.19f,w,.38f,len,wood);
            foreach(int i in sides)foreach(int j in sides){
                var v=p+X*(i*(w*.5f-.27f))+Z*(j*(len*.5f-.27f));
                Bar(P(v.x,-3,v.z),v,.22f,iron);
            }
        }
        void Journey(){
            Walkway("01 Nursery",Curve(S(.64f,-.18f,.015f),S(.64f,6,.015f),S(2,16,.5f),S(5,26,1.02f),S(3,34,1.15f),S(0,44,1.15f),S(0,49,1.15f)),2.48f);
            Deck(S(-2,55,1.15f),10,12);
            Deck(S(5,54,1.15f),4,5);
            StorePart("02 Grading pier",2,true);
            Walkway("03 Pools",Curve(S(0,61,1.15f),S(0,66,1.15f),S(-3,74,.7f),S(-3,83,.58f),S(3,96,1.02f),S(8,106,2.1f),S(9,115,3.1f),S(4,128,3.6f),S(-1,142,4),S(-1,148,4)),2.75f);
            Deck(S(-1,152,4),10,8);
            StorePart("04 Weighbridge",2,true);
            Walkway("05 Slip",Curve(S(-1,156,4),S(-1,162,4),S(1,169,3.6f),S(1,175,3.6f)),3.1f,true);
            Deck(S(1,180,3.6f),14,10);
            Deck(S(-15,181,3.6f),8,8);
            Deck(S(-8.5f,181,3.6f),5,3);
            StorePart("06 Release desk",2,true);
            Walkway("07 Cradles",Curve(S(1,185,3.6f),S(1,192,3.6f),S(6,203,3.6f),S(8,214,4.6f),S(8,221,4.6f)),2.72f,true);
            Deck(S(8,226,4.6f),10,10);
            StorePart("08 Windlass",2,true);
            Walkway("09 West return",Curve(S(13,226,4.6f),S(18,226,4.6f),S(26,239,5.7f),S(37,243,6.85f),S(66,248,10.2f),S(91,252,14.15f),S(116,252,18.25f),S(123,252,19.08f),S(129,252,19.08f)),3.16f,true);
            routes.Add(("Grader",new[]{S(0,49,1.15f),S(0,55,1.15f),S(-4.45f,55,1.15f),S(0,55,1.15f),S(0,61,1.15f)}));
            routes.Add(("Turnout",new[]{S(-1,148,4),S(-1,156,4)}));
            routes.Add(("Counter",new[]{S(1,175,3.6f),S(1,181,3.6f),S(-15,181,3.6f),S(1,181,3.6f),S(1,185,3.6f)}));
            routes.Add(("Landing",new[]{S(8,221,4.6f),S(8,226,4.6f),S(13,226,4.6f)}));
        }

        void Grove(){
            Vector3 Trunk(float x,float t,float r,float height,float dx,float lean){
                var basis=S(x,t,-1.5f);
                float twist=R(-1,1);
                Vector3 At(float f)=>basis+Y*height*f+(X*dx+Z*lean)*(f*f)+r*.34f*X*Sin(5*f);
                Vector3[] Cross(float h,float radius){
                    var ring=new Vector3[32];
                    for(int i=0;i<ring.Length;i++){
                        float a=-2*PI*i/ring.Length;
                        float k=1+.16f*Cos(5*a+3*h+twist)+.076f*Sin(9*a+7*h)+.04f*Cos(13*a-2*h);
                        ring[i]=At(h)+Horiz(a+.106f*h)*r*radius*k;
                    }
                    return ring;
                }
                var profile=new (float,float,Color)[]{(0,1.4f,tide),(.032f,1.19f,milk),(.045f,1.11f,pearl),(.061f,1.04f,rose),(.074f,.997f,wax),(.077f,1.04f,frost),(.111f,.986f,cream),(.122f,.951f,bone),(.14f,.899f,salt),(.18f,.79f,shell),(.265f,.69f,wax),(.38f,.54f,bone),(.51f,.5f,shell),(.65f,.57f,wax),(.78f,.9f,shell),(.81f,1.06f,rose),(.85f,1.21f,cream),(.93f,1.62f,wax),(1,1.77f,bone)};
                Vector3[] prev=null;
                foreach(var (f,radius,col) in profile){
                    var section=Cross(f,radius);
                    if(prev!=null)Join(prev,section,col);
                    prev=section;
                }
                Cap(prev,salt,true);
                for(int i=0;i<6;i++){
                    var d=Horiz(i*PI/3+.2f);var a=basis+d*r*1.39f;
                    var b=At(.115f)+d*r*.75f;
                    Drum(a,b,r*.31f,r*.2f,milk,9);Drum(b,At(.39f)+d*r*.36f,r*.2f,r*.139f,cream,9);
                }
                // The nacre encrusts a smaller pier supporting a cargo conduit.
                Bar(At(.93f),At(1)+Y*2,r*.45f,slate,12);
                return At(1)+Y*1.3f;
            }
            void Arch(Vector3 a,Vector3 b,float height,float thick){
                Vector3 d=b-a,across=d.normalized,side=Vector3.Cross(Y,across);
                Vector3[] prev=null;
                for(int i=0;i<=26;i++){
                    float k=i*PI/26;
                    var ctr=Vector3.Lerp(a,b,.5f-.5f*Cos(k))+Y*(height*Sin(k));
                    var axis=(-across*Cos(k)*height+Y*(d.magnitude*.5f*Sin(k))).normalized;
                    var row=new Vector3[20];
                    for(int j=0;j<row.Length;j++){
                        float u=j*PI*.1f;
                        float rad=thick*(.59f+.69f*Pow(Abs(Cos(k)),5))*(1+.088f*Cos(7*u+2*k)+.046f*Sin(4*u));
                        row[j]=ctr+(axis*Cos(u)+side*Sin(u)*1.29f)*rad;
                    }
                    if(prev!=null)Join(prev,row,shell,new[]{cream,wax,bone,cream,shell,wax,new Color(.91f,.66f,.54f),frost,salt,shell});
                    prev=row;
                }
            }
            var trunks=new[]{
                (-14f,16f,4.7f,42f,-4f,1f),(19,28,6.2f,54f,3f,3f),(-9,38,5.1f,35f,-3f,0f),
                (10,46,4.6f,44f,5f,3f),(-13,58,5f,60f,-14f,2f),(10,68,5f,47f,2f,1f),
                (-14,82,5.3f,46f,-6f,3f),(8,88,3.5f,33f,8f,1f),(-18,101,8f,67f,-2f,2f),
                (26,109,7f,40f,1f,1f),(-5,116,5f,39f,-5f,1f),(16,132,4f,37f,6f,-2f)};
            var crowns=new List<Vector3>();
            foreach(var a in trunks)crowns.Add(Trunk(a.Item1,a.Item2,a.Item3,a.Item4,a.Item5,a.Item6));
            for(int i=2;i<crowns.Count;i++)Beam(crowns[i-2],crowns[i],2.7f,1.7f,slate);
            for(int i=0;i<crowns.Count;i+=2)Beam(crowns[i],crowns[i+1],2,1.3f,umber);
            Arch(S(-10,36,-1.5f),S(10,46,-1.5f),13,2.77f);
            Arch(S(-12,58,-1.5f),S(-3.85f,43,-1.5f),10.4f,2.38f);
            Arch(S(-13,58,-1.5f),S(10,68,-1.5f),19,3.6f);
            Arch(S(-14,82,-1.5f),S(8,88,-1.5f),14,3.5f);
            Arch(S(26,109,-2),S(-5,116,-2),21,4.4f);
            Arch(S(-5,116,-2),S(16,132,-2),11.6f,2.5f);
            for(int i=0;i<18;i++){
                int sign=i%2==1?1:-1;
                float x=sign*R(34,72),t=i*7+12;
                float y=R(61,114);
                var v=Trunk(x,t,R(6,11),y,sign*R(2,15),4);
                var anchor=S(x,t,y)+Y*1.7f;
                Beam(v,anchor,3,4,iron);Bar(anchor,Roof(anchor.z,Acos((anchor.x-C)/Width(anchor.z)),-18),.41f,slate);
            }
            StorePart("10 Pearl arcade",1,true);
            // Small fluted colonies and raised tide lines around the feet.
            void Shelf(Vector3 centre,float r,float h){
                var v=new Vector3[18];var u=new Vector3[18];var t=new Vector3[18];
                for(int i=0;i<v.Length;i++){
                    float k=-2*PI*i/v.Length;
                    Vector3 dir=Horiz(k)*(r*(1+.104f*Sin(5*k)+.09f*Cos(4*k+.3f)));
                    v[i]=centre+dir+Y*h*(.15f*Cos(7*k)+.16f*Sin(2*k));
                    u[i]=centre+dir*.55f-Y*h;
                    t[i]=centre+dir*.86f-Y*h*.08f;
                }
                Join(u,v,rose);Join(v,t,wax);Cap(t,frost,true);
            }
            for(int i=0;i<trunks.Length;i++){
                var v=trunks[i];
                var c=S(v.Item1,v.Item2);var r=v.Item3;
                for(int j=0;j<34;j++){
                    float angle=R(-PI,PI);
                    float level=R(-.18f,2.9f);
                    var q=c+Horiz(angle)*(r*(1.22f-level*.098f))+Y*level;
                    float size=R(.66f,1.61f);
                    Drum(q-Y*(level+1.4f),q-Y*.18f,size*.74f,size*.66f,Shade(bone,.94f),9);
                    Shelf(q,size,.48f+level*.12f);
                    Shelf(q+Y*.18f,size*.82f,.22f);
                }
            }
            StorePart("11 Growth bands",1);
            void Grass(Vector3 p,float height,int count,bool red){
                for(int j=0;j<count;j++){
                    var d=Horiz(R(0,6.28f));var a=p+d*R(.01f,.68f);
                    float h=R(.33f,1.05f)*height;
                    var b=a+Y*h*.74f+d*h*.13f;var c=b+Y*h*.26f+d*h*.22f;
                    var side=Vector3.Cross(d,Y)*R(.021f,.066f);
                    Color tint=Shade(red?reed:moss,R(.61f,1.19f));
                    Face(a-side,a+side,b+side*.76f,b-side*.76f,tint);
                    Face(b-side*.76f,b+side*.76f,c,c,Shade(tint,1.3f));
                    if(red&&j%4==1)Drum(b,c,.048f,.023f,ochre,4);
                }
            }
            for(int i=0;i<trunks.Length;i++){
                var v=trunks[i];
                for(int j=0;j<9;j++){
                    float f=R(-PI,PI);
                    var q=S(v.Item1,v.Item2,-.5f)+Horiz(f)*(v.Item3*1.51f+R(.28f,1.6f));
                    Grass(q,R(1.25f,2.9f),28,j%3==0);
                }
                var start=crowns[i]-Y*1.7f;
                for(int j=0;j<25;j++){
                    var a=start+Horiz(R(0,6.28f))*(v.Item3*1.6f);
                    Bar(a,a-Y*R(3,14),R(.045f,.19f),moss,4);
                }
            }
            StorePart("12 Samphire and reed",1);
        }

        // Growing tube along a logarithmic spiral. Hollow to the last whorl, flared and ribbed lip.
        void Nautilus(Vector3 p,float r,float yaw,float curl,Color tint,int loops=66,int facets=25){
            var spin=Quaternion.Euler(r>2?19:7,yaw,r>2?-48:-12);
            Vector3[] Rib(float f,float wall){
                float k=(f-1)*curl;
                float rad=r*Exp(k*.183f);
                var outwards=P(Cos(k),Sin(k),0);
                var centre=outwards*rad*.53f;
                var row=new Vector3[facets];
                float depth=.516f*(1+.26f*SmoothStep(0,1,InverseLerp(.91f,1,f)));
                for(int j=0;j<facets;j++){
                    float a=2*PI*j/facets;
                    var q=outwards*Cos(a)+Z*Sin(a)*.91f;
                    float size=rad*depth*wall*(1+.041f*Cos(11*a+2*k)+.031f*Sin(3*a)+.038f*Cos(53*f));
                    row[j]=p+spin*(centre+q*size+Y*(rad*.1f*Sin(2*a)*Pow(f,20))-X*(.19f*r));
                }
                return row;
            }
            var u=Rib(0,1f);
            for(int i=1;i<=loops;i++){
                float f=i/(float)loops;var v=Rib(f,1);
                Color col=i==loops?cream:(i%11==3?rose:i%11==4?bone:Shade(tint,1-.067f*Sin(f*90)));
                Join(u,v,col);u=v;
            }
            for(int i=0;i<=12;i++){
                var v=Rib(1-i*.009f,.846f);
                Join(u,v,i==0?cream:Color.Lerp(rose,deep,i/11f));u=v;
            }
            Cap(u,deep,false);
        }
        void Sling(float x,float t,float h,float r,float yaw,float high,bool empty=false){
            var p=S(x,t,h);
            if(!empty)Nautilus(p,r,yaw,11.75f,r>6?frost:wax);
            var c=p-Y*(r*.51f);
            RingAt(c,r*.845f,r*.054f,ox,36);
            RingAt(c+Y*r*.045f,r*.852f,r*.017f,brass,36);
            RingAt(c-Y*r*.39f,r*.48f,r*.048f,iron,30);
            for(int k=0;k<16;k++){
                var f=Horiz(k*PI*.125f);
                Beam(c+f*(r*.84f),c-Y*r*.39f+f*r*.473f,.034f*r,.038f*r,ox);
            }
            for(int k=0;k<4;k++){
                var f=Horiz(k*PI*.5f+.7854f);
                var toe=c+f*r*.852f;
                var pad=S(x,t,high-1)+f*r*.25f;
                Bar(toe,pad,Max(.045f,r*.012f),iron,7);
                Block(toe,.1f*r,.18f*r,.107f*r,brass);
                Block(pad,.19f*r,.27f*r,.17f*r,ox);
                Beam(pad,S(x,t,high),.22f,.23f,slate);
            }
            // Rollers travel on the crossbeam above this sling.
            Block(S(x,t,high),3.3f,2.6f,3.04f,iron);
            Block(S(x,t,high-1.1f),3.45f,.37f,3.3f,ochre);
        }
        void Docks(){
            // The open-sided assembly shed is structurally independent of the big hull.
            const float high=51;
            var bays=new[]{145f,166,188,207,231,254};
            foreach(float t in bays){
                foreach(int side in sides){
                    float x=side*36;
                    Block(S(x,t,22),2.36f,58,3.44f,iron);
                    Block(S(x,t,2),4.95f,10,5.2f,slate);
                    Block(S(x,t,6.8f),5.31f,.62f,5.6f,ox);
                    Block(S(x-side*1.22f,t,28),.24f,42,2.3f,ox);
                    Beam(S(x,t,32),S(x*.59f,t,high),1.34f,1.45f,copper);
                    Beam(S(x,t,29),S(x*.59f,t,high),.56f,.6f,iron);
                    for(int k=0;k<4;k++)Block(S(x,t,11+k*10),3.25f,.57f,3.96f,slate);
                }
                Block(S(0,t,high),74,1.6f,2.8f,slate);
                Block(S(0,t,high-1),74,.46f,3,ox);
                Block(S(0,t,high+5),74,1.18f,2.35f,iron);
                for(int i=-9;i<9;i++){
                    var u=S(i*4,t,high+(i%2==0?0:5));var v=S(i*4+4,t,high+(i%2==0?5:0));
                    Beam(u,v,.64f,.54f,ox);
                }
            }
            foreach(int side in sides){
                for(int k=0;k<4;k++){
                    float x=side*(35-k*7.2f);
                    Block(S(x,199,57),7.09f,1.15f,119,iron);
                    Block(S(x,199,56.3f),.86f,1,120,slate);
                }
                for(int i=0;i<5;i++){
                    float a=bays[i],b=bays[i+1];
                    Beam(S(side*36,a,48),S(side*36,b,16),.85f,.86f,slate);
                    Beam(S(side*36,a,16),S(side*36,b,48),.85f,.86f,ox);
                    Block(S(side*37,(a+b)/2,11),5.5f,1.28f,b-a,iron);
                    Block(S(side*37,(a+b)/2,28),6,1.51f,b-a,slate);
                    for(int j=0;j<4;j++){
                        float t=a+(j+.3f)*(b-a)/4;
                        Block(S(side*34.66f,t,12.15f),.39f,.62f,1.42f,lamp);
                        Bar(S(side*37,t,25),S(side*37,t,33),.32f,brass);
                    }
                }
                for(int i=0;i<3;i++)Bar(S(side*(16+3*i),198,54),S(side*(16+3*i),254,54),.39f,iron);
            }
            StorePart("13 Gantry",0,true);
            Sling(-16,166,26,6.7f,48,high);
            Sling(17,166,19,8,124,high);
            Sling(10,188,6.9f,3.2f,0,high,true);
            Sling(-22,188,20,7.25f,38,high);
            Sling(-8,207,10.7f,9.5f,-38,high);
            Sling(21,207,30,5.7f,28,high);
            Sling(23,231,15,8.3f,80,high);
            Sling(-15,231,29,7,55,high);
            Sling(4,254,18,11,156,high);
            StorePart("14 Eight live cradles and one empty",1,true);
        }

        void Work(){
            // Booth built into the inside of the first root fork.
            var pier=S(-4.7f,55,1.15f);
            var counter=S(-15,183.22f,3.6f);
            void RoofFrame(Vector3 m,bool turn){
                Vector3 a=turn?X:Z,b=turn?-Z:-X;
                Vector3 Pos(float x,float z,float y)=>m+a*x+b*z+Y*y;
                foreach(float u in new[]{-3f,3f}){
                    foreach(float v in new[]{-1.49f,1.49f}){
                        var p=Pos(u,v,0);
                        Bar(p,p+Y*3.65f,.116f,wood);
                        for(int j=0;j<4;j++)Bar(p+Y*(2.58f+j*.052f),p+Y*(2.62f+j*.052f),.145f,rope);
                        Beam(p+Y*2.13f,p+Y*3.16f-a*Sign(u)*1.04f,.12f,.13f,wood);
                    }
                    Beam(Pos(u,-1.93f,3.11f),Pos(u,1.93f,3.97f),.17f,.19f,wood);
                }
                Beam(Pos(-3.25f,-1.45f,2.98f),Pos(3.25f,-1.45f,2.98f),.23f,.2f,wood);
                for(int j=0;j<17;j++){
                    float x=-3+j*.37f;
                    Beam(Pos(x,1.48f,.11f),Pos(x,1.48f,3.81f+R(-.16f,.05f)),.352f,.106f,Shade(wood,R(.8f,1.24f)));
                }
                for(int j=0;j<15;j++){
                    float x=-3.51f+.468f*j;
                    Vector3 A(float d,float z)=>Pos(d,z,3.66f+.24f*z-.25f*Cos(d*.64f)+.05f*Sin(d*7));
                    Face(A(x,-2.15f),A(x+.468f,-2.15f),A(x+.468f,1.91f),A(x,1.91f),j==1||j==12?umber:indigo);
                    var drop=Y*R(.19f,.36f);
                    Face(A(x,-2.15f),A(x+.468f,-2.15f),A(x+.468f,-2.15f)-drop,A(x,-2.15f)-drop,indigo);
                }
                Beam(Pos(-2.9f,.67f,.91f),Pos(2.9f,.67f,.91f),1.1f,.145f,plank);
                Beam(Pos(-2.91f,1.2f,1.69f),Pos(2.91f,1.2f,1.69f),.49f,.099f,wood);
                for(int i=-2;i<=2;i++){
                    foreach(float depth in new[]{.22f,1.08f})Beam(Pos(i*1.21f,depth,.02f),Pos(i*1.21f,depth,.85f),.12f,.16f,wood);
                }
                foreach(float x in new[]{-1.5f,.62f}){
                    var p=Pos(x,-.77f,.49f);
                    Bar(p-Y*.058f,p+.034f*Y,.264f,rope,16);
                    for(int i=0;i<3;i++){
                        var f=Horiz(i*2.0944f);
                        Bar(p+f*.15f,p+f*.204f-Y*.5f,.041f,wood);
                    }
                }
            }
            RoofFrame(pier,false);RoofFrame(counter,true);
            StorePart("15 Grader and ledger stall",2,true);
            void BenchWork(Vector3 o,bool turn){
                var a=turn?X:Z;var b=turn?-Z:-X;
                Vector3 At(float h,float d,float y)=>o+a*h+b*d+Y*y;
                var l=At(-2.45f,-.76f,2.14f);
                Lantern(l);Bar(l+Y*.15f,l+Y*1.12f,.019f,iron);
                Lantern(At(1.9f,.36f,1.17f));
                Line(At(-2.86f,-.19f,2.76f),At(2.86f,-.19f,2.76f),.28f,.024f,rope);
                for(int i=0;i<8;i++){
                    float x=(i-3.5f)*.581f;
                    var p=At(x,-.19f,2.14f+R(-.11f,.1f));
                    var r=R(.09f,.164f);
                    Bar(p,At(x,-.19f,2.48f+.28f*x*x/8),.009f,rope);
                    Bar(p-b*.017f,p+b*.017f,r,wax,16);
                    Bar(p-b*.021f,p-b*.017f,r*.72f,i%3==0?rose:jade,14);
                    Bar(p-b*.026f,p-b*.021f,r*.4f,cream,12);
                    var tag=At(x*.48f,.18f,1.085f);
                    Beam(tag-a*.071f,tag+a*.071f,.037f,.2f,cream);
                    for(int k=0;k<2+i%4;k++){
                        float rad=.062f,angle=(float)k/(1+i%4)*2.1f-1.05f;
                        Bar(tag-b*.024f-Y*.049f,tag-b*.024f+a*(rad*Sin(angle))+Y*(.079f*Cos(angle)-.008f),.005f,i%3==1?ox:indigo,5);
                    }
                }
                for(int i=0;i<8;i++){
                    float x=R(-2.42f,2.4f);
                    var p=At(x,1.098f,1.74f);
                    float r=R(.052f,.111f);
                    Drum(p,p+Y*.17f,r*.7f,r,Shade(i%2==0?pearl:rose,R(.63f,1)),14);Bar(p+Y*.174f,p+Y*.18f,r*.82f,deep,12);
                }
                var cup=At(-1.34f,.34f,.99f);
                Drum(cup,cup+.118f*Y,.052f,.077f,cream,16);
                Bar(cup+.12f*Y,cup+.122f*Y,.064f,wood,16);
                for(int j=0;j<4;j++)RingAt(At(-2.22f,.62f,1.01f+j*.035f),.263f-j*.012f,.037f,rope,18);
                if(!turn){
                    Nautilus(At(.46f,.57f,1.265f),.31f,47,10,frost,34,12);
                    Nautilus(At(-.44f,.64f,1.13f),.161f,120,9,milk,24,10);
                }
            }
            BenchWork(pier,false);BenchWork(counter,true);
            foreach(var p in new[]{S(4,52,1.15f),S(5,52,1.15f),S(-16,179,3.6f),S(-14.8f,179,3.6f),S(9,228,4.6f)}){
                Bar(p,p+.82f*Y,.39f,wood,14);
                for(int j=0;j<6;j++)Bar(p+j*.144f*Y,p+Y*(j*.144f+.058f),.42f,j%3==0?iron:rope,14);
                RingAt(p+Y*.93f,.262f,.043f,rope,13);
            }
            StorePart("16 Shift samples and tools");
        }
        void PassageSun(){
            var mask=SunField(Assets+"/Daylight.asset",1536,2048,40,320,264,336,0,128);
            foreach(var s in surfaces){s.SetTexture("_Depth",mask);EditorUtility.SetDirty(s);}
        }
        Texture2D SunField(string path,int width,int height,float offsetX,float offsetZ,float spanX,float spanZ,float low,float vertical,Vector2 basis=default){
            bool precise=basis!=Vector2.zero;
            var mask=AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            bool create=!mask;
            if(create)
                mask=new Texture2D(width,height,precise?TextureFormat.R16:TextureFormat.R8,false,true)
                    { name="Sun study",filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp };
            var light=new Vector3(.42f,-1,.295f);
            var tilt=new Vector4(-light.x/light.y,-light.z/light.y,offsetX,offsetZ);
            var pixels=precise?null:new byte[width*height];
            var high=precise?new ushort[width*height]:null;
            foreach(var group in precise?new[]{root.gameObject,GameObject.Find("11  Walking network")}:new[]{root.gameObject})
            foreach(var f in group.GetComponentsInChildren<MeshFilter>())
            {
                if(!f.sharedMesh||!f.sharedMesh.isReadable||!f.TryGetComponent<MeshRenderer>(out var renderer)
                   ||renderer.shadowCastingMode==ShadowCastingMode.Off||!renderer.enabled) continue;
                if(precise&&f.name==FarTag)continue;
                var verts=f.sharedMesh.vertices;
                var triangles=f.sharedMesh.triangles;
                var m=f.transform.localToWorldMatrix;
                for(int i=0;i<verts.Length;i++)
                {
                    var p=m.MultiplyPoint3x4(verts[i]);
                    if(precise){
                        float px=p.x+tilt.x*p.y,pz=p.z+tilt.y*p.y;
                        verts[i]=P((px*basis.x+pz*basis.y+offsetX)*width/spanX-.5f,(pz*basis.x-px*basis.y+offsetZ)*height/spanZ-.5f,p.y-low);
                        continue;
                    }
                    verts[i]=P((p.x+tilt.x*p.y+tilt.z)*width/spanX-.5f,(p.z+tilt.y*p.y+tilt.w)*height/spanZ-.5f,p.y-low);
                }
                for(int j=0;j<triangles.Length;j+=3)
                {
                    var a=verts[triangles[j]];var b=verts[triangles[j+1]];var c=verts[triangles[j+2]];
                    var ab=b-a;var ac=c-a;
                    float det=ab.x*ac.y-ac.x*ab.y;
                    if(Abs(det)<.00001f)continue;
                    int x0=Max(0,CeilToInt(Min(a.x,Min(b.x,c.x))));
                    int x1=Min(width-1,FloorToInt(Max(a.x,Max(b.x,c.x))));
                    int y0=Max(0,CeilToInt(Min(a.y,Min(b.y,c.y))));
                    int y1=Min(height-1,FloorToInt(Max(a.y,Max(b.y,c.y))));
                    for(int y=y0;y<=y1;y++)
                    for(int x=x0;x<=x1;x++)
                    {
                        float u=((x-a.x)*ac.y-(y-a.y)*ac.x)/det;
                        float v=((y-a.y)*ab.x-(x-a.x)*ab.y)/det;
                        if(u<0||v<0||u+v>1)continue;
                        int h=RoundToInt((a.z+u*ab.z+v*ac.z)*(precise?65535:255)/vertical);
                        int k=y*width+x;
                        if(precise){if(h>high[k])high[k]=(ushort)Min(h,65535);}
                        else if(h>pixels[k])pixels[k]=(byte)Min(h,255);
                    }
                }
            }
            if(precise)mask.SetPixelData(high,0);else mask.SetPixelData(pixels,0);
            mask.Apply(false);
            if(create) AssetDatabase.CreateAsset(mask,path);
            else EditorUtility.SetDirty(mask);


            return mask;
        }

        void Basins(){
            const string pkg="Packages/com.mochie.shaders/Unity/Textures/";
            var shader=Shader.Find("Mochie/Water");
            if(!shader||ShaderUtil.ShaderHasError(shader))throw new Exception("Check Mochie Water");
            for(int i=0;i<2;i++){
                bool night=i==1;
                string label=night?"18 Sling pool":"17 Nursery pool";
                float a=night?140:13,b=night?256:140,w=night?36:29;
                Color water=night?H("133046"):H("378F89");
                var path=Assets+"/"+label+".mat";
                var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
                if(!mat){mat=new Material(shader);AssetDatabase.CreateAsset(mat,path);}
                mat.shader=shader;
                mat.SetFloat("_TransparencyMode",0);mat.SetFloat("_ZWrite",1);mat.SetFloat("_FoamToggle",0);
                mat.SetOverrideTag("RenderType","Opaque");mat.renderQueue=2000;
                mat.SetInt("_SrcBlend",1);mat.SetInt("_DstBlend",0);
                mat.EnableKeyword("_OPAQUE_MODE_ON");
                mat.SetColor("_Color",water);mat.SetColor("_DepthTint",water);
                mat.SetFloat("_LightVolumesToggle",1);mat.EnableKeyword("_LIGHTVOLUMES_ON");
                mat.SetFloat("_AdditiveLightVolumeStrength",.24f);
                mat.SetFloat("_Roughness",night?.201f:.164f);
                mat.SetFloat("_ReflStrength",night?1.4f:1.13f);mat.SetFloat("_SpecStrength",.4f);
                mat.SetFloat("_NormalStr0",night?.16f:.29f);mat.SetFloat("_NormalStr1",.166f);
                mat.SetVector("_NormalMapScale0",new Vector4(1.44f,2.55f,0,0));
                mat.SetVector("_NormalMapScale1",new Vector4(4.12f,3.41f,0,0));
                mat.SetVector("_NormalMapScroll0",new Vector4(.017f,-.036f,0,0));
                mat.SetVector("_NormalMapScroll1",new Vector4(-.025f,.012f,0,0));
                mat.SetTexture("_NormalMap0",AssetDatabase.LoadAssetAtPath<Texture2D>(pkg+"Normal 2.png"));
                mat.SetTexture("_NormalMap1",AssetDatabase.LoadAssetAtPath<Texture2D>(pkg+"Normal 3.png"));
                if(!mat.GetTexture("_NormalMap0")||!mat.GetTexture("_NormalMap1"))throw new Exception("Missing wave normals");
                var envPath=Assets+"/"+label+" reflection.asset";
                var cube=AssetDatabase.LoadAssetAtPath<Cubemap>(envPath);
                var camera=new GameObject("Light survey",typeof(Camera)).GetComponent<Camera>();
                camera.gameObject.hideFlags=HideFlags.HideAndDontSave;
                bool fresh=!cube;
                if(!cube)cube=new Cubemap(256,TextureFormat.RGBA32,true);
                camera.CopyFrom(GameObject.Find("Main Camera").GetComponent<Camera>());
                camera.transform.position=night?S(6,184,.42f):S(-7,68,.57f);
                camera.farClipPlane=9500;
                try{if(!camera.RenderToCubemap(cube))throw new Exception("Water reflection failed");}
                finally{Object.DestroyImmediate(camera.gameObject);}
                if(fresh)AssetDatabase.CreateAsset(cube,envPath);else EditorUtility.SetDirty(cube);
                mat.SetTexture("_ReflCube",cube);mat.SetFloat("_Reflections",1);
                mat.SetFloat("_UnderwaterToggle",0);mat.SetFloat("_CausticsToggle",0);
                mat.SetColor("_EmissionColor",Color.black);WaterInspector(mat);
                EditorUtility.SetDirty(mat);
                Face(S(-w,a,-.548f),S(w,a,-.548f),S(w,b,-.548f),S(-w,b,-.548f),water);
                StorePart(label);
                var panel=root.Find(label);
                var mesh=panel.GetComponent<MeshFilter>().sharedMesh;
                mesh.uv=new[]{Vector2.zero,Vector2.right,Vector2.one,Vector2.up};
                mesh.RecalculateTangents();EditorUtility.SetDirty(mesh);
                var renderer=panel.GetComponent<MeshRenderer>();renderer.sharedMaterial=mat;
                renderer.shadowCastingMode=ShadowCastingMode.Off;
                // Separate the two working pools from the navigation channel with real tidal sills.
                foreach(int sign in sides){
                    Beam(S(w*sign,a,-.89f),S(w*sign,b,-.89f),1.3f,1.41f,slate);
                    Beam(S(w*sign,a,-.219f),S(w*sign,b,-.219f),1.37f,.16f,copper);
                }
                foreach(float e in new[]{a,b}){
                    if(e==140&&!night)continue;
                    Beam(S(-w,e,-.94f),S(w,e,-.94f),1.3f,1.23f,slate);
                }
                StorePart(label+" retaining wall",0,true);
            }
        }
        void Upper(){
            const float Ht=28.755f;
            var gate=S(-15,175,3.6f);
            // Quayside to hoist head, with a rising maintenance walk as a second way up.
            Walkway("19 Cliff stair",Curve(S(3,226,4.6f),S(-2,226,4.65f),S(-17,225,8.2f),S(-28,223,11.55f),S(-31,217,13.65f),
                S(-31,201,19.15f),S(-31,184,24.48f),S(-28,176,27),S(-24,175,Ht),S(-22,175,Ht)),2.52f,true);
            Block(S(-19.5f,175,Ht-.24f),5,.48f,5,iron);
            foreach(int side in sides){
                Beam(S(-21,175+side*2.05f,Ht-.32f),S(-21,175+side*2.05f,49),.22f,.22f,slate);
                Beam(S(-17.35f,175+side*2.06f,-1.5f),S(-17.35f,175+side*2.06f,40),.315f,.315f,ox);
                Beam(S(-12.68f,175+side*2.06f,-1.5f),S(-12.68f,175+side*2.06f,40),.315f,.315f,ox);
                Beam(S(-21,175+side*2.05f,49),S(-21,175+side*9,51),.55f,.61f,slate);
                Beam(S(-17.7f,175+side*2.06f,39),S(-11,175+side*2.06f,39),.53f,.56f,slate);
                Bar(S(-14.4f,175+side*2.06f,38.86f),S(-14.4f,175+side*2.06f,39.65f),.85f,ox,16);
            }
            Beam(S(-15,175,39),S(-10.85f,175,39),.87f,.88f,slate);
            Beam(S(-15,172.65f,39),S(-15,177.36f,39),.67f,.61f,slate);

            foreach(int side in sides){
                var a=S(-21.96f,175+side*2.39f,Ht);var b=S(-17.19f,175+side*2.39f,Ht);
                Bar(a+Y,b+Y,.077f,brass);Bar(a+Y*.48f,b+Y*.48f,.045f,slate);
                for(int j=0;j<=4;j++){var p=Vector3.Lerp(a,b,j*.25f);Bar(p,p+Y,.056f,ox);}
            }
            StorePart("20 Hoist head",0,true);
            routes.Add(("High gallery",new[]{S(-22,175,Ht),S(-18,175,Ht)}));
            // Three directions have guardrails or a sill. The fourth opens to the dock.
            void Fence(float x,float t,float y,float x2,float t2){
                Vector3 a=S(x,t,y),b=S(x2,t2,y);
                int n=CeilToInt(Vector3.Distance(a,b)/2.1f);
                for(int j=0;j<=n;j++){var p=Vector3.Lerp(a,b,j/(float)n);Bar(p,p+Y*1.03f,.052f,iron);}
                Bar(a+Y,b+Y,.063f,ox);Bar(a+.44f*Y,b+.44f*Y,.032f,slate);
            }
            foreach(float t in new[]{49f,61f}){
                Fence(-7,t,1.15f,-1.29f,t);Fence(1.29f,t,1.15f,3,t);
            }
            Fence(-7,49,1.15f,-7,61);Fence(3,49,1.15f,3,51.5f);Fence(3,56.5f,1.15f,3,61);Fence(7,51.5f,1.15f,7,56.5f);
            foreach(float t in new[]{148f,156f}){Fence(-6,t,4,-2.74f,t);Fence(.74f,t,4,4,t);}
            Fence(-6,148,4,-6,156);Fence(4,148,4,4,156);
            foreach(float t in new[]{175f,185f}){Fence(-6,t,3.6f,-.63f,t);Fence(2.63f,t,3.6f,8,t);}
            Fence(8,175,3.6f,8,185);Fence(-6,175,3.6f,-6,179.42f);Fence(-6,182.58f,3.6f,-6,185);
            Fence(-11,179.54f,3.6f,-6,179.54f);Fence(-11,182.46f,3.6f,-6,182.46f);
            Fence(-19,177,3.6f,-19,185);Fence(-19,177,3.6f,-17,177);Fence(-13,177,3.6f,-11,177);
            Fence(3,221,4.6f,6.54f,221);Fence(9.46f,221,4.6f,13,221);Fence(3,231,4.6f,13,231);
            foreach(int x in new[]{3,13}){Fence(x,221,4.6f,x,224.31f);Fence(x,227.69f,4.6f,x,231);}
            StorePart("21 Landing rails",0,true);
            // The load car and its balance travel equal distances on the two guide rails.
            Block(Vector3.down*.16f,3.93f,.32f,3.93f,iron);
            foreach(int j in sides)foreach(int k in sides){
                var p=P(1.87f*j,0,1.87f*k);
                Bar(p,p+Y*3.2f,.078f,ox);Bar(p+Y*.98f,p+Y*1.14f,.099f,ochre);
                Beam(p+Y*3.18f,Y*3.82f,.15f,.19f,ox);
            }
            Block(P(0,3.2f,0),4,.19f,4,slate);
            Beam(P(1.88f,1,-1.88f),P(1.88f,1,1.88f),.09f,.11f,ochre);
            Beam(P(-1.88f,1,1.88f),P(1.88f,1,1.88f),.09f,.11f,ochre);
            StorePart("22 Freight car");
            var car=root.Find("22 Freight car");car.localPosition=gate;
            var floor=car.gameObject.AddComponent<BoxCollider>();
            floor.center=-Y*.16f;floor.size=P(3.93f,.32f,3.93f);
            for(int i=-3;i<=3;i++)Block(Y*(i*.55f),1.43f,.52f,2.11f,i%2==0?slate:iron);
            StorePart("23 Iron balance");
            var weight=root.Find("23 Iron balance");weight.localPosition=S(-11.21f,175,32);
            Transform Cable(string name,float x,float drop){
                for(int j=0;j<2;j++){
                    var hook=Z*(j*.8f-.4f);
                    Bar(hook,hook-Y,.046f,iron);
                }
                StorePart(name);
                var line=root.Find(name);
                line.localPosition=S(x,175,39);line.localScale=P(1,drop,1);return line;
            }
            var main=Cable("24 Car falls",-15,31.58f);
            var load=Cable("25 Balance falls",-11.21f,5.1f);
            var holder=new GameObject("Stand here").transform;holder.SetParent(car,false);
            holder.localPosition=X*.34f;holder.localRotation=Quaternion.Euler(0,180,0);
            var station=car.gameObject.AddComponent<VRC.SDK3.Components.VRCStation>();
            station.PlayerMobility=VRC.SDK3.Components.VRCStation.Mobility.Immobilize;
            station.seated=false;station.disableStationExit=false;station.stationEnterPlayerLocation=holder;station.stationExitPlayerLocation=holder;
            var driver=UdonSharpUndo.AddComponent<KeelhouseHoist>(car.gameObject);
            driver.lower=gate;driver.balance=weight.localPosition;driver.chair=station;driver.weight=weight;driver.cable=main;driver.returnLine=load;
            UdonSharpEditorUtility.CopyProxyToUdon(driver);
            var backing=UdonSharpEditorUtility.GetBackingUdonBehaviour(driver);
            backing.interactText="Ride freight lift";backing.proximity=2.9f;EditorUtility.SetDirty(backing);
        }
        [MenuItem("Tools/Nightjar/Prepare hoist")]
        static void CompileHoist(){
            var asset=UdonSharpEditorUtility.GetUdonSharpProgramAsset(typeof(KeelhouseHoist));
            if(!asset){
                asset=ScriptableObject.CreateInstance<UdonSharp.UdonSharpProgramAsset>();
                asset.sourceCsScript=AssetDatabase.LoadAssetAtPath<MonoScript>(Assets+"/KeelhouseHoist.cs");
                if(!asset.sourceCsScript)throw new Exception("No hoist script.");
                AssetDatabase.CreateAsset(asset,Assets+"/KeelhouseHoist.asset");
            }
            UdonSharp.UdonSharpProgramAsset.CompileAllCsPrograms(true);
        }
        void Services(){
            // The old atlas belongs to Lockwater. Extra warm and cool sources use its existing manager.
            var rig=GameObject.Find("Lockwater - Light Volumes and reservoir mist");
            var manager=rig.GetComponent<LightVolumeManager>();
            var sources=manager.PointLightVolumeInstances.Where(v=>v!=null&&!v.transform.IsChildOf(root)).ToList();
            void Sync(UdonSharp.UdonSharpBehaviour b){
                UdonSharpEditorUtility.CopyProxyToUdon(b);EditorUtility.SetDirty(b);
                if(PrefabUtility.IsPartOfPrefabInstance(b)){
                    PrefabUtility.RecordPrefabInstancePropertyModifications(b);
                    PrefabUtility.RecordPrefabInstancePropertyModifications(UdonSharpEditorUtility.GetBackingUdonBehaviour(b));
                }
            }
            foreach(var p in lights.Concat(new[]{S(-8,207,2),S(23,231,5.4f),S(10,188,3.8f)})){
                var obj=new GameObject("Local glow "+sources.Count);
                obj.transform.SetParent(root,false);obj.transform.position=p;
                bool cool=p.z< -200;
                var light=UdonSharpUndo.AddComponent<PointLightVolumeInstance>(obj);
                light.LightVolumeManager=manager;light.RegistryOrder=sources.Count;
                light.SetParametric();light.SetPointLight();light.SetLightSourceSize(cool?1.74f:.16f);
                light.SetColorAndIntensity(cool?new Color(.22f,.76f,.89f):new Color(1,.46f,.14f),cool?16:10);
                light.UpdateTransform();sources.Add(light);Sync(light);
            }
            manager.PointLightVolumeInstances=sources.ToArray();Sync(manager);
            var fog=rig.GetComponentInChildren<VolumetricFogManager>();
            fog.transform.position=P(36,13,-84);fog.transform.localScale=P(420,54,582);
            PrefabUtility.RecordPrefabInstancePropertyModifications(fog.transform);Sync(fog);
            void Sound(string id,Vector3 pos,float near,float far,float volume){
                var clip=AssetDatabase.LoadAssetAtPath<AudioClip>(Assets+"/"+id+".wav");
                if(!clip)return;
                var o=new GameObject(id);o.transform.SetParent(root,false);o.transform.position=pos;
                var src=o.AddComponent<AudioSource>();src.clip=clip;src.spatialBlend=1;src.dopplerLevel=0;
                src.loop=true;src.playOnAwake=true;src.volume=volume;src.rolloffMode=AudioRolloffMode.Linear;
                src.minDistance=near;src.maxDistance=far;
            }
            Sound("Shell chimes",S(-5,55,3.3f),1,14,.38f);
            Sound("Runoff",S(4,83,.4f),4,49,.53f);
            Sound("Cable strain",S(8,188,7),4,52,.44f);
            Sound("Lower air",S(-8,215,10),12,96,.47f);
        }
        static bool IsPassageScene(Scene s){
            if(s.path!=Study||SceneManager.sceneCount!=1)return false;
            var roots=s.GetRootGameObjects().Where(o=>o.name!="!ftraceLightmaps"||!o.GetComponent<ftLightmapsStorage>()).ToArray();
            return roots.Length==9 && new[]{Hub,Root,District.RootName,"VRCWorld","Main Camera","Floor",
                "Lockwater - Light Volumes and reservoir mist","EventSystem","Directional Light"}.All(id=>roots.Any(o=>o.name==id));
        }
        [MenuItem("Tools/Nightjar/Develop passage")]
        static void BuildPassage(){
            if(EditorApplication.isPlayingOrWillChangePlaymode||Lightmapping.isRunning)throw new Exception("Edit mode only.");
            for(int i=0;i<SceneManager.sceneCount;i++){
                var current=SceneManager.GetSceneAt(i);
                if(!current.isDirty)continue;
                if(!IsPassageScene(current))
                    throw new Exception("Unsaved scene. Keeping editor unchanged.");
                string save=AssetDatabase.GenerateUniqueAssetPath("Assets/Scenes/Passage before refresh.unity");
                if(!EditorSceneManager.SaveScene(current,save,true))throw new Exception("Snapshot failed");
                Directory.CreateDirectory("Backups/Passage");
                string backup="Backups/Passage/"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss")+".unity";
                File.Copy(save,backup);
                if(File.ReadAllBytes(save).SequenceEqual(File.ReadAllBytes(backup))) AssetDatabase.DeleteAsset(save);
            }
            string active=SceneManager.GetActiveScene().path;
            if(active!=Study&&active!=District.ScenePath&&active!="Assets/Scenes/Keelhouse Walkthrough.unity")throw new Exception("Open a Nightjar scene first.");
            if(!File.Exists(Study)&&!AssetDatabase.CopyAsset("Assets/Scenes/Keelhouse Walkthrough.unity",Study))throw new Exception("Scene copy failed");
            var scene=active==Study?SceneManager.GetActiveScene():EditorSceneManager.OpenScene(Study,OpenSceneMode.Single);
            if(!GameObject.Find(District.RootName)||!GameObject.Find(Root))throw new Exception("Check the source walkthrough");
            var shader=Shader.Find("Nightjar/Shell passage");
            if(!shader||ShaderUtil.ShaderHasError(shader))throw new Exception("Check the passage shader");
            if(!Shader.Find("Mochie/Water"))throw new Exception("Waiting for the Mochie water shader to import");
            if(!AssetDatabase.IsValidFolder(Assets))AssetDatabase.CreateFolder(Dir,"Passage");
            var prev=GameObject.Find(Hub);
            var k=new Keelhouse();
            for(int j=0;j<4;j++){
                var path=Assets+"/"+new[]{"Metal","Nacre","Cedar","Pool"}[j]+".mat";
                var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
                if(!mat){mat=new Material(shader);AssetDatabase.CreateAsset(mat,path);}
                mat.SetFloat("_Surface",j);EditorUtility.SetDirty(mat);k.surfaces[j]=mat;
            }
            if(prev){
                var mgr=GameObject.Find("Lockwater - Light Volumes and reservoir mist").GetComponent<LightVolumeManager>();
                mgr.PointLightVolumeInstances=mgr.PointLightVolumeInstances.Where(q=>q&&!q.transform.IsChildOf(prev.transform)).ToArray();
                Object.DestroyImmediate(prev);
            }
            k.root=new GameObject(Hub).transform;
            k.Journey();k.Grove();k.Docks();k.Work();k.Upper();
            k.PassageSun();k.Services();k.Basins();
            Physics.SyncTransforms();AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(scene);
            if(!EditorSceneManager.SaveScene(scene))throw new Exception("Passage save failed");
            k.CheckPassage();ViewPassage();
            var sv=SceneView.lastActiveSceneView;
            if(sv!=null)sv.LookAt(S(-2,54,3.16f),Quaternion.LookRotation(P(-.3f,.09f,-1)),6.8f,false,true);
        }
        void CheckPassage(){
            var report=new List<string>();
            float total=0;
            foreach(var set in routes){
                var path=set.Item2;
                float dist=0;
                for(int i=1;i<path.Length;i++)dist+=Vector3.Distance(path[i],path[i-1]);
                total+=dist;
                string forward=Walk(path),reverse=Walk(path.Reverse().ToArray());
                report.Add($"{set.Item1} {dist:F1} m, out {forward}, back {reverse}");
            }
            report.Add("Orchard link "+Walk(new[]{P(86,0,7),P(86,0,-7),P(73.64f,0,-7),S(.64f,0),S(.64f,4)}));
            report.Add("Service road link "+Walk(new[]{S(129,252,19.08f),P(201.1f,20,-290)}));
            var meshes=root.GetComponentsInChildren<MeshFilter>();
            var manager=GameObject.Find("Lockwater - Light Volumes and reservoir mist").GetComponent<LightVolumeManager>();
            report.Add($"{meshes.Length} meshes, {meshes.Sum(m=>m.sharedMesh.triangles.Length/3)} triangles, {total:F1} route test metres including spurs");
            report.Add($"{manager.PointLightVolumeInstances.Count(v=>v)} light sources, {manager.LightVolumeInstances.Count(v=>v&&v.Texture0)} volumes, {root.GetComponentsInChildren<AudioSource>().Length} audio sources");
            File.WriteAllLines(Files+"/Checks.txt",report);
        }
        [MenuItem("Tools/Nightjar/Photograph passage")]
        static void ViewPassage(){
            if(SceneManager.GetActiveScene().path!=Study)return;
            var cam=new GameObject("Path camera",typeof(Camera)).GetComponent<Camera>();
            cam.gameObject.hideFlags=HideFlags.HideAndDontSave;
            cam.CopyFrom(GameObject.Find("Main Camera").GetComponent<Camera>());
            var prev=RenderTexture.active;
            const int W=1728,L=972;
            var rt=RenderTexture.GetTemporary(W,L,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
            var tex=new Texture2D(W,L,TextureFormat.RGB24,false);
            void Shot(string name,Vector3 eye,Vector3 at,float fov=66){
                cam.transform.position=eye;cam.transform.LookAt(at);cam.fieldOfView=fov;
                cam.targetTexture=rt;cam.aspect=16f/9;cam.farClipPlane=18000;cam.nearClipPlane=.07f;
                cam.Render();RenderTexture.active=rt;tex.ReadPixels(new Rect(0,0,W,L),0,0);tex.Apply();
                File.WriteAllBytes(Files+"/"+name+".jpg",tex.EncodeToJPG(94));
            }
            try{
                Shot("01 Nursery",S(0,1,1.67f),S(3,31,6));
                Shot("02 Arch",S(4.7f,29,2.68f),S(-1.1f,57,7),76);
                Shot("03 Grader",S(.15f,49,2.8f),S(-3.29f,55.9f,2.97f),64);
                Shot("04 Chimes",S(-3.98f,53.88f,2.76f),S(-5.21f,55.1f,2.6f),61);
                Shot("05 Pools",S(-2.87f,78,2.27f),S(2,109,7),76);
                Shot("06 Cut",S(9,115,4.76f),S(0,157,11));
                Shot("07 Berth",S(-1,148,5.63f),S(0,201,14),74);
                Shot("08 Watch",S(1,180,5.25f),S(-3,207,10),68);
                Shot("09 Ledger",S(-12,180,5.2f),S(-15.56f,183.7f,5.35f),69);
                Shot("10 Hangers",S(6,203,5.25f),S(-9,210,11),75);
                Shot("11 Out",S(8,224,6.22f),S(-1,181,11),75);
                Shot("12 Passage",S(141,13,132),S(0,129,9),65);
                Shot("13 Return",S(0,65,2.7f),S(-3,48,4),69);
                Shot("14 Cross",S(-15,180.8f,5.25f),S(5,195,9),76);
                Shot("15 Hoist",S(-15,181,5.25f),S(-15,175,6),72);
                Shot("16 Gallery",S(-19,175,30.4f),S(4,206,15),77);
                Shot("17 Launch",S(13,227,6.24f),S(-13,190,15),71);
            }finally{
                RenderTexture.active=prev;cam.targetTexture=null;RenderTexture.ReleaseTemporary(rt);Object.DestroyImmediate(tex);Object.DestroyImmediate(cam.gameObject);
            }
        }
    }
}
