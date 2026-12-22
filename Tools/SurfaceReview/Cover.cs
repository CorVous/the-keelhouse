using System.Numerics;
using System.Runtime.InteropServices;
using System.IO.Compression;
using System.Security.Cryptography;

namespace SurfaceReview;

static class Cover
{
    readonly record struct P(double X,double Y)
    {
        public static P operator -(P a,P b)=>new(a.X-b.X,a.Y-b.Y);
        public static P operator +(P a,P b)=>new(a.X+b.X,a.Y+b.Y);
        public static P operator *(P a,double k)=>new(a.X*k,a.Y*k);
        public double Cross(P b)=>X*b.Y-Y*b.X;
    }

    // The cut is evaluated in double precision on axes of the source triangle.
    // Keep all residual polygons: duplicate coverage is never counted twice.
    static bool Covered(Triangle a,List<Triangle> larger,List<Vector2>? remainder=null)
    {
        var n=Vector3.Abs(Vector3.Cross(a.B-a.A,a.C-a.A));
        int axis=n.X>n.Y?(n.X>n.Z?0:2):(n.Y>n.Z?1:2);
        int x=(axis+1)%3,y=(axis+2)%3;
        P Local(Vector3 p)=>new((double)p[x]-a.A[x],(double)p[y]-a.A[y]);
        var corners=new P[]{default,Local(a.B),Local(a.C)};
        double size=corners[1].Cross(corners[2]);
        if(Math.Abs(size)<1e-10)return false;
        var sign=Math.Sign(size);
        var pieces=new List<List<P>>{new(corners)};
        foreach(var b in larger)
        {
            var result=new List<List<P>>();
            var edges=new P[]{Local(b.A),Local(b.B),Local(b.C)};
            foreach(var polygon in pieces)
            {
                var v=polygon;
                for(int j=0;j<3&&v.Count>=3;j++)
                {
                    var p=edges[j];
                    var side=edges[(j+1)%3]-p;
                    var inside=new List<P>(v.Count+1);
                    var outside=new List<P>(v.Count+1);
                    var last=v[^1];var prior=sign*side.Cross(last-p);
                    foreach(var q in v)
                    {
                        var now=sign*side.Cross(q-p);
                        if(prior<0&&now>0||prior>0&&now<0)
                        {
                            var point=last+(q-last)*(prior/(prior-now));
                            inside.Add(point);outside.Add(point);
                        }
                        if(now>=0)inside.Add(q);
                        if(now<=0)outside.Add(q);
                        last=q;prior=now;
                    }
                    if(outside.Count>=3)result.Add(outside);
                    v=inside;
                }
            }
            if(result.Count>64)return false;
            if(result.Count==0)return true;
            pieces=result;
        }
        double left=0;
        foreach(var p in pieces)
        {
            for(int k=2;k<p.Count;k++)
            {
                double piece=(p[k-1]-p[0]).Cross(p[k]-p[0]);
                left+=Math.Abs(piece);
                if(remainder==null||Math.Abs(piece)<1e-12)continue;
                if(piece*sign<0)throw new Exception("Inverted remainder");
                foreach(var q in new[]{p[0],p[k-1],p[k]})
                    remainder.Add(new((float)(q.Cross(corners[2])/size),(float)(corners[1].Cross(q)/size)));
            }
        }
        return left<=Math.Min(Math.Abs(size)*1e-10,1e-11);
    }

    static int[] Mask(Triangle[] faces,List<(int a,int b)> contacts,Dictionary<int,Vector2[]>? cut=null)
    {
        var byId=new Dictionary<int,List<int>>();
        void Add(int a,int b)
        {
            if(!byId.TryGetValue(a,out var adjacent))byId[a]=adjacent=new();
            adjacent.Add(b);
        }
        foreach(var (a,b) in contacts)
        {
            if(!Overlap.Test(faces[a],faces[b],1e-7,1e-5,out var h)||h.Opposite)continue;
            Add(a,b);Add(b,a);
        }
        float Area(int i)
        {
            var t=faces[i];
            return Vector3.Cross(t.B-t.A,t.C-t.A).LengthSquared();
        }
        // Work from the largest surface down. A face allowed to cover another
        // one stays in the final mesh even if other candidates touch it.
        var kept=new HashSet<int>();
        var drop=new List<int>();
        foreach(int i in byId.Keys.OrderByDescending(Area).ThenBy(i=>i))
        {
            var bigger=new List<Triangle>();
            foreach(int b in byId[i])
                if(kept.Contains(b))bigger.Add(faces[b]);
            var left=cut!=null&&bigger.Count>0?new List<Vector2>():null;
            if(bigger.Count>0&&bigger.Count<=32&&Covered(faces[i],bigger,left)){drop.Add(i);continue;}
            kept.Add(i);
            if(left!=null&&left.Count>0&&left.Count<=12&&Valid(faces[i],bigger,left))
                cut!.Add(i,left.ToArray());
        }
        drop.Sort();
        return drop.ToArray();
    }

