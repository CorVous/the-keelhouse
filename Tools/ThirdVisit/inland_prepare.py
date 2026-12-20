"""InlandSave is the only writer. Make a trip in the open Keelhouse scene using Moor's controller and camera."""
from pathlib import Path
import sys
t=Path(__file__).resolve().parent
tag=sys.argv[1]
assert tag.startswith('Inland') and tag.isalpha()
m=(t/'Moor.cs.txt').read_text()
s=m[:m.index('bool pilot=')].replace('MoorTrial',tag)
s+=m[m.index('var walker='):m.index('  if(line=="Gale"){')]
s=s.replace(' if(pilot&&line!="Gale")continue;', ' if(line=="Gale")continue;')
s=s.replace('  if(pilot&&role!="work")continue;', '''  var part=System.IO.File.ReadAllLines("Tools/ThirdVisit/InlandCases.tsv").Skip(1).Select(x=>x.Split('\\t')).Single(x=>x[0]==key)[1];
  if(tag=="InlandPilot"&&part!="pilot")continue;''')
code=(t/('InlandBanks.cs.txt' if tag in ('InlandPilot','InlandBanks') else 'InlandTrace.cs.txt' if tag=='InlandTrace' else 'Inland.cs.txt')).read_text()
fit=(t/'InlandFit.cs.txt').read_text()
if tag=='InlandFinal':
 fit=fit.replace('reload=tag=="InlandAfter"', 'reload=true').replace('if(geometry7(m)!=System.IO.File.ReadAllText(expected))','if(geometry7(m)!=(u7<3?System.IO.File.ReadAllLines(directory+"InlandCast/Panels.tsv")[u7].Split((char)9)[2]:System.IO.File.ReadAllText(expected)))')
s=s.replace('var walker=',fit[:fit.index('if(preview||apply7||reload)')]+'var walker=').replace(' var foot=',fit[fit.index('if(preview||apply7||reload)'):]+'\n var foot=')
curve=(t.parents[1]/'Assets/Editor/Nightjar/Passage.cs').read_text()
curve=curve[curve.index('Vector3[] Curve(params'):curve.index('void Walkway(string')].replace('CeilToInt','Mathf.CeilToInt')
s=s.replace("dy=Mathf.Max(dy,Mathf.Abs(now.y-aim.y));", """if(offset==0&&order==1&&i%10==1)report.Add(string.Join("\\t","Sample",key,n,aim.x,aim.y,aim.z,now.y,now.y-aim.y));
      dy=Mathf.Max(dy,Mathf.Abs(now.y-aim.y));""")
s+=curve+code+'\n}\n}\n'
s+=m[m.index('}finally{UnityEngine.Object.DestroyImmediate(foot)'):m.index('System.IO.File.WriteAllLines(outdir+"Mesh.tsv"')]
s+='System.IO.File.WriteAllLines(outdir+"Path.tsv",report);\n'+(t/'InlandWrite.cs.txt').read_text()+'\n}finally{\n foreach(var kv in prev7)kv.Key.sharedMesh=kv.Value;foreach(var mm in mock7)UnityEngine.Object.DestroyImmediate(mm);\n'
s+=m[m.index(' UnityEngine.Object.DestroyImmediate(walker);'):].replace(',fixtures=meshes.Count','')
(t/'Output'/(tag+'.cs.txt')).write_text(s)

