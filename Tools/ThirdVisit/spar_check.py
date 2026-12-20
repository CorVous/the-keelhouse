"""Compare both local handoffs, final cull and all 850 identical walking steps."""
from pathlib import Path
import csv,shutil
from collections import defaultdict
t=Path(__file__).resolve().parent
o=t/'Output'
e=t/'Evidence'/'Lattice'
def table(base,name):
 with (base/(name+'.tsv')).open(encoding='utf-8-sig') as f:
  return list(csv.reader(f,delimiter='\t'))
def write(name,rows):
 with (e/(name+'.tsv')).open('w',encoding='utf-8',newline='') as f:
  csv.writer(f,delimiter='\t',lineterminator='\n').writerows(rows)
a,b=o/'SparStock',o/'SparSaved'
for src,key in [(a,'Stock'),(b,'Saved')]:
 r=src.with_suffix('.txt').read_text(encoding='utf-8-sig')
 assert all(w in r for w in ['same = True','isDirty = False','restored = True','built = '+str(3918+sum(int(row[-1])>=0 for row in table(src,'Cuts')))]),r
 d=e/key
 d.mkdir(exist_ok=True,parents=True)
 shutil.copy(src.with_suffix('.txt'),d/'Restore.txt')
 for f in ['Models.tsv','Cuts.tsv','Mask.tsv','Moves.tsv','Eyes.tsv']:shutil.copy(src/f,d/f)
 for site in ['WStair32','RCloth42','RShore22']:
  for ty in ['Auto','Prior']:shutil.copy(src/(site+ty+'.jpg'),d)
 for i in (2508,2509):
  for j in (0,1):
   for k in (0,6):
    for v in 'ab':shutil.copy(src/f'Group{i}L{j}D{k}{v}.jpg',d)
assert table(a,'Pool')==table(b,'Pool') and len(table(a,'Pool'))==4124
assert table(a,'Eyes')==table(b,'Eyes')
ma,mb=table(a,'Mask'),table(b,'Mask')
assert len(ma)==len(mb)==241 and len({tuple(x[:3]) for x in ma})==241
masks=[['group','stage','direction','cohort','fov','bias','distance_m','lost_old','gained_old','lost_new','gained_new','delta']]
sums=defaultdict(list)
for u,v in zip(ma,mb):
 assert u[:5]==v[:5] and abs(float(u[5])-float(v[5]))<=.00011
 i,k,j=map(int,u[:3])
 cohort='fresh' if j>=5 else 'pilot' if i==2509 and j<=1 else 'prior'
 if i not in (2508,2509):
  assert u==v
  continue
 p,q=int(u[8])+int(u[9]),int(v[8])+int(v[9])
 sums[k,cohort].append((p,q))
 masks.append([i,k,j,cohort]+u[3:6]+u[8:10]+v[8:10]+[q-p])
write('Masks',masks)
for (k,c),vals in sorted(sums.items()):
 print(k,c,len(vals),sum(x for x,y in vals),sum(y for x,y in vals),'worse',sum(y>x for x,y in vals))
wa,wb=table(a,'Moves'),table(b,'Moves')
assert len(wa)==len(wb)==850 and len(set(r[0] for r in wa))==850
out=[]
for u,v in zip(wa,wb):
 assert u[0]==v[0] and u[3:]==v[3:]
 out.append([u[0],int(u[1]),int(v[1]),int(v[1])-int(u[1]),int(u[2]),int(v[2])])
write('Route',[['step','old','new','change','control_old','control_new']]+out)
for direction in ['W','R']:
 part=[r for r in out if r[0][0]==direction]
 print(direction,len(part),sum(x[1] for x in part),sum(x[2] for x in part),'worse',sum(x[3]>0 for x in part),'controls',max(max(x[-2:]) for x in part))
 print('Largest increase',sorted(part,key=lambda x:-x[3])[:3])
 print('Most improved',sorted(part,key=lambda x:x[3])[:3])
print('All',sum(x[1] for x in out),sum(x[2] for x in out))
print('Target',[x for x in out if x[0] in ('WStair32','RCloth42','RShore22')])
c=table(b,'Corners')[1:]
assert len(c)==22
assert all(r[3]==r[4] and float(r[5])<=.25 and all(int(v)==0 for v in r[6:9]) for r in c)
assert sum(' lattice' in r[1] for r in c)==8
print('Triangles',sum(int(r[3]) for r in c),'max mm',max(float(r[5]) for r in c))
for f in ['Corners.tsv','CornerCheck.txt']:shutil.copy(b/f,e/'Saved'/f)
for case in (a,b):
 models=[r for r in table(case,'Models') if r[0] in ('2508','2509')]
 print(case.name,[sum(int(r[5]) for r in models if int(r[1])==k) for k in (0,1,2)])

