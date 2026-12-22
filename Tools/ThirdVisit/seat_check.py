"""Compare the final assets against the trial and check all newly added hardware at every tier."""
from seat_form import *
import hashlib,shutil
e=O.parent/'Evidence'/'StayPins'
def lines(key,name):return [r.split('\t') for r in (O/key/(name+'.tsv')).read_text().splitlines()]
def write(name,rows):(e/name).write_text(''.join('\t'.join(map(str,r))+'\n' for r in rows))
sizes=[['mesh','before','after','sourceChange','positionsMax','normalMax','colorMismatches','bufferHash']]
for i,row in enumerate(lines('SeatReload','Mesh')):
 assert (O/'SeatEqual'/f'{i}.bin').read_bytes()==(O/'SeatLast'/f'{i}.bin').read_bytes()==(O/'SeatReload'/f'{i}.bin').read_bytes()
 backup=O/'SeatSave'/f'Original{i}.asset'
 before=backup.stat().st_size
 after=Path(row[5]).stat().st_size
 assert hashlib.sha256(backup.read_bytes()).hexdigest()==lines('SeatStart','Mesh')[i][6]
 assert hashlib.sha256(Path(row[5]).read_bytes()).hexdigest()==row[6]
 v,t=src(i,'SeatReload');old,it=src(i)
 assert len(t)-len(it)==4400 and len(v)-len(old)==7536
 p=v[t[-4400:]]
 if i==0:ref=p
 offset=np.linalg.norm(p['p']-ref['p'],axis=2).max()
 rotation=np.linalg.norm(p['n']-ref['n'],axis=2).max()
 tint=(p['c']!=ref['c']).any(2).sum()
 assert offset<.001 and rotation<.002 and not tint,(i,offset,rotation,tint)
 sizes.append([row[2],before,after,after-before,offset,rotation,tint,row[7]])
write('Installed.tsv',sizes)
for row in lines('SeatReload','Clear'):
 if row[0]=='near' or row[0]=='route':assert row[-2:]==['0','0'],row
 if row[0]=='shaft':assert float(row[-1])>.84
for row in lines('SeatReload','Pairs'):assert row[-1]=='0' and float(row[-3])>.99
print('files',sum(row[3] for row in sizes[1:]),'max drift',max(row[4] for row in sizes[1:]))
if not (O/'SeatReplay/Events.tsv').exists():sys.exit(0)
events=lines('SeatReplay','Events')
old={r[0]:r for r in lines('SeatTwin','Events')}
views=lines('SeatReplay','Eyes')
assert len({r[0] for r in views})==len(views)==3383
assert sum(1 for v in views if v[0].startswith('Extra'))==372
checks=[['label','name','from','to','autoMatchError','installed','fullTrial','delta']]
for row in events:
 if row[1] not in ('District180','Slings Backstays'):continue
 prior=old.get(row[0])
 if prior:assert prior[1:4]==row[1:4]
 checks.append([*row,prior[5] if prior else '-',int(row[5])-int(prior[5]) if prior else '-'])
write('Replay.tsv',checks)
print('poses',len(views),'events',len(events),'mismatches',sum(int(r[4])!=0 for r in events))
for family in ['District180','Slings Backstays']:
 rows=[r for r in checks if r[1]==family]
 print(family,len(rows),'auto mismatch',max(int(r[4]) for r in rows),'peak',max(int(r[5]) for r in rows),'largest absolute change from trial',max((abs(int(r[7])),r[0]) for r in rows if r[7]!='-'))
for key in ['SeatEqual','SeatLast','SeatReload','SeatReplay']:
 target=e/key;target.mkdir(exist_ok=True)
 for f in (O/key).glob('*.tsv'):
  if f.name!='Route.tsv':shutil.copyfile(f,target/f.name)
 for label in {'SeatReload':['Closer','CrownSide','Outer','EndTipClear','EndTipR','EndTipA','Over','OtherEnd','Walk','EndAR','EndB','EndBR','Pilot','Across'],'SeatReplay':['Stay0x0','Stay1x14','Stay2x0','Stay3x28','Road65','Walk4B5_3Auto','Walk4B5_3Prior','Extra0x80','Extra1x120','Extra2x120']}.get(key,[]):
  f=O/key/(label+'.jpg')
  if f.exists():shutil.copyfile(f,target/f.name)
 if key=='SeatReplay':
  log=(O/'SeatReplay.txt').read_text()
  assert 'isDirty = False' in log and 'restored = True' in log and 'same = True' in log
  (target/'Status.txt').write_text(log)

