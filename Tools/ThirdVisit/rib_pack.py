"""Archive measured fixtures and a selection of uncropped Unity frames."""
from rib_check import t,o,dest,read,rows,write
import shutil
for name in ('Stock','Pilot','Test','Base','Saved'):
 p=o/('Rib'+name)
 dst=dest/name
 dst.mkdir(exist_ok=True,parents=True)
 for f in p.iterdir():
  if f.suffix in ['.tsv','.txt'] and f.name!='Pool.tsv':shutil.copy(f,dst/f.name)
 if (p.with_suffix('.txt')).exists():shutil.copy(p.with_suffix('.txt'),dst/'Restored.txt')
 if name not in ('Base','Saved'):continue
 for group in ['2651L1D2','2508L1D2','3102L1D2','3109L1D0','3105L1D2','2508L2D2']:
  for side in 'ab':
   key='Group'+group+side+'.jpg'
   if (p/key).exists():shutil.copy(p/key,dst/key)
 for pose in ['WStair32','RShore22','RShore61','RCrane21','RCloth42','WRoad60','RCloth70','WQuay25']:
  for side in ['Prior','Auto']:
   key=pose+side+'.jpg'
   if (p/key).exists():shutil.copy(p/key,dst/key)
checks=read('Saved','Corners')[1:]
assert len(checks)==14
assert all(r[3]==r[4] and r[6:9]==['0']*3 for r in checks)
print('Source triangles',sum(int(r[3]) for r in checks),'max mm',max(float(r[5]) for r in checks),'raw byte change',sum(int(r[9]) for r in checks))
a,b=read('Base','Models'),read('Saved','Models')
assert len(a)==len(b)
changes=[(x,y) for x,y in zip(a,b) if x[3:6]!=y[3:6]]
assert len(changes)==14 and all('supports' in y[3] for x,y in changes)
print('Delta vertices, triangles',*[sum(int(y[i])-int(x[i]) for x,y in changes) for i in (4,5)])
assert read('Base','Eyes')==read('Saved','Eyes')
print('Same eyes',len(read('Base','Eyes')))
for what in ['inside','end']:
 q=[r for r in rows(dest/'SavedShapes.tsv')[1:] if r[4]==what]
 print(what,len(q),*[sum(int(r[i]) for r in q) for i in (-3,-2)],'regressions',sum(int(r[-1])>0 for r in q))
for label in ['Base','Saved']:
 q=read(label,'Moves')
 print(label,'peak',max(q,key=lambda r:int(r[1]))[:2],'over120',sum(int(r[1])>120 for r in q))
print('Archived KiB',sum(x.stat().st_size for x in dest.rglob('*') if x.is_file())//1024)

import statistics as stats
test=read('Saved','Paired')[1:]
assert len(test)==198
q={(k,int(r),m):float(ms) for k,r,m,pos,ms in test}
assert len(q)==len(test)
summ=[['view','saved_ms','prior_ranges_ms','stock_prior_ranges_ms','median_range_delta','median_profile_delta','median_joint_delta','saved_slower_turns']]
for key in dict.fromkeys(x[0] for x in test):
 series=[[q[key,r,m] for r in range(6)] for m in 'ABC']
 a,b,c=series
 def change(x,y):return round(stats.median(u-v for u,v in zip(x,y)),5)
 summ.append([key,*[round(stats.mean(vals),5) for vals in series],change(a,b),change(b,c),change(a,c),sum(x>y for x,y in zip(a,c))])
for r in summ:print(*r)
write('Comparison',summ)
for m,n in ['AB','BC','AC']:
 d=[q[k,i,m]-q[k,i,n] for k,i,mode in q if mode=='A']
 print(m,n,'mean',round(stats.mean(d),5),'median',round(stats.median(d),5),'higher',sum(x>0 for x in d))
shutil.copy(t.parent/'Visit'/'Output'/'bench'/'Output'/'RibPaired.txt',dest/'Saved'/'PairedRestored.txt')

