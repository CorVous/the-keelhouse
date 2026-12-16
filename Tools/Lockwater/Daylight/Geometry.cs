using V = System.Numerics.Vector3;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

record struct Vertex(V P,V N,uint Color);
record struct Face(ushort A,ushort B,ushort C);
class Part {
    public string Name;
    public Vertex[] Points;
    public Face[] Faces;
    public System.Numerics.Vector2[] UV;
    public List<int>[] Groups;
    public Part(string dir,string[] row){
        Name=row[0];
        var shift=new V(float.Parse(row[2]),float.Parse(row[3]),float.Parse(row[4]));
        byte[] raw=File.ReadAllBytes(Path.Combine(dir,"Buffers",Name+".bin"));
        if(Convert.ToHexString(SHA256.HashData(raw)).ToLowerInvariant()!=row[7])throw new Exception(Name);
        var n=int.Parse(row[5]);
        Points=MemoryMarshal.Cast<byte,Vertex>(raw.AsSpan(0,n*28)).ToArray();
        Faces=MemoryMarshal.Cast<byte,Face>(raw.AsSpan(n*28)).ToArray();
        UV=new System.Numerics.Vector2[n];
        for(int i=0;i<n;i++)Points[i].P+=shift;
        int[] roots=Enumerable.Range(0,n).ToArray();
        int Root(int i)=>roots[i]==i?i:roots[i]=Root(roots[i]);
        foreach(var f in Faces)roots[Root(f.B)]=roots[Root(f.C)]=Root(f.A);
        Groups=Enumerable.Range(0,n).GroupBy(Root).Select(g=>g.ToList()).ToArray();
    }
    public static Part[] All(){
        return new[]{"..","../Lower"}.SelectMany(d=>File.ReadLines(d+"/Specs.tsv")
            .Select(line=>new Part(d,line.Split('\t')))).ToArray();
    }
}
