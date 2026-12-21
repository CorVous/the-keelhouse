"""Count frame intervals by paired round, keeping inclusive costs beside steady timing."""
from pathlib import Path
import csv,statistics as st,sys
t=Path(__file__).resolve().parent
def rows(p):return list(csv.reader(p.open(encoding='utf-8-sig'),delimiter='\t'))
def save(p,data):
 with p.open('w',encoding='utf-8',newline='') as f:csv.writer(f,delimiter='\t',lineterminator='\n').writerows(data)
def audit(d):
 data={}
 for site,mode,run,frame,cpu,interval in rows(d/'Probe.tsv'):
  r=data.setdefault(site,{}).setdefault(mode,{}).setdefault(int(run),[])
  assert len(r)==int(frame)
  r.append((float(cpu),float(interval)))
 summary=[['site','mode','ms','gain','wins','cpu','all','p95','drift']]
 for place,block in data.items():
  assert all(len(values)==6 and all(len(row)==36 for row in values.values()) for values in block.values())
  def values(m,col=1):return [st.mean(z[col] for z in block[m][j][3:-2]) for j in range(6)]
  a,b=values('Normal'),values('Full')
  mid=[(x+y)/2 for x,y in zip(a,b)]
  for mode in block:
   steady=values(mode)
   delta=[x-y for x,y in zip(mid,steady)]
   allframes=[v for run in block[mode].values() for cpu,v in run]
   summary.append([place,mode,*[round(k,4) for k in [st.median(steady),st.median(delta),sum(x>0 for x in delta),st.median(values(mode,0)),st.mean(allframes),sorted(allframes)[int(.95*len(allframes))],st.median(abs(x-y) for x,y in zip(a,b))]]])
 save(d/'Costs.tsv',summary)
if __name__=='__main__':
 for tag in sys.argv[1:]:audit(t/'Output'/tag)

