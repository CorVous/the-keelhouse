using V=System.Numerics.Vector3;
class Lamp {
    public float Power;
    public V Axis;
    public static Lamp[] Fixtures(Part[] parts){
        var bulbs=Find(parts).Where(l=>{
            var d=l.Size;
            // Slits, lettering and broad window panels contribute through hemisphere rays.
            return d.Length()>.23f&&d.Length()<3.85f&&d.X>.018f&&d.Z>.018f&&d.Y>.018f;
        }).ToArray();
        foreach(var l in bulbs) {
            V d=l.Size;
            l.Axis=d.X>d.Z?V.UnitX*d.X:V.UnitZ*d.Z;
            l.Power=Math.Clamp(d.Length()*1.6f,.34f,2.2f);
            if(l.Name.StartsWith("Teku"))l.Power*=.76f;
        }
        Console.WriteLine($"{bulbs.Length} local emitters");
        return bulbs;
    }
    public float Irradiance(Tree tree,V p,V normal){
        var delta=Center-p;
        var r2=delta.LengthSquared();
        if(r2>36||r2<.0025f)return 0;
        float incidence=V.Dot(delta,normal)/MathF.Sqrt(r2);
        if(incidence<=0)return 0;
        float fade=1-r2/36;
        float e=Power*incidence*fade*fade*(.55f+.45f*Math.Max(delta.Y,0)/MathF.Sqrt(r2))/(.73f+r2);
        if(e<.006f)return 0;
        float reached=0;
        for(int j=-1;j<=1;j++){
            V towards=delta+Axis*(j*.3f);
            float d=towards.Length();
            if(d<.002f)continue;
            float first=tree.Trace(p,towards/d,d,false,out bool lit);
            if(lit||first>=d-.015f)reached+=1f/3;
        }
        return e*reached;
    }
    public V Min=new V(float.PositiveInfinity),Max=new V(float.NegativeInfinity);
    public V Center=>(Max+Min)/2;
    public V Size=>Max-Min;
    public string Name;
    public static Lamp[] Find(Part[] parts){
        List<Lamp> bulbs=new();
        foreach(var mesh in parts){
            foreach(var group in mesh.Groups){
                if(mesh.Points[group[0]].Color>>24>=30)continue;
                var b=new Lamp{Name=mesh.Name};
                foreach(int i in group){
                    V p=mesh.Points[i].P;
                    b.Min=V.Min(p,b.Min);b.Max=V.Max(p,b.Max);
                }
                bulbs.Add(b);
            }
        }
        for(int k=bulbs.Count-1;k>=0;k--){
            var a=bulbs[k];
            for(int j=0;j<k;j++){
                var b=bulbs[j];
                var dist=V.Max(V.Zero,V.Max(b.Min-a.Max,a.Min-b.Max));
                if(b.Name!=a.Name||dist.LengthSquared()>.065f*.065f)continue;
                b.Min=V.Min(a.Min,b.Min);b.Max=V.Max(a.Max,b.Max);bulbs.RemoveAt(k);break;
            }
        }
        return bulbs.Where(b=>b.Size.LengthSquared()>.0001f).ToArray();
    }
}
