"""Check isolated trials, all installed strips and the distance transition."""
from pathlib import Path
import csv,sys,shutil
T=Path(__file__).resolve().parent
E=T/'Evidence'/'PlankSides'
O=T/'Output'
if '--collect' in sys.argv:
 for key in ('ThreadSides','RangeRecheck'):
  (E/key).mkdir(exist_ok=True)
  for f in (O/key).iterdir():
   if f.name in ('Depth.tsv','Sides.tsv','Pack.tsv','Table.tsv','Poses.tsv') or f.name.startswith(('Face276','Face54','Strip')) and f.suffix=='.jpg':
    shutil.copyfile(f,E/key/f.name)
 shutil.copyfile(O/'RangeRecheck.txt',E/'RangeRecheck'/'Restore.txt')
def rows(p):
 with (E/(p+'.tsv')).open() as f:return list(csv.DictReader(f,delimiter='\t'))
trial=rows('ThreadSides/Table')
assert len(trial)==20
for a,b in zip(trial[::2],trial[1::2]):
 assert a['View']==b['View'] and a['Pixels']==b['Pixels']
 assert a['DeltaControl']==b['DeltaControl']=='0' and b['Delta047']==b['Delta083']=='0'
print('trial total',sum(int(r['Delta047'])+int(r['Delta083']) for r in trial))
def targets(p):return [r for r in rows(p) if r['Index']=='48']
prev=targets('../DepthStudy/RangeExtra/Profile')
now=targets('RangeRecheck/Depth')
assert len(prev)==len(now)==4
for a,b in zip(prev,now):
 for k in ('At','Enabled','Eye','Radius','Vertices','Bottom','Top'):assert a[k]==b[k],(k,a,b)
 assert a['Cull']=='0' and b['Cull']=='2'
 print(b['At'],b['Enabled'],a['Triangles'],b['Triangles'])
panels={int(r['TriB']) for r in rows('Opposed') if r['Class']=='strip'}
d=rows('RangeRecheck/Sides')
assert len(panels)==22 and len(d)==44
assert {(int(r['Triangle']),int(r['Side'])) for r in d}=={(k,s) for k in panels for s in (-1,1)}
assert all(int(r['Hit'])>10000 and r['Repeat']=='0' for r in d)
tot=[int(r['Delta047'])+int(r['Delta083']) for r in d]
print('replay',len(tot),'sum',sum(tot),'peak',max(tot))
assert all(k in (E/'RangeRecheck/Restore.txt').read_text() for k in ['restored = True','same = True','isDirty = False'])

