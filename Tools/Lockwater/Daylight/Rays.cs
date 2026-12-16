using V=System.Numerics.Vector3;
using System.Runtime.CompilerServices;

struct Triangle {
    public V A,E,F,Centroid;
    public bool Emissive;
    public Triangle(Vertex a,Vertex b,Vertex c){
        A=a.P;E=b.P-A;F=c.P-A;Centroid=A+(E+F)/3;
        Emissive=(a.Color>>24)<30;
    }
}

class Tree {
    struct Node {
        public V Min,Max;
        public int First,Count;
    }
    readonly Triangle[] triangles;
    readonly Node[] nodes;
    int used=1;
    static readonly IComparer<Triangle>[] splits=Enumerable.Range(0,3).Select(i=>
        Comparer<Triangle>.Create((a,b)=>a.Centroid[i].CompareTo(b.Centroid[i]))).ToArray();
    public Tree(Part[] parts){
        triangles=parts.SelectMany(p=>p.Faces.Select(f=>new Triangle(p.Points[f.A],p.Points[f.B],p.Points[f.C]))).ToArray();
        nodes=new Node[triangles.Length*2];
        Build(0,0,triangles.Length);
    }
    void Build(int id,int first,int count){
        V lo=new V(float.PositiveInfinity),hi=-lo,cl=lo,ch=hi;
        for(int i=first;i<first+count;i++){
            ref var t=ref triangles[i];
            V b=t.A+t.E,c=t.A+t.F;
            lo=V.Min(lo,V.Min(t.A,V.Min(b,c)));hi=V.Max(hi,V.Max(t.A,V.Max(b,c)));
            cl=V.Min(cl,t.Centroid);ch=V.Max(ch,t.Centroid);
        }
        ref var node=ref nodes[id];
        node.Min=lo-new V(.0001f);node.Max=hi+new V(.0001f);
        if(count<=6){node.First=first;node.Count=count;return;}
        var ext=ch-cl;
        int axis=ext.X>ext.Y?(ext.X>ext.Z?0:2):(ext.Y>ext.Z?1:2);
        float split=(cl[axis]+ch[axis])*.5f;
        int m=first,last=first+count;
        for(int i=first;i<last;i++){
            if(triangles[i].Centroid[axis]<split){
                (triangles[m],triangles[i])=(triangles[i],triangles[m]);m++;
            }
        }
        if(m-first<count/12+1||last-m<count/12+1){
            Array.Sort(triangles,first,count,splits[axis]);m=first+count/2;
        }
        node.First=used;used+=2;
        Build(node.First,first,m-first);Build(node.First+1,m,last-m);
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    float Near(int id,V pos,V inv,float end){
        ref var n=ref nodes[id];
        var a=(n.Min-pos)*inv;var b=(n.Max-pos)*inv;
        var lo=V.Min(a,b);var hi=V.Max(a,b);
        float min=Math.Max(0,Math.Max(lo.X,Math.Max(lo.Y,lo.Z)));
        return min<=Math.Min(end,Math.Min(hi.X,Math.Min(hi.Y,hi.Z)))?min:float.PositiveInfinity;
    }
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    public float Trace(V pos,V dir,float end,bool any,out bool light){
        Span<int> stack=stackalloc int[96];
        int n=1;stack[0]=0;light=false;
        V inv=V.One/V.ConditionalSelect(V.Equals(dir,V.Zero),new V(1e-11f),dir);
        while(n>0){
            ref Node node=ref nodes[stack[--n]];
            int start=node.First;
            if(node.Count==0){
                float l=Near(start,pos,inv,end),r=Near(start+1,pos,inv,end);
                if(l<r){
                    if(r<=end)stack[n++]=start+1;
                    if(l<=end)stack[n++]=start;
                }else{
                    if(l<=end)stack[n++]=start;
                    if(r<=end)stack[n++]=start+1;
                }
                continue;
            }
            for(int i=start;i<start+node.Count;i++){
                ref var t=ref triangles[i];
                var p=V.Cross(dir,t.F);
                float det=V.Dot(t.E,p);
                if(Math.Abs(det)<1e-10f)continue;
                var s=pos-t.A;
                float u=V.Dot(s,p)/det;
                if(u<0||u>1)continue;
                var q=V.Cross(s,t.E);
                float v=V.Dot(dir,q)/det;
                if(v<0||u+v>1)continue;
                float d=V.Dot(t.F,q)/det;
                if(d<=.00015f||d>=end)continue;
                if(any)return d;
                end=d;light=t.Emissive;
            }
        }
        return end;
    }
}
