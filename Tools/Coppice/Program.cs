using System.Numerics;
using static System.Numerics.Vector3;
using static System.MathF;
using V=System.Numerics.Vector3;

var d="Output/";
var tasks=File.ReadAllLines(d+"Targets.tsv").Select(x=>x.Split('\t')).ToArray();
var summaries=new string[tasks.Length];
Parallel.For(0,tasks.Length,new ParallelOptions{MaxDegreeOfParallelism=4},ix=>{
 var input=tasks[ix];string key=input[0];float span=float.Parse(input[3]);
 using var r=new BinaryReader(File.OpenRead(d+key+".raw"));
 int n=r.ReadInt32(),nt=r.ReadInt32()/3;
 bool foot=input[1].StartsWith("Bank ")||input[1].StartsWith("Root ")||input[1].StartsWith("Reef ");
 var pos=new V[n];var seen=new Dictionary<V,int>();var src=new int[n];var parent=new int[n];
 var longSide=new bool[n];var locked=new bool[n];var neighbours=new HashSet<int>[n];var around=new HashSet<int>[n];
 var planes=new List<(V p,V normal)>[n];
 for(int i=0;i<n;i++){
  V p=pos[i]=new(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
  if(!seen.TryGetValue(p,out int k)){
   seen.Add(p,k=i);neighbours[k]=new();around[k]=new();planes[k]=new();
  }
  src[i]=k;parent[i]=i;
 }
 int Find(int a){while(parent[a]!=a){parent[a]=parent[parent[a]];a=parent[a];}return a;}
 var faces=new int[nt][];var normals=new V[nt];
 var edges=new Dictionary<(int,int),int>();
 for(int i=0;i<nt;i++){
  var t=faces[i]=new[]{src[r.ReadInt32()],src[r.ReadInt32()],src[r.ReadInt32()]};
  var normal=Cross(pos[t[1]]-pos[t[0]],pos[t[2]]-pos[t[0]]);
  if(normal.LengthSquared()<1e-16f){foreach(int a in t)locked[a]=true; continue;}
  normals[i]=Normalize(normal);
  // Keep flat bearing pads in place, including feet above the local trench.
  if(foot&&pos[t[0]].Y< -2&&pos[t[0]].Y==pos[t[1]].Y&&pos[t[1]].Y==pos[t[2]].Y)
   foreach(int a in t)locked[a]=true;
  for(int j=0;j<3;j++){
   int a=t[j],b=t[(j+1)%3];
   if(foot&&Abs(pos[a].Y-pos[b].Y)>6f)longSide[a]=longSide[b]=true;
   around[a].Add(i);neighbours[a].Add(b);neighbours[b].Add(a);
   planes[a].Add((pos[a],normals[i]));
   parent[Find(a)]=Find(b);
   var e=a<b?(a,b):(b,a);edges[e]=edges.GetValueOrDefault(e)+1;
  }
 }
 foreach(var (e,m)in edges)if(m!=2)locked[e.Item1]=locked[e.Item2]=true;
 var components=seen.Values.GroupBy(Find).Select(g=>g.ToArray()).ToArray();
 int[] group=new int[n],left=new int[n];float[] size=new float[n];
 foreach(var g in components){
  int root=g[0];left[root]=g.Length;
  var low=pos[root];var high=low;
  foreach(int j in g){group[j]=root;low=V.Min(low,pos[j]);high=V.Max(high,pos[j]);}
  size[root]=Distance(low,high);
  // Preserve the bounds of every component.
  for(int axis=0;axis<3;axis++){
   locked[g.MinBy(j=>pos[j][axis])]=true;
   locked[g.MaxBy(j=>pos[j][axis])]=true;
  }
 }
 // Only contract existing edges onto an existing endpoint. Every displaced
 // vertex carries its initial face planes through all subsequent changes.
 float tolerance=foot?.88f:input[1].Contains("stockade")?.16f:.42f;
 var jump=new float[n];float worst=0,travel=0;
 int remain=nt;int[] remap=Enumerable.Range(0,n).ToArray();
 bool Can(int a,int b){
  if(locked[a]||left[group[a]]<=6||!neighbours[a].Contains(b))return false;
  if(neighbours[a].Count<3||neighbours[b].Count<3)return false;
  int common=0;
  foreach(int c in neighbours[a])if(neighbours[b].Contains(c))common++;
  if(common!=2)return false;
  int links=0;
  foreach(int i in around[a]){
   var f=faces[i];
   if(f.Contains(b)){links++;continue;}
   V p=pos[f[0]==a?b:f[0]],q=pos[f[1]==a?b:f[1]],s=pos[f[2]==a?b:f[2]];
   var normal=Cross(q-p,s-p);float length=normal.Length();
   if(length<1e-8f || Dot(normal,normals[i])<.52f*length)return false;
  }
  return links==2;
 }

 float Score(int a,int b,out float err){
  err=0;
  float length=Distance(pos[a],pos[b]);
  float tol=Min(longSide[a]?.175f:tolerance,size[group[a]]*.08f);
  if(longSide[a]&&pos[a].Y!=pos[b].Y)return 1e9f;
  if(length+jump[a]>Min(size[group[a]]*.35f,tolerance*9))return 1e9f;
  foreach(var (p,normal) in planes[a]){
   err=Max(err,Abs(Dot(pos[b]-p,normal)));if(err>tol)return 1e9f;
  }
  return err+.036f*length;
 }
 for(int pass=0;pass<18;pass++){
  var choices=new List<(float score,int a,int b)>();
  foreach(int a in seen.Values){
   if(locked[a]||remap[a]!=a)continue;
   (float score,int a,int b) best=(1e9f,a,-1);
   foreach(int b in neighbours[a]){
    float score=Score(a,b,out _);
    if(score<best.score&&Can(a,b))best=(score,a,b);
   }
   if(best.b>=0)choices.Add(best);
  }
  if(choices.Count==0)break;
  choices.Sort();int done=0;
  foreach(var (cost,a,b)in choices){
   if(remap[b]!=b||!Can(a,b)||Score(a,b,out var err)>cost+.00001f)continue;
   var na=neighbours[a];var nb=neighbours[b];
   foreach(int i in around[a]){
    var f=faces[i];
    if(f.Contains(b)){
     foreach(int k in f)if(k!=a)around[k].Remove(i);
     faces[i]=null;remain--;
    }else{
     f[Array.IndexOf(f,a)]=b;
     around[b].Add(i);
    }
   }
   foreach(int k in na){
    neighbours[k].Remove(a);
    if(k==b)continue;
    // A shared neighbour whose only incident faces are the removed pair
    // is retained by the other incident face of the manifold.
    neighbours[k].Add(b);nb.Add(k);
   }
   remap[a]=b;planes[b].AddRange(planes[a]);left[group[a]]--;
   longSide[b]|=longSide[a];jump[b]=Max(jump[b],jump[a]+Distance(pos[a],pos[b]));
   worst=Max(worst,err);travel=Max(jump[b],travel);done++;
  }
  if(done==0)break;
 }
 int Resolve(int j){while(remap[j]!=j)j=remap[j];return j;}
 int[] ids=src.Select(Resolve).ToArray();
 if(components.Any(g=>g.Select(Resolve).Distinct().Count()!=left[group[g[0]]]))throw new Exception(key);
 using var w=new BinaryWriter(File.Create(d+key+".map"));
 foreach(int v in ids)w.Write(v);
 summaries[ix]=string.Join("\t",key,nt,remain,components.Length,worst,travel,span,input[1]);
});
File.WriteAllLines(d+"Built.tsv",summaries);
Console.WriteLine($"{tasks.Length} meshes");
