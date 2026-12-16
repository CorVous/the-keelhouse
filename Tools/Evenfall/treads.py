import sys,math
from pathlib import Path
sys.path.insert(0,'Tools/Winnow')
import boards
boards.out=Path('Tools/Evenfall/Output')
for n in ['Spindle Sailmakers climb','Spindle Potters climb']:
 p,q=boards.get(n);out=[]
 j=0
 while j+16<=len(q):
  heights=[p[i][1]for i in q[j]]
  if max(heights)==min(heights):
   vs=[p[i] for r in q[j:j+16]for i in r]
   h=max(x[1] for x in vs)-min(x[1] for x in vs)
   if .028<h<.031 and 2.3<max(math.dist(a,vs[0])for a in vs)<2.8:
    out.append(j);j+=16;continue
  j+=1
 print(n,len(out),out[:10])
 (boards.out.parent/(n+'.txt')).write_text(''.join(str(i)+'\n'for i in out))
