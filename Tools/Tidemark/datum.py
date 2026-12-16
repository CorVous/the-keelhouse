import sys
sys.path.insert(0,'Tools/Holdfast')
from sound import *
from functools import lru_cache
from math import sin,cos,pi,tau
base=Path("Tools/Tidemark")
out=base/'Output'
out.mkdir(exist_ok=True)
shop.D=out
raw=lru_cache(None)(raw)
ids=[*range(215,261,3),272]
def pt(a):return V(*a[:3])
def flat(p):return V(p[0],0,p[2])
def fmt(p):return tuple(round(q,4) for q in p)
@lru_cache(None)
def axes(n):
 v,t=raw(n+1)
 d=flat(pt(v[3])-pt(v[0])).unit()
 u=Y.cross(d)
 o=(pt(v[0])+pt(v[2]))*.5+d*.58-Y*.019
 return o,d,u
def pos(n,x,k,y=0):
 o,d,u=axes(n)
 return o+d*x+u*k+Y*y
def local(n,p):
 o,d,u=axes(n)
 return V((p-o).dot(d),(p-o).dot(u),p[1])
def tsv(k,l): (out/(k+'.tsv')).write_text(''.join('\t'.join(map(str,r))+'\n'for r in l))
road={251:331,254:336,257:321,260:326,272:321}
deck={n:297 if n in (215,218,227,230,239)else 303 if n in (236,248)else 300 for n in ids[:12]}
@lru_cache(None)
def tops(n):
 i=road.get(n,deck.get(n))
 o,d,u=axes(n)
 v,t=raw(i)
 L={j:local(n,pt(a))for j,a in enumerate(v)if abs(a[1]-o[1])<.082 and abs(a[0]-o[0])<8 and abs(a[2]-o[2])<8 and (n in deck or a[6].hex()[:6]=="644238")}
 result=[]
 for tri in t:
  if not all(j in L for j in tri):continue
  a,b,c=[L[j]for j in tri]
  if abs((a-b).cross(c-b)[2])<.1:continue
  if max(q[0]for q in (a,b,c))<-.7 or min(abs(q[1])for q in (a,b,c))>7.97:continue
  result.extend([(a,b),(a,c),(b,c)])
 for aid in {227:[321,356],233:[366],236:[336],239:[321],242:[326],245:[376]}.get(n,[]):
  where=shop.D;shop.D=D
  vv,tt=raw(aid)
  shop.D=where
  J={j:local(n,pt(a))for j,a in enumerate(vv)if abs(a[1]-o[1])<.08 and abs(a[0]-o[0])<10 and abs(a[2]-o[2])<10 and a[6].hex()[:6]=='644238'}
  for tri in tt:
   if not all(j in J for j in tri):continue
   a,b,c=[J[j] for j in tri]
   if abs((a-b).cross(c-b)[2])<.002:continue
   if max(q[0]for q in (a,b,c))<.3 or min(q[0]for q in (a,b,c))>5:continue
   if min(q[1]for q in (a,b,c))>1.18 or max(q[1]for q in (a,b,c))< -1.18:continue
   result.extend([(a,b),(a,c),(b,c)])
 return result
@lru_cache(None)
def edge(n,k):
 a=[p+(q-p)*((k-p[1])/(q[1]-p[1])) for p,q in tops(n) if abs(p[1]-q[1])>.00001 and min(p[1],q[1])-.00001<=k<=max(p[1],q[1])+.00001]
 p=max(a,key=lambda p:p[0])
 return p[0],tops(n)[0][0][2]+.011 if n in deck else p[2]
if __name__=='__main__':
 tsv('Axes',[[n,*a,*b,*u]for n in ids for a,b,u in [axes(n)]])
 views=[]
 for n in ids:
  for name,x,k,y,x1,k1,y1,f in [('Sky',.95,.01,6,1,0,0,57),('Top',-2.2,-1,1.54,1.85,0,0,68),('Land',3,-1.8,1.3,-.5,.8,.15,69),('Below',10,.04,-1.35,6,0,-1.15,66)]:
   views.append([name+str(n),*fmt(pos(n,x,k,y)),*fmt(pos(n,x1,k1,y1)),f])
 tsv('Views',views)
