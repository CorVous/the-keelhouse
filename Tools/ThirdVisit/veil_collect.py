"""Use complete turns for inclusive means, steady samples for paired medians. Count all control changes."""
from pathlib import Path
import csv,sys,shutil
from collections import defaultdict
from statistics import median,mean
t=Path(__file__).resolve().parent
tag=sys.argv[1]
assert tag in ('VeilTry','VeilCheck','VeilSaved')
u=t/'Output'/tag
e=t/'Evidence'/'Drift'/tag
e.mkdir(exist_ok=True)
s=u.with_suffix('.txt').read_text(encoding='utf-8-sig')
assert all(k in s for k in ('same = True','isDirty = False','restored = True','reverted = 0','Count = 1370')) and s.split('activeUndo = ')[1].split(',')[0]==s.split('afterUndo = ')[1].split(',')[0],s[:200]
(e/'Session.txt').write_text(s.rstrip()+'\n',encoding='utf8')
def read(name):
 shutil.copyfile(u/name,e/name)
 with (u/name).open(encoding='utf-8-sig') as f:return list(csv.DictReader(f,delimiter='\t'))
layers=read('Layers.tsv');frames=read('Frames.tsv')
print(len(layers),sum(int(r['verts']) for r in layers)/24)
sites=list(dict.fromkeys(r['site'] for r in frames))
assert len(sites)==(3 if tag=='VeilTry' else 5 if tag=='VeilSaved' else 7) and len(frames)==len(sites)*25
times=defaultdict(list)
shutil.copyfile(u/'Times.tsv',e/'Times.tsv')
with (u/'Times.tsv').open(encoding='utf-8-sig') as f:
 for site,mode,i,k,submit,value in csv.reader(f,delimiter='\t'):
  a=times[site,mode,int(i)]
  assert len(a)==int(k)
  a.append((float(submit),float(value)))
assert len(times)==len(sites)*50 and all(len(a)==44 for a in times.values())
out=[['site','mode','steady','ms_saved','wins','redraw_drift','inclusive','median_submit','peak','pixels_gt2','pixels_gt8','pixels_gt32']]
for site in sites:
 def series(m):
  turns=[times[site,m,i] for i in range(10)]
  return [median(j[1] for j in a[1:-2]) for a in turns],mean(j[1] for a in turns for j in a),median(j[0] for a in turns for j in a)
 a=series('Control')[0];b=series('Repeat')[0]
 drift=median(abs(x-y) for x,y in zip(a,b))
 for m in ['Control','Repeat','Short','Round','None']:
  checks=[r for r in frames if r['mode']==m and r['site']==site]
  assert len(checks)==5
  worst=[max(int(r[k]) for r in checks) for k in ('peak','over2','over8','over32')]
  ts,avg,submit=series(m)
  gain=[(x+y)/2-z for x,y,z in zip(a,b,ts)]
  out.append([site,m,round(median(ts),4),round(median(gain),4),sum(g>0 for g in gain),round(drift,4),round(avg,4),round(submit,4),*worst])
  print(*out[-1])
with (e/'Results.tsv').open('w',encoding='utf8',newline='') as f:csv.writer(f,delimiter='\t',lineterminator='\n').writerows(out)

