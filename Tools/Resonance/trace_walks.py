import sys
from pathlib import Path
sys.path.insert(0,"Tools/Grade")
import analyze
from analyze import runs
analyze.D=Path('Tools/Resonance/Output')
def stats(pts):
 a=[(q[4]-p[4])*1000 for p,q in zip(pts,pts[1:])]
 return [(abs(j-k),i+1)for i,(j,k)in enumerate(zip(a,a[1:]))]
def report(phase):
 groups={}
 for name,h,s,p,fail in runs(phase):
  if fail:print(name,h,s,fail);continue
  row=groups.setdefault(name.split()[0],[])
  row.extend((x,name,h,s,p[i][:3])for x,i in stats(p))
 for k,v in groups.items():
  x,name,h,s,p=max(v)
  print(k,round(x,2),sum(y[0]>6 for y in v),name,h,s,' '.join(str(round(j,2))for j in p))
if __name__=='__main__':
 for phase in sys.argv[1:]:report(phase)
