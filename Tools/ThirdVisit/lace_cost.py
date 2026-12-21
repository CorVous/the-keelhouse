"""Check the available margin inside existing LOD levels. Temporary diagnostic only."""
from pathlib import Path
import sys,shutil,csv,statistics as st,collections
t=Path(__file__).resolve().parent
o=t/'Output'
def read(p):return p.read_text(encoding='utf-8-sig')
base=read(o/'EdgeWalkD.cs.txt')
head=base[:base.index(' {\n  results.Clear();')]+read(t/'Costs/Turn.cs.txt')
tail=base[base.index('  System.IO.File.WriteAllLines(outdir+"SkylineViews.tsv"'):]
runner=read(t/'BollardRun.cs.txt').replace('Standard','Normal').replace('Repeat','Full')
tag='Lace'
sites=['Start','Water_Backwash','Rail0_9','LineSound','ReverseNursery','Pier','Right','Orchard','Bank','Arc','ReverseHomes']
names=['Normal','Before','Fit','Move','Full']
body=r'''
 var attached=new Dictionary<MeshRenderer,Material[]>();
 var owns=new List<Shader>();var made=new List<Material>();
 var oldAsync=ShaderUtil.allowAsyncCompilation;
 var sites72=new[]{$SITES};int rounds72=6,frames72=36;var capture72=new[]{0,-15,18};
 var names72=new[]{$MODES};
 var changes91=new List<(LODGroup g,LOD[] l,LOD[] revised,float size,Vector3 pt,bool meridian)>();
 var pool91=scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<LODGroup>(true))
  .Where(g=>g&&g.gameObject.activeInHierarchy&&g.enabled&&g.lodCount>0).Distinct().ToArray();
 var changes75=System.IO.File.ReadAllLines("Tools/ThirdVisit/Evidence/Widen/Proof/Changes.tsv");
 foreach(var line75 in changes75){
  var col75=line75.Split('\t');var group75=pool91[int.Parse(col75[0])];
  if(group75.name!=col75[1])throw new Exception("Group order "+group75.name);
  var levels75=group75.GetLODs();var edits75=col75[2].Split(' ').Select(s=>s=="Infinity"?float.PositiveInfinity:float.Parse(s)).ToArray();
  if(col75[2]==col75[3])continue;
  var copies75=levels75.SelectMany(l=>l.renderers).OfType<MeshRenderer>().Where(r=>r&&pairs.ContainsKey(r)).Select(r=>pairs[r]).Where(mirrors.ContainsKey).Select(r=>mirrors[r]).Distinct();
  var track75=levels75[0].renderers.Any(r=>r&&r.name.Contains(" meridian "));
  foreach(var g in copies75.Concat(new[]{group75})){
   var l=g.GetLODs();var rev=l.ToArray();
   var sc=g.transform.lossyScale;
   float span=g.size*Mathf.Max(Mathf.Abs(sc.x),Mathf.Abs(sc.y),Mathf.Abs(sc.z));
   for(int j=0;j<rev.Length;j++)rev[j].screenRelativeTransitionHeight=span/edits75[j];
   changes91.Add((g,l,rev,g.size,g.localReferencePoint,track75));
  }
 }
 void ProtectLace(LOD[] levels, Vector3 center, float size)
{
    float reach = 0;
    int valves = 0;
    foreach (var part in levels[0].renderers)
    {
        if (!part) continue;
        if (part.name.StartsWith("Bloom Lace valve ", StringComparison.Ordinal)) valves++;
        var box = part.bounds;
        var d = box.center - center;
        var edge = new Vector3(Mathf.Abs(d.x), Mathf.Abs(d.y), Mathf.Abs(d.z)) + box.extents;
        reach = Mathf.Max(reach, edge.magnitude);
    }
    if (valves == 0) return;
    for (int k = 0; k < levels.Length; k++)
    {
        float margin = k == 0 ? 142f : k == levels.Length - 1 ? 238f * Mathf.Sqrt(valves) : 200f;
        float distance = (reach + margin) * 2.98f;
        levels[k].screenRelativeTransitionHeight = Mathf.Min(levels[k].screenRelativeTransitionHeight, size / distance);
    }
}
 var changes78=new List<(LODGroup g,LOD[] l,LOD[] revised,float size,Vector3 pt)>();
 var newModels78=new Dictionary<MeshFilter,Mesh>();
 foreach(var g in pool91){
  var l=g.GetLODs();
  if(!l[0].renderers.Any(r=>r&&r.name.StartsWith("Bloom Lace stair mantle ")))continue;
  var rev=l.ToArray();
  var sc=g.transform.lossyScale;
  float span=g.size*Mathf.Max(Mathf.Abs(sc.x),Mathf.Abs(sc.y),Mathf.Abs(sc.z));
  ProtectLace(rev,g.transform.TransformPoint(g.localReferencePoint),span);
  changes78.Add((g,l,rev,g.size,g.localReferencePoint));
  foreach(var r in l[1].renderers){
   if(pairs.ContainsKey((MeshRenderer)r))throw new Exception("Mirror");
   var mf=r.GetComponent<MeshFilter>();
   newModels78[mf]=mf.sharedMesh;
  }
 }
 if(changes78.Count!=7||newModels78.Count!=12)throw new Exception("Lace group count "+changes78.Count+" "+newModels78.Count);
 void Pick72(string name){
  foreach(var kv in newModels78)kv.Key.sharedMesh=name=="Fit"?initial78[kv.Key]:kv.Value;
  foreach(var q in changes78){
   q.g.SetLODs(name=="Fit"||name=="Move"?q.revised:q.l);q.g.size=q.size;q.g.localReferencePoint=q.pt;
  }
  foreach(var q in changes91){
   q.g.SetLODs(name=="Before"?q.revised:q.l);q.g.size=q.size;q.g.localReferencePoint=q.pt;
  }
 }
 try{
  ShaderUtil.allowAsyncCompilation=false;
'''
runner=runner[runner.index('  var differences72='):].replace(' }finally{',' }finally{\n  Pick72("Normal");')
def quote(s):return ','.join('"'+x+'"' for x in s)
s=(head+body.replace('$SITES',quote(sites)).replace('$MODES',quote(names))+runner+'\n'+tail).replace('Tools/Visit/Output/bench/Output/EdgeWalkD','Tools/ThirdVisit/Output/Tiers'+tag)
s=s.replace(' var aspect=AppDomain',"""
 var initial78=gs.Where(gr=>gr&&gr.enabled&&gr.lodCount>1&&gr.GetLODs()[0].renderers.Any(r=>r&&r.name.StartsWith("Bloom Lace stair mantle ")))
  .SelectMany(gr=>gr.GetLODs()[1].renderers).Where(r=>r).Select(r=>r.GetComponent<MeshFilter>()).Distinct().ToDictionary(x=>x,x=>x.sharedMesh);
 var aspect=AppDomain""")
(o/('Tiers'+tag+'.cs.txt')).write_text(s,encoding='utf8')

