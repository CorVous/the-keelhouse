"""Separate slow sustained views from isolated waits without changing any timing gate."""
from pathlib import Path
from collections import defaultdict
from statistics import median,mean
import csv, math
t=Path(__file__).resolve().parent
u=t.parent/'Visit'/'Output'/'bench'/'Output'
e=t/'Evidence'
import sys
quayrepeat=sys.argv[1:]==['quayrepeat']
quay=quayrepeat or sys.argv[1:]==['quay']
spanreach=quay or sys.argv[1:]==['spanreach']
sextant=spanreach or sys.argv[1:]==['sextant']
bend=sextant or sys.argv[1:]==['bend']
operculum=bend or sys.argv[1:]==['operculum']
samphire=operculum or sys.argv[1:]==['samphire']
veil=samphire or sys.argv[1:]==['veil']
shore=veil or sys.argv[1:]==['shore']
dest=e/('SpanReachPacing' if spanreach else 'SextantPacing' if sextant else 'BendPacing' if bend else 'OperculumPacing' if operculum else 'SamphirePacing' if samphire else 'VeilPacing' if veil else 'ShorePacing' if shore else 'AislePacing')
if quay:dest=e/'QuayPacing'
if quayrepeat:dest=e/'QuayRepeatPacing'
dest.mkdir(exist_ok=True)
runs='EdgeWalk LaceWalk CanalWalk PetalWalk PlatformWalk TrussWalk AbutWalk AbutRepeat AisleWalk'.split()
if shore:runs.append('ShoreWalk')
if veil:runs.append('VeilWalk')
if samphire:runs.append('SamphireWalk')
if operculum:runs.append('OperculumWalk')
if bend:runs.append('BendWalk')
if sextant:runs.append('SextantWalk')
if spanreach:runs.append('SpanReachWalk')
if quay:runs.append('QuayWalk')
if quayrepeat:runs.append('QuayRepeat')
def read(p):
 with p.open(encoding='utf-8-sig') as f:return list(csv.DictReader(f,delimiter='\t'))
def write(name,rows):
 with (dest/(name+'.tsv')).open('w',newline='',encoding='utf8') as f:
  csv.writer(f,delimiter='\t',lineterminator='\n').writerows(rows)
def rounded(x):return round(x,5)
def p95(v):return sorted(v)[math.ceil(.95*len(v))-1]
hist=defaultdict(list)
stalls=[['run','site','route','view','index','wait','submit','pending','position']]
history=[['run','site','renders','inclusive','innerMedian','innerP95','innerSlow','innerTotal','innerSubmitMedian','firstMax','worstInner','worstRoute','largestSingleWaitRemoved']]
for tag in runs:
 k=tag+'D'
 totals=read(e/tag/(k+'Areas.tsv'))
 times={(r['Run'],r['View']):r for r in read(e/tag/(k+'Times.tsv'))}
 assert len(times)==362 and len(totals)==124
 sites=defaultdict(list)
 main=defaultdict(list)
 start=defaultdict(list)
 for route,n,trim in [('Sweep',39,0),('Back',39,0),('Turns',75,1),('Stress',114,2),('Revisit',114,2)]:
  by=defaultdict(list)
  with (u/k/('Normal'+route+'.tsv')).open(encoding='utf-8-sig') as f:
   for key,i,before,after,queued,end,interval in csv.reader(f,delimiter='\t'):
    i=int(i)
    assert i==len(by[key]) and int(queued)==min(n-1,i+2)
    site=key.rsplit('_',trim)[0]
    value=float(interval)
    submit=float(after)-float(before)
    pending=float(end)-float(after)
    by[key].append(value)
    sites[site].append(value)
    pos='initial' if i==0 else 'drain' if i>=n-2 else 'inner'
    if i==0:start[site].append(value)
    if pos=='inner':main[site].append((value,submit,route,key,i))
    if value>=16.67:stalls.append([tag,site,route,key,i,rounded(value),rounded(submit),rounded(pending),pos])
  for name,data in by.items():
   results=times[route,name]
   assert len(data)==n and abs(mean(data)-float(results['MeanMs']))<.00001
   assert abs(median(data[1:-2])-float(results['MedianMs']))<.00001
   assert abs(max(data[1:-2])-float(results['MaxMs']))<.00001
 assert sum(map(len,main.values()))==19710 and sum(map(len,sites.values()))==20796
 for r in totals:
  site=r['View']
  allwait=sites[site]
  wait=[q[0] for q in main[site]]
  loc=max(main[site])
  avg=mean(allwait)
  assert abs(avg-float(r['MeanMs']))<.00001
  score=(sum(allwait)-max(allwait))/(len(allwait)-1)
  hist[site].append((avg,median(wait),score))
  history.append([tag,site,len(allwait),rounded(avg),rounded(median(wait)),rounded(p95(wait)),sum(w>=5 for w in wait),len(wait),rounded(median(q[1] for q in main[site])),rounded(max(start[site])),rounded(loc[0]),loc[2]+'/'+loc[3]+'/'+str(loc[4]),rounded(score)])
assert len(hist)==124 and all(len(x)==len(runs) for x in hist.values())
rank=[['site','current','currentInnerMedian','currentWithoutLargest','inclusiveMisses','medianMisses','missesWithoutLargest','runs','typicalMean','typicalInnerMedian']]
for site,series in sorted(hist.items(),key=lambda kv:kv[1][-1][0],reverse=True):
 rank.append([site,*map(rounded,series[-1]),*(sum(s[j]>=5 for s in series) for j in range(3)),len(series),rounded(median(x[0] for x in series)),rounded(median(x[1] for x in series))])
write('Stalls',stalls)
write('History',history)
write('BySite',rank)
for row in rank[1:19]:print(*row[:7])
print('consistent misses', [r[0] for r in rank[1:] if r[5]==len(runs)])
print('current full counts',len([s for s in stalls if s[0]==runs[-1]]))

