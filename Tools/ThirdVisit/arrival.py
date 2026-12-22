"""Counterbalance the first six sights without modifying the benchmark or averaging into it."""
from pathlib import Path
import sys,statistics
p=Path(__file__).parent
keys=['Intake','Lark','ReverseCrest','Water_Backwash','Diving','Arc']
tag='Arrival'
source='LarkD'
if sys.argv[2:]==['Draft']:
    keys=['Pier','ReverseHarp','Lark','Ivory','ReverseCrest','Water_Backwash','Water_Down','Arc']
    tag='DraftReturn'
    source='DraftD'
if sys.argv[2:]==['Stay']:
    keys=['ReverseFleece','LineReturn','Rail2_2','Lark','Pier','Water_Backwash','ReverseCrest','Arc']
    tag='StayReturn'
    source='StayD'
if sys.argv[2:]==['Grove']:
    keys=['West','ReverseCrest','Backwash','Arc','Orchard','Water_Backwash','Pier','Homes']
    tag='GroveReturn'
    source='GroveD'
if sys.argv[2:]==['Truss']:
    keys=['Intake','Lark','ReverseCrest','Water_Backwash','Diving','Arc','Pier','ReverseCanal']
    tag='TrussReturn'
    source='TrussWalkD'
n=len(keys)
if sys.argv[1]=='prepare':
    text=(p/'Output'/f'{source}.cs.txt').read_text(encoding='utf8')
    i=text.index(' var trial=repeatTurns?')
    j=text.index(' bool reverse=repeatTurns?',i)
    k=text.index('  if(results.Count!=4836)',j)
    end=text.index('  System.IO.File.WriteAllLines(outdir+"SkylineViews.tsv"',k) if source=='TrussWalkD' else text.index(' }finally{scope?.Dispose()',k)
    select=','.join('"'+key+'"' for key in keys)
    code=text[:i]+f''' var wheel=new[]{{{select}}};
 for(int run=0;run<{n};run++){{
 var trial=Enumerable.Range(0,{n}).Select(j=>views.Single(x=>x[0]==wheel[(run+j)%{n}])).ToArray();
'''+text[j:k].replace('var key=repeatTurns?v[0]+"_"+run:v[0];','var key=run+"_"+v[0];')+'  if(results.Count!='+str(n*n*39)+')return "Wrong arrival count";\n }\n'+text[end:]
    if source in ('DraftD','StayD','GroveD'):
        code=code.replace('bool reverse=repeatTurns?run%2==1:backwards;', 'bool reverse=run%2==1;')
    if source=='GroveD':
        code=code.replace(' var wheel=new[]', ''' var checks=new List<string>{"run_view\\tangle\\tdistrict_active\\tintersecting_bounds"};
 var trunks=gs.Where(g=>g.name.StartsWith("Bloom White trunks")).ToArray();
 var wheel=new[]''').replace('  for(int i=0;i<4;i++)cam.Render();','''  foreach(int yaw in new[]{-11,0,11}){
    host.transform.rotation=Quaternion.AngleAxis(yaw,Vector3.up)*heading;
    var planes=GeometryUtility.CalculateFrustumPlanes(cam);
    int n=distant[236].enabled?(GeometryUtility.TestPlanesAABB(planes,distant[236].bounds)?1:0):
        trunks.Count(g=>g.GetLODs().SelectMany(l=>l.renderers).Any(r=>GeometryUtility.TestPlanesAABB(planes,r.bounds)));
    checks.Add(string.Join("\\t",key,yaw,distant[236].enabled,n));
  }
  host.transform.rotation=heading;
  for(int i=0;i<4;i++)cam.Render();''').replace('if(results.Count!=2496)', '''System.IO.File.WriteAllLines(outdir+"TrunkViews.tsv",checks);
 if(results.Count!=2496)''')
    (p/'Output'/f'{tag}.cs.txt').write_text(code.replace(source,tag),encoding='utf8')
else:
    data=p.parent/'Visit/Output/bench/Output'/tag
    groups={}
    for l in (data/'NormalSweep.tsv').read_text(encoding='utf-8-sig').splitlines():
        a=l.split('\t')
        groups.setdefault(a[0],[]).append(list(map(float,a[1:])))
    assert len(groups)==n*n and all(len(samples)==39 for samples in groups.values())
    rows=['run_view\tmean_ms\tfirst_ms\tsecond_ms\tthird_ms\tmax_ms\tmedian_ms\tmax_submit_ms']
    for name,r in groups.items():
        waits=[a[-1] for a in r]
        rows.append(name+'\t'+'\t'.join(f'{v:.4f}' for v in [r[-1][-2]/39,*waits[:3],max(waits),statistics.median(waits),max(a[2]-a[1] for a in r)]))
    (p/'Evidence'/f'{tag}.tsv').write_text('\n'.join(rows)+'\n',encoding='utf8')
    print('\n'.join(row for row in rows if 'Lark' in row or row.startswith('0_') or 'view' in row))
