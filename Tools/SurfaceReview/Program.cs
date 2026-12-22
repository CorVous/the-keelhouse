using System.Globalization;
using System.Numerics;
using SurfaceReview;

CultureInfo.CurrentCulture=CultureInfo.InvariantCulture;
const double gap=.0005, area=.00001;
Triangle deck=new(new(0,0,0),new(2,0,0),new(0,0,2),0);
Triangle cap=new(new(.1f,0,.1f),new(.2f,0,.1f),new(.1f,0,.2f),1);
Triangle Shift(Triangle t, Vector3 s)=>new(t.A+s,t.B+s,t.C+s,t.Index);
void Check(bool ok,string label){if(!ok)throw new Exception(label);}
Check(Overlap.Test(deck,cap,gap,area,out var h)&&Math.Abs(h.Area-.005)<1e-7&&!h.Opposite,"flush cap");
Check(!Overlap.Test(deck,Shift(cap,new(0,-.005f,0)),gap,area,out _),"recessed");
Check(!Overlap.Test(deck,new(deck.A,deck.B,-deck.C,1),gap,area,out _),"shared edge");
Check(!Overlap.Test(deck,new(deck.A,deck.B,Vector3.UnitY,1),gap,area,out _),"right angle");
Check(!Overlap.Test(deck,new(deck.A,deck.B,deck.A,1),gap,area,out _),"degenerate");
Check(Overlap.Test(deck,new(deck.A,deck.C,deck.B,1),gap,area,out h)&&h.Opposite,"reverse face");
Check(Overlap.Test(deck,Shift(deck,new(1,.0002f,0)),gap,area,out h)&&Math.Abs(h.Area-.5)<1e-7,"partial overlap");
foreach(var offset in new[]{new Vector3(3200,41,-4400),Vector3.Zero})
foreach(var angle in new[]{0f,.54f,1.5707964f}){
 var rot=Quaternion.CreateFromYawPitchRoll(.4f,angle,.91f);
 Vector3 Map(Vector3 x)=>offset+Vector3.Transform(x,rot);
 Triangle b=new(Map(deck.A),Map(deck.B),Map(deck.C),2);
 Check(Overlap.Test(b,b,gap,area,out h)&&Math.Abs(h.Area-2)<.002&&Vector3.Distance(h.Location,Map((deck.A+deck.B+deck.C)/3))<.002,"rotation or origin");
}
var rand=new Random(41);
var test=Enumerable.Range(0,240).Select(i=>Shift(deck with {Index=i},new(rand.NextSingle()*15,0,rand.NextSingle()*15))).ToArray();
var expected=new HashSet<(int,int)>();
for(int i=0;i<test.Length;i++)for(int j=i+1;j<test.Length;j++)
 if(Overlap.Test(test[i],test[j],gap,area,out _))expected.Add((i,j));
var tree=new SurfaceTree(test);
int checks=expected.Count;
tree.Compare(tree,gap,area,(a,b,h)=>Check(expected.Remove((Math.Min(a,b),Math.Max(a,b))),"unexpected or repeated pair"));
Check(expected.Count==0,"missing pairs");
int cross=0;
tree.Compare(new SurfaceTree(test.ToArray()),gap,area,(_,_,_)=>cross++);
Check(cross==checks*2+test.Length,"cross-mesh count");
Console.WriteLine($"Geometry tests passed. {checks} pairs matched exhaustive search, {cross} cross-mesh hits.");
if(args.Length==0)return;
if(args[0]=="lanes"){World.Lanes(args[1]);return;}
if(args[0]=="cover"){Cover.Run(args[1]);return;}
if(args[0]=="world"){World.Scan(args[1],args.Length>2?args[2]:null);return;}
if(args.Length!=2)throw new ArgumentException("input.bin output.tsv");
using var input=new BinaryReader(File.OpenRead(args[0]));
using var output=new StreamWriter(args[1]);
output.WriteLine("mesh\tface_a\tface_b\tarea_m2\tgap_m\tlocal_x\tlocal_y\tlocal_z\tfacing");
int count=0,faces=0,same=0,reverse=0;
while(input.BaseStream.Position<input.BaseStream.Length)
{
    int id=input.ReadInt32(),n=input.ReadInt32(),len=input.ReadInt32();
    if(n<0||len<0||len%3!=0||12L*n+4L*len>input.BaseStream.Length-input.BaseStream.Position)
        throw new InvalidDataException($"Bad record {id}");
    var vertices=new Vector3[n];
    for(int i=0;i<n;i++)vertices[i]=new(input.ReadSingle(),input.ReadSingle(),input.ReadSingle());
    var tris=new Triangle[len/3];
    Vector3 Read()=>vertices[input.ReadInt32()];
    for(int i=0;i<tris.Length;i++)tris[i]=new(Read(),Read(),Read(),i);
    var mesh=new SurfaceTree(tris);
    mesh.Compare(mesh,gap,area,(i,j,hit)=>{
        if(hit.Opposite)reverse++;else same++;
        var v=hit.Location;
        output.WriteLine($"{id}\t{i}\t{j}\t{hit.Area:G7}\t{hit.Gap:G5}\t{v.X}\t{v.Y}\t{v.Z}\t{(hit.Opposite?"reverse":"same")}");
    });
    faces+=tris.Length;count++;
}
Console.WriteLine($"{count} meshes, {faces} triangles, {same} same-facing and {reverse} opposing pairs.");

