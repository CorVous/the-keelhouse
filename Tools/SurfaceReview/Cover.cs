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
    static bool Covered(Triangle a,List<Triangle> larger)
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
                left+=Math.Abs((p[k-1]-p[0]).Cross(p[k]-p[0]));
        }
        return left<=Math.Min(Math.Abs(size)*1e-10,1e-11);
    }

    static int[] Mask(Triangle[] faces,List<(int a,int b)> contacts)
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
            if(bigger.Count>0&&bigger.Count<=32&&Covered(faces[i],bigger))drop.Add(i);
            else kept.Add(i);
        }
        drop.Sort();
        return drop.ToArray();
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
    }

    static void Scan(string dir,string name,BinaryWriter dest,StreamWriter report,HashSet<string> done)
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
            var drop=Mask(faces,hits);
            if(drop.Length==0)continue;
            var removed=drop.ToHashSet();
            int count=hits.Count(h=>removed.Contains(h.a)||removed.Contains(h.b));
            if(drop.Length>=faces.Length||count<drop.Length)throw new Exception("Invalid coverage mask");
            var bytes=new byte[12*n+4*m];
            MemoryMarshal.AsBytes(xyz.AsSpan()).CopyTo(bytes);
            MemoryMarshal.AsBytes(idx.AsSpan()).CopyTo(bytes.AsSpan(n*12));
            var key=sha.ComputeHash(bytes);
            bool distinct=done.Add(Convert.ToHexString(key));
            if(distinct)
            {
                dest.Write(n);dest.Write(m);dest.Write(drop.Length);
                dest.Write(key);
                foreach(int j in drop)dest.Write(j);
            }
            report.WriteLine($"{name}\t{id}\t{faces.Length}\t{hits.Count}\t{drop.Length}\t{count}\t{distinct}");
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
        report.WriteLine("kind\tsource\tfaces\tsame\tdrop\tcleared\tunique");
        Scan(dir,"source",data,report,done);
        Scan(dir,"reduced",data,report,done);
        using var output=File.Create(Path.Combine(dir,"Covered.indices.gz"));
        using var zip=new GZipStream(output,CompressionLevel.Optimal);
        using var writer=new BinaryWriter(zip);
        writer.Write("NJC1"u8);writer.Write(done.Count);
        stream.Position=0;stream.CopyTo(zip);
    }
}

