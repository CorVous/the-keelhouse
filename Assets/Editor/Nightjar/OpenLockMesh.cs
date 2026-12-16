using System;
using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
using Object = UnityEngine.Object;

namespace Nightjar
{
    internal sealed partial class District
    {
        internal static void OpenRim(Transform parent)
        {
            var rim=new District(parent);
            rim.Keel(true);
            foreach(Transform part in parent)
            {
                part.name="Through - "+part.name;
                Pack(part);
            }
        }
    }

    // Dimensions in metres. Paths and the collider checks share centre lines.
    // The structure remains stationary. All height changes are in the walkable mesh.
    internal sealed partial class OpenLock
    {
        internal const string Root="Nightjar - Open Lock";
        const string Store="Assets/Nightjar/Open Lock";
        const string Output="Library/NightjarReview/Open Lock";
        const string StagingKey="Nightjar.OpenLock.Staged";
        readonly Transform root;
        readonly Material mat;
        readonly Action<string,Vector3[]> survey;
        static readonly Vector3 up=Vector3.up;
        static readonly Color chalk=Hue("EADCBF"), ash=Hue("B5AB9A"), lime=Hue("F3EADB"), 
            steel=Hue("344753"), basalt=Hue("56606A"), shadow=Hue("182F38"), verd=Hue("458781"),
            teal=Hue("7DB0A1"), brass=Hue("BC7142"), safety=Hue("F89A3D"), deep=Hue("1B4853"),
            brine=Hue("C0746B"), fresh=Hue("377575");
        static Color Hue(string html)
        {
            ColorUtility.TryParseHtmlString("#"+html,out var c);
            return c;
        }
        static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
        OpenLock(Transform parent,Material material,Action<string,Vector3[]> callback=null)
        {
            root=parent; mat=material; survey=callback;
        }

