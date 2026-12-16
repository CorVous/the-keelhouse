using V=System.Numerics.Vector3;
using F=System.Numerics.Vector2;

class Chart {
    public Part Mesh;
    public List<int> Vert;
    public V Base,U,W,Normal;
    public float Width,Height,Factor;
    public int X,Y,N,M;
    public bool Curved;
    public bool Draped;
    public bool Rotated;
    public Chart(Part mesh,List<int> verts){
        Mesh=mesh;Vert=verts;
        var vs=mesh.Points;
        var start=vs[verts[0]];
        V o=start.P,n=start.N;
        float maxError=0;
        foreach(int i in verts){
            maxError=Math.Max(maxError,Math.Abs(V.Dot(vs[i].P-o,n)));
        }
        Curved=maxError>.002f;
        Normal=n;
        // Thin rods and mouldings get axes parallel to their own edges.
        float best=float.PositiveInfinity;
        for(int j=-1;j<Math.Min(verts.Count,12);j++){
            var axis=j<0?(Math.Abs(n.X)<.75f?V.UnitX:V.UnitZ):vs[verts[(j+1)%verts.Count]].P-vs[verts[j]].P;
            V w=V.Cross(n,axis);
            if(w.LengthSquared()<1e-12f)continue;
            w=V.Normalize(w);
            V u=V.Cross(w,n);
            F lo=new F(float.PositiveInfinity),hi=-lo;
            foreach(int i in verts){
                V r=vs[i].P-o;
                F f=new F(V.Dot(r,u),V.Dot(r,w));
                lo=F.Min(lo,f);hi=F.Max(hi,f);
            }
            var ext=hi-lo;
            var score=(ext.X+.06f)*(ext.Y+.06f);
            if(score>=best)continue;
            best=score; Base=o+u*lo.X+w*lo.Y;
            U=u;W=w;Width=ext.X;Height=ext.Y;
        }
        if(Height>Width){(Width,Height)=(Height,Width);(U,W)=(W,U);}
        Factor=start.Color>>24<30?0:n.Y<-.7f?.54f:Width<1.5f?1.45f:1f;
        if(Curved)Factor=0;
        // Many woven panels bend across the diagonal. Keep their two triangles
        // in one chart and sample the actual surface on each side of that seam.
        if(Curved && verts.Count==4 && Width*Height>.014f && (start.Color>>24)>=30){
            V b=vs[verts[1]].P,c=vs[verts[2]].P,d=vs[verts[3]].P;
            float x=Math.Max(V.Distance(o,b),V.Distance(c,d));
            float y=Math.Max(V.Distance(o,d),V.Distance(b,c));
            if(x*y<2.5f*Width*Height){
                Base=o;Draped=true;Rotated=y>x;
                Width=Math.Max(x,y);Height=Math.Min(x,y);
                Factor=.93f;
            }
        }
    }
    public void Size(float rate){
        N=1+(int)MathF.Round(Width*Factor*rate);M=1+(int)MathF.Round(Height*Factor*rate);
    }
    public void Map(int size){
        if(Draped){
            var xy=new[]{F.Zero,F.UnitX,F.One,F.UnitY};
            for(int i=0;i<4;i++){
                F corner=Rotated?new F(xy[i].Y,xy[i].X):xy[i];
                Mesh.UV[Vert[i]]=(new F(X+.5f,Y+.5f)+corner*new F(N-1,M-1))/size;
            }
            return;
        }
        foreach(int i in Vert){
            var v=Mesh.Points[i].P-Base;
            float x=Math.Clamp(V.Dot(v,U)/Math.Max(Width,1e-6f),0,1);
            float y=Math.Clamp(V.Dot(v,W)/Math.Max(Height,1e-6f),0,1);
            Mesh.UV[i]=new F(X+.5f+(N-1)*x,Y+.5f+(M-1)*y)/size;
        }
    }
    public V Drape(float x,float y,out V normal,out V axis){
        if(Rotated)(x,y)=(y,x);
        var vs=Mesh.Points;
        V b=vs[Vert[1]].P-Base,c=vs[Vert[2]].P-Base,d=vs[Vert[3]].P-Base;
        V u=x>y?b:c-d,v=x>y?c-b:d;
        normal=V.Normalize(V.Cross(u,v));axis=V.Normalize(u);
        if(V.Dot(normal,Normal)<0)normal=-normal;
        return Base+u*x+v*y;
    }
    public static int Pack(Chart[] charts,int size,float rate){
        foreach(var c in charts)c.Size(rate);
        int x=0,y=0,row=0;
        foreach(var c in charts.OrderByDescending(a=>a.M).ThenByDescending(a=>a.N)){
            if(x+c.N>size){x=0;y+=row;row=0;}
            if(c.N>size)throw new Exception("Oversized chart");
            c.X=x;c.Y=y;x+=c.N;row=Math.Max(row,c.M);
        }
        return y+row;
    }
}
