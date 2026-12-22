"""Matched cost of fan, court and bath treatment. Use the installed PetalWalkD trial setup."""
from pathlib import Path
t=Path(__file__).resolve().parent
o=t/'Output'
def read(p):return p.read_text(encoding='utf-8-sig')
base=read(o/'PetalWalkD.cs.txt')
head=base[:base.index(' {\n  results.Clear();')]+read(t/'Costs/Turn.cs.txt')
tail=base[base.index('  System.IO.File.WriteAllLines(outdir+"SkylineViews.tsv"'):]

tag='PetalPairs'
sites=['ReverseOrchard','Rail0_9','Sound','LineSound','ReverseNursery','Bank']
rule=''
body=r'''
 var names72=new[]{"Normal","Canal","Full"};
 var sites72=new[]{$SITES};int rounds72=6,frames72=36;var capture72=new[]{0,-15,18};
 var owns=new List<Shader>();
 var pool88=scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<LODGroup>(true))
  .Where(g=>g&&g.gameObject.activeInHierarchy&&g.enabled&&g.lodCount>0).Distinct().ToArray();
 var eligible88=new List<(int idx,LODGroup group,LOD[] initial,LOD[] adjusted,float size,Vector3 origin)>();
 foreach(int i in new[]{777,778,779,2626,2732,2733,3101,3102,3103,3104,3105,3106,3107,3108,3109}){
  var g=pool88[i];var tiers88=g.GetLODs();var arr=tiers88.ToArray();
  var sc=g.transform.lossyScale;
  var row93=System.IO.File.ReadLines("Tools/ThirdVisit/Evidence/Petal/PetalReserve/Transitions.tsv").Single(l=>l.StartsWith(i+"\t")).Split('\t');
  var old93=row93[2].Split(' ').Select(float.Parse).ToArray();var current93=row93[3].Split(' ').Select(float.Parse).ToArray();
  float diameter93=g.size*Mathf.Max(Math.Abs(sc.x),Mathf.Abs(sc.y),Mathf.Abs(sc.z));
  if(row93[1]!=g.name||arr.Length!=old93.Length)throw new Exception("Wrong group "+i);
  for(int h=0;h<arr.Length;h++){
   if(Math.Abs(arr[h].screenRelativeTransitionHeight-diameter93/current93[h])>.00001f)throw new Exception("Range "+i+" "+h);
   arr[h].screenRelativeTransitionHeight=diameter93/old93[h];
  }
  foreach(var raw in tiers88.Last().renderers.OfType<MeshRenderer>()){
   if(!pairs.TryGetValue(raw,out var mr91))continue;
   var mirror91=mirrors[mr91];var m91=mirror91.GetLODs();var adj91=m91.ToArray();
   for(int j=0;j<m91.Length;j++)adj91[j].screenRelativeTransitionHeight=arr[j].screenRelativeTransitionHeight;
   eligible88.Add((i,mirror91,m91,adj91,mirror91.size,mirror91.localReferencePoint));
  }
  eligible88.Add((i,g,tiers88,arr,g.size,g.localReferencePoint));
 }
 if(eligible88.Count!=24)throw new Exception("Wrong number of groups");
 void Pick72(string profile88){
  foreach(var entry88 in eligible88){
   bool use88=profile88=="Canal";
   var g=entry88.group;g.SetLODs(use88?entry88.adjusted:entry88.initial);
   g.size=entry88.size;g.localReferencePoint=entry88.origin;
  }
 }
 try{
'''
runner=read(t/'BollardRun.cs.txt')
runner=runner[runner.index('  var differences72='):runner.index(' }finally{')].replace('Standard','Normal').replace('Repeat','Full')
body=body.replace('$SITES',','.join('"'+k+'"' for k in sites))
(o/(tag+'.cs.txt')).write_text((head+rule+body+runner+' }finally{Pick72("Normal");}\n'+tail).replace('Tools/Visit/Output/bench/Output/PetalWalkD','Tools/ThirdVisit/Output/'+tag),encoding='utf8')
