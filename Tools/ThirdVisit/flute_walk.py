"""Compare the full 850-step course with the last crane checkpoint."""
from pathlib import Path
import csv,shutil
t=Path(__file__).resolve().parent
o=t/'Output'
d=t/'Evidence'/'Fluted'
e=d/'Course'
e.mkdir(parents=True,exist_ok=True)
def read(name,file):
 return list(csv.reader((o/name/(file+'.tsv')).read_text(encoding='utf-8-sig').splitlines(),delimiter='\t'))
k='FluteWalk'
src=o/k
before=read('SparSky','Pool')
now=read(k,'Pool')
assert len(before)==len(now)==4124
changed=[]
for a,b in zip(before,now):
 assert a[:4]==b[:4],(a,b)
 if a[4]!=b[4]:
  changed.append([a[0],a[1],a[4],b[4]])
with (e/'Cutoffs.tsv').open('w',newline='') as f:
 csv.writer(f,delimiter='\t',lineterminator='\n').writerows([['id','group','before','after']]+changed)
print('cutoffs changed',len(changed))
assert read(k,'Eyes')==read('SparSky','Eyes')
extra=sum(int(r[-1])>=0 for r in read(k,'Cuts'))
report=src.with_suffix('.txt').read_text(encoding='utf-8-sig')
assert all(w in report for w in ['same = True','isDirty = False','restored = True','built = '+str(3918+extra)]),report
shutil.copy(src.with_suffix('.txt'),e/'Restore.txt')
for f in ['Models','Eyes','Mask','Moves','Cuts']:shutil.copy(src/(f+'.tsv'),e)
for site in ['WCloth58','RQuay10','RShore72','RCrane5']:
 for ty in ['Auto','Prior']:shutil.copy(src/(site+ty+'.jpg'),e)
m=read(k,'Mask')
assert len(m)==241
print('isolated shape mismatches',sum(x[6:]!=y[6:] for x,y in zip(m,read('SparSky','Mask'))))
sets=[read(n,'Moves') for n in ['SparSky',k]]
assert all(len(x)==850 for x in sets)
result=[]
for x,z in zip(*sets):
 assert x[0]==z[0] and int(z[2])==0
 result.append([x[0],int(x[1]),int(z[1]),int(z[1])-int(x[1])])
with (e/'FullRoute.tsv').open('w',newline='') as f:
 csv.writer(f,delimiter='\t',lineterminator='\n').writerows([['step','before','after','delta']]+result)
for direction in ['W','R']:
 rows=[r for r in result if r[0][0]==direction]
 print(direction,'sums',[sum(x[j] for x in rows) for j in (1,2)],'up',sum(x[-1]>0 for x in rows),'down',sum(x[-1]<0 for x in rows))
 print('largest increases',sorted(rows,key=lambda x:-x[-1])[:5])
 print('remaining',sorted(rows,key=lambda x:-x[2])[:3])
print('Targets',[x for x in result if x[0] in ['WCloth58','RQuay10','RCloth22','RShore20','RRoad52','RShore72','RCrane5','WQuay56']])
print('new flags',[x for x in result if x[2]>120>=x[1]])

