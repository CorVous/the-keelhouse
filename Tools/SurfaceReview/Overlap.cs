using System.Numerics;

namespace SurfaceReview;

readonly record struct Triangle(Vector3 A, Vector3 B, Vector3 C, int Index)
{
    public Vector3 Min => Vector3.Min(A, Vector3.Min(B,C));
    public Vector3 Max => Vector3.Max(A, Vector3.Max(B,C));
}

readonly record struct Hit(double Area, double Gap, Vector3 Location, bool Opposite);

static class Overlap
{
    // Compute in a translated double-precision frame. Project onto the dominant
    // axis of the first face, clip to the common footprint, then measure the
    // distance between planes on that footprint, not at distant corners.
    readonly record struct D(double X, double Y, double Z)
    {
        public D(Vector3 x) : this(x.X,x.Y,x.Z) {}
        public static D operator -(D a,D b) => new(a.X-b.X,a.Y-b.Y,a.Z-b.Z);
        public static D operator +(D a,D b) => new(a.X+b.X,a.Y+b.Y,a.Z+b.Z);
        public static D operator *(D a,double b) => new(a.X*b,a.Y*b,a.Z*b);
        public double Dot(D b) => X*b.X+Y*b.Y+Z*b.Z;
        public D Cross(D b) => new(Y*b.Z-Z*b.Y,Z*b.X-X*b.Z,X*b.Y-Y*b.X);
        public D Rotate(int i) => i==0 ? new(Y,Z,X) : i==1 ? new(Z,X,Y) : this;
        public int Dominant => Math.Abs(X)>Math.Abs(Y) ?
            Math.Abs(X)>Math.Abs(Z)?0:2 : Math.Abs(Y)>Math.Abs(Z)?1:2;
    }

    public static bool Test(in Triangle a,in Triangle b,double gapLimit,double areaLimit,out Hit hit)
    {
        hit=default;
        var o=new D(a.A);
        D p=new D(a.B)-o, q=new D(a.C)-o;
        D x=new D(b.A)-o, y=new D(b.B)-o, z=new D(b.C)-o;
        D n=p.Cross(q), m=(y-x).Cross(z-x);
        double nn=n.Dot(n), mm=m.Dot(m), dot=n.Dot(m);
        if(nn<1e-20 || mm<1e-20 || dot*dot < .999999*nn*mm) return false;
        int axis=n.Dominant;
        n=n.Rotate(axis); m=m.Rotate(axis);
        if(m.Z==0) return false;
        Span<D> u=stackalloc D[10], v=stackalloc D[10];
        u[0]=default; u[1]=p.Rotate(axis); u[2]=q.Rotate(axis);
        x=x.Rotate(axis); y=y.Rotate(axis); z=z.Rotate(axis);
        double sign=Math.Sign(m.Z);
        int count=Clip(u,3,v,x,y,sign);
        if(count<3)return false;
        count=Clip(v,count,u,y,z,sign);
        if(count<3)return false;
        count=Clip(u,count,v,z,x,sign);
        if(count<3)return false;
        double area=0, distance=0;
        D center=default;
        for(int i=0;i<count;i++)
        {
            var c=v[i];
            // Vertices of the clipped polygon lie on A. Signed distance
            // to B is affine, so its extreme values occur at vertices.
            distance=Math.Max(distance,Math.Abs(m.Dot(c-x)));
            center+=c;
            area+=c.Cross(v[(i+1)%count]).Z;
        }
        distance/=Math.Sqrt(mm);
        if(distance>gapLimit)return false;
        area=Math.Abs(area*.5/n.Z)*Math.Sqrt(nn);
        if(area<=areaLimit)return false;
        var h=o+(center*(1d/count)).Rotate(axis==0?1:axis==1?0:2);
        hit=new(area,distance,new((float)h.X,(float)h.Y,(float)h.Z),dot<0);
        return true;
    }

