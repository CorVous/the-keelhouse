import sys
from pathlib import Path
sys.path.insert(0,'Tools/Grade')
import analyze
analyze.D=Path('Tools/Ferrules/Output')
from analyze import runs
def raw(tag):
 data=list(runs(tag))
 results=[]
 groups=[('routes',data[:284]),('landings',data[284:716])] if len(data)==892 else []
 assert len(data) in (176,892)
 groups.append(('slips',data[-176:-80]))
 for j,n in enumerate(['Wood','Nest','Bird','Crab']):
  groups.append((n,data[-80+j*4::16]+data[-80+j*4+1::16]+data[-80+j*4+2::16]+data[-80+j*4+3::16]))
 for name,group in groups:
  moves=0;bursts=0;maximum=0;worst=0;failures=0
  for n,h,s,p,failed in group:
   failures+=int(bool(failed))
   if failed:print(n,h,s,failed)
   dy=[b[4]-a[4]for a,b in zip(p,p[1:])]
   delta=[abs(b-a)for a,b in zip(dy,dy[1:])]
   moves+=len(p);bursts+=sum(x>.006 for x in delta)
   maximum=max(maximum,max(delta));worst=max(worst,max(map(abs,dy)))
  results.append([name,len(group),failures,moves,round(worst*1000,3),round(maximum*1000,3),bursts])
 return results

if __name__=='__main__':
 for tag in sys.argv[1:]:
  print(tag)
  rows=raw(tag)
  for row in rows:print(*row)
  if tag in ('Final','Save','Saved'):
   assert [r[1]for r in rows]==[284,432,96,20,20,20,20]
   assert all(r[2]==0 and r[6]==0 and r[5]<6 and r[4]<15 for r in rows)
  if tag=='Saved':
   b=analyze.D
   assert (b/'Saved.bin').read_bytes()==(b/'Final.bin').read_bytes()==(b/'Save.bin').read_bytes()
