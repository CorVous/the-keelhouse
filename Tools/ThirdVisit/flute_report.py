"""Validate the independent Chamber views and count regressions against the same local baseline."""
from flute_check import proof,table,write,e,o
import shutil
proof('Chamber',['Trips.tsv'])
rows=table(e/'Chamber/Trips.tsv')
assert len(rows)==24 and len({r['azimuth'] for r in rows})==6 and all(r['zone']=='3' and r['residual']=='0' for r in rows)
print('Chamber views',len(rows),'signal',sum(int(r['visible'])>0 for r in rows),'peak local/region',max(int(r['travel_pop']) for r in rows),max(int(r['all_pop']) for r in rows))
for tag in ('Edge','Reach'):
 old=table(e/'Trial'/tag/'Trips.tsv')
 saved=table(e/tag/'Trips.tsv')
 assert len(old)==len(saved)
 values=[]
 for a,b in zip(old,saved):
  assert all(a[k]==b[k] for k in ['code','zone','azimuth','height','fov','bias','travel','offset','eye'])
  values.append([a['code'],a['azimuth'],a['travel'],a['offset'],int(a['all_pop']),int(b['all_pop']),int(b['all_pop'])-int(a['all_pop'])])
 write(tag+'Fix',[['group','yaw','travel','offset','before','after','delta']]+values)
 print(tag,'before/after',sum(v[4] for v in values),sum(v[5] for v in values),'biggest improvement',min(values,key=lambda v:v[6]),'worst',max(values,key=lambda v:v[6]))
for tag in ['Reach','Chamber']:
 for img in (o/('Flute'+tag)).glob('*.jpg'):
  if img.stem.endswith(('local','far')):shutil.copyfile(img,e/tag/img.name)
for site in ['WCloth58','RQuay10','RShore72','RCrane5']:
 for name in ('Auto','Prior'):
  shutil.copy(o/'SparSky'/(site+name+'.jpg'),e/'Course'/('Stock'+site+name+'.jpg'))
walk=table(e/'Course/FullRoute.tsv')
assert len(walk)==850
print('walk over threshold',sum(int(r['before'])>120 for r in walk),sum(int(r['after'])>120 for r in walk))
print('walk totals',*[sum(int(r[k]) for r in walk) for k in ('before','after')])

