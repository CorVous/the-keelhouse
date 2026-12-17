from pathlib import Path
from statistics import median
from collections import defaultdict
root=Path('Tools/Tenth')
out=root/'Output'
def measure(stem,blocks,views=18):
 data=defaultdict(list)
 for line in (out/(stem+'Time.tsv')).read_text().splitlines():
  cam,mode,j,n,sub,ms=line.split()
  if int(j)>=0:
   assert int(n)==10
   data[cam,mode].append(float(ms))
 assert len(data)==views*2 and all(len(t)==blocks for t in data.values())
 a,b=sorted(set(k[1]for k in data))
 cams=sorted({k[0]for k in data},key=lambda k:-median(data[k,b]))
 lines=['View\tBaselineMs\tTrialMs\tWorstTrialMs\tTrialAtOrUnder10']
 for cam in cams:
  v=data[cam,b]
  lines.append(f'{cam}\t{median(data[cam,a]):.4f}\t{median(v):.4f}\t{max(v):.4f}\t{sum(x<=10 for x in v)}')
 for k in a,b:
  print(k,len(cams),sum(median(data[c,k])<=10 for c in cams),sum(max(data[c,k])<=10 for c in cams),median(median(data[c,k]) for c in cams))
 pixels=[line.split()for line in(out/(stem+'Pixels.tsv')).read_text().splitlines()]
 assert len(pixels)==111 and all(int(r[-1])==0 for r in pixels)
 print('peak, total above 12 and 48',max(int(r[2])for r in pixels),sum(int(r[3])for r in pixels),sum(int(r[4])for r in pixels))
 (root/(stem+'Times.tsv')).write_text('\n'.join(lines)+'\n',newline='\n')
if __name__=='__main__':
 measure('Axial',7)
