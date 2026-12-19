using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEditor.SceneManagement;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;

namespace Nightjar
{
    // Kilometre-scale caisson yard. +Z is the primary seawater intake.
    internal sealed partial class Keelhouse
    {
        const string Dir="Assets/Nightjar/Keelhouse";
        const string SceneFile="Assets/Scenes/Keelhouse.unity";
        const string Out="Concepts/Keelhouse";
        const string Root="Keelhouse - reef yard";
        const float C=530;
        static Vector3 P(float x,float y,float z)=>new Vector3(x,y,z);
        static Vector3 Y=Vector3.up,X=Vector3.right,Z=Vector3.forward;
        static Color H(string s){ColorUtility.TryParseHtmlString("#"+s,out var c);return c;}
        static readonly Color shell=H("E1D4B9"),cream=H("FFF1D4"),stone=H("AEAB9F"), umber=H("946D50"),
            bone=H("CEBEA2"), slate=H("435962"),deep=H("1C3941"),copper=H("BB6238"),ochre=H("F0AA4D"),
            tide=H("46837F"),black=H("142E38"), pearl=H("8DBEB0"), salt=H("F7EDD7");
        readonly List<Vector3> verts=new List<Vector3>(), normals=new List<Vector3>();
        readonly List<Color32> colors=new List<Color32>();
        readonly List<int> indices=new List<int>();
        readonly List<(string,Vector3[])> routes=new List<(string,Vector3[])>();
        Transform root;Material stoneMat,waterMat;
        void Face(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Color col)
        {
            int n=verts.Count;
            Vector3 v=Vector3.Cross(c-a,d-b).normalized;
            if(v.sqrMagnitude<.5f)return;
            verts.Add(a);verts.Add(b);verts.Add(c);verts.Add(d);
            for(int j=0;j<4;j++){normals.Add(v);colors.Add(col);}
            if(Vector3.Cross(b-a,c-a).sqrMagnitude>1e-12f){indices.Add(n);indices.Add(n+1);indices.Add(n+2);}
            if(Vector3.Cross(c-a,d-a).sqrMagnitude>1e-12f){indices.Add(n);indices.Add(n+2);indices.Add(n+3);}
        }
        void Flush(string name,bool water=false)
        {
            string path=Dir+"/"+name+".asset";
            Mesh mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);
            bool fresh=!mesh;
            if(fresh)mesh=new Mesh{name=name};else mesh.Clear();
            mesh.indexFormat=verts.Count>65000?IndexFormat.UInt32:IndexFormat.UInt16;
            mesh.SetVertices(verts);mesh.SetNormals(normals);mesh.SetColors(colors);mesh.SetTriangles(indices,0);
            if(fresh)AssetDatabase.CreateAsset(mesh,path);else EditorUtility.SetDirty(mesh);
            var part=new GameObject(name,typeof(MeshRenderer),typeof(MeshFilter));
            part.transform.SetParent(root,false);
            part.GetComponent<MeshFilter>().sharedMesh=mesh;
            var r=part.GetComponent<MeshRenderer>();
            r.sharedMaterial=water?waterMat:stoneMat;
            r.lightProbeUsage=LightProbeUsage.Off;r.reflectionProbeUsage=ReflectionProbeUsage.Off;
            if(!water)part.AddComponent<MeshCollider>().sharedMesh=mesh;else r.shadowCastingMode=ShadowCastingMode.Off;
            verts.Clear();colors.Clear();normals.Clear();indices.Clear();
        }
        // Closed sections with separate faces at the chines. Keep accessible decks facing up.
        void Join(Vector3[] a,Vector3[] b,Color col,Color[] bands=null)
        {
            for(int i=0;i<a.Length;i++){
                int j=(i+1)%a.Length;
                Face(a[i],a[j],b[j],b[i],bands==null?col:bands[i%bands.Length]);
            }
        }
        void Cap(Vector3[] a,Color col,bool top)
        {
            Vector3 p=Vector3.zero;
            foreach(var q in a)p+=q;p/=a.Length;
            for(int i=0;i<a.Length;i++){
                var b=a[(i+1)%a.Length];
                if(top)Face(p,a[i],b,p,col);else Face(p,b,a[i],p,col);
            }
        }
        static Vector3[] Rect(Vector3 c,Vector3 x,Vector3 y)=>new[]{c-x-y,c+x-y,c+x+y,c-x+y};
        void Beam(Vector3 a,Vector3 b,float w,float h,Color col)
        {
            Vector3 f=(b-a).normalized,r=Abs(f.y)>.999f?X:Vector3.Cross(Y,f).normalized,u=Vector3.Cross(f,r);
            var m=Rect(a,r*w*.5f,u*h*.5f);var n=Rect(b,r*w*.5f,u*h*.5f);
            Join(m,n,col);Cap(m,col,false);Cap(n,col,true);
        }
        void Box(float x,float y,float z,float w,float h,float len,Color col)=>Beam(P(x,y,z-len/2),P(x,y,z+len/2),w,h,col);
        void Drum(Vector3 a,Vector3 b,float r,float t,Color col,int n=16,bool cap=true)
        {
            Vector3 f=(b-a).normalized,x=Abs(f.y)>.999f?X:Vector3.Cross(Y,f).normalized,s=Vector3.Cross(f,x);
            var u=new Vector3[n];var v=new Vector3[n];
            for(int j=0;j<n;j++){
                float k=2*PI*j/n;var d=x*Cos(k)+s*Sin(k);
                u[j]=a+d*r;v[j]=b+d*t;
            }
            Join(u,v,col);if(cap){Cap(u,col,false);Cap(v,col,true);}
        }
        // Section lofts. The launch end is narrow and split. The intake is a deep, blunt shoulder.
        static float Ease(float a,float b,float z)=>SmoothStep(0,1,InverseLerp(a,b,z));
        static float Width(float z)=>655+375*Ease(-3320,-560,z)+132*Ease(-410,1270,z)-580*Ease(1770,3020,z);
        static float Spring(float z)=>112+128*Ease(-3270,300,z)+93*Ease(250,1870,z)-124*Ease(2020,3020,z);
        static float Height(float z)=>152+290*Ease(-3200,-1070,z)+172*Ease(-300,1600,z)-364*Ease(1770,3020,z);
        static Vector3 Roof(float z,float a,float radial=0)=>P(C+(Width(z)+radial)*Cos(a),Spring(z)+(Height(z)+radial)*Sin(a),z);
        static int[] sides={-1,1};
        static float[] stations={-3350,-3030,-2630,-2320,-2050,-1790,-1510,-1240,-980,-730,-470,-220,30,285,530,760,990,1220,1450,1670,1870,2070,2260,2440,2600,2740,2880,3020};
        void SlipWalls()
        {
            foreach(int s in sides){
                Vector3[] Ring(float z){
                    float w=Width(z),h=Spring(z);
                    Vector3 At(float x,float y)=>P(C+s*(w+x),y,z);
                    return new[]{At(-132,-88),At(80,-88),At(191,10),At(191,25),At(155,32),
                        At(132,h*.46f),At(135,h*.49f),At(95,h*.61f),At(65,h-28),At(72,h-17),
                        At(63,h+7),At(-68,h+7),At(-71,h-21),At(-57,h-25),At(-63,34),At(-132,16)};
                }
                Color[] band={deep,copper,black,ochre,slate,stone,slate,bone,deep,copper,stone,deep,ochre,slate,stone,black};
                Sweep(-3350,3020,148,Ring,band,s<0);
                // The two low storm chines turn back into the shoulder.
                for(int i=0;i<stations.Length-1;i++){
                    float z=stations[i], w=Width(z), h=Spring(z),x=C+s*w;
                    float beam=34+31*Ease(-3000,200,z);
                    Vector3[] Rib(float e,float py,float l,float b)=>Rect(P(x+s*e,py,z),X*l,Z*b);
                    var a=Rib(20,-53,219,beam*.93f);var b=Rib(23,28,205,beam*.7f);
                    var c=Rib(3,h+11,89,beam*.48f);
                    Join(b,a,slate);Join(c,b,i%3==1?shell:stone);Cap(c,cream,false);
                    if(i%3==0) Box(x+s*145,h*.42f,z,27,h*.25f,beam*1.56f,copper);
                }
                Flush(s>0?"02  Starboard caisson wall":"01  Port caisson wall");
            }
        }
        void Sweep(float a,float b,int n,Func<float,Vector3[]> section,Color[] band,bool reversed=false)
        {
            Vector3[] prev=null;
            for(int i=0;i<=n;i++){
                var row=section(Lerp(a,b,(float)i/n));
                if(i==0)Cap(row,band[0],reversed);
                else if(reversed)Join(row,prev,shell,band);else Join(prev,row,shell,band);
                prev=row;
            }
            Cap(prev,band[0],!reversed);
        }
        static (float,float) Opening(float z)
        {
            float centre=1.57f+.30f*Ease(-760,-634,z)-.69f*Ease(1110,1267,z)+.39f*Ease(2253,2780,z), arc=0;
            void Eye(float p,float len,float ang,float width){
                float f=(z-p)/len;
                if(Abs(f)>=1)return;
                centre=ang;arc=width*Sqrt(1-f*f);
            }
            if(z< -2110)arc=1.31f*Sqrt(Clamp01((-2110-z)/1170));
            Eye(-1240,480,1.49f,.203f);
            Eye(238,872,1.87f,.616f);
            Eye(1760,493,1.18f,.33f);
            return (centre-arc,centre+arc);
        }
        void Carapace()
        {
            // One continuous double shell. The slot runs out to the open sea.
            var samples=new SortedSet<float>();
            for(int i=0;i<=170;i++)samples.Add(Lerp(-3350,3020,i/170f));
            foreach(float z0 in new[]{-2110,-1720,-760,-634,1110,1267,2253})
                foreach(float q in new[]{-8,-2,0,2,8})samples.Add(z0+q);
            foreach(int sign in sides){
                Vector3[] prev=null;float prior=0;
                foreach(float z in samples){
                    var op=Opening(z);
                    float end=sign>0?op.Item1:PI-op.Item2;
                    float A(float a)=>sign>0?a:PI-a;
                    Vector3 V(float t,float d)=>Roof(z,A(t),d);
                    var row=new List<Vector3>();
                    const int count=24;
                    for(int i=0;i<=count;i++)row.Add(V(end*i/count,15));
                    row.Add(V(end, -28));
                    for(int i=count-1;i>=0;i--)row.Add(V(end*i/count,-28));
                    var arr=row.ToArray();
                    if(prev!=null){
                        for(int j=0;j<arr.Length;j++){
                            int k=(j+1)%arr.Length;
                            Color color=j<count?shell:(j==count?umber:(j==arr.Length-1?deep:bone));
                            if(j==count-1)color=copper;
                            if(j==count+1)color=slate;
                            if(sign>0)Face(prev[j],prev[k],arr[k],arr[j],color);else Face(prev[k],prev[j],arr[j],arr[k],color);
                        }
                        if(op.Item2>op.Item1+.001f||Opening(prior).Item2>Opening(prior).Item1+.001f){
                            var p=prev[count]+Y*8;var q=arr[count]+Y*8;
                            Beam(p,q,21,17,copper);Beam(p+Y*11,q+Y*11,7,6,ochre);
                        }
                    }
                    else Cap(arr,stone,sign>0);
                    prev=arr;prior=z;
                }
                Cap(prev,stone,sign<0);
                // Longitudinal rails carry the roof gantries.
                foreach(float ang in new[]{.132f,.186f}){
                    float a=sign>0?ang:PI-ang;
                    for(int j=0;j<105;j++){
                        float z=Lerp(-3350,3020,j/105f),u=Lerp(-3350,3020,(j+1)/105f);
                        Beam(Roof(z,a,20),Roof(u,a,20),22,21,slate);
                        Beam(Roof(z,a,33),Roof(u,a,33),8,6,ochre);
                    }
                }
                Flush(sign>0?"04  Daylight vault east":"03  Daylight vault west");
            }
            foreach(float z in new[]{-2890,-2490,-2092,-1800,-1470,-1110,-696,-295,292,815,1187,1740,2295,2580,2830,3000}){
                var op=Opening(z);
                float thick=z==-2092||z==1187||z==2295?76:32;
                foreach(int sign in sides){
                    float end=sign>0?op.Item1:PI-op.Item2;
                    Vector3 R(float a,float off)=>Roof(z,sign>0?a:PI-a,off);
                    if(op.Item2-op.Item1>.001f)
                        Beam(R(end,-65),R(end,7),thick,thick,slate);
                    // Tapered interior frames and thin external standing seams.
                    for(int j=0;j<28;j++){
                        float a=end*j/28,b=end*(j+1)/28;
                        Beam(R(a,-39),R(b,-39),thick,36,stone);
                        Beam(R(a,-60),R(b,-60),thick*.67f,10,slate);
                        Beam(R(a,17),R(b,17),thick*.49f,9,cream);
                    }
                }
            }
            Flush("05  Transverse frames");
        }
        void Organ()
        {
            // Harbour side of the tidal head. Eleven bored resonators, open at the crown.
            for(int j=0;j<11;j++){
                int row=j%2;
                float z=990+151*j, x=C-Width(z)+114+row*164;
                float top=new[]{889,1025,1220,1150,1335,1428,1265,1185,1060,982,794}[j];
                float r=79+8*row;
                Vector3 At(float y)=>P(x,y,z);
                Vector3[] Ring(float radius,float h){
                    return Enumerable.Range(0,32).Select(k=>At(h)+radius*P(Cos(-PI*k/16),0,Sin(-PI*k/16))).ToArray();
                }
                var changes=new (float r,float y,Color c)[]{(r*1.64f,-64,deep),(r*1.37f,42,stone),(r*1.18f,159,shell),
                    (r,183,slate),(r,top-166,tide),(r*.96f,top-73,deep),(r*1.123f,top-44,copper),(r*1.16f,top-12,copper),
                    (r*1.16f,top,ochre),(r*.88f,top,cream),(r*.78f,top-87,black),(r*.73f,10,deep)};
                for(int i=1;i<changes.Length;i++){
                    var a=changes[i-1];var b=changes[i];Join(Ring(a.r,a.y),Ring(b.r,b.y),b.c);
                }
                foreach(float f in new[]{.35f,.66f,.83f}){
                    float h=f*top;
                    Drum(At(h),At(h+12),r+6,r+6,umber,32);
                }
                for(int k=0;k<5;k++){
                    Vector3 v=P(Cos(k*PI*.4f),0,Sin(k*PI*.4f));
                    Beam(At(142)+v*r,At(top-84)+v*(r*.975f),7,15,stone);
                }
                if(j>0){
                    float y=663-(j-6)*(j-6)*6;
                    Beam(At(y),P(C-Width(z-151)+114+(1-row)*164,y,z-151),60,40,slate);
                }
            }
            // The arched forehead closes the intake, with a slotted water gate below.
            for(int i=0;i<44;i++){
                float a=i*PI/44,b=(i+1)*PI/44;
                Vector3 m=Roof(3010,a),n=Roof(3010,b);
                float low=Spring(3010)-25;
                Vector3[] Wall(float dz)=>new[]{P(n.x,low,3010+dz),P(m.x,low,3010+dz),m+Z*dz,n+Z*dz};
                Join(Wall(-30),Wall(30),stone);
                Cap(Wall(30),bone,true);Cap(Wall(-30),slate,false);
            }
            for(int i=-6;i<=6;i++){
                float x=C+i*85;
                Box(x,64,2990,29,285,127,shell);
                Box(x,58,3013,83,99,30,tide);
                Box(x,7,3080,56,68,120,slate);
            }
            Box(C,200,3015,1172,53,123,slate);
            Box(C,229,3015,1175,9,128,copper);
            // Separated intakes feed a high weir over the north collecting pool.
            foreach(int j in sides){
                Beam(P(C+j*540,162,2970),P(C+j*507,167,2400),72,121,slate);
                for(int i=0;i<6;i++){
                    float z=2450+i*88;
                    Drum(P(C+j*518,0,z),P(C+j*518,159,z),56,25,stone,12);
                }
            }
            Flush("06  Flood head and eleven voices");
        }
        void Feet()
        {
            // Flared piers break into roots at water level, and divide again at the soffit.
            void RootPier(int side,float z,float x,float rad){
                int start=verts.Count;
                float theta=Acos(Clamp(x/Width(z),.05f,.97f));
                float a=side>0?theta:PI-theta;
                var centre=P(C+side*x,0,z);var cap=Roof(z,a,-21);
                float tall=cap.y;
                Vector3 At(float t)=>Vector3.Lerp(centre,cap,t)+X*(side*rad*.47f*Sin(t*PI));
                Vector3[] Ring(float t,float r){
                    return Enumerable.Range(0,40).Select(i=>{
                        float f=i*PI/20;
                        float k=rad*r*(1+.11f*Cos(5*f+.7f+2*t)+.035f*Sin(9*f));
                        return At(t)+P(k*Cos(f),0,-k*Sin(f)*1.11f);
                    }).ToArray();
                }
                var profile=new (float t,float r,Color c)[]{(-.12f,1.83f,deep),(.036f,1.64f,tide),(.07f,1.22f,pearl),(.11f,1.1f,bone),(.17f,.79f,shell),(.31f,.56f,cream),(.48f,.52f,shell),(.62f,.62f,shell),(.73f,.83f,bone),(.87f,1.27f,stone),(.94f,1.52f,bone),(1.02f,1.7f,shell)};
                for(int i=1;i<profile.Length;i++){
                    var p=profile[i-1];var q=profile[i];Join(Ring(p.t,p.r),Ring(q.t,q.r),q.c);
                }
                for(int j=0;j<5;j++){
                    float u=j*PI*.4f;
                    var d=P(Cos(u),0,Sin(u));
                    var e=centre+d*(rad*2.05f);
                    Drum(e-Y*14,At(.16f)+d*rad*.81f,rad*.38f,rad*.28f,pearl,10);
                    Drum(At(.16f)+d*rad*.81f,At(.48f)+d*rad*.31f,rad*.28f,rad*.17f,shell,10);
                }
                foreach(int dir in sides){
                    var p=Roof(z+dir*rad*2.36f,a,-39);
                    Drum(At(.55f),p,rad*.32f,rad*.68f,bone,12);
                    Drum(At(.69f),p+X*(side*105),rad*.38f,rad*.51f,stone,12);
                }
                Cap(Ring(1.02f,1.7f),bone,true);
                // Scribe the fork and its flutes against the curving underside of the vault.
                for(int j=start;j<verts.Count;j++){
                    var v=verts[j];
                    float t=Clamp((v.x-C)/Width(v.z),-1,1);
                    float ceiling=Spring(v.z)+Height(v.z)*Sqrt(1-t*t)-9;
                    v.y=Min(ceiling,v.y);
                    verts[j]=v;
                }
                var waist=At(.32f);
                Drum(waist,waist+Y*12,rad*.74f,rad*.74f,slate,24);
                Drum(waist+Y*12,waist+Y*15,rad*.71f,rad*.71f,copper,24);
            }
            RootPier(-1,-1860,597,62);RootPier(1,-1790,592,57);
            RootPier(-1,-685,714,79);RootPier(1,-587,689,96);
            RootPier(-1,670,955,80);RootPier(1,360,741,138);
            RootPier(-1,1197,651,101);RootPier(1,1130,825,89);
            RootPier(1,2220,680,143);
            Flush("07  Calcified bearing trees");
            // Apertures between ribs lead to side galleries and the crane rails.
            foreach(int s in sides){
                for(int k=0;k<2;k++){
                    float y=k==0?59:137;
                    for(int i=0;i<68;i++){
                        float z=-2100+i*71,u=z+71;
                        Vector3 At(float q)=>P(C+s*(Width(q)-96),y,q);
                        Beam(At(z),At(u),57,19,stone);
                        Beam(At(z)-Y*10-X*(s*26),At(u)-Y*10-X*(s*26),6,8,deep);
                        if(i%2==0)Beam(At(z),At(u)+X*s*42-Y*44,13,14,bone);
                    }
                }
            }
            Flush("08  Gallery corbels");
        }
        void Jaw()
        {
            // Dock gate leaves withdrawn into the two landing horns.
            foreach(int s in sides){
                float x=C+s*520;
                Box(x,92,-3200,211,267,286,slate);
                Box(x,164,-3230,217,96,276,bone);
                Box(x,216,-3230,225,15,293,copper);
                Box(x,240,-3150,123,44,110,shell);
                for(int i=0;i<5;i++){
                    float px=x+s*(i*31-101);
                    Box(px,84,-3357,22,202,41,stone);
                    Box(px,84,-3358,8.58f,149,46,deep);
                }
                // Inclined gate jacks, two tall triangular legs and a deep sheave.
                var head=P(C+s*420,512,-2480);
                foreach(int j in sides){
                    var foot=P(C+s*659,116,-2480+j*398);
                    var inset=(head-foot).normalized*.48f;
                    Beam(foot+inset,head-inset,81,64,copper);
                    Beam(foot+X*(s*52),head+X*(s*41),20,44,slate);
                    for(int i=1;i<9;i++){
                        var k=Vector3.Lerp(foot,head,i/9f);
                        Beam(k,k+X*s*61,16,16,ochre);
                    }
                }
                Box(head.x,511,-2480,132,62,161,deep);
                Beam(head+Y*33,head+Y*33-X*s*246,54.52f,35,copper);
                Beam(head+Y*37-X*s*238,head+Y*140,14,16,slate);
                Beam(head,head+Y*143.54f,48,42,stone);
                Beam(head+Y*141,head+Y*45+X*s*188,14,16,slate);
                Beam(head+Y*36,head+Y*36+X*s*208,52,31,copper);
                Box(head.x+s*179,503,-2480,75,99,58,slate);
                for(int i=-1;i<=1;i++)
                    Beam(head-X*s*(214+13*i)+Y*36,P(C+s*(206-13*i),218,-2480),3,3,black);
                Box(C+s*206,208,-2480,66,22,26,ochre);
                Drum(P(C+s*405,-40,-3250),P(C+s*405,143,-3250),57,57,deep,20);
                Drum(P(C+s*405,143,-3250),P(C+s*405,152,-3250),63,63,ochre,20);
            }
            Flush("09  Tow gate and paired derricks");
        }
        void Cargo()
        {
            // Hollow open-ended, ribbed reef units. The throat remains a passage for water.
            void Reef(Vector3 p,float r,float twist,bool hanging){
                Vector3 Pt(float a,float t,float k){
                    float b=a+twist;
                    float y=Sin(b),x=Cos(b);
                    float rho=k*(1-.32f*t*t)*(1+.078f*Cos(9*a+.7f*t)+.06f*Sin(3*a));
                    return p+r*P(rho*x+.135f*t,rho*y*.82f+.09f*Cos(PI*t),t*1.43f);
                }
                Vector3[] Ring(float t,float k)=>Enumerable.Range(0,54).Select(i=>Pt(i*PI/27,t,k)).ToArray();
                for(int j=0;j<16;j++){
                    float a=-1+j/8f,b=a+.125f;
                    Join(Ring(a,1),Ring(b,1),j%5==1?pearl:shell);
                    Join(Ring(b,.62f),Ring(a,.62f),slate);
                }
                foreach(int s in sides){
                    if(s>0)Join(Ring(1,1),Ring(1,.62f),cream);
                    else Join(Ring(-1,.62f),Ring(-1,1),cream);
                    float t=s*.601f;
                    Join(Ring(t-.04f,1.044f),Ring(t+.04f,1.044f),umber);
                    if(!hanging)continue;
                    var top=P(C,Roof(p.z+t*1.43f*r,1.57f).y-97,p.z+t*1.43f*r);
                    Beam(P(C-675,top.y-110,top.z),P(C+675,top.y-110,top.z),48,48,slate);
                    foreach(int dir in sides){
                        var end=top+X*(675*dir)-Y*110;
                        Beam(end,P(C+dir*(Width(top.z)-28),Spring(top.z)-12,top.z),52,61,copper);
                        Beam(end,P(C+dir*675,0,top.z),36,44,slate);
                        var clasp=Pt(dir<0?PI-twist:-twist,t,1.03f);
                        Beam(clasp,top+X*(clasp.x-C)-Y*110,4,4,deep);
                        Box(clasp.x,clasp.y,clasp.z,17,23,21,copper);
                    }
                }
            }
            Reef(P(C-55,156,-1485),117,.22f,true);
            Reef(P(C+102,121,-952),75,.53f,true);
            Reef(P(C,31,-2856),155,.21f,false);
            Flush("10  Two reef slings and outbound caisson");
        }
        void Paths(bool surveyOnly=false)
        {
            void Road(string name,float w,params Vector3[] ps){
                // Landings are level for the entire width of all joining decks.
                if(w>=9){
                    var list=new List<Vector3>();
                    for(int k=0;k<ps.Length;k++){
                        var here=ps[k];
                        bool node=here.z==160||here.z==-1720||here.z==-2040||here.z==2230||here.z==620||here.z==1010;
                        if(node&&k>0) list.Add(here+Vector3.ProjectOnPlane(ps[k-1]-here,Y).normalized*16);
                        list.Add(here);
                        if(node&&k+1<ps.Length)list.Add(here+Vector3.ProjectOnPlane(ps[k+1]-here,Y).normalized*16);
                    }
                    ps=list.ToArray();
                }
                routes.Add((name,ps));
                if(surveyOnly)return;
                for(int j=1;j<ps.Length;j++){
                    var p=ps[j-1];var q=ps[j];
                    Vector3 f=q-p;float len=f.magnitude;f.y=0;f.Normalize();
                    Vector3 right=Vector3.Cross(Y,f);
                    float d=w*.5f,h=Min(5,w*.127f);
                    Vector3[] End(Vector3 at)=>new[]{at-right*d-Y*h,at+right*d-Y*h,at+right*d,at-right*d};
                    var a=End(p-f*.065f);var b=End(q+f*.065f);
                    Join(a,b,stone,new[]{deep,slate,bone,slate});Cap(a,stone,false);Cap(b,stone,true);
                    foreach(int s in sides){
                        Vector3 edge=right*s*(d-.19f);
                        Beam(p+edge-Y*.055f,q+edge-Y*.055f,.34f,.14f,ochre);
                        Beam(p+edge-Y*h,q+edge-Y*h,.64f,h*.54f,copper);
                    }
                    if(w<8)continue;
                    int spans=CeilToInt(len/(w>15?206:92));
                    for(int k=0;k<spans;k++){
                        Vector3 t=Vector3.Lerp(p,q,(k+.5f)/spans);
                        if(t.y<3||t.y>320|| (name=="Crossing"&&Abs(t.x-C)<246))continue;
                        float rad=Min(t.y*.12f,w*.53f);
                        // Leave the entire flat pier head below the low edge of an inclined span.
                        float depth=h+rad*.8f*Abs(q.y-p.y)/Vector3.ProjectOnPlane(q-p,Y).magnitude;
                        Drum(P(t.x,-9,t.z),t-Y*depth,rad*1.6f,rad*.7f,slate,10);
                        var centre=t-Y*((depth+h)*.5f+.35f);
                        Beam(centre-right*(w*.5f+.5f),centre+right*(w*.5f+.5f),1.65f,depth-h+2,stone);
                    }
                    if(w>15){
                        foreach(int s in sides){
                            var offset=right*s*(d-1.45f);
                            Beam(p+offset-Y*7,q+offset-Y*7,3,9,slate);
                            int n=CeilToInt(len/39);
                            for(int k=0;k<n;k++){
                                Vector3 v=Vector3.Lerp(p,q,(float)k/n)+offset;
                                Vector3 m=Vector3.Lerp(p,q,(k+1f)/n)+offset;
                                Beam(v-Y*10,m-Y*25,2,2,copper);
                                Beam(v-Y*25,m-Y*25,2.6f,3,deep);
                                Beam(v-Y*25,m-Y*10,2,2,copper);
                            }
                        }
                    }
                }
            }
            Vector3 p0=P(207,11,160),south=P(207,213,-2040),east=P(899,213,-2040),
                north=P(244,168,2230),ne=P(899,168,2230),fork=P(207,92,-1720),p1=P(899,49,620);
            Road("Orchard sill",3.6f,P(87,.018f,44),P(87,1.45f,48.65f),P(87,1.45f,51),P(87,2,68));
            Road("Seed run",9,P(87,2,68),P(87,6,160),p0);
            Road("West lock",12,p0,P(207,13,-102),P(197,25,-424),P(165,25,-887),P(165,51,-1300),fork,south);
            Road("Towpath",11,south,P(196,111,-2310),P(202,35,-2770),P(202,25,-3110),P(202,25,-3345));
            Road("Crossing",18,south,P(445,280,-2040),P(615,280,-2040),east);
            Road("Harbour arm",12,east,P(895,83,-2450),P(879,37,-2910),P(875,25,-3345));
            Road("East lock",14,east,P(902,54,-1620),P(879,20,-960),P(840,20,-370),P(879,48,325),p1);
            Road("Spring arcade",13,p1,P(939,78,1140),P(934,101,1530),ne);
            Road("Intake",17,ne,north);
            Road("Gauge walk",14,north,P(185,92,1620),P(106,56,1190),P(91,27,650),p0);
            Road("Inside neck",13,p0,P(491,44,294),p1);
            Road("Head reach",12,north,P(280,150,2670),P(280,150,2892),P(774,150,2892),P(774,150,2680),ne);
            Vector3 top=P(455,932,1010);
            Road("Crown incline",22,fork,P(302,92,-1720),P(262,267,-1100),P(258,429,-519),P(285,619,90),P(350,789,605),top);
            Road("Upper works",23,top,P(461,993,1480),P(410,988,1920),P(407,928,2223),P(393,792,2650),P(466,707,2960));
            if(surveyOnly)return;
            // Anchor high flights to the vault perimeter, with an open truss over the launch channel.
            foreach(int s in sides){
                Beam(P(207,185,-2040+s*8),P(445,253,-2040+s*8),9,12,copper);
                Beam(P(445,253,-2040+s*8),P(615,253,-2040+s*8),9,12,copper);
                Beam(P(615,253,-2040+s*8),P(899,185,-2040+s*8),9,12,copper);
            }
            Flush("11  Walking network");
            // Suspension off independent portals on either side of the skylight.
            foreach(var r in routes.Where(k=>k.Item1=="Crown incline"||k.Item1=="Upper works")){
                var ps=r.Item2;
                for(int i=1;i<ps.Length;i++){
                    int n=CeilToInt((ps[i]-ps[i-1]).magnitude/204);
                    for(int j=0;j<n;j++){
                        var p=Vector3.Lerp(ps[i],ps[i-1],j/(float)n);
                        if(p.y<280)continue;
                        float a=Acos((p.x-C)/Width(p.z));var gap=Opening(p.z);
                        foreach(int s in sides){
                            Vector3 q;
                            if(a>gap.Item1&&a<gap.Item2){
                                q=Roof(p.z,s>0?gap.Item1-.02f:gap.Item2+.02f);
                            }else q=Roof(p.z,a-s*.043f);
                            Beam(p+X*s*9-Y*12,q,6,7,slate);
                        }
                    }
                }
            }
            Flush("12  Suspended railway stays");
            Color sea=H("31828A");
            Face(P(-46000,-.608f,-46000),P(-46000,-.608f,46000),P(46000,-.608f,46000),P(46000,-.608f,-46000),sea);
            Flush("13  Tidal datum",true);
        }

