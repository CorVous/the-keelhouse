"""Compare the previous reduced quay and current detail at identical course poses."""
from pathlib import Path
t=Path(__file__).resolve().parent
o=t/'Output'
s=(o/'PrismCost.cs.txt').read_text(encoding='utf8')
s=s[:s.index(' var orig42=')]+r'''
 var groups42=gs.Where(g=>g.GetLODs()[0].renderers.Any(r=>r&&(r.name.StartsWith("Bloom Planks ")||r.name.StartsWith("Bloom Landing oak ")||r.name.StartsWith("Holdfast - bank")))).ToArray();
 var orig42=new List<(LODGroup g,int j,MeshRenderer r,Mesh mesh)>();
 var type42=aspect.Assembly.GetType("Nightjar.KeelDistant");
 using(var prev42=(IDisposable)Activator.CreateInstance(type42,true)){
   type42.GetMethod("Install",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).Invoke(prev42,new object[]{groups42,Array.Empty<Renderer>()});
   foreach(var g42 in groups42){
    var lev42=g42.GetLODs();
    for(int k42=1;k42<lev42.Length;k42++)foreach(var r42 in lev42[k42].renderers){
     var m42=UnityEngine.Object.Instantiate(r42.GetComponent<MeshFilter>().sharedMesh);meshes.Add(m42);
     orig42.Add((g42,k42,(MeshRenderer)r42,m42));
    }
   }
 }
 if(groups42.Length!=17||orig42.Count!=54)throw new Exception("Originals "+groups42.Length+" "+orig42.Count);
 System.IO.File.WriteAllLines(outdir+"Before.tsv",orig42.Select(x=>string.Join("\t",x.g.name,x.j,x.r.name,x.mesh.GetIndexCount(0)/3)));
''' + s[s.index(' IDisposable scope=null;'):]
s=s.replace('"Rail2_2","ReverseHomes","Start","Orchard"','"Rail2_2","ReverseHomes","Start","Orchard","Water_Backwash","LineSound"')
(o/'CovePaired.cs.txt').write_text(s.replace('Output/PrismCost','Output/CovePaired'),encoding='utf8')
