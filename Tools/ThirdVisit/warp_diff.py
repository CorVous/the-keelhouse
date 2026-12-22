"""Keep residual pose IDs and whole-district regressions separate from raft coverage."""
from pathlib import Path
import csv
root=Path(__file__).resolve().parent/'Evidence'/'Warp'
def data(folder):
 with (root/folder/'Trips.tsv').open(encoding='utf-8-sig') as f:return list(csv.DictReader(f,delimiter='\t'))
summary=[]
for tag in ['','Hold']:
 for a,b in zip(data('WarpBefore'+tag), data('WarpAfter'+tag)):
  axes=['code','zone','azimuth','height','fov','bias','travel','offset','eye']
  assert all(a[k]==b[k] for k in axes)
  row={'set':tag or 'First',**{k:a[k] for k in axes}}
  row['both_visible']=int(min(int(a['visible']),int(b['visible']))>0)
  for k in ['visible','local_loss','proxy_loss','travel_pop','all_pop']:
   row[k+'_before']=int(a[k])
   row[k+'_saved']=int(b[k])
   row[k+'_change']=int(b[k])-int(a[k])
  summary.append(row)
assert len(summary)==144
for name,subset in [('Pairs',summary),('Regressions',[x for x in summary if x['all_pop_change']>0]),('Residuals',[x for x in summary if x['travel_pop_saved']>0])]:
 with (root/(name+'.tsv')).open('w',newline='') as f:
  w=csv.DictWriter(f,fieldnames=list(summary[0]),delimiter='\t',lineterminator='\n')
  w.writeheader()
  w.writerows(subset)
 print(name,len(subset),max((x['all_pop_change'] for x in subset),default=0))
print('with signal',sum(x['both_visible'] for x in summary))
for x in sorted(summary,key=lambda x:-x['all_pop_change'])[:7]:
 print(x['code'],x['azimuth'],x['travel'],x['offset'],x['all_pop_change'],x['eye'])

