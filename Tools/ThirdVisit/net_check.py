"""Compare matched aspect changes on six rafts with separate end and blind scores."""
from pathlib import Path
from collections import defaultdict
import csv,sys,shutil
t=Path(__file__).resolve().parent
o=t/'Output'
e=t/'Evidence'/'Net'
e.mkdir(exist_ok=True,parents=True)
def table(tag,name):
 with (o/tag/(name+'.tsv')).open(encoding='utf-8-sig') as f:return list(csv.DictReader(f,delimiter='\t'))
def save(name,data):
 with (e/(name+'.tsv')).open('w',encoding='utf8',newline='') as f:csv.writer(f,delimiter='\t',lineterminator='\n').writerows(data)
def scores(tag):
 vals=table(tag,'Steps')
 assert len(vals)=={'NetBase':88,'NetSaved':88,'NetHold':44,'NetLines':132}[tag]
 return {(r['cluster'],int(r['step']),int(r['view'])):r for r in vals}
tag=sys.argv[1]
a=scores('NetBase');b=scores(tag)
if tag=='NetLines':a.update(scores('NetHold'))
assert a.keys()==b.keys() and len(b)==(132 if tag=='NetLines' else 88)
out=[['cluster','step','view','split','switch','old_m','new_m','old_pixels','new_pixels','delta','residual_old','residual_new']]
for key,r in b.items():
 u=a[key]
 id,j,d=key
 assert all(r[k]==u[k] for k in ('kind','fov','bias'))
 split='fresh' if d>=8 else 'group' if id!='1382' else 'direction' if d>3 else 'pilot'
 kind='end' if r['kind']=='end' else 'first' if j==0 else 'frame'
 x=int(u['changed']);y=int(r['changed'])
 out.append([id,j,d,split,kind,u['distance'],r['distance'],x,y,y-x,int(u['residual']),int(r['residual'])])
save(tag+'Switches',out)
print('restore max',max(max(r[-2:]) for r in out[1:]))
for split in ('pilot','direction','group','first_eight','fresh'):
 for kind in ('first','frame','end'):
  q=[r for r in out[1:] if r[4]==kind and ((split=='first_eight' and r[2]<8) or split==r[3])]
  print(split,kind,len(q),sum(r[7] for r in q),sum(r[8] for r in q),'worse',sum(r[9]>0 for r in q),'both zero',sum(r[7]==r[8]==0 for r in q))
for id in ['1382','1383','805']:
 q=[r for r in out[1:] if r[0]==id and r[4]=='frame']
 print(id,'frames',sum(r[7] for r in q),sum(r[8] for r in q))
print('regressions',sorted(out[1:],key=lambda r:-r[9])[:3])
for name in (['NetBase',tag]+(['NetHold'] if tag=='NetLines' else [])):
 p=o/name
 dst=e/name
 dst.mkdir(exist_ok=True)
 for f in ('Steps.tsv','Profiles.tsv'):shutil.copy(p/f,dst/f)
 shutil.copy(t.parent/'Visit'/'Output'/'bench'/'Output'/(name+'.txt'),dst/'Restored.txt')
 for prefix in ('G1382S1D2','G1383S1D5','G805S1D4','G1382S2D6','G1383S0D4','G1382S0D6','G805S0D8','G1383S0D8'):
  if (name=='NetHold') != prefix.endswith('D8') and name!='NetLines':continue
  for side in 'ab':
   f=prefix+side+'.jpg'
   shutil.copy(p/f,dst/f)
 if name=='NetLines':
  for f in ['Source.tsv','Check.txt']:shutil.copy(p/f,dst/f)

if tag=='NetLines':
 for name,count,prefix in [('NetDive',22,'G805S0D8'),('NetSwim',12,'G0_1S0D8')]:
  vals=table(name,'Steps')
  assert len(vals)==count and not any(int(r['residual']) for r in vals)
  print(name,'with signal',sum(int(r['visible_pixels'])>0 for r in vals),count)
  dst=e/name
  dst.mkdir(exist_ok=True)
  shutil.copy(o/name/'Steps.tsv',dst/'Steps.tsv')
  shutil.copy(t.parent/'Visit'/'Output'/'bench'/'Output'/(name+'.txt'),dst/'Restored.txt')
  for side in 'abc':
   f=prefix+side+'.jpg'
   shutil.copy(o/name/f,dst/f)
  if name=='NetSwim':
   for side in 'abc':
    f='G0_1S0D9'+side+'.jpg'
    shutil.copy(o/name/f,dst/f)

