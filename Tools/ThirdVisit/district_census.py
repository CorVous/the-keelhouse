"""Check district membership and the cost of each constituent tier."""
from pathlib import Path
import sys
t=Path(__file__).resolve().parent
o=t/'Output'
stage='Sounding'
s=(t/'WalkProfiles.cs.txt').read_text(encoding='utf-8-sig')
a=s.index(' // Set the same bias')
b=s.index(' }finally{foreach(var entry7 in restoredLevels)',a)
ref=r'''
 var owners98=new Dictionary<Renderer,(int idx,int tier)>();
 for(int idx=0;idx<pool.Length;idx++)
 for(int k=0;k<members[idx].Length;k++)
 foreach(var r in members[idx][k].renderers)if(r)owners98[r]=(idx,k);
 var census98=new List<string>{"id\tgroup\ttier\tdistance\tcut\ttriangles\tshown\tmesh\tname\tmat\tcenter\tbounds"};
 var inventory98=new List<string>{"id\tmat\tnear\tfar\tsourceNear\tx\ty\tz\tmerged\tmembers\tgroups\tunowned\tmissing\tfirst\tlast"};
 int Count98(Renderer r){
  var mesh98=r.GetComponent<MeshFilter>()?.sharedMesh;
  if(!mesh98)return 0;
  return Enumerable.Range(0,mesh98.subMeshCount).Sum(x=>(int)(mesh98.GetIndexCount(x)/3));
 }
 for(int id=0;id<centers.Length;id++){
  var cc=centers[id];var district98=new HashSet<Renderer>();var groups98=new HashSet<int>();
  int unowned=0;
  void Row98(Renderer r,bool proxy){
   var k=owners98.TryGetValue(r,out var value98)?value98:(-1,-1);
   int idx=k.Item1,lvl=k.Item2;
   if(idx>=0)groups98.Add(idx);else if(!proxy)unowned++;
   var off98=idx<0?-1:Vector3.Distance(cc,centersLocal[idx]);
   var cut98=idx<0?-1:sizes[idx]/members[idx][lvl].screenRelativeTransitionHeight/(2*Mathf.Tan(57.5f*Mathf.Deg2Rad));
   census98.Add(string.Join("\t",id,idx,lvl,off98,cut98,Count98(r),Shown(r)!=r,r.GetComponent<MeshFilter>()?.sharedMesh?.name,r.name,r.sharedMaterial?.name,r.bounds.center.ToString("F2"),r.bounds.size.ToString("F2")));
  }
  Row98(distant[id],true);
  for(int j=starts[id];j<starts[id+1];j++){
   var raw98=driver.details[j];district98.Add(raw98);Row98(raw98,false);
  }
  int misses=groups98.Sum(x=>members[x].SelectMany(l=>l.renderers).Count(r=>!district98.Contains(r)));
  inventory98.Add(string.Join("\t",id,distant[id].sharedMaterial?.name,Mathf.Sqrt(enterSquared[id]),Mathf.Sqrt(leaveSquared[id]),Mathf.Sqrt(driver.enterSquared[id]),cc.x,cc.y,cc.z,Count98(distant[id]),district98.Count,groups98.Count,unowned,misses,groups98.Sum(x=>members[x][0].renderers.Where(r=>r).Sum(Count98)),groups98.Sum(x=>members[x].Last().renderers.Where(r=>r).Sum(Count98))));
 }
 System.IO.File.WriteAllLines(outdir+"Districts.tsv",inventory98);
 System.IO.File.WriteAllLines(outdir+"Census.tsv",census98);
'''
(o/(stage+'.cs.txt')).write_text((s[:a]+ref+s[b:]).replace('WalkProfiles',stage),encoding='utf8')