    static int Clip(Span<D> src,int size,Span<D> dst,D a,D b,double sign)
    {
        D side=b-a, prev=src[size-1];
        double last=sign*side.Cross(prev-a).Z;
        int written=0;
        for(int i=0;i<size;i++)
        {
            D cur=src[i];
            double next=sign*side.Cross(cur-a).Z;
            if((last<0 && next>0)||(last>0 && next<0))
                dst[written++]=prev+(cur-prev)*(last/(last-next));
            if(next>=0)dst[written++]=cur;
            prev=cur;
            last=next;
        }
        return written;
    }
}

// AABB hierarchy for large batch meshes. The index order survives sorting.
sealed class SurfaceTree
{
    readonly Triangle[] faces;
    readonly List<Node> nodes=new();
    readonly record struct Node(Vector3 Min,Vector3 Max,int Start,int End,int Left,int Right);
    static readonly IComparer<Triangle>[] order=Enumerable.Range(0,3).Select(i=>
        Comparer<Triangle>.Create((a,b)=>(a.A[i]+a.B[i]+a.C[i]).CompareTo(b.A[i]+b.B[i]+b.C[i]))).ToArray();
    public SurfaceTree(Triangle[] data)
    {
        faces=data;
        if(data.Length>0) Build(0,data.Length);
    }
    int Build(int start,int end)
    {
        Vector3 min=faces[start].Min,max=faces[start].Max;
        for(int i=start+1;i<end;i++)
        {
            min=Vector3.Min(min,faces[i].Min);
            max=Vector3.Max(max,faces[i].Max);
        }
        int pos=nodes.Count;
        nodes.Add(default);
        int l=-1,r=-1;
        if(end-start>8)
        {
            var d=max-min;
            int axis=d.X>=d.Y && d.X>=d.Z?0:d.Y>=d.Z?1:2;
            Array.Sort(faces,start,end-start,order[axis]);
            int mid=start+(end-start)/2;
            l=Build(start,mid); r=Build(mid,end);
        }
        nodes[pos]=new(min,max,start,end,l,r);
        return pos;
    }
    public void VisitBox(Vector3 lo,Vector3 hi,Action<Triangle> emit)
    {
        void Visit(int i)
        {
            var node=nodes[i];
            if(Vector3.GreaterThanAny(node.Min,hi)||Vector3.GreaterThanAny(lo,node.Max))return;
            if(node.Left>=0){Visit(node.Left);Visit(node.Right);return;}
            for(int j=node.Start;j<node.End;j++)
            {
                var t=faces[j];
                if(!Vector3.GreaterThanAny(t.Min,hi)&&!Vector3.GreaterThanAny(lo,t.Max))emit(t);
            }
        }
        if(faces.Length>0)Visit(0);
    }
    public void Compare(SurfaceTree other, double gap,double area,Action<int,int,Hit> emit)
    {
        if(faces.Length==0||other.faces.Length==0)return;
        bool self=ReferenceEquals(this,other);
        Vector3 pad=new((float)gap);
        void Visit(int i,int j)
        {
            var a=nodes[i];var b=other.nodes[j];
            if(Vector3.GreaterThanAny(a.Min,b.Max+pad)||Vector3.GreaterThanAny(b.Min,a.Max+pad))return;
            if(self && i==j && a.Left>=0)
            {
                Visit(a.Left,a.Left);Visit(a.Left,a.Right);Visit(a.Right,a.Right);
            }
            else if(a.Left>=0 && a.End-a.Start>=b.End-b.Start)
            {
                Visit(a.Left,j);Visit(a.Right,j);
            }
            else if(b.Left>=0)
            {
                Visit(i,b.Left);Visit(i,b.Right);
            }
            else for(int u=a.Start;u<a.End;u++)
                for(int v=self && i==j?u+1:b.Start;v<b.End;v++)
                {
                    ref readonly var x=ref faces[u];ref readonly var y=ref other.faces[v];
                    if(Vector3.GreaterThanAny(x.Min,y.Max+pad)||Vector3.GreaterThanAny(y.Min,x.Max+pad))continue;
                    if(Overlap.Test(x,y,gap,area,out var h))emit(x.Index,y.Index,h);
                }
        }
        Visit(0,0);
    }
}
