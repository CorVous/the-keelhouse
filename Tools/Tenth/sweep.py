from pathlib import Path
from statistics import median
from collections import defaultdict
import sys
root=Path('Tools/Tenth')
out=root/'Output'
def summary(name,file,needed):
 data=defaultdict(list)
 for line in (out/file).read_text().splitlines():
  cam,mode,j,n,sub,ms=line.split()
  if int(j)>=0:
   assert int(n)==10
   data[cam,mode].append(float(ms))
 assert len(data)==needed and all(len(times)==4 for times in data.values())
 order=sorted(data,key=lambda k:(k[1],-median(data[k])))
 lines=['View\tMode\tMedianMs\tWorstBlockMs\tAtOrUnder10']
 for k in order:
  times=data[k]
  lines.append(f'{k[0]}\t{k[1]}\t{median(times):.4f}\t{max(times):.4f}\t{sum(v<=10 for v in times)}')
 for mode in sorted({k[1]for k in order}):
  keys=[k for k in order if k[1]==mode]
  print(mode,len(keys),sum(median(data[k])<=10 for k in keys),sum(max(data[k])<=10 for k in keys),'within; slowest',keys[0][0],round(median(data[keys[0]]),3))
 (root/name).write_text('\n'.join(lines)+'\n',newline='\n')
if __name__=='__main__':
 summary('TraverseTimes.tsv','Traverse/Route.tsv',111)
 summary('GridTimes.tsv','GridTime.tsv',36)
 summary('TurnTimes.tsv','TurnTime.tsv',54)
