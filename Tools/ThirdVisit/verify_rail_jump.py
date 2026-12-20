"""Check trolley replay coverage and acceptance independently of the runtime summary."""
import csv,collections,itertools,sys
from pathlib import Path
root=Path('Tools/ThirdVisit/Output/RailJumps')
with (root/'Family.tsv').open(encoding='utf-8-sig') as stream:rows=list(csv.DictReader(stream,delimiter='\t'))
report=(root/'Report.tsv').read_text(encoding='utf-8-sig').splitlines()
for line,ncars,nlegs in [('Gale',12,18),('Salt',8,8),('Sound',12,14)]:
 r=[t for t in rows if t['Line']==line]
 counts=collections.Counter((int(t['Leg']),int(t['Rate']),t['VR'],t['Stall']) for t in r)
 assert counts==collections.Counter(itertools.product(range(nlegs),[30,72,90],['True','False'],['True','False']))
 assert set(int(t['Car']) for t in r)==set(range(ncars))
 for i in range(ncars):
  shapes=[s.split('\t') for s in report if s.startswith(f'{line}\t{i}\t') and 'Collider' in s]
  assert len(shapes)==11 and all(t[4]=='True' and t[6]=='True' for t in shapes)
  assert {t[2] for t in shapes if t[5]=='True'}==set('Seat '+x for x in 'ABCD')
 print(line,ncars,'cars',nlegs,'legs',len(r),'runs')
assert all(row['Gate']=='True' and row['Dropped']=='0' and row['Fail']=='0' and float(row['RegroupError'])<.01 and abs(float(row['LandOffset']))<.01 and abs(float(row['YawWrite']))<.001 for row in rows)
print(sum(int(row['Frames']) for row in rows),'frames',sum(int(row['Sends']) for row in rows),'pose sends')
for key in ['PeakY','MaxYError','PeakWalkError','YawWrite','DepartSpeed','LandSpeed','LandOffset','Dropped','RegroupError']:
 vals=[float(row[key]) for row in rows]
 print(key,min(vals),max(vals))