        static Material Mat(string name,float water)
        {
            string path=Dir+"/"+name+".mat";
            var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
            var shader=Shader.Find("Nightjar/Keelhouse Clay");
            if(!shader||ShaderUtil.ShaderHasError(shader))throw new Exception("Check clay material");
            if(!mat){mat=new Material(shader);AssetDatabase.CreateAsset(mat,path);}
            mat.SetFloat("_Water",water);
            EditorUtility.SetDirty(mat);return mat;
        }

        // Historic blockout generator. Never overwrite the working scene.
        static void Build()
        {
            if(File.Exists(SceneFile))throw new InvalidOperationException("Protecting the existing Keelhouse scene.");
            var source=SceneManager.GetActiveScene();
            if(source.path!=District.ScenePath || EditorApplication.isPlayingOrWillChangePlaymode || !GameObject.Find(District.RootName))
                throw new Exception("Run with Lockwater active in Edit mode.");
            var scene=SceneManager.GetSceneByPath(SceneFile);
            if(scene.IsValid()&&scene.isDirty)throw new Exception("The yard contains unsaved changes.");
            if(!scene.IsValid()&&File.Exists(SceneFile))scene=EditorSceneManager.OpenScene(SceneFile,OpenSceneMode.Additive);
            if(!scene.IsValid())scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
            var prior=scene.GetRootGameObjects();
            if(prior.Length>0&&(prior.Length!=1||prior[0].name!=Root))throw new Exception("Unexpected content in study.");
            Directory.CreateDirectory(Out);
            if(!AssetDatabase.IsValidFolder(Dir))AssetDatabase.CreateFolder("Assets/Nightjar","Keelhouse");
            SceneManager.SetActiveScene(scene);
            var draft=new GameObject(Root);
            var k=new Keelhouse{root=draft.transform};
            try{
                k.stoneMat=Mat("Chalk",0);k.waterMat=Mat("Inlet",1);
                k.SlipWalls();k.Carapace();k.Organ();k.Feet();k.Jaw();k.Cargo();k.Paths();
            } catch { Object.DestroyImmediate(draft);throw; }
            finally{SceneManager.SetActiveScene(source);}
            if(prior.Length==1)Object.DestroyImmediate(prior[0]);
            k.Sun();
            EditorSceneManager.MarkSceneDirty(scene);
            if(!EditorSceneManager.SaveScene(scene,SceneFile))throw new Exception("Yard save failed.");
            AssetDatabase.SaveAssets();
            Physics.SyncTransforms();
            Survey();
            k.Inspect();
            var sv=SceneView.lastActiveSceneView;
            if(sv!=null){sv.LookAt(P(530,350,-20),Quaternion.Euler(23,-32,0),3650,false,true);sv.Repaint();}
        }
        [MenuItem("Tools/Nightjar/Photograph Keelhouse")]
        static void Survey()
        {
            var cam=new GameObject("Yard camera",typeof(Camera)).GetComponent<Camera>();
            cam.gameObject.hideFlags=HideFlags.HideAndDontSave;
            cam.CopyFrom(GameObject.Find("Main Camera").GetComponent<Camera>());
            var prev=RenderTexture.active;
            const int W=1728,L=972;
            var rt=RenderTexture.GetTemporary(W,L,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
            var tex=new Texture2D(W,L,TextureFormat.RGB24,false);
            void Shot(string name,Vector3 eye,Vector3 at,float fov){
                cam.transform.position=eye;cam.transform.LookAt(at);cam.fieldOfView=fov;
                if(cam.orthographic)cam.transform.rotation=Quaternion.LookRotation(-Y,X);
                cam.targetTexture=rt;cam.aspect=16f/9;cam.farClipPlane=44000;
                cam.nearClipPlane=eye.y>1450?4f:.16f;
                cam.Render();RenderTexture.active=rt;tex.ReadPixels(new Rect(0,0,W,L),0,0);tex.Apply();
                File.WriteAllBytes(Out+"/"+name+".jpg",tex.EncodeToJPG(95));
            }
            try{
                Shot("01 Sea",P(5910,3030,-5690),P(535,287,-440),29);
                Shot("02 Organ",P(-5110,2480,4700),P(321,398,287),38);
                Shot("03 Gate",P(790,86,-4820),P(517,306,-1510),37);
                Shot("04 Basin",P(-4,66,-348),P(333,138,311),69);
                Shot("05 Orchard",P(87,1.72f,45),P(412,157,557),77);
                Shot("06 Slings",P(490,281.65f,-2032),P(490,151,-1440),63);
                Shot("07 Spring",P(600,47,101),P(1270,162,571),71);
                Shot("08 Flood",P(205,150,2165),P(-327,366,1570),74);
                Shot("09 Roof",P(451,994.65f,1480),P(-352,1010,1771),65);
                Shot("10 Town",P(0,1.61f,3),P(8,7,39),72);
                Shot("11 Spine",P(80,1980,-3840),P(500,311,310),60);
                Shot("12 Quay",P(9,1.64f,33),P(82,79,-256),76);
                Shot("14 Ridge",P(1031,1580,3001),P(-264,663,1310),74);
                Shot("15 Chamber",P(622,315,-1955),P(426,149,-1353),66);
                Shot("16 Scale",P(-261,269,-410),P(195,75,155),70);
                Shot("17 Release",P(869.9f,26.65f,-3100),P(456,99,-2705),73);
                Shot("18 Profile",P(-6940,1370,58),P(530,483,-177),34);
                Shot("19 Channel",P(530,76,-2260),P(506,165,-1179),73);
                Shot("20 Canopy",P(135,15,162),P(33,181,633),80);
                Shot("21 Watch",P(0,1.65f,13),P(163,101,324),78);
                Shot("22 Slip",P(40,21,-65),P(38,23,78),63);
                cam.orthographic=true;cam.orthographicSize=2020;
                Shot("13 Plan",P(530,7000,-165),P(530.01f,0,-165),42);
            }finally{
                RenderTexture.active=prev;cam.targetTexture=null;
                RenderTexture.ReleaseTemporary(rt);
                Object.DestroyImmediate(tex);Object.DestroyImmediate(cam.gameObject);
            }
        }
        void Sun(){
            const int width=2048, height=3072;
            const string path=Dir+"/Sun study.asset";
            var mask=AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            bool create=!mask;
            if(create)
                mask=new Texture2D(width,height,TextureFormat.R8,false,true)
                    { name="Sun study",filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp };
            var light=new Vector3(.46f,-1,.34f);
            var tilt=new Vector4(-light.x/light.y,-light.z/light.y,847,1536);
            var pixels=new byte[width*height];
            foreach(var group in new[]{root.gameObject})
            foreach(var f in group.GetComponentsInChildren<MeshFilter>())
            {
                if(!f.sharedMesh||!f.sharedMesh.isReadable||!f.TryGetComponent<MeshRenderer>(out var renderer)
                   ||renderer.shadowCastingMode==ShadowCastingMode.Off||!renderer.enabled) continue;
                var verts=f.sharedMesh.vertices;
                var triangles=f.sharedMesh.triangles;
                var m=f.transform.localToWorldMatrix;
                for(int i=0;i<verts.Length;i++)
                {
                    var p=m.MultiplyPoint3x4(verts[i]);
                    verts[i]=P((p.x+tilt.x*p.y)/3+tilt.z-.5f,(p.z+tilt.y*p.y)/3+tilt.w-.5f,p.y);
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
                        int h=RoundToInt((a.z+u*ab.z+v*ac.z)/6);
                        int k=y*width+x;
                        if(h>pixels[k])pixels[k]=(byte)Min(h,255);
                    }
                }
            }
            mask.SetPixelData(pixels,0);
            mask.Apply(false);
            if(create) AssetDatabase.CreateAsset(mask,path);
            else EditorUtility.SetDirty(mask);

            foreach(var m in new[]{stoneMat,waterMat}){
                m.SetTexture("_SunHeights",mask);m.SetVector("_Projection",tilt);EditorUtility.SetDirty(m);
            }
        }
        static string Walk(Vector3[] path)
        {
            var g=new GameObject("Deck test"){hideFlags=HideFlags.HideAndDontSave};
            g.transform.position=path[0]+Y*.045f;
            var cc=g.AddComponent<CharacterController>();
            cc.radius=.33f;cc.height=1.85f;cc.center=Y*.925f;
            cc.stepOffset=.28f;cc.skinWidth=.025f;cc.minMoveDistance=0;cc.slopeLimit=40;
            Physics.SyncTransforms();
            try{
                for(int k=1;k<path.Length;k++){
                    int count=CeilToInt(Vector3.Distance(path[k-1],path[k])/.17f);
                    for(int j=1;j<=count;j++){
                        var target=Vector3.Lerp(path[k-1],path[k],(float)j/count);
                        var d=target-g.transform.position;d.y=0;
                        cc.Move(Vector3.ClampMagnitude(d,.21f));cc.Move(-Y*.118f);
                        if(Vector3.Distance(target,g.transform.position)>.235f)return "stopped at "+target;
                    }
                }
                return "pass";
            }finally{Object.DestroyImmediate(g);}
        }
        void Inspect()
        {
            var fs=root.GetComponentsInChildren<MeshFilter>();
            Bounds b=new Bounds(P(C,0,0),Vector3.zero);
            foreach(var m in fs)if(m.GetComponent<MeshCollider>())b.Encapsulate(m.sharedMesh.bounds);
            var report=new List<string>{$"Solid extents {b.min} to {b.max}, size {b.size}",
                $"{fs.Length} batches, {fs.Sum(f=>f.sharedMesh.triangles.Length/3)} triangles. Gravity {Physics.gravity}"};
            float dist=0;int fail=0;
            foreach(var r in routes){
                var ps=r.Item2;int errors=0;float len=0;string first="";
                for(int i=1;i<ps.Length;i++){
                    var a=ps[i-1];var d=ps[i]-a;len+=d.magnitude;
                    int n=CeilToInt(d.magnitude/.45f);
                    for(int j=0;j<=n;j++){
                        Vector3 p=a+d*((float)j/n);
                        var h=Physics.OverlapCapsule(p+Y*.59f,p+Y*1.66f,.34f);
                        if(!Physics.Raycast(p+Y*.28f,-Y,out var floor,.45f)||floor.normal.y<.87f||h.Length>0){
                            if(errors++==0)first=$" at {p} hits "+string.Join(",",h.Select(v=>v.name))+" floor "+floor.collider?.name;
                        }
                    }
                }
                string fwd=Walk(ps),back=Walk(ps.Reverse().ToArray());
                report.Add($"{r.Item1}  {len:F0} m  {errors} issues{first}   walk {fwd}, return {back}");
                dist+=len;if(errors>0||fwd!="pass"||back!="pass")fail++;
            }
            report.Add($"{routes.Count-fail}/{routes.Count} clear routes. Total {dist:F0} m");
            var obstructions=new HashSet<string>();
            // Test one continuous box down to the open sea. The cargo layer is the load itself.
            for(int z=-1720;z>=-3600;z-=4){
                foreach(var hit in Physics.OverlapBox(P(C,92,z),P(187,92,2.05f))){
                    if(hit.name.StartsWith("10  Two reef"))continue;
                    if(obstructions.Count==0)report.Add($"Channel first contact {hit.name} at Z={z}");
                    obstructions.Add(hit.name);
                }
            }
            report.Add("374 m by 184 m tow channel, Z -1720 to -3600, excluding cargo. Obstructions "+obstructions.Count);
            File.WriteAllLines(Out+"/Checks.txt",report);
            Debug.Log(report.Last());
        }

