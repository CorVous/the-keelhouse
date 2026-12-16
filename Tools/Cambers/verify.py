import sys
from fit import *

def sides(tag):
 d=collections.defaultdict(list)
 for *keys,k,h,label in read(out/('Sides'+tag+'.tsv')):
  d[tuple(keys)].append((float(h),label))
 maxima={k:max((abs(a[0]-b[0]),a[1],b[1])for a,b in zip(v,v[1:]))for k,v in d.items()}
 print(len(maxima),len({k[:3]for k in maxima}),sum(1 for v in maxima.values()if v[0]>.012),sum(1 for v in maxima.values()if v[0]>.03))
 print(sorted(maxima.items(),key=lambda row:-row[1][0])[:3])
 return maxima
def drops(tag):
 rows=read(out/('Lips'+tag+'.tsv'))
 print(len(rows),collections.Counter((r[-2],r[-3])for r in rows),min(float(r[-1])for r in rows),max(float(r[-1])for r in rows))

def wide(tag):
 v=iter(struct.iter_unpack('f',(out/('Wide'+tag+'.bin')).read_bytes()))
 def one(n):
  return [[next(v)[0] for k in range(1041 if n.startswith("Turn")else 301)]for j in range(29)]
 rows={n:one(n)for n in list(spots)+['Blue boards']}
 assert next(v,False)==False
 return rows

def area(a,b,c):
 x,y,z=(v-w for v,w in zip(b,a))
 u,v,w=(k-l for k,l in zip(c,a))
 return (y*w-z*v,z*u-x*w,x*v-y*u)
def quality():
 for r in read(base/'Pieces.tsv'):
  i=int(r[0]);pts,ts=get(i)
  ps=list(pts)
  buf=(out/(str(i)+'.patch')).read_bytes()
  lim=16*int(r[10])
  for j,x,y,z in struct.iter_unpack('ifff',buf[:lim]):
   ps[j]=(x,y,z)
  omit=set(j for j, in struct.iter_unpack('i',buf[lim:]))
  if i in [1,2]:
   buf=(out/(str(i)+'.split')).read_bytes()
   n,k=struct.unpack_from('ii',buf);extra=list(pts)
   for a,b,t in struct.iter_unpack('iif',buf[8:8+12*n]):
    v=tuple(x+(y-x)*t for x,y in zip(extra[a],extra[b]))
    extra.append(v);ps.append(v)
   pts=extra;ts=list(struct.iter_unpack('iii',buf[8+12*n:]))
  flips=[];bad=[]
  for j,t in enumerate(ts):
   if j in omit or all(pts[a]==ps[a]for a in t):continue
   n=area(*(pts[a]for a in t));m=area(*(ps[a]for a in t))
   if math.hypot(*m)<1e-8 and math.hypot(*n)>1e-7:bad.append(j)
   if sum(x*y for x,y in zip(n,m))<0:flips.append(j)
  assert not flips and not bad,(i,flips[:5],bad[:5])

def verify(tag):
 quality()
 a=wide("Before");b=wide(tag)
 assert sum(len(l) for v in b.values()for l in v)==449558
 assert not any(x>-90 and y<-90 for n in b for l,h in zip(a[n],b[n]) for x,y in zip(l,h))
 assert not any(y<-90 for n in b for l in b[n][2:-2] for y in l)
 for n,r in b.items():
  if n=='Gauge':continue
  # Walking lanes only, excluding the sign 2.9 m before Fifth Tide
  # and the overhead sign beyond the 2.8 m Needle joint test.
  worst=max((round(abs(x-y)*1000,2),j-14,k-len(h)//2) for j,h in enumerate(r) if abs(j-14)<=10 for k,(x,y)in enumerate(zip(h,h[1:])) if (n!="Door Fifth tide" or k>80) and (n!="Turn 3" or abs(k-520)<=140))
  print(n,worst)
  assert worst[0]<12
 print('Before and after')
 sides("Before");edges=sides(tag);drops(tag)
 assert len(edges)==1444 and max(h for h,*_ in edges.values())<.009
 assert all(r[-2]=='True' and int(r[-3])>0 and abs(float(r[-1]))<.145 for r in read(out/('Lips'+tag+'.tsv')))
 status=(out/('Walk'+tag+'.txt')).read_text(encoding='utf-8-sig').splitlines()
 print(status[:2])
 assert len(status)==1 and status[0].startswith('232844 143 ') and float(status[0].split()[2])<.056
if __name__=='__main__':verify(sys.argv[1]if len(sys.argv)>1 else 'Saved')
