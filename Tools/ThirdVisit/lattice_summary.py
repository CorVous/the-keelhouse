"""Separate the final cutoff from the district swap. Keep the no-signal observations."""
from pathlib import Path
import csv,shutil
t=Path(__file__).resolve().parent
p=t/'Output'/'LatticeSight'
d=t/'Evidence'/'Lattice'/'Sight'
d.mkdir(parents=True,exist_ok=True)
report=p.with_suffix('.txt').read_text(encoding='utf-8-sig')
assert all(w in report for w in ['same = True','isDirty = False','restored = True']),report
shutil.copy(p.with_suffix('.txt'),d/'Restore.txt')
def read(name):
 f=p/(name+'.tsv')
 shutil.copy(f,d)
 return list(csv.DictReader(f.read_text(encoding='utf-8-sig').splitlines(),delimiter='\t'))
sight,trips,owners,members=map(read,['Sight','Trips','Owners','Members'])
assert len(sight)==88==len({(r['id'],r['view'],r['from']) for r in sight})
assert len(trips)==48==len({(r['code'],r['azimuth'],r['travel'],r['offset']) for r in trips})
assert not any(int(r['restored']) for r in sight)
assert not any(int(r['residual']) for r in trips)
for code,id,owner in [('314','2508','450'),('315','2509','451')]:
 a=[r for r in sight if r['id']==id]
 b=[r for r in trips if r['code']==code]
 assert len(a)==44 and len(b)==24 and all(r['zone']==owner for r in b)
 print(id,'hidden',sum(r['proxy_on']=='True' for r in a),'signal total',sum(int(r['signal']) for r in a),'maximum',max(int(r['signal']) for r in a))
 for k in ['visible','local_loss','proxy_loss','travel_pop','all_pop']:
  print(k,sum(int(r[k]) for r in b),max(int(r[k]) for r in b))
 w=max([r for r in b if int(r['offset'])==-1],key=lambda r:int(r['all_pop']))
 print('largest stored',w['azimuth'],w['travel'],w['all_pop'])
 for kind in ['local','far','full']:
  f=p/(code+'_'+w['azimuth']+'_'+w['travel']+kind+'.jpg')
  shutil.copy(f,d)

def fetch(key,case):
 src=t/'Output'/key
 assert all(w in src.with_suffix('.txt').read_text(encoding='utf-8-sig') for w in ['same = True','isDirty = False','restored = True','built = 1104'])
 ds=d.parent/case
 ds.mkdir(exist_ok=True)
 shutil.copy(src.with_suffix('.txt'),ds/'Restore.txt')
 def copy(name):
  f=src/(name+'.tsv')
  shutil.copy(f,ds)
  return list(csv.DictReader(f.read_text(encoding='utf-8-sig').splitlines(),delimiter='\t'))
 a,b=copy('Trips'),copy('Sight')
 assert len(a)==48 and len(b)==88 and not any(int(r['residual']) for r in a) and not any(int(r['restored']) for r in b)
 if 'Final' in key:
  c=copy('Verified')
  assert len(c)==20 and all(float(r['max_mm'])<.25 and float(r['normal_err'])<.001 and int(r['attributes'])==int(r['outside'])==0 for r in c)
  print('district corners',sum(int(r['triangles']) for r in c),max(float(r['max_mm']) for r in c))
  copy('Members')
  copy('Owners')
 return a,b
final,finals=fetch('LatticeFinal','Final')
hold,h_sight=fetch('LatticeHold','Hold')
hf,hf_sight=fetch('LatticeFinalHold','FinalHold')
out=[['sample','group','yaw','travel','offset','eye','signal_before','signal_after','old_inside','new_inside','old_all','new_all','change']]
for case,old,new in [('First',trips,final),('Held',hold,hf)]:
 for x,y in zip(old,new):
  assert all(x[k]==y[k] for k in 'code zone azimuth height fov bias travel offset distance district_far eye'.split())
  out.append([case]+[x[k] for k in ['code','azimuth','travel','offset','eye']]+[int(r[k]) for k in ['visible','travel_pop','all_pop'] for r in [x,y]]+[int(y['all_pop'])-int(x['all_pop'])])
 for id in ['314','315']:
  g=[x for x in out if x[0]==case and x[1]==id]
  assert len(g)==24
  print(case,id,'visible pairs',sum(min(x[6:8])>0 for x in g),'pop totals/whole',[sum(x[z] for x in g) for z in range(8,12)],'worse',sum(x[-1]>0 for x in g),'max',max(x[-1] for x in g))
  worst=max([x for x in g if int(x[4])==-1],key=lambda x:x[10])
  for folder,k in [('LatticeHold','Hold'),('LatticeFinalHold','FinalHold')] if case=='Held' else [('LatticeFinal','Final')]:
   for kind in ['local','far']:
    image=t/'Output'/folder/(id+'_'+worst[2]+'_'+worst[3]+kind+'.jpg')
    shutil.copy(image,d.parent/k)
with (d.parent/'Transitions.tsv').open('w',newline='') as f:
 csv.writer(f,delimiter='\t',lineterminator='\n').writerows(out)
for old,new in zip(sight,finals):
 assert all(old[k]==new[k] for k in ['id','view','bias','fov','from','owner'])
print('Final visible on either side of former cull',[(q,sum(int(r['signal']) for r in finals if r['from'].endswith(q))) for q in ['Near','Far']])