        // Compose only on-disk scene records. Never open duplicate VRChat descriptors or save the active editor scene.
        [MenuItem("Tools/Nightjar/Create Keelhouse walkthrough")]
        static void Assemble()
        {
            const string path="Assets/Scenes/Keelhouse Walkthrough.unity";
            if(File.Exists(path))throw new Exception("Walkthrough already exists. Preserve it before creating another.");
            var study=SceneManager.GetSceneByPath(SceneFile);
            if(!study.IsValid()||study.isDirty)throw new Exception("Load the saved Keelhouse layer first.");
            string town=File.ReadAllText(District.ScenePath).Replace("\r\n","\n"),yard=File.ReadAllText(SceneFile).Replace("\r\n","\n");
            const string section="--- !u!1660057539 &9223372036854775807";
            int start=yard.IndexOf("--- !u!1 &",StringComparison.Ordinal);
            int end=yard.LastIndexOf(section,StringComparison.Ordinal);
            int at=town.LastIndexOf(section,StringComparison.Ordinal);
            if(start<0||end<=start||at<0||!town.Contains("m_Name: Nightjar - Lockwater")||town.Contains(Root))throw new Exception("Unexpected scene layout.");
            string geometry=yard.Substring(start,end-start);
            var ids=new System.Text.RegularExpressions.Regex(@"(?m)^--- !u!\d+ &(-?\d+)");
            var used=new HashSet<string>(ids.Matches(town).Cast<System.Text.RegularExpressions.Match>().Select(m=>m.Groups[1].Value));
            foreach(System.Text.RegularExpressions.Match m in ids.Matches(geometry))
                if(!used.Add(m.Groups[1].Value))throw new Exception("File ID collision. Keep the scenes additive.");
            var additions=yard.Substring(end).Split('\n').Where(l=>l.StartsWith("  - {fileID: ")).ToArray();
            if(additions.Length!=1||!geometry.Contains("m_Name: "+Root)||town.Split(new[]{"far clip plane: 850\n"},StringSplitOptions.None).Length!=2)
                throw new Exception("Check source, study and camera.");
            string combined=town.Insert(at,geometry).TrimEnd()+"\n"+additions[0].TrimEnd()+"\n";
            combined=combined.Replace("far clip plane: 850\n","far clip plane: 18000\n");
            using(var stream=File.Open(path,FileMode.CreateNew,FileAccess.Write))
            using(var writer=new StreamWriter(stream))writer.Write(combined);
            AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
            var deps=AssetDatabase.GetDependencies(path,false);
            var keep=AssetDatabase.GetDependencies(District.ScenePath,false).Where(d=>d!=District.ScenePath);
            var shapes=study.GetRootGameObjects().Single().GetComponentsInChildren<MeshFilter>();
            if(!AssetDatabase.LoadAssetAtPath<SceneAsset>(path)||keep.Except(deps).Any()||shapes.Length!=13||
                shapes.Any(m=>!deps.Contains(AssetDatabase.GetAssetPath(m.sharedMesh))))throw new Exception("Check dependencies.");
            File.WriteAllText(Out+"/Walkthrough.txt",$"Imported {path} with all town dependencies and {shapes.Length} structural meshes. Far clip 18000 m.");
        }
    }
}