    // Disjoint remainders for rigid, exactly level panels. Keep the continuous
    // triangle as owner. Validate the *rounded* Unity positions after splitting.
    static bool Valid(Triangle t,List<Triangle> owners,List<Vector2> left)
    {
        int axis=-1;
        for(int k=0;k<3;k++)
            if(t.A[k]==t.B[k]&&t.A[k]==t.C[k])axis=k;
        if(axis<0||owners.Any(b=>b.A[axis]!=t.A[axis]||b.B[axis]!=t.A[axis]||b.C[axis]!=t.A[axis]))return false;
        Vector3 Blend(Vector2 v)
        {
            float At(int k)=>(float)(t.A[k]+((double)t.B[k]-t.A[k])*v.X+((double)t.C[k]-t.A[k])*v.Y);
            return new(At(0),At(1),At(2));
        }
        double sum=0;
        var full=Vector3.Cross(t.B-t.A,t.C-t.A)[axis];
        for(int j=0;j<left.Count;j+=3)
        {
            var a=Blend(left[j]);var b=Blend(left[j+1]);var c=Blend(left[j+2]);
            var tri=new Triangle(a,b,c,0);
            var part=Vector3.Cross(b-a,c-a)[axis];
            if(part*full<=0||Math.Abs(part)<1e-8)return false;
            var u=left[j+1]-left[j];var v=left[j+2]-left[j];
            var fraction=u.X*v.Y-u.Y*v.X;
            if(Math.Abs(part-full*fraction)>Math.Min(.00002,Math.Abs(part)*.005))return false;
            if(owners.Any(o=>Overlap.Test(tri,o,1e-7,1e-6,out _)))return false;
            sum+=fraction;
        }
        return (1-sum)*Math.Abs(full)>.0004;
    }

    static void Test()
    {
        Triangle a=new(new(0,0,0),new(2,0,0),new(0,0,2),0);
        Triangle b=new(a.A,a.B,new(1,0,1),1);
        Triangle c=new(a.A,b.C,a.C,2);
        if(!Covered(a,[b,c])||Covered(a,[b,b])||
           Covered(a,[b,c with {B=new(1,0,1.001f)}])||
           !Mask([a,b,c],[(0,1),(0,2)]).SequenceEqual([1,2])||
           Mask([a,a with {B=a.C,C=a.B}],[(0,1)]).Length!=0||
           !Mask([a,a,a],[(0,1),(1,2),(2,0)]).SequenceEqual([1,2]))
            throw new Exception("Cover tests failed");
        var partial=new Dictionary<int,Vector2[]>();
        var shift=Vector3.UnitX;
        var end=new Triangle(a.A+shift,a.B+shift,a.C+shift,1);
        if(Mask([a,end],[(0,1)],partial).Length!=0||partial.Count!=1||partial[1].Length!=6)
            throw new Exception("Panel clipping test failed");
        partial.Clear();
        Mask([a,end with {A=end.A+Vector3.UnitY*.0001f}],[(0,1)],partial);
        if(partial.Count!=0)throw new Exception("Non-level join");
    }

