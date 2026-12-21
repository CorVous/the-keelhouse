"""Check the available margin inside existing LOD levels. Temporary diagnostic only."""
from pathlib import Path
import sys,shutil,csv,statistics as st,collections
t=Path(__file__).resolve().parent
o=t/'Output'
def read(p):return p.read_text(encoding='utf-8-sig')
base=read(o/'OakRepeatD.cs.txt')
head=base[:base.index(' {\n  results.Clear();')]+read(t/'Costs/Turn.cs.txt')
tail=base[base.index('  System.IO.File.WriteAllLines(outdir+"SkylineViews.tsv"'):]
runner=read(t/'BollardRun.cs.txt').replace('Standard','Normal').replace('Repeat','Full')
tag='Edge'
sites=['Pier','Right','Arc','ReverseHomes','Rain','ReverseBottom','Bank']
names=['Normal','Edge','Walk','Full']
body=r'''
 var attached=new Dictionary<MeshRenderer,Material[]>();
 var owns=new List<Shader>();var made=new List<Material>();
 var oldAsync=ShaderUtil.allowAsyncCompilation;
 var sites72=new[]{$SITES};int rounds72=6,frames72=36;var capture72=new[]{0,-15,18};
 var names72=new[]{$MODES};
 var changes91=new List<(LODGroup g,LOD[] l,LOD[] revised,float size,Vector3 pt,bool meridian)>();
 var pool91=scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<LODGroup>(true))
  .Where(g=>g&&g.gameObject.activeInHierarchy&&g.enabled&&g.lodCount>0).Distinct().ToArray();
 var changes75=System.IO.File.ReadAllLines("Tools/ThirdVisit/Output/WidenProof/Changes.tsv");
 foreach(var line75 in changes75){
  var col75=line75.Split('\t');var group75=pool91[int.Parse(col75[0])];
  if(group75.name!=col75[1])throw new Exception("Group order "+group75.name);
  var levels75=group75.GetLODs();var edits75=col75[3].Split(' ').Select(s=>s=="Infinity"?float.PositiveInfinity:float.Parse(s)).ToArray();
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
 void Pick72(string name){
  foreach(var q in changes91){
   q.g.SetLODs(name=="Edge"||name=="Walk"&&!q.meridian?q.revised:q.l);q.g.size=q.size;q.g.localReferencePoint=q.pt;
  }
 }
 try{
  ShaderUtil.allowAsyncCompilation=false;
'''
runner=runner[runner.index('  var differences72='):].replace(' }finally{',' }finally{\n  Pick72("Normal");')
def quote(s):return ','.join('"'+x+'"' for x in s)
s=(head+body.replace('$SITES',quote(sites)).replace('$MODES',quote(names))+runner+'\n'+tail).replace('Tools/Visit/Output/bench/Output/OakRepeatD','Tools/ThirdVisit/Output/Tiers'+tag)
(o/('Tiers'+tag+'.cs.txt')).write_text(s,encoding='utf8')
if 'audit' in sys.argv:
 code=read(t/'loft.py')
 exec(code[code.index('def audit('):code.index("if 'probe' in")].replace("'Loft'","'Tiers'"))
 audit(tag,len(sites),6,36)

