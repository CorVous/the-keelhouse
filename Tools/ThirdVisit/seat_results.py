"""Cross-check saved and reloaded joints, moving cuts, and archive the evidence."""
from seat_form import *
import shutil,hashlib
e=O.parent/'Evidence'/'StayPins'
def lines(key,name):return [r.split('\t') for r in (O/key/(name+'.tsv')).read_text().splitlines()]
def write(name,rows):(e/name).write_text(''.join('\t'.join(map(str,r))+'\n' for r in rows))
e.mkdir(exist_ok=True,parents=True)
movement=lines('SeatWays','Events')
old={t[0]:t for k in ['RiggingSaved','RiggingOuterSaved'] for t in lines(k,'Events')}
views=lines('SeatWays','Eyes')
assert len({r[0] for r in views})==len(views)
assert sum(1 for v in views if v[0].startswith('Stay'))==452
sizes=[['mesh','before','after','sourceChange','bufferHash']]
for i,row in enumerate(lines('SeatRead','Mesh')):
 assert (O/'SeatFit'/f'{i}.bin').read_bytes()==(O/'SeatSave'/f'{i}.bin').read_bytes()==(O/'SeatRead'/f'{i}.bin').read_bytes()
 backup=O/'SeatSave'/f'Original{i}.asset'
 before=backup.stat().st_size
 after=Path(row[5]).stat().st_size
 assert hashlib.sha256(backup.read_bytes()).hexdigest()==lines('SeatStart','Mesh')[i][6]
 assert hashlib.sha256(Path(row[5]).read_bytes()).hexdigest()==row[6]
 sizes.append([row[2],before,after,after-before,row[7]])
write('Files.tsv',sizes)
for row in lines('SeatRead','Clear'):
 if row[0]=='near' or row[0]=='route':assert row[-2:]==['0','0'],row
 if row[0]=='shaft':assert float(row[-1])>.84
for row in lines('SeatRead','Pairs'):assert row[-1]=='0' and float(row[-3])>.99
checks=[['label','name','from','to','autoMatchError','current','prior','delta']]
for row in movement:
 if row[1] not in ('District180','Slings Backstays'):continue
 prior=old.get(row[0])
 if prior:assert prior[1:4]==row[1:4]
 checks.append([*row,prior[5] if prior else '-',int(row[5])-int(prior[5]) if prior else '-'])
write('Transitions.tsv',checks)
print('poses',len(views),'events',len(movement),'mismatches',sum(int(r[4])!=0 for r in movement))
for family in ['District180','Slings Backstays']:
 rows=[r for r in checks if r[1]==family]
 print(family,len(rows),'auto mismatch',max(int(r[4]) for r in rows),'peak',max(int(r[5]) for r in rows),'largest change',max((int(r[7]),r[0]) for r in rows if r[7]!='-'))
for key in ['SeatStart','SeatOne','SeatFit','SeatSave','SeatRead','SeatWays']:
 target=e/key;target.mkdir(exist_ok=True)
 for f in (O/key).glob('*.tsv'):
  if f.name!='Route.tsv':shutil.copyfile(f,target/f.name)
 for label in {'SeatStart':['Pilot','Crown','Walk'],'SeatOne':['Closer','CrownSide'],'SeatRead':['Closer','CrownSide','Outer','EndTipClear','EndTipR','EndTipA','Over','OtherEnd','Walk','EndAR','EndB','EndBR','Pilot','Across'],'SeatWays':['Stay0x0','Stay1x14','Stay2x0','Stay3x28','Road65','Walk4B5_3Auto','Walk4B5_3Prior']}.get(key,[]):
  f=O/key/(label+'.jpg')
  if f.exists():shutil.copyfile(f,target/f.name)
 if key=='SeatWays':
  log=(O/'SeatWays.txt').read_text()
  assert 'isDirty = False' in log and 'restored = True' in log and 'same = True' in log
  (target/'Status.txt').write_text(log)

