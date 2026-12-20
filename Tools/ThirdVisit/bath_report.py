"""Compare the normal editor batch with the actual final build mesh for all nine walk groups."""
from pathlib import Path
import csv,shutil
t=Path(__file__).resolve().parent
o=t/'Output'
d=t/'Evidence'/'Fluted'/'BathAudit'
d.mkdir(exist_ok=True,parents=True)
def read(tag,key):
 return list(csv.reader((o/tag/(key+'.tsv')).read_text(encoding='utf-8-sig').splitlines(),delimiter='\t'))
def save(key,data):
 with (d/(key+'.tsv')).open('w',newline='') as f:csv.writer(f,delimiter='\t',lineterminator='\n').writerows(data)
k='BathAudit'
txt=(o/(k+'.txt')).read_text(encoding='utf-8-sig')
assert all(w in txt for w in ['same = True','isDirty = False','restored = True']),txt
assert read('FluteWalk','Eyes')==read(k,'Eyes')
assert read('FluteWalk','Pool')==read(k,'Pool')
batches=read(k,'Batches')
assert len(batches)==10 and len(set(r[0] for r in batches))==10
assert all(int(r[5])<int(r[7]) for r in batches[1:])
for r in batches[1:]:print(r[0],r[2],r[3],r[5],r[6],r[8],r[9])
for name in ['Moves','Cuts','Batches','Mask']:shutil.copy(o/k/(name+'.tsv'),d)
shutil.copy(o/(k+'.txt'),d)
values=[]
for a,b in zip(read('FluteWalk','Moves'),read(k,'Moves')):
 assert a[0]==b[0] and a[2]==b[2]=='0'
 values.append([a[0],int(a[1]),int(b[1]),int(b[1])-int(a[1])])
assert len(values)==850
save('Matched',[['step','regular_batch','build_profiles','delta']]+values)
print('sum',*[sum(r[i] for r in values) for i in [1,2]],'over 120',*[sum(r[i]>120 for r in values) for i in [1,2]])
print('worse',sorted(values,key=lambda x:-x[-1])[:6])
print('improved',sorted(values,key=lambda x:x[-1])[:6])
print('unchanged',sum(r[-1]==0 for r in values))
for r in sorted(values,key=lambda r:-abs(r[-1]))[:3]:
 for suffix in ('Prior.jpg','Auto.jpg'):
  for tag in [k,'FluteWalk']:
   p=o/tag/(r[0]+suffix)
   if p.exists():shutil.copy(p,d/(tag+p.name))

