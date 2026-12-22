"""Read alternating-frame measurements without treating a cloned shader as an original."""
from pathlib import Path
import collections, statistics as st, csv, sys, shutil
t=Path(__file__).resolve().parent
name=sys.argv[1]
p=t/'Output'/name
q=t/'Evidence/Ribbed'/name
q.mkdir(parents=True,exist_ok=True)
report=(p.parent/(name+'.txt')).read_text(encoding='utf-8-sig')
assert all(k in report for k in ['same = True','reverted = 0','isDirty = False','restored = True'])
assert report.split('activeUndo = ')[1].split(',')[0]==report.split('afterUndo = ')[1].split(',')[0]
(q/'Session.txt').write_text(report)
for item in ['Keys.tsv','Frames.tsv','Selected.tsv','Grid.tsv','Properties.tsv']:
 shutil.copyfile(p/item,q/item)
def rows(f):
 with (q/f).open(encoding='utf-8-sig') as s:return list(csv.DictReader(s,delimiter='\t'))
keys=(q/'Keys.tsv').read_text(encoding='utf-8-sig').splitlines()
assert any('_RIB_' in key for key in keys)
frames=rows('Frames.tsv')
ms=collections.defaultdict(list)
for site,variant,i,j,submit,elapsed in csv.reader((p/'Probe.tsv').read_text(encoding='utf-8-sig').splitlines(),delimiter='\t'):
 g=ms[site,variant,int(i)]
 assert len(g)==int(j)
 g.append(float(elapsed))
data=[['site','variant','rounds','median','incl','win_vs_clone','gain_vs_clone','gain_vs_originals','drift','max_channel','above8','above32']]
for site in sorted(set(k[0] for k in ms)):
 n=max(k[2] for k in ms if k[0]==site)+1
 def med(v,i):return st.median(ms[site,v,i][3:-2])
 for v in sorted(set(k[1] for k in ms if k[0]==site)):
  if name=='RibbedPier':assert n==8 and all(len(ms[site,v,i])==48 for i in range(n))
  gain=[med('Recompile',i)-med(v,i) for i in range(n)]
  delta=[.5*(med('Normal',i)+med('Full',i))-med(v,i) for i in range(n)]
  drift=st.median(abs(med('Normal',i)-med('Full',i)) for i in range(n))
  images=[x for x in frames if x['site']==site and x['mode']==v]
  assert len(images)==5
  data.append([site,v,n,round(st.median(med(v,i) for i in range(n)),5),round(st.mean(x for i in range(n) for x in ms[site,v,i]),5),sum(d>0 for d in gain),round(st.median(gain),5),round(st.median(delta),5),round(drift,5),max(int(r['peak']) for r in images),sum(int(r['over8']) for r in images),sum(int(r['over32']) for r in images)])
  print(*data[-1])
with (q/'Results.tsv').open('w',newline='') as f:csv.writer(f,delimiter='\t',lineterminator='\n').writerows(data)

