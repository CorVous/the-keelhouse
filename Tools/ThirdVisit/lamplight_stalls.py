"""Describe stalls and sustained costs. The course report remains unchanged."""
from pathlib import Path
import csv, statistics as st
t=Path(__file__).resolve().parent
for name in ['Lamplight','LamplightRepeat','Mooring','Bowline','Fairlead','Crosshead','Baluster','Perch','Verdigris','Wick','Lantern','Spindle','Bracework','BraceRepeat','Trestle','TrestleRepeat','Lacquer','Keystone','Abutment','AbutmentRepeat','Cistern','CisternRepeat','Understory','Louvre','Tarn','Slipway','Swivel']:
 root=t.parent/'Visit/Output/bench/Output'/(name+'D')
 spikes=[]
 rows=[]
 for test in ('Sweep','Back','Turns','Stress','Revisit'):
  groups={}
  with (root/('Normal'+test+'.tsv')).open(encoding='utf-8-sig') as f:
   for site,i,start,after,batch,end,delta in csv.reader(f,delimiter='\t'):
    group=groups.setdefault(site,[])
    if int(i)<3:continue
    group.append(float(delta))
    if float(delta)>=10:
     spikes.append([site,test,i,float(delta),float(after)-float(start)])
  for site,vals in groups.items():
   rows.append([site,test,len(vals),st.mean(vals),st.median(vals),max(vals),sum(v>=5 for v in vals)])
 assert len(rows)==362 and sum(row[2] for row in rows)==19710
 print(name,len(spikes),'10+ ms',sorted(spikes,key=lambda r:-r[3])[:5])
 print('Highest medians',sorted(rows,key=lambda r:-r[4])[:3])
 print([r for r in rows if r[0] in ('Arc','ReverseCrest','Water_Backwash')])
 for table,fields,values in [('SlowIntervals','view pass index interval_ms submit_ms',spikes),('Distributions','view pass observations mean median peak at_least_5ms',rows)]:
  with (t/'Evidence'/name/(table+'.tsv')).open('w',newline='') as f:
   w=csv.writer(f,delimiter='\t',lineterminator='\n')
   w.writerow(fields.split())
   w.writerows(values)

