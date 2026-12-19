using System.Numerics;
using System.Text.Json;
using System.Runtime.InteropServices;
namespace SurfaceReview;

static partial class World
{
    record Source(int n,long offset,int faces,long[] ids,float[] lo,float[] hi);
    record Instance(long id,string path,string asset,long local,float[] matrix,int zone,long[][] lod)
    {
        public Source Data=null!;
        public Vector3 Min=new(float.PositiveInfinity),Max=new(float.NegativeInfinity);
        public Vector3 Transform(Vector3 p)
        {
            var m=matrix;
            return new(m[0]*p.X+m[1]*p.Y+m[2]*p.Z+m[3],m[4]*p.X+m[5]*p.Y+m[6]*p.Z+m[7],
                m[8]*p.X+m[9]*p.Y+m[10]*p.Z+m[11]);
        }
        public void Locate(Source mesh)
        {
            Data=mesh;
            for(int i=0;i<8;i++)
            {
                var p=Transform(new((i&1)==0?mesh.lo[0]:mesh.hi[0],(i&2)==0?mesh.lo[1]:mesh.hi[1],(i&4)==0?mesh.lo[2]:mesh.hi[2]));
                Min=Vector3.Min(Min,p);
                Max=Vector3.Max(Max,p);
            }
        }
        public bool Exclusive(Instance b)
        {
            if(zone!=0 && zone==-b.zone)return true;
            return lod.Length==1 && b.lod.Length==1 && lod[0][0]==b.lod[0][0] && lod[0][1]!=b.lod[0][1];
        }
    }
    static readonly Source Cube=new(-1,-1,12,Array.Empty<long>(),[-.5f,-.5f,-.5f],[.5f,.5f,.5f]);
    // Canonical box covers the Unity primitive's six surfaces. Its synthetic triangle
    // indices are audit-only. They must never be used as source triangle IDs.
    static SurfaceTree Read(Instance r,BinaryReader reader)
    {
        var s=r.Data;
        Vector3[] points;
        int[] ids;
        if(s==Cube)
        {
            points=new Vector3[8];
            for(int i=0;i<8;i++)points[i]=new((i&1)-.5f,((i>>1)&1)-.5f,((i>>2)&1)-.5f);
            ids=[0,2,3,0,3,1,4,5,7,4,7,6,0,1,5,0,5,4,2,6,7,2,7,3,0,4,6,0,6,2,1,3,7,1,7,5];
        }
        else
        {
            reader.BaseStream.Position=s.offset;
            if(reader.ReadInt32()!=s.n)throw new InvalidDataException("mesh id mismatch");
            points=new Vector3[reader.ReadInt32()];ids=new int[reader.ReadInt32()];
            if(ids.Length!=s.faces*3)throw new InvalidDataException("face count mismatch");
            reader.BaseStream.ReadExactly(MemoryMarshal.AsBytes(points.AsSpan()));
            reader.BaseStream.ReadExactly(MemoryMarshal.AsBytes(ids.AsSpan()));
        }
        for(int i=0;i<points.Length;i++)points[i]=r.Transform(points[i]);
        Triangle[] faces=new Triangle[s.faces];
        for(int i=0;i<faces.Length;i++)faces[i]=new(points[ids[3*i]],points[ids[3*i+1]],points[ids[3*i+2]],i);
        return new SurfaceTree(faces);
    }
    static IEnumerable<T> Rows<T>(string name) where T:class =>
        File.ReadLines(name).Select(s=>JsonSerializer.Deserialize<T>(s)??throw new InvalidDataException(name));

