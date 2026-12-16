using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Nightjar
{
    internal sealed partial class District
    {
        // Each bed has a cast grown around its path. Its edge lifts on the side
        // where the farmers bring stock onto the raft. The lining is modeled too.
        void Shell(float x,float z,int bed)
        {
            const int ribs=48, rows=40;
            const int stride=ribs+1, skin=stride*(rows+1);
            var points=new Vector3[2*skin];
            var uv=new Vector2[points.Length];
            var outside=new List<int>();
            var inside=new List<int>();
            var lip=new List<int>();
            void Quad(List<int> group,int a,int b,int c,int d)
            {
                group.Add(a); group.Add(b); group.Add(c);
                group.Add(c); group.Add(d); group.Add(a);
            }
            float doorway=bed==1 || bed==4 ? -2 : 0;
            float height=6.42f+bed%3*.86f;
            for(int j=0;j<=rows;j++)
            {
                float v=(float)j/rows;
                float along=(v-.5f)*10.6f;
                float cut=1-SmoothStep(0,1,InverseLerp(1.98f,3.22f,Abs(along-doorway)));
                float right=bed<=1 ? 1.04f*cut : 0;
                float left=(bed==2 || bed==4) ? 1.04f*cut : 0;
                for(int i=0;i<=ribs;i++)
                {
                    float u=(float)i/ribs;
                    float t=Lerp(right,PI-left,u);
                    float flute=Pow(.5f+.5f*Cos(24*t+v*2.3f+bed),2);
                    float wave=1+.043f*flute+.016f*Sin(11*PI*v+2*t);
                    float arch=Sin(t);
                    float fan=.95f+.095f*Sin(v*PI)+.034f*Sin(t*4+bed+v);
                    int k=j*stride+i;
                    for(int side=0;side<=1;side++)
                    {
                        float radius=wave*fan-.061f*side;
                        int p=k+side*skin;
                        points[p]=new Vector3(6.22f*radius*Cos(t)+.52f*Sin(PI*v)*arch,
                            arch*height*radius*(.9f+v*.15f)-.89f,along+.36f*flute*arch);
                        uv[p]=new Vector2(u,v);
                    }
                    if(i<ribs && j<rows)
                    {
                        Quad(j==1 || j==rows-2 ? lip : outside,k,k+1,k+stride+1,k+stride);
                        int n=k+skin;
                        Quad(inside,n,n+stride,n+stride+1,n+1);
                    }
                    if(i<ribs && j==0) Quad(lip,k+1,k,k+skin,k+skin+1);
                    if(i<ribs && j==rows) Quad(lip,k,k+1,k+skin+1,k+skin);
                    if(i==0 && j<rows) Quad(lip,k,k+stride,k+stride+skin,k+skin);
                    if(i==ribs && j<rows) Quad(lip,k+stride,k,k+skin,k+stride+skin);
                }
            }
            string path=Folder+"/Shell "+(bed+1)+".asset";
            Mesh mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);
            bool first=mesh==null;
            if(first) mesh=new Mesh {name="Growing shell "+(bed+1)};
            else mesh.Clear();
            mesh.vertices=points;
            mesh.uv=uv;
            mesh.subMeshCount=3;
            mesh.SetTriangles(outside,0);
            mesh.SetTriangles(inside,1);
            mesh.SetTriangles(lip,2);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            if(first) AssetDatabase.CreateAsset(mesh,path);
            else EditorUtility.SetDirty(mesh);
            var shell=new GameObject("Mature shell "+(bed+1),typeof(MeshRenderer),typeof(MeshFilter),typeof(MeshCollider));
            shell.transform.SetParent(area,false);
            shell.transform.position=new Vector3(x,0,z);
            shell.GetComponent<MeshFilter>().sharedMesh=mesh;
            shell.GetComponent<MeshRenderer>().sharedMaterials=new[]{pearl,bed%2==0?glass:lime,tile};
            shell.GetComponent<MeshCollider>().sharedMesh=mesh;
            GameObjectUtility.SetStaticEditorFlags(shell,StaticEditorFlags.BatchingStatic);
        }
    }
}
