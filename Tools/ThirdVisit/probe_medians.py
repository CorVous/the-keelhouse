import csv,statistics as st,sys
from pathlib import Path
from collections import defaultdict
p=Path(__file__).resolve().parent
for key in sys.argv[1:]:
 d=p/'Output'/key
 val=defaultdict(list)
 for site,mode,run,i,cpu,interval in csv.reader((d/'Probe.tsv').open(),delimiter='\t'):
  if int(i)>=3:val[site,mode,int(run)].append(float(interval))
 sites=list(dict.fromkeys(k[0] for k in val))
 labels=list(dict.fromkeys(k[1] for k in val))
 runs=sorted(set(k[2] for k in val))
 with (d/'Median.tsv').open('w',newline='') as f:
  out=csv.writer(f,delimiter='\t',lineterminator='\n')
  out.writerow(['site','mode','p50','gain','minGain','maxGain']+['median'+str(n) for n in runs])
  for s in sites:
   def med(m):return [st.median(val[s,m,r]) for r in runs]
   a,b=med(labels[0]),med(labels[-1]);ref=[(x+y)*.5 for x,y in zip(a,b)]
   for m in labels:
    q=med(m);gain=[x-y for x,y in zip(ref,q)]
    row=[s,m,*[round(x,4) for x in (st.median(q),st.median(gain),min(gain),max(gain),*q)]]
    out.writerow(row)
    print(*row[:6])