    static void Scan(string dir,string name,BinaryWriter dest,StreamWriter report,HashSet<string> done,BinaryWriter cuts,HashSet<string> patches)
    {
        using var reader=new BinaryReader(File.OpenRead(Path.Combine(dir,name+".bin")));
        int meshes=0,dropped=0,pairs=0,cleared=0;
        using var sha=SHA256.Create();
        while(reader.BaseStream.Position<reader.BaseStream.Length)
        {
            int id=reader.ReadInt32(),n=reader.ReadInt32(),m=reader.ReadInt32();
            var xyz=new Vector3[n];var idx=new int[m];
            reader.BaseStream.ReadExactly(MemoryMarshal.AsBytes(xyz.AsSpan()));
            reader.BaseStream.ReadExactly(MemoryMarshal.AsBytes(idx.AsSpan()));
            var faces=new Triangle[m/3];
            for(int j=0;j<faces.Length;j++)
                faces[j]=new(xyz[idx[3*j]],xyz[idx[3*j+1]],xyz[idx[3*j+2]],j);
            var tree=new SurfaceTree(faces.ToArray());
            var hits=new List<(int a,int b)>();
            tree.Compare(tree,.0005,.00001,(a,b,h)=>{if(!h.Opposite)hits.Add((a,b));});
            pairs+=hits.Count;
            if(hits.Count==0)continue;
            var cut=new Dictionary<int,Vector2[]>();
            var drop=Mask(faces,hits,cut);
            if(drop.Length==0&&cut.Count==0)continue;
            var removed=drop.ToHashSet();
            int count=hits.Count(h=>removed.Contains(h.a)||removed.Contains(h.b));
            if(drop.Length>=faces.Length||count<drop.Length)throw new Exception("Invalid coverage mask");
            var bytes=new byte[12*n+4*m];
            MemoryMarshal.AsBytes(xyz.AsSpan()).CopyTo(bytes);
            MemoryMarshal.AsBytes(idx.AsSpan()).CopyTo(bytes.AsSpan(n*12));
            var key=sha.ComputeHash(bytes);
            bool distinct=drop.Length>0&&done.Add(Convert.ToHexString(key));
            if(distinct)
            {
                dest.Write(n);dest.Write(m);dest.Write(drop.Length);
                dest.Write(key);
                foreach(int j in drop)dest.Write(j);
            }
            if(cut.Count>0&&patches.Add(Convert.ToHexString(key)))
            {
                cuts.Write(n);cuts.Write(m);cuts.Write(cut.Count);cuts.Write(key);
                foreach(var pair in cut.OrderBy(e=>e.Key))
                {
                    cuts.Write(pair.Key);cuts.Write((byte)pair.Value.Length);
                    foreach(var v in pair.Value){cuts.Write(v.X);cuts.Write(v.Y);}
                }
            }
            int extra=cut.Values.Sum(v=>v.Length/3-1);
            bool Fitted(int a,int b)
            {
                if(removed.Contains(a)||removed.Contains(b))return false;
                if(!cut.ContainsKey(a)&&!cut.ContainsKey(b))return false;
                float Area(Triangle t)=>Vector3.Cross(t.B-t.A,t.C-t.A).LengthSquared();
                float x=Area(faces[a]),y=Area(faces[b]);
                return cut.ContainsKey((x<y||x==y&&a>b)?a:b)&&Overlap.Test(faces[a],faces[b],1e-7,1e-5,out _);
            }
            int fitted=hits.Count(h=>Fitted(h.a,h.b));
            report.WriteLine($"{name}\t{id}\t{faces.Length}\t{hits.Count}\t{drop.Length}\t{count}\t{distinct}\t{cut.Count}\t{extra}\t{fitted}");
            meshes++;dropped+=drop.Length;cleared+=count;
            if(meshes%500==0){report.Flush();Console.WriteLine($"{name} #{id} {meshes} matches {dropped} faces");}
        }
        Console.WriteLine($"{name} {meshes} matches {dropped} faces eliminated {cleared} of {pairs} contact pairs");
    }
    public static void Run(string dir)
    {
        Test();
        if(dir=="test")return;
        var done=new HashSet<string>();
        using var stream=new MemoryStream();
        using var data=new BinaryWriter(stream);
        using var report=new StreamWriter(Path.Combine(dir,"covered.tsv"));
        using var patchesStream=new MemoryStream();
        using var edits=new BinaryWriter(patchesStream);
        var patches=new HashSet<string>();
        report.WriteLine("kind\tsource\tfaces\tsame\tdrop\tcleared\tunique\tcut\textra\tfitted");
        Scan(dir,"source",data,report,done,edits,patches);
        Scan(dir,"reduced",data,report,done,edits,patches);
        using(var panels=File.Create(Path.Combine(dir,"Panels.indices.gz")))
        using(var z=new GZipStream(panels,CompressionLevel.Optimal))
        using(var w=new BinaryWriter(z))
        {
            w.Write("NJP1"u8);w.Write(patches.Count);
            patchesStream.Position=0;patchesStream.CopyTo(z);
        }
        using var output=File.Create(Path.Combine(dir,"Covered.indices.gz"));
        using var zip=new GZipStream(output,CompressionLevel.Optimal);
        using var writer=new BinaryWriter(zip);
        writer.Write("NJC1"u8);writer.Write(done.Count);
        stream.Position=0;stream.CopyTo(zip);
    }
}