        // Each strip shares normals along its length. A new strip makes a hard chine.
        sealed class Hull
        {
            readonly List<Vector3> vertices=new List<Vector3>();
            readonly List<int> faces=new List<int>();
            readonly List<Color32> colours=new List<Color32>();
            void Add(Vector3 p,Color c)
            {
                vertices.Add(p); colours.Add(c);
            }
            void Triangle(int i,int j,int k)
            {
                if(Vector3.Cross(vertices[j]-vertices[i],vertices[k]-vertices[i]).sqrMagnitude<1e-11f) return;
                faces.Add(i); faces.Add(j); faces.Add(k);
            }
            public void Skin(Vector3[] a,Vector3[] b,Color c,Color d,bool flip=false)
            {
                for(int j=0;j<a.Length;j++)
                {
                    Add(a[j],c); Add(b[j],d);
                    if(j==0)continue;
                    int n=vertices.Count-4;
                    if(!flip){Triangle(n,n+1,n+2);Triangle(n+2,n+1,n+3);}
                    else {Triangle(n,n+2,n+1);Triangle(n+2,n+3,n+1);}
                }
            }
            public void Cap(Vector3[] points,Vector3 centre,Color c,Vector3 normal)
            {
                int start=vertices.Count;
                Add(centre,c);
                foreach(var p in points)Add(p,c);
                for(int j=1;j<=points.Length;j++)
                {
                    int b=start+j, a=start+j%points.Length+1;
                    if(Vector3.Dot(Vector3.Cross(vertices[b]-centre,vertices[a]-centre),normal)>0)
                        Triangle(start,b,a);
                    else Triangle(start,a,b);
                }
            }
            public void StoreMesh(Transform root,Material material,string name,bool solid=true)
            {
                if(vertices.Count==0) return;
                var path=Store+"/"+name+".asset";
                var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);
                bool isNew=!mesh;
                if(isNew)mesh=new Mesh{name=name};
                else mesh.Clear();
                mesh.indexFormat=vertices.Count>65000?IndexFormat.UInt32:IndexFormat.UInt16;
                mesh.SetVertices(vertices);
                mesh.SetColors(colours);
                mesh.SetTriangles(faces,0);
                mesh.RecalculateNormals();
                mesh.RecalculateBounds();
                if(isNew)AssetDatabase.CreateAsset(mesh,path);
                else EditorUtility.SetDirty(mesh);
                var g=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer));
                g.transform.SetParent(root,false);
                g.GetComponent<MeshFilter>().sharedMesh=mesh;
                var r=g.GetComponent<MeshRenderer>();
                r.sharedMaterial=material;
                r.lightProbeUsage=LightProbeUsage.Off;
                r.reflectionProbeUsage=ReflectionProbeUsage.Off;
                if(solid)g.AddComponent<MeshCollider>().sharedMesh=mesh;
                else r.shadowCastingMode=ShadowCastingMode.Off;
            }
        }

        // Chordal Catmull-Rom in plan, graded separately by distance. Flat
        // throats leave room for a second way to join without a lip.
        static Vector3[] Plan(params Vector3[] controls)
        {
            var result=new List<Vector3>();
            for(int i=0;i<controls.Length-1;i++)
            {
                Vector3 b=controls[i],c=controls[i+1];
                Vector3 a=i==0?2*b-c:controls[i-1];
                Vector3 d=i+2==controls.Length?2*c-b:controls[i+2];
                float len=(b-c).magnitude;
                Vector3 m=(c-a).normalized*len,n=(d-b).normalized*len;
                int steps=Max(4,CeilToInt(len/7));
                for(int j=0;j<steps;j++)
                {
                    float v=(float)j/steps;
                    result.Add(Vector3.Lerp(b,c,v*v*(3-2*v))+v*(1-v)*(m*(1-v)-n*v));
                }
            }
            result.Add(controls[controls.Length-1]);
            return result.ToArray();
        }

        delegate float Shape(float t);
        static float Bell(float t,float centre,float radius)
        {
            float s=Clamp01(1-Abs(t-centre)/radius);
            return s*s*(3-2*s);
        }
        static float Arc(float t,float from,float to)
        {
            float u=2*(t-from)/(to-from)-1;
            return Sqrt(Max(0,1-u*u));
        }
        static Vector3[] Curve(int count,Func<int,Vector3> p)
        {
            var a=new Vector3[count];
            for(int i=0;i<count;i++)a[i]=p(i);
            return a;
        }

        // A complete closed shell, including soffit, splayed foundation and end faces.
        // For a span, the arch removes mass from the underside all the way through.
        void Reach(string name,Vector3[] p,float half,Color wall,Color top,
                   Shape arch=null,Shape width=null,float flare=.16f,bool gate=false)
        {
            int n=p.Length;
            float[] distance=new float[n];
            for(int j=1;j<n;j++)
            {
                Vector3 v=p[j]-p[j-1];v.y=0;
                distance[j]=distance[j-1]+v.magnitude;
            }
            float length=distance[n-1], start=p[0].y,end=p[n-1].y;
            // Include the apron plus a full sampling interval on level ground.
            float enter=gate?7:47, leave=gate?26:47;
            float[] t=new float[n],w=new float[n],height=new float[n];
            var side=new Vector3[n];
            for(int j=0;j<n;j++)
            {
                t[j]=distance[j]/length;
                float q=Clamp01((distance[j]-enter)/(length-enter-leave));
                p[j].y=Lerp(start,end,q);
                w[j]=width!=null?width(t[j]):half;
                if(gate) w[j]=Lerp(2.95f,w[j],SmoothStep(0,1,InverseLerp(4,63,distance[j])));
                float ceiling=arch==null?0:arch(t[j]);
                height[j]=Max(2.8f,(p[j].y+13)*(1-ceiling)+Min(p[j].y+13,half*.82f)*ceiling);
                Vector3 tangent=p[Min(n-1,j+1)]-p[Max(0,j-1)];
                side[j]=Vector3.Cross(up,tangent).normalized;
            }
            if(survey!=null){survey(name,p);return;}
            var g=new Hull();
            Vector3[] Edge(Func<int,float> x,Func<int,float> y)=>Curve(n,j=>p[j]+x(j)*side[j]+y(j)*up);
            float Zero(int j)=>0;
            var left=new List<Vector3>();var right=new List<Vector3>();
            Vector3[] last=null;
            void Band(Vector3[] points,Color c,Color? d=null)
            {
                if(last!=null)g.Skin(last,points,c,d??c,true);
                left.Add(points[0]); right.Add(points[n-1]);
                last=points;
            }
            float Splay(int j)=>Min(w[j]*1.45f,height[j]*flare);
            float Base(int j)=>w[j]+Splay(j);
            float Drop(int j)=>Min(height[j]*.22f,Min(5,w[j]*.4f));
            float Lip(int j)=>Min(.55f,w[j]*.064f);
            // Clockwise around a section, starting beneath the left eave.
            Band(Edge(j=>-w[j]+Lip(j),j=>-Drop(j)),wall);
            Band(Edge(j=>-w[j],j=>-.67f*Drop(j)),steel);
            Band(Edge(j=>-w[j],Zero),top);
            Band(Edge(j=>-w[j]+Lip(j),Zero),brass);
            Band(Edge(j=>-w[j]*.90f,Zero),ash);
            Band(Edge(j=>-w[j]*.87f,Zero),top);
            Band(Edge(j=>-.66f,Zero),top);
            Band(Edge(j=>-.31f,Zero),safety);
            Band(Edge(j=>.31f,Zero),steel);
            Band(Edge(j=>.66f,Zero),safety);
            Band(Edge(j=>w[j]*.87f,Zero),top);
            Band(Edge(j=>w[j]*.90f,Zero),lime);
            Band(Edge(j=>w[j]-Lip(j),Zero),ash);
            Band(Edge(j=>w[j],Zero),brass);
            Band(Edge(j=>w[j],j=>-.67f*Drop(j)),top);
            Band(Edge(j=>w[j]-Lip(j),j=>-Drop(j)),steel);
            void Wall(int k,bool reverse)
            {
                var layers=new[]{.035f,.12f,.47f,.78f,.91f,.935f,1f};
                var colors=new[]{wall*.58f,wall*.86f,wall,wall*.95f,wall*.83f,verd,steel};
                for(int r=0;r<layers.Length;r++)
                {
                    int idx=reverse?layers.Length-1-r:r;
                    float u=reverse?(idx==0?0:layers[idx-1]):layers[idx];
                    Band(Edge(j=>k*(w[j]-Lip(j)+u*u*u*(Splay(j)+Lip(j))),j=>-Lerp(Drop(j),height[j],u)),colors[idx]);
                }
            }
            Wall(1,false);
            Band(Edge(j=>-Base(j),j=>-height[j]),shadow);
            Wall(-1,true);
            g.Cap(left.ToArray(),p[0]-up*height[0]*.46f,wall,p[0]-p[1]);
            g.Cap(right.ToArray(),p[n-1]-up*height[n-1]*.46f,wall,p[n-1]-p[n-2]);
            // A waist-high upstand gives a human measure on the long spans.
            // Ease it out before junctions so the full width of each turn is free.
            foreach(int k in new[]{-1,1})
            {
                float H(int j)=>1.08f*SmoothStep(0,1,InverseLerp(gate?5:enter,gate?10:enter+6,distance[j]))
                    *(k==1&&name=="12  High aqueduct"?Opening(p[j].x):1)
                    *SmoothStep(0,1,InverseLerp(leave,leave+6,length-distance[j]));
                var a=Edge(j=>k*(w[j]-.2f),Zero);
                var b=Edge(j=>k*(w[j]-.2f),H);
                var c=Edge(j=>k*(w[j]-.46f),H);
                var d=Edge(j=>k*(w[j]-.46f),Zero);
                g.Skin(a,b,steel,steel,k<0);
                g.Skin(b,c,safety,safety,k<0);
                g.Skin(c,d,wall,ash,k<0);
            }
            g.StoreMesh(root,mat,name);
        }
    }
}
