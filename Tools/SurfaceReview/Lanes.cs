using System.Numerics;
namespace SurfaceReview;

static partial class World
{
    // Clip triangles to a narrow parallelepiped that climbs with the deck.
    // Independent of physics, catching visual-only geometry as well.
    sealed class Lane
    {
        public string id, label;
        public Vector3 start,end,forward,right,lo,hi;
        public float length,rise;
        public Lane(string row)
        {
            var f=row.Split('\t');
            id=string.Join('\t',f.Take(3));label=f[9];
            Vector3 Read(int j)=>new(float.Parse(f[j]),float.Parse(f[j+1]),float.Parse(f[j+2]));
            start=Read(3);end=Read(6);
            var horizontal=(end-start) with { Y=0 };
            length=horizontal.Length();
            forward=horizontal/length;
            right=Vector3.Cross(Vector3.UnitY,forward);
            rise=(end.Y-start.Y)/length;
            lo=Vector3.Min(start,end)+new Vector3(-.231f,.22f,-.231f);
            hi=Vector3.Max(start,end)+new Vector3(.231f,1.84f,.231f);
        }
        Vector3 Local(Vector3 p)
        {
            p-=start;
            float station=Vector3.Dot(forward,p);
            return new(station,p.Y-station*rise,Vector3.Dot(right,p));
        }
        static int Cut(Span<Vector3> a,int n,Span<Vector3> b,int axis,float plane,float sign)
        {
            if(n==0)return 0;
            int j=0;
            var p=a[n-1];float prev=(p[axis]-plane)*sign;
            for(int i=0;i<n;i++)
            {
                var q=a[i];float next=(q[axis]-plane)*sign;
                if((prev<0&&next>0)||(prev>0&&next<0))b[j++]=Vector3.Lerp(p,q,prev/(prev-next));
                if(next>=0)b[j++]=q;
                p=q;prev=next;
            }
            return j;
        }
        public bool Intersect(Triangle t,out Vector3 min,out Vector3 max)
        {
            min=new Vector3(float.PositiveInfinity);max=-min;
            Span<Vector3> a=stackalloc Vector3[12], b=stackalloc Vector3[12];
            a[0]=Local(t.A);a[1]=Local(t.B);a[2]=Local(t.C);
            int n=Cut(a,3,b,2,-.23f,1);
            n=Cut(b,n,a,2,.23f,-1);
            n=Cut(a,n,b,1,.22f,1);
            n=Cut(b,n,a,1,1.84f,-1);
            n=Cut(a,n,b,0,0,1);
            n=Cut(b,n,a,0,length,-1);
            if(n<3)return false;
            for(int i=0;i<n;i++){min=Vector3.Min(min,a[i]);max=Vector3.Max(max,a[i]);}
            return true;
        }
    }
    public static void Lanes(string dir)
    {
        var test=new Lane("1\t2\t3\t0\t0\t0\t10\t5\t0\ttest");
        if(!test.Intersect(new(new(4,2,-1),new(4,4,1),new(4,4,-1),1),out var mn,out var mx)
           ||Math.Abs(mn.X-4)>.001||mx.Y<1.82||
           test.Intersect(new(new(0,0,-1),new(10,5,1),new(0,0,1),1),out _,out _))
            throw new Exception("Inclined walk test failed");
        var lanes=File.ReadLines(Path.Combine(dir,"lanes.tsv")).Skip(1).Select(s=>new Lane(s)).ToArray();
        var sources=Rows<Source>(Path.Combine(dir,"source.jsonl")).ToArray();
        var byId=sources.SelectMany(s=>s.ids.Select(i=>(i,s))).ToDictionary(x=>x.i,x=>x.s);
        using var reader=new BinaryReader(File.OpenRead(Path.Combine(dir,"source.bin")));
        using var output=new StreamWriter(Path.Combine(dir,"visual-lanes.tsv"));
        output.WriteLine("route\tsection\tlane\trenderer\tfaces\tfrom\tto\tbottom\ttop\tx\ty\tz\tpath\tother");
        int total=0,loaded=0,hits=0;
        foreach(var r in Rows<Instance>(Path.Combine(dir,"renderers.jsonl")))
        {
            if(r.zone<0||r.lod.Any(l=>l[1]>0))continue;
            if(r.asset==""&&r.local==10202)r.Locate(Cube);
            else if(byId.TryGetValue(r.id,out var s))r.Locate(s);
            else continue;
            total++;
            SurfaceTree? tree=null;
            foreach(var a in lanes)
            {
                if(Vector3.GreaterThanAny(a.lo,r.Max)||Vector3.GreaterThanAny(r.Min,a.hi))continue;
                if(tree==null){tree=Read(r,reader);loaded++;}
                int count=0;
                var low=new Vector3(float.PositiveInfinity);
                var high=-low;
                tree.VisitBox(a.lo,a.hi,t=>{
                    if(!a.Intersect(t,out var mn,out var mx))return;
                    low=Vector3.Min(low,mn);
                    high=Vector3.Max(high,mx);
                    count++;
                });
                if(count==0)continue;
                var pt=Vector3.Lerp(a.start,a.end,low.X/a.length);
                output.WriteLine($"{a.id}\t{r.id}\t{count}\t{low.X}\t{high.X}\t{low.Y}\t{high.Y}\t{pt.X}\t{pt.Y}\t{pt.Z}\t{a.label}\t{r.path}");
                hits++;
            }
        }
        Console.WriteLine($"{lanes.Length} runs, {total} primary renderers, {loaded} in bounds, {hits} candidate pairs");
    }
}

