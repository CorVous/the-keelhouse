"""Retest loft rigging through combined meshes omitted by Tackle."""
from pathlib import Path
t=Path(__file__).resolve().parent
s=(t/'Rim.cs.txt').read_text(encoding='utf-8-sig')
v=(t/'Tackle.cs.txt').read_text(encoding='utf-8-sig')
p=s[:s.index('var re=new Dictionary')].replace("RimSaved","ShoalRope")
p+=v[:v.index(" var byR=")]
p+=v[v.index(' void Test(bool air7'):v.index(' foreach(bool air7 in new[]{true,false})')]
p+="""
 var rig=filters.Where(f=>new[]{"Rigging • Race","Rigging • Pull rod","Rigging • Shuttle","Rigging • Live flax","Slings Running line"}.Contains(f.sharedMesh.name)&&Math.Abs(f.GetComponent<MeshRenderer>().bounds.center.z+1479)<60).ToArray();
 var dist=UnityEngine.Object.FindObjectOfType<Nightjar.KeelDistance>();
 var district=dist.distant[521].GetComponent<MeshFilter>();
 if(district.sharedMesh.name!="Quarter 521")throw new Exception(district.name);
 var loft=sc.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<LODGroup>(true)).Where(g=>g.enabled&&g.gameObject.activeInHierarchy).ToArray();
 var standing=loft.Single(g=>g.name=="Long view 1364").GetLODs();
 var moving=loft.Single(g=>g.name=="Long view 1363").GetLODs();
 if(standing.Length!=4||moving.Length!=4||rig.Length!=5)throw new Exception("Rig membership "+rig.Length);
 int id7=0;
 // Project each actual array. Pose-dependent moving and fixed LOD thresholds differ.
 foreach(var tuple in new[]{(0,0),(0,1),(0,2),(0,3),(1,3),(2,3),(3,3),(3,4),(4,4)}){
   var selected=new List<MeshFilter>();
   if(tuple.Item1<4)selected.AddRange(standing[tuple.Item1].renderers.Select(r=>r.GetComponent<MeshFilter>()));
   else selected.Add(district);
   if(tuple.Item2<4)selected.AddRange(moving[tuple.Item2].renderers.Select(r=>r.GetComponent<MeshFilter>()));
   selected.AddRange(rig);
   Test(false,id7++,selected.ToArray());
 }
 Save("Shots",shots);Save("Swaps",swaps);Save("Items",report);
"""
p+=v[v.rindex('}finally{\n foreach(var x7'):]
import sys
if len(sys.argv)>1:
 name='ShoalTable'+sys.argv[1]
 assert name in ('ShoalTablePrior','ShoalTableTrial','ShoalTableApply','ShoalTableSaved')
 def text7(file):return (t/(file+'.cs.txt')).read_text(encoding='utf-8-sig')
 p=p.replace('"ShoalRope"','"'+name+'"').replace(' void Test(bool',text7("ShoalTable")+'\n void Test(bool')
 p=p.replace('  }finally{cam.RemoveCommandBuffer',text7("ShoalAngles")+'\n  }finally{cam.RemoveCommandBuffer')
 p=p.replace('}finally{\n foreach(var x7',' Save("Views",rows);\n'+text7('ShoalApply')+'\n}finally{\n foreach(var x7')
else:name='ShoalRope'
p+='\n'+s[s.index(' cam.targetTexture=null;RenderTexture.active=prior;'):s.index('return new{sc.isDirty')]+'return new{sc.isDirty,photos=rows.Count,items=report.Count};'
(t/'Output'/(name+'.cs.txt')).write_text(p,encoding='utf-8')

