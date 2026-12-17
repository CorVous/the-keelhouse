from pathlib import Path
import math
D=Path('Tools/Clearway')
(D/'Output').mkdir(exist_ok=True)
def rows(name):return [line.split('\t')for line in Path('Concepts/Keelhouse/'+name+'.tsv').read_text(encoding='utf-8-sig').splitlines()]
def xyz(a):return tuple(float(x)for x in a.strip('()').split(','))
out=[]
for a,b,p in rows('Spatfall/Test')[1:]:
 if a<b:out.append((a+' to '+b,[xyz(q)for q in p.split()]))
for source in ('Waders','Lace'):
 for name,*v in rows(source+'/Paths'):
  if name=='The changing bench':continue
  out.append((name,[xyz(q)for q in v]))
out.append(('Changing bench revised',[(441.18,4.98,3786.3),(439.7125,4.997,3786.517),(425,7.78,3788.37),(395,7.78,3792.38),(385.72,5.46,3792.13),(384.5,5.46,3792.13),(384.5,5.46,3795.7)]))
print(len(out),'paths',round(sum(math.dist(a,b)for k,p in out for a,b in zip(p,p[1:]))),'metres')
with (D/'Routes.tsv').open('w',encoding='utf-8')as f:
 for k,(name,p) in enumerate(out):
  run=0
  section=[p[0]]
  for u,v in zip(p,p[1:]):
   n=math.ceil(math.dist(u,v)/8)
   for j in range(1,n+1):section.append(tuple(a+(b-a)*j/n for a,b in zip(u,v)))
  for a,b in zip(section,section[1:]):
   if math.dist(a,b)<.0001:continue
   f.write('\t'.join(map(str,(k,name,round(run,4),*a,*b)))+'\n')
   run+=math.dist(a,b)
