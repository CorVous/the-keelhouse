"""Retain measured and unobserved draws. Pair alternating timing rounds with both controls."""
import csv,sys,shutil,statistics as st
from pathlib import Path
from collections import defaultdict,Counter
t=Path(__file__).resolve().parent
tag=sys.argv[1]
assert tag.startswith('Shelter') and tag.isalpha()
o=t/'Output'/tag
e=t/'Evidence'/'ShelterView'/tag
e.mkdir(exist_ok=True)
def read(name):
 with (o/(name+'.tsv')).open(encoding='utf-8-sig') as f:return list(csv.DictReader(f,delimiter='\t'))
def save(name,rows):
 with (e/(name+'.tsv')).open('w',encoding='utf8',newline='') as f:csv.writer(f,delimiter='\t',lineterminator='\n').writerows(rows)
s=o.with_suffix('.txt').read_text(encoding='utf-8-sig')
assert all(k in s for k in ['same = True','isDirty = False','restored = True','reverted = 0','Count = 1370'])
(e/'Session.txt').write_text(s.rstrip()+'\n',encoding='utf8')
parts=read('Parts')
shots=read('Individual')
frames=read('Frames')
counts=read('Counts')
timings=defaultdict(list)
with (o/'Times.tsv').open(encoding='utf-8-sig') as f:
 for site,mode,r,i,cpu,dt in csv.reader(f,delimiter='\t'):
  q=timings[site,mode,int(r)]
  assert int(i)==len(q)
  q.append((float(cpu),float(dt)))
by=defaultdict(list)
for row in shots:by[row['site'],row['id']].append(row)
assert len(by)==len(parts)
for row in parts:
 views=by[row['site'],row['id']]
 assert len(set(v['angle'] for v in views))==len(views)
 for k in ('peak','over2','over8','over32'):
  assert max(int(v[k]) for v in views)==int(row[k])
for name in ['Parts','Individual','Counts','Frames','Times']:
 shutil.copyfile(o/(name+'.tsv'),e/(name+'.tsv'))
summary=[['site','mode','draws','faces','max2','max8','max32','innerMedian','gain','wins','controlDifference','inclusive','submit']]
extent=[['site','shader','measured','zero','speck','patch','light','remaining']]
for site in sorted({r['site'] for r in parts}):
 subset=[r for r in parts if r['site']==site]
 for shader in sorted({r['shader'] for r in subset}):
  sizes=Counter()
  for p in subset:
   if p['shader']!=shader:continue
   n=int(p['over8'])
   key='zero' if int(p['over2'])==0 else 'speck' if n<=8 else 'patch' if n<=128 else 'light' if n<=1024 else 'remaining'
   sizes[key]+=int(p['faces'])
  extent.append([site,shader,sum(sizes.values()),*[sizes[n] for n in ('zero','speck','patch','light','remaining')]])
 def series(mode):
  blocks=[timings[site,mode,i] for i in range(8)]
  assert all(len(q)==48 for q in blocks)
  return [st.median(dt for _,dt in q[1:-2]) for q in blocks],st.mean(dt for q in blocks for _,dt in q),st.median(cpu for q in blocks for cpu,_ in q)
 a=series('Control')[0]
 b=series('Repeat')[0]
 d=st.median(abs(x-y) for x,y in zip(a,b))
 for c in counts:
  label=c['mode']
  if c['site']!=site or label in ('Tested','Frustum'):continue
  v=[f for f in frames if f['site']==site and f['mode']==label]
  assert len(v)==9
  n=tuple(max(int(q[k]) for q in v) for k in ['over2','over8','over32'])
  if label in ('Control','Repeat'):assert n[0]==0
  w,avg,cpu=series(label)
  delta=[(x+y)/2-z for x,y,z in zip(a,b,w)]
  summary.append([site,label,int(c['objects']),int(c['faces']),*n,round(st.median(w),4),round(st.median(delta),4),sum(x>0 for x in delta),round(d,4),round(avg,4),round(cpu,4)])
save('Results',summary)
save('Contributors',extent)
for r in summary:print(*r)
print('measurements',len(parts),len(shots))

