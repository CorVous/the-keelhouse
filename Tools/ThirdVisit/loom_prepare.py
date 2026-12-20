"""New views of all Hearth homes, stalls, Lace and Molt groups and two causeways."""
from pathlib import Path
import sys,subprocess
t=Path(__file__).resolve().parent
o=t/'Output'
tag=sys.argv[1]
assert tag in ('LoomOld','LoomNew','LoomWalk')
base='SillWalk' if tag=='LoomWalk' else 'SillOld'
subprocess.run([sys.executable,'-B',str(t/'sill_prepare.py'),base],check=True)
s=(o/(base+'.cs.txt')).read_text(encoding='utf-8-sig').replace('Output/'+base,'Output/'+tag)
if base=='SillOld':
 a=s.index('    var test9=')
 b=s.index('var scenes21=',a)
 s=s[:a]+r'''    var test9=new[]{1066,1067,1068,1096,1671,2747,2760,3210};
    var prefixes22=new[]{"Hearth Roof and frame ","Hearth Stall ","Hearth Workshop ","Hearth Living room ","Wash Lace ","Wash Molt ","Wash Needle causeway rails "};
    var all9=Enumerable.Range(0,members.Length).Where(i=>members[i][0].renderers.Any(r=>prefixes22.Any(p=>r.name.StartsWith(p,StringComparison.Ordinal)))).ToArray();
    if(all9.Length!=74)throw new Exception("Unexpected roster "+all9.Length);
    var district22=Enumerable.Range(0,live.Count).SelectMany(i=>live[i].p.Select(r=>new{r,i})).ToLookup(x=>x.r,x=>x.i);
    var map22=new List<string>{"id\tlevel\tname\tquarter\tmaterial\tmesh\tcenter\tsize\tentry\texit\tfaces"};
    '''+s[b:]
 s=s.replace('models9.Add(string.Join',r'''var owner22=district22[Shown(r)].DefaultIfEmpty(-1).Single();
      var far22=owner22<0?null:distant[owner22];
      map22.Add(string.Join("\t",idx9,k,r.name,owner22,far22?far22.sharedMaterial.name:"",far22?far22.GetComponent<MeshFilter>().sharedMesh.name:"",far22?centers[owner22].ToString():"",far22?far22.bounds.size.ToString():"",far22?Mathf.Sqrt(enterSquared[owner22]):0f,far22?Mathf.Sqrt(leaveSquared[owner22]):0f,far22?far22.GetComponent<MeshFilter>().sharedMesh.GetIndexCount(0)/3:0));
      models9.Add(string.Join''')
 s=s.replace('System.IO.File.WriteAllLines(outdir+"Models.tsv"','System.IO.File.WriteAllLines(outdir+"Districts.tsv",map22); System.IO.File.WriteAllLines(outdir+"Models.tsv"')
 s=s.replace('float fov9=new[]','if(lev9[k].screenRelativeTransitionHeight==0)continue;float fov9=new[]')
 s=s.replace('26,-53,129,169,-109,4,68,106,197,247,269','9,-64,141,178,-120,33,82,113,208,259,289')
 s=s.replace('2f,-8f,4f,-14f,-3f,9f,-29f,-43f,-16f,-32f,-1f','-1f,-8f,-3f,-9f,-2f,4f,-26f,-36f,-20f,-31f,-1f')
 s=s.replace('||idx9==2653||','||')
else:
 s=s.replace('if(new[]{"WQuay56","RShore82"', 'if(new[]{"RYera14","WCloth77","RCloth6","RCloth13","WStair37","WCrane11","WCloth48","WCloth51","WCloth74","WShore72","WQuay56","RShore82"')
(o/(tag+'.cs.txt')).write_text(s,encoding='utf-8')

