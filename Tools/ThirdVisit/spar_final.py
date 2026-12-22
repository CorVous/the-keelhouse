"""Repeat the walking course after both districts take over the final local cull."""
from pathlib import Path
import csv,shutil
t=Path(__file__).resolve().parent
o=t/'Output'
d=t/'Evidence'/'Lattice'
e=d/'Course'
e.mkdir(parents=True,exist_ok=True)
def read(name,file):
 return list(csv.reader((o/name/(file+'.tsv')).read_text(encoding='utf-8-sig').splitlines(),delimiter='\t'))
import sys
k='SparSky' if 'sky' in sys.argv else 'SparFinal'
if k=='SparSky':
 e=d/'SkyCourse'
 e.mkdir(exist_ok=True,parents=True)
src=o/k
before=read('SparStock','Pool')
now=read(k,'Pool')
assert len(before)==len(now)==4124
changed=[]
for a,b in zip(before,now):
 assert a[:4]==b[:4]
 if a[4]!=b[4]:
  assert a[4].split()[:-1]==b[4].split()[:-1] and b[4].endswith('Infinity'),(a,b)
  changed.append([a[0],a[1],a[4],b[4]])
assert [x[0] for x in changed]==['2350','2351','2508','2509','2626','2627','2628','2629'],changed
with (e/'Cutoffs.tsv').open('w',newline='') as f:
 csv.writer(f,delimiter='\t',lineterminator='\n').writerows([['id','group','before','after']]+changed)
assert read(k,'Eyes')==read('SparStock','Eyes')
extra=sum(int(r[-1])>=0 for r in read(k,'Cuts'))
report=src.with_suffix('.txt').read_text(encoding='utf-8-sig')
assert all(w in report for w in ['same = True','isDirty = False','restored = True','built = '+str(3918+extra)]),report
shutil.copy(src.with_suffix('.txt'),e/'Restore.txt')
for f in ['Models','Eyes','Mask','Moves','Cuts']:shutil.copy(src/(f+'.tsv'),e)
for site in ['WStair32','RCloth42','RShore22']:
 for ty in ['Auto','Prior']:shutil.copy(src/(site+ty+'.jpg'),e)
m=read(k,'Mask')
assert len(m)==241
if k=='SparSky':assert m==read('SparFinal','Mask')
print('isolated shape mismatches',sum(x[6:]!=y[6:] for x,y in zip(m,read('SparSaved','Mask'))))
sets=[read(n,'Moves') for n in ['SparStock','SparSaved',k]]
assert all(len(x)==850 for x in sets)
result=[]
for x,y,z in zip(*sets):
 assert x[0]==y[0]==z[0] and int(z[2])==0
 result.append([x[0],int(x[1]),int(y[1]),int(z[1]),int(z[1])-int(x[1])])
with (e/'FullRoute.tsv').open('w',newline='') as f:
 csv.writer(f,delimiter='\t',lineterminator='\n').writerows([['step','before','cranes_only','after','delta']]+result)
for direction in ['W','R']:
 rows=[r for r in result if r[0][0]==direction]
 print(direction,'sums',[sum(x[j] for x in rows) for j in range(1,4)],'up',sum(x[-1]>0 for x in rows),'down',sum(x[-1]<0 for x in rows))
 print('largest increases',sorted(rows,key=lambda x:-x[-1])[:4])
 print('remaining',sorted(rows,key=lambda x:-x[3])[:3])
print('Targets',[x for x in result if x[0] in ['WStair32','RCloth42','RShore22']])

