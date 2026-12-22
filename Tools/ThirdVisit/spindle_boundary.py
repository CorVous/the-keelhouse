"""Check both district boundaries independently from the per-model probes."""
from spindle_report import *
def table(p,name):
 return list(csv.DictReader((p/(name+'.tsv')).read_text(encoding='utf-8-sig').splitlines(),delimiter='\t'))
def state(tag):
 p=load(tag,['Changes','RosterDetails','Districts'],720)
 rows=table(p,'Changes')
 assert len(rows)==240
 assert not any(int(r['control']) for r in rows)
 d={int(r['district']):r for r in table(p,'Districts')}
 items=table(p,'RosterDetails')
 roster={}
 for q,r in d.items():
  subset=[x for x in items if int(x['district'])==q]
  assert len(subset)==int(r['input'])
  roster[q]=[(x['id'],x['level'],x['name'],x['material']) for x in subset]
  if tag=='Edges':
   last={i:max(int(x['level']) for x in subset if x['id']==i) for i in set(x['id'] for x in subset)}
   triangles=sum(int(x['faces']) for x in subset if int(x['level'])==last[x['id']])
   if q!=238:
    assert r['name']==f'Quarter {q} market' and triangles==int(r['faces']),(q,r['name'],triangles,r['faces'])
 return {tuple(int(r[f]) for f in ('district','direction','boundary')):r for r in rows},d,roster
a,da,ra=state('PriorEdges')
b,db,rb=state('Edges')
assert a.keys()==b.keys() and len(a)==240 and ra==rb and len(ra)==15
records=[]
for (i,k,j),r in a.items():
 s=b[i,k,j]
 assert all(r[key]==s[key] for key in ('point','fov','range'))
 x=int(r['change']);y=int(s['change'])
 records.append([i,k,'in' if j==0 else 'out',r['range'],r['point'],r['fov'],x,y,y-x,r['near_count'],s['near_count']])
save(e/'Boundaries.tsv',[['id','direction','boundary','range','camera','fov','before','after','delta','local_before','local_after'],*records])
summary=[['id','before_faces','after_faces','before','after','worse','flags_before','flags_after','max_before','max_after']]
for q in ['all','upper','other','in','out']+sorted(da):
 rs=[r for r in records if q=='all' or q=='upper' and r[1]>=4 or q=='other' and r[0] not in (237,238,317,325,499,500) or q==r[2] or q==r[0]]
 ids={r[0] for r in rs}
 counts=[sum(int(src[i]['faces']) for i in ids) for src in (da,db)]
 x,y=[[r[j] for r in rs] for j in (6,7)]
 row=[q,*counts,sum(x),sum(y),sum(r[8]>0 for r in rs),sum(v>120 for v in x),sum(v>120 for v in y),max(x),max(y)]
 summary.append(row)
 print(*row)
save(e/'DistrictSummary.tsv',summary)
print('highest remaining',sorted(records,key=lambda r:-r[7])[:2])
print('largest increase',max(records,key=lambda r:r[8]))
for i in (237,316,317,318,321,325,499,500):
 for d in (0,5):
  for side in (0,1):
   for tag in ('PriorEdges','Edges'):
    for letter in 'ab':
     name=f'Q{i}D{d}S{side}{letter}.jpg'
     shutil.copyfile(t/'Output'/('LoomEdgesNew' if tag=='PriorEdges' else 'ArchEdges')/name,e/tag/name)