    public static void Scan(string dir,string? filter)
    {
        const double gap=.0005,area=.00001;
        var pad=new Vector3((float)gap);
        var sources=Rows<Source>(Path.Combine(dir,"source.jsonl")).ToArray();
        var byId=sources.SelectMany(s=>s.ids.Select(i=>(i,s))).ToDictionary(x=>x.i,x=>x.s);
        var all=new List<Instance>();
        int unresolved=0,boxes=0;
        foreach(var r in Rows<Instance>(Path.Combine(dir,"renderers.jsonl")))
        {
            if(r.asset=="" && r.local==10202) {r.Locate(Cube);boxes++;}
            else if(byId.TryGetValue(r.id,out var s))r.Locate(s);
            else {unresolved++;continue;}
            all.Add(r);
        }
        var list=all.OrderBy(r=>r.Min.Z).ToArray();
        Console.WriteLine($"{list.Length} renderers ({boxes} primitive boxes), {unresolved} unresolved, {list.Sum(r=>(long)r.Data.faces)} triangles");
        using var reader=new BinaryReader(File.OpenRead(Path.Combine(dir,"source.bin")));
        using var output=new StreamWriter(Path.Combine(dir,filter==null?"world.tsv":"focus.tsv"));
        output.WriteLine("renderer_a\trenderer_b\tsame\texact_same\topp\tpeak_m2\tgap_m\tx\ty\tz\tface_a\tface_b\tpath_a\tpath_b");
        int simultaneous=0,excluded=0,hits=0,pairs=0,loaded=0;
        // Cache world-space trees within a triangle budget, not an object count.
        var lru=new LinkedList<Instance>();
        var cache=new Dictionary<long,(LinkedListNode<Instance> node,SurfaceTree tree)>();
        int resident=0;
        SurfaceTree Get(Instance r)
        {
            if(cache.TryGetValue(r.id,out var val))
            {
                lru.Remove(val.node);lru.AddFirst(val.node);
                return val.tree;
            }
            while(resident+r.Data.faces>2200000 && lru.Last!=null)
            {
                resident-=lru.Last.Value.Data.faces;
                cache.Remove(lru.Last.Value.id);
                lru.RemoveLast();
            }
            loaded++;
            var t=Read(r,reader);
            cache.Add(r.id,(lru.AddFirst(r),t));
            resident+=r.Data.faces;
            return t;
        }
        bool Selected(Instance r)=>filter==null || r.path.Contains(filter,StringComparison.OrdinalIgnoreCase);
        for(int i=0;i<list.Length;i++)
        {
            var a=list[i];
            if(i%1000==0) {output.Flush();Console.WriteLine($"{i} processed, {pairs} flagged, {hits} same facing, {loaded} tree loads");}
            SurfaceTree? left=null;
            var selected=Selected(a);
            for(int j=i;j<list.Length;j++)
            {
                var b=list[j];
                if(b.Min.Z>a.Max.Z+pad.Z)break;
                if(Vector3.GreaterThanAny(a.Min,b.Max+pad)||Vector3.GreaterThanAny(b.Min,a.Max+pad))continue;
                if(!selected&&!Selected(b))continue;
                if(a.Exclusive(b)){excluded++;continue;}
                simultaneous++;
                left??=Get(a);
                var right=i==j?left:Get(b);
                int same=0,exact=0,opp=0,u=-1,v=-1;
                Hit peak=default;
                left.Compare(right,gap,area,(x,y,h)=>{
                    if(h.Opposite)opp++;else {same++;if(h.Gap<1e-7)exact++;}
                    if(peak.Area==0 || (peak.Opposite && !h.Opposite) ||
                       (peak.Opposite==h.Opposite && peak.Area<h.Area))
                    {peak=h;u=x;v=y;}
                });
                if(same+opp==0)continue;
                hits+=same;pairs++;
                var p=peak.Location;
                output.WriteLine($"{a.id}\t{b.id}\t{same}\t{exact}\t{opp}\t{peak.Area:G7}\t{peak.Gap:G5}\t{p.X}\t{p.Y}\t{p.Z}\t{u}\t{v}\t{a.path}\t{b.path}");
            }
        }
        Console.WriteLine($"{simultaneous} candidate pairs, {excluded} mutually exclusive, {pairs} with overlap, {hits} same-facing triangle pairs.");
    }
}
