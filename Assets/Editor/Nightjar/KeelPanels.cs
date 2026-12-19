using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using UnityEngine;
using UnityEngine.Rendering;

namespace Nightjar
{
    // Split partially overlapping panels at their common boundary. Recipes
    // address original face numbers, including on the independently reduced LOD.
    internal sealed class KeelPanels
    {
        readonly Dictionary<string, Dictionary<int, Vector2[]>> patches = new Dictionary<string, Dictionary<int, Vector2[]>>();
        internal int fitted, extra, added;
        internal KeelPanels(HashSet<(int,int)> sizes)
        {
            const string path="Tools/SurfaceReview/Panels.indices.gz";
            using(var file=File.OpenRead(path))
            using(var zip=new GZipStream(file,CompressionMode.Decompress))
            using(var reader=new BinaryReader(zip))
            {
                if(reader.ReadUInt32()!=0x31504a4e)throw new InvalidDataException(path);
                int count=reader.ReadInt32();
                if(count<1||count>100000)throw new InvalidDataException(path);
                for(int i=0;i<count;i++)
                {
                    int n=reader.ReadInt32(),m=reader.ReadInt32(),k=reader.ReadInt32();
                    if(n<3||m<6||m%3!=0||k<1||k>=m/3||k>1000000)throw new InvalidDataException(path);
                    string key=Convert.ToBase64String(reader.ReadBytes(32));
                    var patch=new Dictionary<int,Vector2[]>(k);
                    for(int j=0;j<k;j++)
                    {
                        int face=reader.ReadInt32(),length=reader.ReadByte();
                        if(face<0||face>=m/3||length<3||length>12||length%3!=0)throw new InvalidDataException(path);
                        var corners=new Vector2[length];
                        for(int v=0;v<length;v++)
                        {
                            var w=new Vector2(reader.ReadSingle(),reader.ReadSingle());
                            if(!(w.x>=-1e-6f&&w.y>=-1e-6f&&w.x+w.y<=1.000001f))throw new InvalidDataException(path);
                            corners[v]=w;
                        }
                        patch.Add(face,corners);
                    }
                    sizes.Add((n,m));patches.Add(key,patch);
                }
                if(zip.ReadByte()!=-1)throw new InvalidDataException(path);
            }
        }

        readonly struct Vertex
        {
            public readonly int a,b,c;
            public readonly Vector2 w;
            public Vertex(int a,int b,int c,Vector2 w){this.a=a;this.b=b;this.c=c;this.w=w;}
            // Do the subtraction in double precision to match the offline validator.
            public float At(float x,float y,float z)=>(float)(x+((double)y-x)*w.x+((double)z-x)*w.y);
            public Vector3 Position(Vector3[] p)=>new Vector3(At(p[a].x,p[b].x,p[c].x),At(p[a].y,p[b].y,p[c].y),At(p[a].z,p[b].z,p[c].z));
        }

        internal int[] Fit(string key,Mesh mesh,ref Vector3[] positions,int[] raw,int[] skip,out Mesh built)
        {
            built=null;
            if(!patches.TryGetValue(key,out var edits))return null;
            var attrs=mesh.GetVertexAttributes();
            foreach(var a in attrs)
                if(a.format!=VertexAttributeFormat.Float32 && !(a.format==VertexAttributeFormat.UNorm8&&a.dimension==4))return null;
            if(mesh.HasVertexAttribute(VertexAttribute.BlendIndices)||mesh.HasVertexAttribute(VertexAttribute.BlendWeight))return null;
            int n=positions.Length;
            var append=new List<Vertex>();
            var index=new List<int>(raw.Length);
            var reuse=new Dictionary<Vector2,int>(10);
            int first=0, next=0;
            for(int i=0;i<raw.Length;i+=3)
            {
                if(next<skip.Length&&skip[next]==i/3){next++;continue;}
                if(!edits.TryGetValue(i/3,out var patch))
                {
                    index.Add(raw[i]);index.Add(raw[i+1]);index.Add(raw[i+2]);
                    continue;
                }
                first++;
                reuse.Clear();
                reuse.Add(Vector2.zero,raw[i]);reuse.Add(Vector2.right,raw[i+1]);reuse.Add(Vector2.up,raw[i+2]);
                foreach(var w in patch)
                {
                    if(!reuse.TryGetValue(w,out int v))
                    {
                        v=n+append.Count;
                        append.Add(new Vertex(raw[i],raw[i+1],raw[i+2],w));
                        reuse.Add(w,v);
                    }
                    index.Add(v);
                }
            }
            if(first!=edits.Count||next!=skip.Length)throw new InvalidDataException("Overlapping face recipes");
            int total=n+append.Count;
            if(mesh.indexFormat==IndexFormat.UInt16&&total>=65535)return null;
            Array.Resize(ref positions,total);
            for(int i=0;i<append.Count;i++)positions[n+i]=append[i].Position(positions);
            // Keep stream layout, per-corner shading, UV seams and vertex material selectors.
            var result=new Mesh{name=mesh.name,indexFormat=mesh.indexFormat};
            try
            {
                result.SetVertexBufferParams(total,attrs);
                using(var data=Mesh.AcquireReadOnlyMeshData(mesh))
                for(int s=0;s<mesh.vertexBufferCount;s++)
                {
                    int stride=mesh.GetVertexBufferStride(s);
                    if(result.GetVertexBufferStride(s)!=stride||stride%4!=0)throw new InvalidDataException(mesh.name);
                    var bytes=new byte[stride*total];
                    Unity.Collections.NativeArray<byte>.Copy(data[0].GetVertexData<byte>(s),bytes,n*stride);
                    var floats=new float[bytes.Length/4];
                    Buffer.BlockCopy(bytes,0,floats,0,n*stride);
                    int width=stride/4;
                    for(int i=0;i<append.Count;i++)
                    {
                        var v=append[i];
                        for(int j=0;j<width;j++)
                            floats[(n+i)*width+j]=v.At(floats[v.a*width+j],floats[v.b*width+j],floats[v.c*width+j]);
                    }
                    Buffer.BlockCopy(floats,n*stride,bytes,n*stride,append.Count*stride);
                    foreach(var attr in attrs)
                    {
                        if(attr.stream!=s||attr.format!=VertexAttributeFormat.UNorm8)continue;
                        int offset=mesh.GetVertexAttributeOffset(attr.attribute);
                        for(int i=0;i<append.Count;i++)
                        {
                            var v=append[i];
                            for(int j=offset;j<offset+4;j++)
                                bytes[(n+i)*stride+j]=(byte)Mathf.Clamp(Mathf.RoundToInt(v.At(bytes[v.a*stride+j],bytes[v.b*stride+j],bytes[v.c*stride+j])),0,255);
                        }
                    }
                    result.SetVertexBufferData(bytes,0,0,bytes.Length,s);
                }
                result.bounds=mesh.bounds;
                built=result;
                fitted+=first;extra+=(index.Count-raw.Length)/3+skip.Length;added+=append.Count;
                return index.ToArray();
            }
            catch{UnityEngine.Object.DestroyImmediate(result);throw;}
        }
    }
}
