"""Isolate the nine static batches where the editor creates the batch before the build callback."""
from pathlib import Path
t=Path(__file__).resolve().parent
o=t/'Output'
s=(o/'FluteWalk.cs.txt').read_text(encoding='utf-8-sig').replace('FluteWalk','BathAudit')
a=' System.IO.File.WriteAllText(outdir+"Aspects.txt"'
pos=s.index('\n',s.index(a))
s=s[:pos]+r'''
 var bath=new HashSet<string>(Enumerable.Range(1220,9).Select(x=>"Long view "+x));
 var cases=pairs.Where(kv=>bath.Contains(kv.Key.name)).ToArray();
 if(cases.Length!=9)throw new Exception("Missing static group");
 var dataBath=new List<string>{"renderer\tgroup\tbuild_mesh\tbuild_faces\tbatch_mesh\tbatch_submesh\tbatch_faces\tbatch_count\tmirror_cutoffs\tgroup_cutoffs"};
 foreach(var pair in cases){
  var m=pair.Key.GetComponent<MeshFilter>().sharedMesh;
  var bat=pair.Value.GetComponent<MeshFilter>().sharedMesh;
  int sub=pair.Value.subMeshStartIndex;
  if(sub<0||sub>=bat.subMeshCount)throw new Exception("Bad submesh");
  var master=gs.Single(g=>g.GetLODs().Last().renderers.Contains(pair.Key));
  string CutsBath(LODGroup g)=>string.Join(" ",g.GetLODs().Select(l=>g.size*g.transform.lossyScale.x/l.screenRelativeTransitionHeight));
  dataBath.Add(string.Join("\t",pair.Key.name,master.name,m.name,m.GetIndexCount(0)/3,bat.name,sub,bat.GetIndexCount(sub)/3,bat.subMeshCount,CutsBath(mirrors[pair.Value]),CutsBath(master)));
 }
 System.IO.File.WriteAllLines(outdir+"Batches.tsv",dataBath);
 // Only substitute the renderer in the local visibility list. Keep the
 // original level group, material, transforms and the district controller.
 foreach(var x in live)for(int z=0;z<x.p.Length;z++)
 foreach(var pair in cases)if(pair.Value==x.p[z]){
    pair.Value.forceRenderingOff=true;
    x.p[z]=pair.Key;
    pair.Key.forceRenderingOff=false;
 }
 details=live.SelectMany(x=>x.p).ToArray();
''' +s[pos:]
s=s.replace('if(new[]{"WCloth58","RQuay10"','if(new[]{"RShore22","RCloth9","WQuay62","RCloth24","RRoad47","RStair36","RShore32","WCloth58","RQuay10"')
(o/'BathAudit.cs.txt').write_text(s,encoding='utf-8')

