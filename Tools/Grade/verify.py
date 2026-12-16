from analyze import *
def raw(tag):
 data=list(runs(tag))
 results=[]
 for name,group in [('routes',data[:284]),('landings',data[284:716]),('slips',data[716:])]:
  moves=0;bursts=0;maximum=0;worst=0;failures=0
  for n,h,s,p,failed in group:
   failures+=int(bool(failed))
   dy=[b[4]-a[4]for a,b in zip(p,p[1:])]
   delta=[abs(b-a)for a,b in zip(dy,dy[1:])]
   moves+=len(p);bursts+=sum(x>.006 for x in delta)
   maximum=max(maximum,max(delta));worst=max(worst,max(map(abs,dy)))
  results.append([name,len(group),failures,moves,round(worst*1000,3),round(maximum*1000,3),bursts])
 return results

if __name__=='__main__':
 for tag in sys.argv[1:]:
  summary=raw(tag)
  print(tag,summary)
  assert [r[1]for r in summary]==[284,432,96]
  if tag!='Original':
   assert not any(r[2]for r in summary)
   assert summary[1][4]<8.3 and summary[1][5]<2.3 and not summary[1][6]
  if tag=='Saved':
   assert (D/'Saved.bin').read_bytes()==(D/'Final.bin').read_bytes()
