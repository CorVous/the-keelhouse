import sys,math
sys.path.insert(0,"Tools")
import Meridian.build as m,Verge.build as v
from pathlib import Path
base=Path("Tools/Cambers")
def spans():
 for k in range(len(m.routes)):
  m.board(k)
  for i in range(1,len(m.run)):
   if m.nodes[i] in m.pool or m.nodes[i]==m.G or k==9:continue
   yield 0,k,i,m,math.ceil(m.width/.66),1
 for i in range(1,10):
  hi=1 if i!=3 else .034
  yield 21,99,i,v,round((hi+1)*v.lat[i]/.642),hi
with open(base/'Lines.tsv','w')as f:
 for id,k,i,g,n,hi in spans():
  for side in [0,4]:
   for j in range(n+1):
    station=-1+(hi+1)*j/n
    p=g.joint(i,station)[side]
    d=g.f[i-1]if not side else g.f[i]*-1
    print(id,k,i,side,j,n,*p,d[0],d[2],sep='\t',file=f)
