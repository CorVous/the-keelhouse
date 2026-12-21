"""Describe stalls and sustained costs. The course report remains unchanged."""
from pathlib import Path
import csv, statistics as st, sys
from interval_clock import split_clock, validate
validate()
t=Path(__file__).resolve().parent
runs=['Lamplight','LamplightRepeat','Mooring','Bowline','Fairlead','Crosshead','Baluster','Perch','Verdigris','Wick','Lantern','Spindle','Bracework','BraceRepeat','Trestle','TrestleRepeat','Lacquer','Keystone','Abutment','AbutmentRepeat','Cistern','CisternRepeat','Understory','Louvre','Tarn','Slipway','Swivel','Skein','Calcite','Facet','Reach','ReachFinal','Inland','Crestline','Gutter','Selvedge','Tackle','TackleRepeat','Bolt','Heelspan','HeelStop','JointBay','Shoal','Sounder','Rib','Weir','Net','Stillwater','StillwaterRepeat','Warp','Selvage','Lattice','Fluted','Mirror','MirrorAgain','Yard','Sill','Loom','Clothwork','Lintel','Offing','Basin','Prism','Cove','PileDive','BelowDeck','Vela','VelaRepeat','Steam','Stern','Swell','FarSide']
for name in runs:
 if '--check' not in sys.argv and name not in (sys.argv[1:] or runs[-1:]):continue
 root=t.parent/'Visit/Output/bench/Output'/(name+'D')
 spikes=[]
 rows=[]
 for test in ('Sweep','Back','Turns','Stress','Revisit'):
  groups={}
  with (root/('Normal'+test+'.tsv')).open(encoding='utf-8-sig') as f:
   for site,i,start,after,batch,end,delta in csv.reader(f,delimiter='\t'):
    group=groups.setdefault(site,[])
    assert len(group)==int(i)
    group.append((float(start),float(after),int(batch),float(end),float(delta)))
  for site,requests in groups.items():
   vals=[item[-1] for item in requests[3:]]
   for i,(active,submit,remainder) in enumerate(split_clock(requests)):
    start,after,_,_,delta=requests[i]
    if i>=3 and delta>=10:
     spikes.append([site,test,i,delta,','.join(map(str,active)),round(submit,6),round(remainder,6),round(after-start,6)])
   rows.append([site,test,len(vals),st.mean(vals),st.median(vals),max(vals),sum(v>=5 for v in vals)])
 assert len(rows)==362 and sum(row[2] for row in rows)==19710
 print(name,len(spikes),'10+ ms',sorted(spikes,key=lambda r:-r[3])[:5])
 print('Highest medians',sorted(rows,key=lambda r:-r[4])[:3])
 print([r for r in rows if r[0] in ('Arc','ReverseCrest','Water_Backwash')])
 if '--check' in sys.argv:continue
 for table,fields,values in [('AlignedIntervals','view pass index interval_ms active_indices active_submit_ms other_ms same_request_submit_ms',spikes),('Distributions','view pass observations mean median peak at_least_5ms',rows)]:
  with (t/'Evidence'/name/(table+'.tsv')).open('w',newline='') as f:
   w=csv.writer(f,delimiter='\t',lineterminator='\n')
   w.writerow(fields.split())
   w.writerows(values)

