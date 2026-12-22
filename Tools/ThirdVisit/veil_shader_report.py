from pathlib import Path
from collections import defaultdict
from statistics import median,mean
import csv,sys,shutil
t=Path(__file__).resolve().parent
k=sys.argv[1]
assert k in ('VeilShader','VeilReserve')
o=t/'Output'/k
e=t/'Evidence'/'Drift'/k
e.mkdir(exist_ok=True)
s=o.with_suffix('.txt').read_text(encoding='utf-8-sig')
assert all(x in s for x in ('same = True','isDirty = False','restored = True','reverted = 0','Count = 1370')) and s.split('activeUndo = ')[1].split(',')[0]==s.split('afterUndo = ')[1].split(',')[0],s[:300]
(e/'Session.txt').write_text(s.rstrip()+'\n',encoding='utf8')
for name in ['Frames.tsv','Times.tsv']:shutil.copyfile(o/name,e/name)
with (o/'Frames.tsv').open(encoding='utf-8-sig') as f:frames=list(csv.DictReader(f,delimiter='\t'))
sites=list(dict.fromkeys(r['site'] for r in frames))
ts=defaultdict(list)
with (o/'Times.tsv').open(encoding='utf-8-sig') as f:
 for loc,mode,i,j,c,v in csv.reader(f,delimiter='\t'):
  g=ts[loc,mode,int(i)];assert len(g)==int(j)
  g.append(float(v))
assert len(ts)==len(sites)*72 and len(frames)==30*len(sites) and all(len(v)==44 for v in ts.values())
rows=[['site','mode','steady','gain','wins','redraw','gain_over_compile','wins_over_compile','inclusive','max','pixels_gt2','pixels_gt8']]
for site in sites:
 def data(mode):return [median(ts[site,mode,i][1:-2]) for i in range(12)]
 controls=[(x+y)/2 for x,y in zip(data('Control'),data('Repeat'))]
 drift=median(abs(x-y) for x,y in zip(data('Control'),data('Repeat')))
 for mode in ['Control','Repeat','Compile','Early','Clip','Ray']:
  times=data(mode)
  gain=[c-x for c,x in zip(controls,times)]
  cc=[c-x for c,x in zip(data('Compile'),times)]
  screen=[f for f in frames if f['site']==site and f['mode']==mode]
  assert len(screen)==5
  avg=mean(v for i in range(12) for v in ts[site,mode,i])
  r=[site,mode,round(median(times),4),round(median(gain),4),sum(x>0 for x in gain),round(drift,4),round(median(cc),4),sum(x>0 for x in cc),round(avg,4),*[max(int(f[key]) for f in screen) for key in ('peak','over2','over8')]]
  rows.append(r)
  print(*r)
with (e/'Results.tsv').open('w',encoding='utf8',newline='') as f:csv.writer(f,delimiter='\t',lineterminator='\n').writerows(rows)

