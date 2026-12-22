"""Compare like-for-like editor courses, retaining first waits in the reported means.
These are successive revisions. Do not infer a causal cost from differences between runs."""
from pathlib import Path
import statistics as st
import csv
root=Path(__file__).resolve().parent/'Evidence'
runs=['Fiddler','Sail','SailRepeat','Pitch','PitchReturn','Cooper','Tiller','Cantilever','Foothold']
def rows(name,suffix):
 with open(root/name/(name+'D'+suffix+'.tsv'),encoding='utf-8-sig') as f:
  return list(csv.DictReader(f,delimiter='\t'))
def key(k):
 return (k['Run'],k['View'])
locations={};turns={}
for name in runs:
 x=rows(name,'Areas')
 a=rows(name,'Times')
 locations[name]={k['View']:float(k['MeanMs']) for k in x}
 turns[name]={key(k):k for k in a}
 assert len(locations[name])==124 and len(turns[name])==362
 assert sum(int(k['Renders']) for k in a)==20796
 assert locations[name].keys()==locations[runs[0]].keys()
 assert turns[name].keys()==turns[runs[0]].keys()
def write(tag,header,data):
 with open(root/'Foothold'/tag,'w',encoding='utf-8',newline='') as f:
  w=csv.writer(f,delimiter='\t',lineterminator='\n')
  w.writerow(header);w.writerows(data)
def stats(a):return [sum(x>=5 for x in a),round(st.median(a),5),round(min(a),5),round(max(a),5)]
data=[]
for site in locations[runs[-1]]:
 a=[v[site] for v in locations.values()]
 data.append([site,*stats(a),*a])
data.sort(key=lambda v:(-v[1],-v[2]))
write('RepeatAreas.tsv',['View','Misses','Median','Min','Max',*runs],data)
for r in data[:12]:print(*r[:5],r[-1])
data=[]
for pose in turns[runs[-1]]:
 a=[float(v[pose]['MeanMs']) for v in turns.values()]
 p=[float(v[pose]['P95Ms']) for v in turns.values()]
 spike=[float(v[pose]['MaxMs']) for v in turns.values()]
 data.append([*pose,*stats(a),round(st.median(p),5),sum(v>=20 for v in spike),round(max(spike),5),*a])
data.sort(key=lambda r:(-r[2],-r[3]))
write('RepeatTurns.tsv',['Run','View','Misses','Median','Min','Max','MedianP95','Spikes20','WorstInterval',*runs],data)
print('worst turns')
for r in data[:6]:print(*r[:9])
print('most spikes')
for r in sorted(data,key=lambda r:(-r[7],-r[8]))[:5]:print(*r[:9])
