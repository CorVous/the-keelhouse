"""Match complete transverse boards in all three authored timber levels."""
from pathlib import Path
import math,struct
d=Path(__file__).resolve().parent/'Output'
def tab(k):return [l.split('\t')for l in(d/(k+'.tsv')).read_text(encoding='utf-8-sig').splitlines()]
def raw(k):
 b=(d/(k+'.bin')).read_bytes()
 n,t=struct.unpack_from('<ii',b)
 return list(struct.iter_unpack('<6fI4f',b[8:8+44*n])),[a for a, in struct.iter_unpack('<i',b[8+44*n:])]
def mid(p,q):return tuple((a+b)*.5 for a,b in zip(p,q))
def candidates(i):
 def anchors(j):
  v,t=raw(f'{i}_{j}')
  cuts={}
  for k in range(0,len(t),3):
   a,b,c=t[k:k+3]
   p,q=v[a][:3],v[b][:3]
   if j<2:
    if not 3.275<math.dist(p,q)<3.285 or abs(p[1]-q[1])>.003:continue
    if j==0 and v[a][-1]!=41:continue
   elif not 2.8<math.dist(p,q)<3.65 or abs(p[1]-q[1])>.28:continue
   cuts[p,q]=k//3
  return v,t,cuts
 data=[anchors(j)for j in range(3)]
 a,b,c=[r[2]for r in data]
 result=[]
 for p,q in a.keys()&b.keys():
  err,k=min((max(math.dist(p,x),math.dist(q,y)),k)for (x,y),k in c.items())
  if err>.25:continue
  result.append((a[p,q],b[p,q],k,err,mid(p,q)))
 result.sort()
 assert all(all(x[j]<y[j]for j in range(3))for x,y in zip(result,result[1:])),i
 return data,result

def parts(i,length):
 data,edges=candidates(i)
 # Only use the start of a new board. The deck below is a separate, uncut mesh.
 assert edges[0][:3]==(0,0,0)
 # Measure the length along the curve, so a hairpin has a fair share.
 run=[0.]
 for u,v in zip(edges,edges[1:]):run.append(run[-1]+math.dist(u[4],v[4]))
 dist=run[-1]+3
 count=max(2,round(dist/length))
 def seam(e):
  return [len(set(t[:e[j]*3]).intersection(t[e[j]*3:]))for j,(v,t,f) in enumerate(data)]
 cuts=[edges[0]]
 for k in range(1,count):
  target=k*dist/count
  def score(j):
   a,b,c,err,centre=edges[j]
   return abs(run[j]-target)+err*85
  options=[j for j in range(1,len(edges)-1)if abs(run[j]-target)<length*.35 and edges[j][3]<.055]
  if options:
   possible=[(sum(seam(edges[j])),score(j),j)for j in options]
   cuts.append(edges[min(possible)[2]])
 cuts.append(tuple(len(t)//3 for v,t,f in data)+(0,None))
 out=[]
 for k,(a,b)in enumerate(zip(cuts,cuts[1:])):
  lo=[1e5]*3;hi=[-1e5]*3
  for j,(v,t,f)in enumerate(data):
   vs=set(t[a[j]*3:b[j]*3])
   assert vs
   if k>0:
    shared=vs.intersection(t[:a[j]*3])
    assert all(math.dist(v[p][:3],a[4])<=2.6 for p in shared),(i,j,k,len(shared))
    if shared and j!=1:print('shared',i,j,k,len(shared))
   for axis in range(3):
    lo[axis]=min(lo[axis],min(v[p][axis]for p in vs))
    hi[axis]=max(hi[axis],max(v[p][axis]for p in vs))
  out.append((i,k,*a[:3],*b[:3],*mid(lo,hi),math.dist(lo,hi)*.5,a[3]))
 return out
if __name__=='__main__':
 for length in (54,80):
  out=[]
  for i in range(30):
   if i in (12,18):continue
   out.extend(parts(i,length))
  (d/f'Run{length}.tsv').write_text(''.join('\t'.join(map(str,row))+'\n'for row in out))
  print(length,len(out),max(r[-1]for r in out),max(r[-2]for r in out))
