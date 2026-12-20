"""Distinguish recurrent misses from single-turn or first-wait stalls across the latest six passes."""
from pathlib import Path
import csv,statistics
root=Path(__file__).resolve().parent/'Evidence'
runs=['Selvedge','Tackle','TackleRepeat','Bolt','Heelspan','HeelStop']
def table(tag):
 p=root/tag/(tag+'DAreas.tsv')
 a={r['View']:r for r in csv.DictReader(p.open(encoding='utf-8-sig'),delimiter='\t')}
 assert len(a)==124 and sum(int(r['Renders']) for r in a.values())==20796
 return a
def compare():
 data=list(map(table,runs))
 assert all({k:r['Renders'] for k,r in a.items()}=={k:r['Renders'] for k,r in data[0].items()} for a in data)
 lines=[]
 for key in data[0]:
  ms=[float(a[key]['MeanMs']) for a in data]
  lines.append([key,sum(m>=5 for m in ms),round(statistics.median(ms),6),round(max(ms)-min(ms),6)]+ms)
 lines.sort(key=lambda a:(-a[1],-a[2],a[0]))
 with (root/runs[-1]/'RecentSites.tsv').open('w',newline='') as f:
  w=csv.writer(f,delimiter='\t',lineterminator='\n')
  w.writerow(['View','Misses','MedianOfMeansMs','RangeMs']+runs)
  w.writerows(lines)
 for r in lines:
  if r[1]:print(*r[:4])
if __name__=='__main__':compare()

