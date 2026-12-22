"""Matched cost of canal street treatment. Use the installed LaceWalkD trial setup."""
from pathlib import Path
t=Path(__file__).resolve().parent
o=t/'Output'
def read(p):return p.read_text(encoding='utf-8-sig')
base=read(o/'LaceWalkD.cs.txt')
head=base[:base.index(' {\n  results.Clear();')]+read(t/'Costs/Turn.cs.txt')
tail=base[base.index('  System.IO.File.WriteAllLines(outdir+"SkylineViews.tsv"'):]

import sys
stage=sys.argv[1]
assert stage in ('Pilot','Reserve')
tag='CanalCost'+stage
sites=['Pier','Right'] if stage=='Pilot' else ['Arc','ReverseHomes','Orchard','Bank']
rule=read(t/'CanalRule.cs.txt').replace('static void','void')
if stage=='Pilot':rule=rule.replace('100f : k == 1 ? 155f : 220f','60f : k == 1 ? 110f : 180f')
body=r'''
 var names72=new[]{"Normal","Street","All","Full"};
 var sites72=new[]{$SITES};int rounds72=6,frames72=36;var capture72=new[]{0,-15,18};
 var owns=new List<Shader>();
 var pool88=scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<LODGroup>(true))
  .Where(g=>g&&g.gameObject.activeInHierarchy&&g.enabled&&g.lodCount>0).Distinct().ToArray();
 var eligible88=new List<(int idx,LODGroup group,LOD[] initial,LOD[] adjusted,float size,Vector3 origin)>();
 for(int i=2918;i<=2922;i++){
  var g=pool88[i];var tiers88=g.GetLODs();var arr=tiers88.ToArray();
  var sc=g.transform.lossyScale;
  ProtectCanals(arr,g.transform.TransformPoint(g.localReferencePoint),g.size*Mathf.Max(Math.Abs(sc.x),Mathf.Abs(sc.y),Mathf.Abs(sc.z)));
  if(arr[0].screenRelativeTransitionHeight==tiers88[0].screenRelativeTransitionHeight||tiers88.Any(l=>l.renderers.OfType<MeshRenderer>().Any(r=>pairs.ContainsKey(r))))throw new Exception("Check model "+i);
  eligible88.Add((i,g,tiers88,arr,g.size,g.localReferencePoint));
 }
 void Pick72(string profile88){
  foreach(var entry88 in eligible88){
   bool use88=profile88=="All"||profile88=="Street"&&entry88.idx==2921;
   var g=entry88.group;g.SetLODs(use88?entry88.adjusted:entry88.initial);
   g.size=entry88.size;g.localReferencePoint=entry88.origin;
  }
 }
 try{
'''
runner=read(t/'BollardRun.cs.txt')
runner=runner[runner.index('  var differences72='):runner.index(' }finally{')].replace('Standard','Normal').replace('Repeat','Full')
body=body.replace('$SITES',','.join('"'+k+'"' for k in sites))
(o/(tag+'.cs.txt')).write_text((head+rule+body+runner+' }finally{Pick72("Normal");}\n'+tail).replace('Tools/Visit/Output/bench/Output/LaceWalkD','Tools/ThirdVisit/Output/'+tag),encoding='utf8')
