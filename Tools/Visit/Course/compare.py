"""Compare the saved desktop courses and retain the long waits for investigation."""
import csv, statistics as st
from pathlib import Path
base=Path(__file__).resolve().parents[1]
e=base/'Evidence'
src=base/'Output'/'bench'/'Output'
def read(path):
 with path.open(encoding='utf-8-sig',newline='') as fd:
  return list(csv.DictReader(fd,delimiter='\t'))
def write(name,header,rows):
 with (e/name).open('w',encoding='utf-8',newline='') as fp:
  t=csv.writer(fp,delimiter='\t',lineterminator='\n')
  t.writerow(header)
  t.writerows(rows)
def means(name):
 return {r['View']:float(r['MeanMs']) for r in read(e/name)}
a,b=means('Areas.tsv'),means('RoundAreas.tsv')
assert len(a)==124 and a.keys()==b.keys()
diff=sorted([(round(b[k]-a[k],6),k,a[k],b[k]) for k in a],reverse=True)
write('Delta.tsv',['DeltaMs','View','BeforeMs','AfterMs'],diff)
print('Slower locations',sum(d>0 for d,*_ in diff),'median change',round(st.median(d for d,*_ in diff),5),'top five',diff[:5])
rows=[]
for tag in ['SlipA','SlipB','SlipC','RoundA','RoundB','RoundC']:
 count=0
 for f in sorted((src/tag).glob('Normal*.tsv')):
  if f.stem.endswith('Clocks'):continue
  for line in f.read_text(encoding='utf-8-sig').splitlines():
   name,index,start,end,batch,elapsed,dt=line.split('\t')
   count+=1
   if float(dt)>16 or name=='Backwash' and index=='0':
    rows.append([tag,f.stem[6:],name,index,batch,round(float(dt),5)])
 assert count==20796,(tag,count)
 waits=[r[-1] for r in rows if r[0]==tag and r[-1]>16]
 print(tag,'above 16 ms',len(waits),'longest',max(waits,default=None))
write('Waits.tsv',['Pass','Route','View','Interval','QueuedThrough','Ms'],rows)
