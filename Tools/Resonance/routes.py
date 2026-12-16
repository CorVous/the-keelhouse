import sys
sys.path.insert(0,'Tools/Spatway')
import shop
from shop import *
root=Path('Tools/Resonance')
D=shop.D=root/'Output'
def tops(i,minArea=.15):
 v,t=raw(i)
 for j,tri in enumerate(t):
  a,b,c=[V(*v[k][:3])for k in tri]
  n=(b-a).cross(c-a)
  if n[1]>2*minArea:yield j,n[1]*.5,v[tri[0]][6].hex(),[a,b,c]
def pp(a):return ','.join(str(round(x,3))for x in a)
def stations(i):
 q=list(tops(i,1))
 res=[]
 for (_,_,_,(a,b,c)),(_,_,_,(d,e,f)) in zip(q[::2],q[1::2]):
  # The Fen access cut clipped a corner of the outer rim.
  if i==116 and len(res)==42:
   res.append((c,list(tops(i,1))[85][3][0]))
   continue
  if i==116 and len(res)==43:
   res.append((b,c))
   continue
  assert a==d and c==e
  if not res:res.append((a,f))
  assert math.dist(res[-1][0],a)<.001 and math.dist(res[-1][1],f)<.001
  res.append((b,c))
 return res
def mid(ab):return (ab[0]+ab[1])*.5
def lane(rows,off):
 return [mid(ab)+(ab[1]-ab[0]).unit()*min(abs(off),min(j,len(rows)-1-j)*.28)*(1 if off>0 else -1)for j,ab in enumerate(rows)]
def samples(points):
 lengths=[0.]
 for a,b in zip(points,points[1:]):lengths.append(lengths[-1]+math.hypot(a[0]-b[0],a[2]-b[2]))
 n=math.ceil(lengths[-1]/.04)
 j=0
 for k in range(n+1):
  d=lengths[-1]*k/n
  while j+2<len(points) and d>lengths[j+1]:j+=1
  yield points[j]+(points[j+1]-points[j])*((d-lengths[j])/(lengths[j+1]-lengths[j]))
# Each section is ordered east to west. The crossfall at the lower end
# follows the two adjacent facets of the listening walk exactly.
lip=[s[0] for s in stations(116)[42:45]]
def ramp(t,u=0):
 a=lip[1]+(lip[0 if u<0 else 2]-lip[1])*abs(u)
 b=V(-159.22-1.57*u,2.5,-217.275)
 return a*(1-t)+b*t+Y*((b[1]-a[1])*(t*t*(3-2*t)-t))
def sidetrip(u,turn):
 p=ramp(0,u)
 a=p+V(-.225,0,1.45)
 if turn:
  side=V(.988,.0035,.155)*turn
  start=a+side*1.34
  end=ramp(.1,u)
  lead=[a+side*d for d in [5.8,3.2,2.1]]
  for k in range(13):
   t=k/12
   lead.append(start*((1-t)**2)+a*(2*(1-t)*t)+end*t*t)
 else:lead=[a,p]
 return lead+[ramp(k/30,u)for k in range(4 if turn else 1,31)]+[ramp(1,u)-Z*3.5]
def lines():
 for turn,name in [(0,'Stage'),(1,'East'),(-1,'West')]:
  for u in [0,-.3,.3,-.55,.55]:yield name+' '+str(u),sidetrip(u,turn)
 for i,name in [(111,'Roots'),(116,'Listening'),(121,'Counter')]:
  rows=stations(i)
  print(name,len(rows),pp(mid(rows[0])),pp(mid(rows[-1])))
  for o in [0,.48,-.48,.9,-.9]:
   p=lane(rows,o)
   if i==121:p.insert(0,p[0]+X*1.6)
   yield name+' '+str(o),p
if __name__=='__main__':
 with (D/'Lanes.tsv').open('w')as f:
  for name,p in lines():f.write(name+'\t'+' '.join(','.join('%.6f'%v for v in a)for a in samples(p))+'\n')
