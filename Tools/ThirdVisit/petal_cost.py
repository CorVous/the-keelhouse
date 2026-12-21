"""Matched cost of fan, court and bath treatment. Use the installed CanalWalkD trial setup."""
from pathlib import Path
t=Path(__file__).resolve().parent
o=t/'Output'
def read(p):return p.read_text(encoding='utf-8-sig')
base=read(o/'CanalWalkD.cs.txt')
head=base[:base.index(' {\n  results.Clear();')]+read(t/'Costs/Turn.cs.txt')
tail=base[base.index('  System.IO.File.WriteAllLines(outdir+"SkylineViews.tsv"'):]

import sys
stage=sys.argv[1]
assert stage in ('Pilot','Reserve')
tag='PetalCost'+stage
sites=['Pier','Bank'] if stage=='Pilot' else ['Arc','ReverseHomes','Orchard','Right']
rule=read(t/'PetalRule.cs.txt').replace('static void','void')

body=r'''
 var names72=new[]{"Normal","Shells","Bath","All","Full"};
 var sites72=new[]{$SITES};int rounds72=6,frames72=36;var capture72=new[]{0,-15,18};
 var owns=new List<Shader>();
 var pool88=scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<LODGroup>(true))
  .Where(g=>g&&g.gameObject.activeInHierarchy&&g.enabled&&g.lodCount>0).Distinct().ToArray();
 var eligible88=new List<(int idx,LODGroup group,LOD[] initial,LOD[] adjusted,float size,Vector3 origin)>();
 foreach(int i in new[]{777,778,779,2626,2732,2733,3101,3102,3103,3104,3105,3106,3107,3108,3109}){
  var g=pool88[i];var tiers88=g.GetLODs();var arr=tiers88.ToArray();
  var sc=g.transform.lossyScale;
  ProtectPetals(arr,g.transform.TransformPoint(g.localReferencePoint),g.size*Mathf.Max(Math.Abs(sc.x),Mathf.Abs(sc.y),Mathf.Abs(sc.z)));
  foreach(var raw in tiers88.Last().renderers.OfType<MeshRenderer>()){
   if(!pairs.TryGetValue(raw,out var mr91))continue;
   var mirror91=mirrors[mr91];var m91=mirror91.GetLODs();var adj91=m91.ToArray();
   for(int j=0;j<m91.Length;j++)adj91[j].screenRelativeTransitionHeight=arr[j].screenRelativeTransitionHeight;
   eligible88.Add((i,mirror91,m91,adj91,mirror91.size,mirror91.localReferencePoint));
  }
  eligible88.Add((i,g,tiers88,arr,g.size,g.localReferencePoint));
 }
 void Pick72(string profile88){
  foreach(var entry88 in eligible88){
   bool use88=profile88=="All"||profile88=="Shells"&&entry88.idx<3101||profile88=="Bath"&&entry88.idx>=3101;
   var g=entry88.group;g.SetLODs(use88?entry88.adjusted:entry88.initial);
   g.size=entry88.size;g.localReferencePoint=entry88.origin;
  }
 }
 try{
'''
runner=read(t/'BollardRun.cs.txt')
runner=runner[runner.index('  var differences72='):runner.index(' }finally{')].replace('Standard','Normal').replace('Repeat','Full')
body=body.replace('$SITES',','.join('"'+k+'"' for k in sites))
(o/(tag+'.cs.txt')).write_text((head+rule+body+runner+' }finally{Pick72("Normal");}\n'+tail).replace('Tools/Visit/Output/bench/Output/CanalWalkD','Tools/ThirdVisit/Output/'+tag),encoding='utf8')
