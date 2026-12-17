from statistics import median
from spans import tab,d
def times(mode='Timing'):
 nframes={'Timing':18,'Steady':40}[mode]
 rows=tab(mode+'/Timings')
 assert len(rows)==10*nframes
 obs={(k,int(n),kind):float(ms)for k,n,kind,ms in rows}
 summaries=[]
 for key in sorted(set(r[0]for r in rows)):
  a,b=([obs[key,n,tag]for n in range(nframes)] for tag in ('Before','After'))
  delta=[y-x for x,y in zip(a,b)]
  dev=median(abs(x-median(delta))for x in delta)
  summaries.append((key,*(round(m,3)for m in [median(a),median(b),median(delta),dev]),sum(x<0 for x in delta)))
 return summaries
if __name__=='__main__':
 for mode in ['Timing','Steady']:
  for r in times(mode):print(mode,*r)
