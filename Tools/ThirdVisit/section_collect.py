"""Audit image, frame, submission and structural cost of spatial sections."""
from pathlib import Path
from collections import defaultdict
from statistics import median,mean
import csv,shutil,sys
t=Path(__file__).resolve().parent
tag=sys.argv[1]
assert tag.startswith('Shelter') and tag.isalpha()
o=t/'Output'/tag
e=t/'Evidence'/'ShelterView'/tag
e.mkdir(exist_ok=True)
s=o.with_suffix('.txt').read_text(encoding='utf-8-sig')
assert all(k in s for k in ('same = True','isDirty = False','restored = True','reverted = 0','Count = 1370'))
(e/'Session.txt').write_text(s.rstrip()+'\n',encoding='utf8')
def rows(name):
 with (o/(name+'.tsv')).open(encoding='utf-8-sig') as f:return list(csv.DictReader(f,delimiter='\t'))
if tag=='ShelterReplay':
 for key in ['Parts','Faces']:
  rows_all=[]
  for site in dict.fromkeys(q['site'] for q in rows('Frames')):
   lines=(o/(key+site+'.tsv')).read_text(encoding='utf-8-sig').splitlines()
   assert lines and (not rows_all or rows_all[0]==lines[0])
   assert all(q.startswith(site+'\t') for q in lines[1:])
   rows_all.extend(lines if not rows_all else lines[1:])
  (o/(key+'.tsv')).write_text('\n'.join(rows_all)+'\n',encoding='utf8')
parts,frames,faces=map(rows,['Parts','Frames','Faces'])
for key in ['Parts','Frames','Faces','Times']:shutil.copyfile(o/(key+'.tsv'),e/(key+'.tsv'))
timings=defaultdict(list)
with (o/'Times.tsv').open(encoding='utf-8-sig') as f:
 for site,mode,r,i,cpu,dt in csv.reader(f,delimiter='\t'):
  q=timings[site,mode,int(r)]
  assert int(i)==len(q)
  q.append((float(cpu),float(dt)))
out=[['site','mode','meanDraws','meanFaces','max2','max8','max32','peak','innerMedian','gain','wins','drift','inclusive','submit']]
for site in sorted({r['site'] for r in frames}):
 def series(m):
  g=[timings[site,m,r] for r in range(8)]
  assert all(len(seq)==48 for seq in g)
  return [median(q[1] for q in seq[1:-2]) for seq in g],mean(q[1] for seq in g for q in seq),median(q[0] for seq in g for q in seq)
 a=series('Control')[0]
 b=series('Repeat')[0]
 drift=median(abs(x-y) for x,y in zip(a,b))
 for mode in dict.fromkeys(k[1] for k in timings):
  ts,avg,sub=series(mode)
  g=[(x+y)/2-z for x,y,z in zip(a,b,ts)]
  check=[r for r in frames if r['mode']==mode and r['site']==site]
  counts=[r for r in faces if r['mode']==mode and r['site']==site]
  assert len(check)==9 and (len(counts)==9 or not counts and tag=='ShelterHeld')
  n=[max(int(q[k]) for q in check) for k in ('over2','over8','over32','peak')]
  if mode in ('Control','Repeat') and n[0]:print('FAILED 2-level redraw control',site,mode,n)
  out.append([site,mode,*[round(mean(int(r[k]) for r in counts)) if counts else '-' for k in ('draws','faces')],*n,round(median(ts),4),round(median(g),4),sum(x>0 for x in g),round(drift,4),round(avg,4),round(sub,4)])
  print(*out[-1])
with (e/'Results.tsv').open('w',encoding='utf8',newline='') as f:csv.writer(f,delimiter='\t',lineterminator='\n').writerows(out)
print('parts',len(parts),*[sum(int(p[key]) for p in parts) for key in ('faces','vertices','fine','fineVerts')])
