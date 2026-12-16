using V=System.Numerics.Vector3;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Diagnostics;

class Bake {
    readonly Tree tree;
    public const int Size=4096;
    public readonly byte[] Pixels=new byte[Size*Size*4];
    static readonly V sun=V.Normalize(new V(-.42f,1,-.295f));
    static readonly V[] rays=Enumerable.Range(0,24).Select(i=>{
        float h=(i+.5f)/24f,a=i*2.399963f;
        return new V(MathF.Sqrt(h)*MathF.Cos(a),MathF.Sqrt(h)*MathF.Sin(a),MathF.Sqrt(1-h));
    }).ToArray();
    readonly Lamp[] bulbs;
    public Bake(Part[] parts){tree=new Tree(parts);bulbs=Lamp.Fixtures(parts);}
    V Light(V p,V n,V u,V w,int index,Lamp[] nearby){
        // The same opening lights the deck and all nearby fittings.
        float direct=0,sky=0,lamp=0;
        if(V.Dot(n,sun)>0){
            foreach(var r in rays.AsSpan(0,3)){
                var beam=sun+new V(r.X,0,r.Y)*.034f;
                if(tree.Trace(p,beam,100,true,out _)>=100)direct+=1f/3;
            }
        }
        float angle=(float)((index*0.618033988749895 % 1)*6.283185);
        var (s,c)=MathF.SinCos(angle);
        V x=c*u+s*w,y=c*w-s*u;
        foreach(var r in rays){
            var dir=x*r.X+y*r.Y+n*r.Z;
            float t=tree.Trace(p,dir,5,false,out bool emit);
            // Short contact shadows and a longer scale for arcades and rooms.
            sky+=.65f*Math.Min(1,t/(t+.45f)*1.09f)+.35f*t*.2f;
            if(emit)lamp+=1/(1+.28f*t*t);
        }
        float pool=0;
        foreach(var source in nearby)pool+=source.Irradiance(tree,p,n);
        return new V(sky/rays.Length,direct,Math.Min(1,pool+lamp*1.38f/rays.Length));
    }
    static byte Pack(float v)=>(byte)Math.Clamp((int)(v*255+.5f),0,255);
    void Shade(Chart a){
        var dir=a.Normal;
        var v0=a.Mesh.Points[a.Vert[0]];
        if((v0.Color>>24)<30){int off=4*(a.Y*Size+a.X);Pixels[off]=Pixels[off+1]=Pixels[off+3]=255;return;}
        float du=Math.Min(.012f,a.Width*.22f),dv=Math.Min(.012f,a.Height*.22f);
        V centerPoint=a.Base+.5f*(a.U*a.Width+a.W*a.Height);
        float reach=6+.5f*MathF.Sqrt(a.Width*a.Width+a.Height*a.Height);
        var nearby=bulbs.Where(l=>V.DistanceSquared(l.Center,centerPoint)<reach*reach).ToArray();
        var samples=new V[a.N*a.M];
        V mid=V.Zero;
        if(a.Curved){
            foreach(int i in a.Vert)mid+=a.Mesh.Points[i].P;
            mid/=a.Vert.Count;
        }
        for(int j=0;j<a.M;j++)
        for(int i=0;i<a.N;i++){
            float u=a.N==1?a.Width*.5f:Math.Clamp(a.Width*i/(a.N-1),du,a.Width-du);
            float v=a.M==1?a.Height*.5f:Math.Clamp(a.Height*j/(a.M-1),dv,a.Height-dv);
            V pos=a.Curved?mid:a.Base+u*a.U+v*a.W;
            V axis=a.U,side=a.W;
            if(a.Draped){
                pos=a.Drape(u/a.Width,v/a.Height,out dir,out axis);
                side=V.Cross(dir,axis);
            }
            samples[j*a.N+i]=Light(pos+dir*.005f,dir,axis,side,(a.Y+j)*Size+a.X+i,nearby);
        }
        // Filter only within the local face so window light never bleeds across a wall.
        for(int j=0;j<a.M;j++)
        for(int i=0;i<a.N;i++){
            V center=samples[j*a.N+i],sum=V.Zero;
            float den=0;
            for(int b=Math.Max(0,j-2);b<=Math.Min(a.M-1,j+2);b++)
            for(int k=Math.Max(0,i-2);k<=Math.Min(a.N-1,i+2);k++){
                V val=samples[b*a.N+k];
                float w=1f/(1+(k-i)*(k-i)+(b-j)*(b-j));
                sum+=val*w;den+=w;
            }
            V smooth=sum/den;
            int idx=((a.Y+j)*Size+a.X+i)*4;
            Pixels[idx]=Pack(.42f*center.X+.58f*smooth.X);
            Pixels[idx+1]=Pack(.39f*center.Y+.61f*smooth.Y);
            Pixels[idx+2]=Pack(.13f*center.Z+.87f*smooth.Z);
            Pixels[idx+3]=255;
        }
    }
    public void Run(Chart[] charts,Part[] parts,bool test){
        Directory.CreateDirectory("Output");
        var watch=Stopwatch.StartNew();
        long count=0,total=charts.Sum(c=>c.N*c.M);
        var options=new ParallelOptions{MaxDegreeOfParallelism=8};
        var job=test?charts.Where((c,i)=>i%100==0).ToArray():charts;
        int milestone=0;
        Parallel.ForEach(job,options,c=>{
            Shade(c);
            var done=Interlocked.Add(ref count,c.M*c.N);
            int k=(int)(done*20/total);
            if(k>milestone && Interlocked.Exchange(ref milestone,k)<k)
                Console.WriteLine($"{k*5}%  {watch.Elapsed.TotalSeconds:F1}s");
        });
        Console.WriteLine($"{count:N0} lighting samples in {watch.Elapsed.TotalSeconds:F1}s");
        if(test)return;
        foreach(var p in parts)File.WriteAllBytes("Output/"+p.Name+".bin",MemoryMarshal.AsBytes(p.UV.AsSpan()).ToArray());
        File.WriteAllBytes("Output/Light.bin",Pixels);
    }
}
