"""Compare identical areas of the two latest reference runs and Lintel."""
from pathlib import Path
import csv,statistics as st
t=Path(__file__).resolve().parent/'Evidence'
def areas(tag):
 with (t/tag/(tag+'DAreas.tsv')).open(encoding='utf-8-sig') as f:
  result={r['View']:float(r['MeanMs']) for r in csv.DictReader(f,delimiter='\t')}
 assert len(result)==124
 return result
a,b,c=[areas(k) for k in ('Loom','Clothwork','Lintel')]
assert a.keys()==b.keys()==c.keys()
p=t/'Lintel'
src=t.parent.parent/'Visit'/'Output'/'bench'/'Output'/'LintelD'/'Roster.tsv'
import shutil
def roster(k):return sorted(k.read_text(encoding='utf-8-sig').splitlines())
assert len(roster(src))==1370
for sub in ['New','Edges','Walk']:assert roster(src)==roster(p/sub/'Roster.tsv'),sub
shutil.copyfile(src,p/'TimingRoster.tsv')
data=sorted([(k,a[k],b[k],c[k],round(c[k]-b[k],6)) for k in a],key=lambda x:-x[3])
with (p/'Baseline.tsv').open('w',newline='') as f:
 w=csv.writer(f,delimiter='\t',lineterminator='\n')
 w.writerow(['view','loom','clothwork','lintel','difference_vs_clothwork'])
 w.writerows(data)
print('Area changes vs Clothwork',st.median(x[4] for x in data),min(data,key=lambda x:x[4]),max(data,key=lambda x:x[4]))
print('Passed three times',sum(max(x[1:4])<5 for x in data),'Failed three times', [x[0] for x in data if min(x[1:4])>=5])
print('Prior misses',[(x[0],x[3]) for x in data if max(x[1:3])>=5])
print((p/'LintelTiming.txt').read_text().splitlines()[-2:])
