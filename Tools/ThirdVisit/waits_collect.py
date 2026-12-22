"""Check queue order and cumulative readback time before comparing the three starts."""
from pathlib import Path
import csv,math,shutil
from statistics import median,mean
t=Path(__file__).resolve().parent
o=t/'Output'/'Waits'
d=t/'Evidence'/'AislePacing'
def table(path):
 with path.open(encoding='utf-8-sig') as stream:return list(csv.reader(stream,delimiter='\t'))
def save(name,rows):
 with (d/name).open('w',encoding='utf-8',newline='') as stream:
  csv.writer(stream,delimiter='\t',lineterminator='\n').writerows(rows)
session=o.with_suffix('.txt').read_text(encoding='utf-8-sig')
assert all(k in session for k in ('same = True','isDirty = False','restored = True','built = 15996','results = 4836'))
setup=table(o/'Setup.tsv')[1:]
assert len(setup)==372
course=[r[1] for r in table(d.parent/'AisleWalk'/'AisleWalkDTimes.tsv') if r[0]=='Sweep']
assert len(course)==124
headers=['run','site','order','mean','medianInner','max','maxInner','first','maxSubmit','longWaits','longSubmit','gcDuring','warmup']
scores=[headers]
outliers=[['run','view','sample','interval','submit','queuedAt','pending','maxSubmitInWindow','gcInWindow','gcDuringSubmit','gcWhileWaiting']]
def audit(key,rows,order,warm):
 name=rows[0][0]
 assert [r[0] for r in rows]==[name]*39
 waits=[]
 submit=[]
 gc=0
 for i,r in enumerate(rows):
  assert int(r[1])==i and int(r[4])==min(38,i+2)
  wait=float(r[6])
  waits.append(wait)
  assert abs(float(r[5])-sum(waits))<.001 and wait>=0
  submit.append(float(r[3])-float(r[2]))
  if key!='control':
   parts=list(map(int,r[7:]))
   assert len(parts)==5 and parts[0]<=parts[1]<=parts[2] and parts[3]<=parts[4]
   gc+=parts[2]-parts[0]
 for i,r in enumerate(rows):
  queued=int(r[4])
  pending=float(r[5])-float(r[3])
  assert pending>=0
  observed=key!='control'
  changes=int(rows[queued][9])-int(r[7]) if observed else '-'
  if waits[i]>=16.67 or submit[i]>=16.67 or observed and r[7]!=r[9]:
   outliers.append([key,name,i,round(waits[i],4),round(submit[i],4),queued,round(pending,4),round(max(submit[i:queued+1]),4),changes,int(r[8])-int(r[7]) if observed else '-',int(r[9])-int(r[8]) if observed else '-'])
 scores.append([key,name,order,*[round(z,5) for z in [mean(waits),median(waits[1:-2]),max(waits),max(waits[1:-2]),waits[0],max(submit)]],sum(x>=16.67 for x in waits),sum(x>=16.67 for x in submit),gc if key!='control' else '-',warm])
for j,start in enumerate([0,0,41,83]):
 run=j-1 if j else 'control'
 f=o/f'Run{run}.tsv' if j else t.parent/'Visit'/'Output'/'bench'/'Output'/'AisleWalkD'/'NormalSweep.tsv'
 frames=table(f)
 assert len(frames)==4836
 for pos in range(124):
  site=course[(start+(-pos if j==3 else pos))%124]
  sample=frames[pos*39:pos*39+39]
  assert sample[0][0]==site
  warm='-'
  if j:
   record=setup[run*124+pos]
   assert record[:3]==[str(run),site,str(pos)]
   warm=record[4]
  audit(run,sample,pos,warm)
 part=scores[-124:]
 print(run,'long',sum(x[9] for x in part),sum(x[10] for x in part),'over5',sum(x[3]>=5 for x in part),'first',part[0][1],'warm',warm if not j else part[0][-1])
save('Starts.tsv',scores)
save('LongWaits.tsv',outliers)
save('Warmups.tsv',[table(o/'Setup.tsv')[0]]+setup)
shutil.copyfile(o.with_suffix('.txt'),d/'Session.txt')
for name in ['Rail0_16','Rail2_3','Canal','Reef','Pier','Right','Harp','Lark','Arc','Start']:
 print(name,[(q[3],q[5]) for q in scores[1:] if q[1]==name])
for r in outliers[1:]:
 if r[0]!='control':print(*r)
