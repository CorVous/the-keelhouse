"""Pair identical camera poses, including quiet views and both sides of each boundary."""
from pathlib import Path
import csv, shutil, sys
t=Path(__file__).resolve().parent
o=t/'Output'
e=t/'Evidence'/'Warp'
e.mkdir(exist_ok=True,parents=True)
def rows(p):
 return list(csv.DictReader(p.read_text(encoding='utf-8-sig').splitlines(),delimiter='\t'))
def key(r):
 return tuple(r[k] for k in ('code','zone','azimuth','height','fov','bias','travel','offset','distance','from_raft','district_far','eye'))
for suffix in (['','Hold'] if 'held' in sys.argv else ['']):
 tags=['Warp'+mode+suffix for mode in ['Before','After']]
 a,b=[rows(o/tag/'Trips.tsv') for tag in tags]
 assert len(a)==len(b)==len(set(map(key,a)))==72 and list(map(key,a))==list(map(key,b))
 edge=rows(o/tags[1]/'Edge.tsv')
 assert len(edge)==5 and all(q['old_intersects']=='False' and q['new_intersects']=='True' and int(q['inside_vertices'])>0 for q in edge),edge
 geo=rows(o/tags[1]/'Geometry.tsv')
 assert len(geo)==3 and sum(int(x['triangles']) for x in geo)==21302
 for x in geo:
  assert float(x['max_mm'])<=.26 and float(x['normal'])<=.0005 and x['contained']=='True',x
  assert not any(float(x[k]) for k in ['colours','uv3','lod_end']),x
 for tag in tags:
  d=e/tag
  d.mkdir(exist_ok=True)
  multi=tag.startswith('WarpAfter') and (o/'WarpSaved.txt').is_file()
  source='WarpSaved' if multi else tag
  report=(o/(source+'.txt')).read_text(encoding='utf-8-sig')
  assert all(q in report for q in ('same = True','isDirty = False','restored = True','built = 3768' if multi else 'built = 864'))
  shutil.copy(o/(source+'.txt'),d/'Restore.txt')
  for f in (o/tag).glob('*.tsv'):
   if f.stem=='Corners' or (suffix and f.stem in ['Members','Owners','Geometry']):continue
   shutil.copy(f,d/f.name)
  for g in ['805','1382','1383']:
   for pose in (['161_-1'] if suffix else ['165_-1']):
    for state in ['local','far','full']:
     name=g+'_'+pose+state+'.jpg'
     if state=='full' and tag==tags[0]:continue
     shutil.copy(o/tag/name,d/name)
 for g in ['1382','1383','805','all']:
  z=[(u,v) for u,v in zip(a,b) if g=='all' or u['code']==g]
  print(suffix or 'First',g,len(z),'visible',sum(min(int(u['visible']),int(v['visible']))>0 for u,v in z))
  for col in ['visible','local_loss','proxy_loss','travel_pop','all_pop','residual']:
   pairs=[(int(u[col]),int(v[col])) for u,v in z]
   print(col, sum(x for x,y in pairs),sum(y for x,y in pairs),'peak',max(y for x,y in pairs),'worse',sum(x<y for x,y in pairs))
 print('largest residual',[(v['code'],v['azimuth'],v['travel'],v['offset'],v['proxy_loss']) for v in sorted(b,key=lambda x:-int(x['proxy_loss']))[:3]])

if (o/'WarpInspect'/'Inspection.txt').is_file():shutil.copy(o/'WarpInspect'/'Inspection.txt',e/'Inspection.txt')

