"""Compare identical areas of the two latest reference runs and Offing."""
from pathlib import Path
import csv,statistics as st
t=Path(__file__).resolve().parent/'Evidence'
def areas(tag):
 with (t/tag/(tag+'DAreas.tsv')).open(encoding='utf-8-sig') as f:
  result={r['View']:float(r['MeanMs']) for r in csv.DictReader(f,delimiter='\t')}
 assert len(result)==124
 return result
a,b,c=[areas(k) for k in ('Clothwork','Lintel','Offing')]
assert a.keys()==b.keys()==c.keys()
p=t/'Offing'
src=t.parent.parent/'Visit'/'Output'/'bench'/'Output'/'OffingD'/'Roster.tsv'
import shutil
def roster(k):return sorted(k.read_text(encoding='utf-8-sig').splitlines())
assert len(roster(src))==1370
for sub in ['Verify','Walk']:assert roster(src)==roster(p/sub/'Roster.tsv'),sub
shutil.copyfile(src,p/'TimingRoster.tsv')
assert roster(src.parent/'Skyline.tsv')==roster(p/'Verify'/'Skyline.tsv')==roster(p/'Walk'/'Skyline.tsv')
shutil.copyfile(src.parent/'SkylineViews.tsv',p/'TimingViews.tsv')
data=sorted([(k,a[k],b[k],c[k],round(c[k]-b[k],6)) for k in a],key=lambda x:-x[3])
with (p/'Baseline.tsv').open('w',newline='') as f:
 w=csv.writer(f,delimiter='\t',lineterminator='\n')
 w.writerow(['view','clothwork','lintel','offing','difference_vs_lintel'])
 w.writerows(data)
print('Area changes vs Lintel',st.median(x[4] for x in data),min(data,key=lambda x:x[4]),max(data,key=lambda x:x[4]))
print('Passed three times',sum(max(x[1:4])<5 for x in data),'Failed three times', [x[0] for x in data if min(x[1:4])>=5])
print('Prior misses',[(x[0],x[3]) for x in data if max(x[1:3])>=5])
print((p/'OffingTiming.txt').read_text().splitlines()[-2:])
with (p/'Verify'/'SkylineViews.tsv').open(encoding='utf-8-sig') as f:
 poses=list(csv.DictReader(f,delimiter='\t'))[:124]
assert {a['view'] for a in poses}==set(c)
with (p/'TimingViews.tsv').open(encoding='utf-8-sig') as f:
 timed=list(csv.DictReader(f,delimiter='\t'))
assert set(c)<={x['view'] for x in timed}
with (p/'Savings.tsv').open('w',newline='') as f:
 w=csv.writer(f,delimiter='\t',lineterminator='\n')
 w.writerow(['number_of_reduced_models','sites','change_median','improved','under_before','under_now','worst_change','site'])
 for n in sorted(set(int(u['count']) for u in poses)):
  keys=[v['view'] for v in poses if int(v['count'])==n]
  change=[c[v]-b[v] for v in keys]
  row=[n,len(keys),round(st.median(change),6),sum(v<0 for v in change),sum(b[v]<5 for v in keys),sum(c[v]<5 for v in keys),round(max(change),6),keys[change.index(max(change))]]
  print(*row)
  w.writerow(row)
print('crossings',sorted(k for k in c if b[k]>=5 and c[k]<5),sorted(k for k in c if b[k]<5 and c[k]>=5))
