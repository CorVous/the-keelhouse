"""Recount all measured crossings, compare against the other walks, retain runnable source evidence."""
import csv, shutil, re, hashlib
from pathlib import Path
T=Path(__file__).resolve().parent
O=T/'Output'
E=T/'Evidence/Camber'
def rows(p):
 with p.open(encoding='utf-8-sig') as f:return list(csv.DictReader(f,delimiter='\t'))
def output(p,head,data):
 with p.open('w',encoding='utf8',newline='') as f:
  w=csv.writer(f,delimiter='\t',lineterminator='\n')
  w.writerow(head.split())
  w.writerows(data)
for name in ('CamberFamily','CamberAfter','BendPilot','BendTrial','BendSave','BendSaved'):
 d=O/name
 if name.startswith('Camber'):
  report=(O/(name+'.txt')).read_text(encoding='utf-8-sig')
  assert all(x in report for x in ('same = True','isDirty = False','restored = True','reverted = 0','Count = 1370'))
  assert re.search(r'activeUndo = (\d+), afterUndo = \1\b',report)
  shutil.copyfile(O/(name+'.txt'),E/(name+'.txt'))
 elif name in ['BendSave','BendSaved']:
  for j in range(6):
   p=f'{j}.bin'
   assert (d/p).read_bytes()==(O/'BendTrial'/p).read_bytes()
  if name=='BendSave':
   for p in ('Walks.tsv','Pushes.tsv','Fit.tsv'):
    assert (d/p).read_bytes()==(O/'BendTrial'/p).read_bytes()
   continue
 target=E/name
 target.mkdir(exist_ok=True)
 for f in d.iterdir():
  if f.suffix=='.tsv' or f.suffix=='.jpg' and (name=='BendSaved' or name=='BendTrial' and f.name.startswith('Before')):
   shutil.copyfile(f,target/f.name)
fit=rows(E/'BendSaved/Fit.tsv')
assert len(fit)==6
ledger=[]
for j,x in enumerate(fit):
 assert int(x['inside'])>0 and int(x['outside'])>0
 assert float(x['maxAngle'])<25.1 and int(x['new74'])>=4
 def digest(p):return hashlib.sha256(p.read_bytes()).hexdigest()
 source=T.parents[1]/x['asset']
 backup=O/'BendBackup'/f'{j}.asset'
 ledger.append((j,x['asset'],digest(backup),digest(source),source.stat().st_size-backup.stat().st_size,digest(O/'BendSaved'/f'{j}.bin')))
 assert ledger[-1][2]!=ledger[-1][3]
output(E/'Meshes.tsv','id path previous_sha256 current_sha256 delta_bytes tested_geometry_sha256',ledger)
def compare(table,expected):
 a=rows(E/f'BendTrial/{table}.tsv')
 b=rows(E/f'BendSaved/{table}.tsv')
 assert len(a)==2*expected and len(b)==expected and a[expected:]==b
 assert all(x['stage']=='Before' for x in a[:expected]) and all(x['stage']=='After' for x in b)
 return a[:expected],b
walk,save=compare('Walks',198)
initial,push=compare('Pushes',36)
def path(w):return tuple(w[key] for key in 'radius lane direction weave'.split())
def clip(w):return int(w['miss'])!=0 or int(w['sides'])!=0
assert len(set(map(path,save)))==198
assert not any(int(w['air']) for w in walk+save)
assert [path(w) for w in walk if clip(w)]==[path(w) for w in save if clip(w)]
assert max(float(w['furthest']) for w in initial+push)<0
for batch in (walk,save):
 print(batch[0]['stage'],'moves',sum(int(w['steps']) for w in batch),'rail paths',sum(clip(w) for w in batch),'max vertical step',max(float(w['peakVerticalStep']) for w in batch),'max step change',max(float(w['peakDeltaStep']) for w in batch))
print('delta of peak offsets',max(float(y['maxOff'])-float(x['maxOff']) for x,y in zip(walk,save)))
print('worst lateral push',max(float(w['furthest']) for w in push))
def roster(label):
 d=E/label
 r=rows(d/'Roster.tsv')
 assert len(r)==8 and all(int(x['colliders'])==1 for x in r)
 rr=rows(d/'Floors.tsv')
 assert len(rr)==38
 assert all(int(x['count'])==999*int(r[int(x['site'])]['spans']) for x in rr)
 assert not any(int(x[k]) for x in rr for k in ('noFloor','noVisible'))
 assert len(rows(d/'Spans.tsv'))==sum(int(x['count']) for x in rr)//999
 return rr
a,b=map(roster,('CamberFamily','CamberAfter'))
assert [x for x in a if x['site']!='7']==[x for x in b if x['site']!='7']
assert sum(int(w['wallOnFloor']) for w in a)==sum(int(w['wallOnVisible']) for w in a)==233*5
assert not any(int(x[k]) for x in b for k in ('wallOnFloor','wallOnVisible'))
assert max(float(x['maxDelta']) for x in b if x['level']=='0')<1e-5
assert max(float(x['maxDelta']) for x in b if x['site']!='2')<.00011
assert len([x for x in b if float(x['maxDelta'])>.025])==4
print('samples on physical surfaces',sum(int(x['count']) for x in b if x['level']=='0'),'mesh comparisons',sum(int(x['count']) for x in b))

