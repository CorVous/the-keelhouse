from pathlib import Path
from math import dist
R=Path("Tools/Gravel")
L=Path("Tools/Loquat")
def rows(f):return [l.split('\t')for l in f.read_text(encoding='utf-8-sig').splitlines()]
a=rows(L/'Routes.tsv')
h=rows(L/'Output/SavedHits.tsv')
assert len(h)==9
shots=[];test=[];lines=[]
def shot(title,p,q,fov=72):shots.append([title,*p,*q,fov])
for i,r in enumerate(sorted(h,key=lambda r:int(r[0]))):
 k=int(r[0])
 t=a[k]
 p=list(map(float,t[3:6]))
 q=list(map(float,t[6:9]))
 assert t[1] in ['South','North']
 n=(float(r[5])+float(r[6]))*.5/dist(p,q)
 x,y,z=[l+(m-l)*n for l,m in zip(p,q)]
 label=t[1]+str(k)
 lines.append([label,k,x,y,z,float(r[8]),min(abs(float(r[c]))for c in (9,10))])
 d=a[k-1];eye=[float(d[3]),18.08,float(d[5])]
 shot(label,eye,[x,16.68,z])
 for u in range(k-1,k+2):test.append([i,label,'',*a[u][3:9]])
for label,p,q in [('Post',(87,7.2,134),(87,6.55,143.75)),('Join',(87,7.6,152),(87,6.5,144)),('Top',(87,26,143.7),(87,6,143.75)),('Seed',(87,7.55,158),(87,6.6,151))]:shot(label,p,q)
def write(f,rows):
 with (R/f).open("w") as fp:
  for r in rows:print(*r,sep='\t',file=fp)
write('All.tsv',shots)
write('Hits.tsv',lines)
for j,(lo,hi) in enumerate([(126,144),(144,150),(150,151.6),(151.6,163)]):
 def y(z):return 6+min(z-144,0)/19+max(0,min(z-150,1.6))*.023
 test.append([9,'Post','',87,y(lo),lo,87,y(hi),hi])
for k,r in enumerate(a[:232]):
 test.append([10 if k<116 else 11,'Full '+r[1],'',*r[3:9]])
write('Routes.tsv',test)
