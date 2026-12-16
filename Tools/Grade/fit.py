from pathlib import Path
import math,struct,collections
here=Path('Tools/Grade')
out=here/'Output'
def read(name):
 b=(out/(name+'.mesh')).read_bytes()
 nv,nt=struct.unpack_from('<2i',b)
 return list(struct.iter_unpack('<6f4s4f',b[8:8+nv*44])),list(struct.iter_unpack('<3i',b[8+nv*44:]))

from math import sin,cos,tau,hypot,dist
def sub(a,b):return tuple(x-y for x,y in zip(a,b))
def dot(a,b):return sum(x*y for x,y in zip(a,b))
def norm(a):return math.sqrt(dot(a,a))
def unit(a):return tuple(x/norm(a) for x in a)
def mid(a,b):return tuple((x+y)/2 for x,y in zip(a,b))
def yset(a,y):return a[0],y,a[2]
def drop(a,d):return yset(a,a[1]-d)
def cross(a,b):return a[1]*b[2]-a[2]*b[1],a[2]*b[0]-a[0]*b[2],a[0]*b[1]-a[1]*b[0]
def tint(h):return bytes.fromhex(h+'ff')
class Surface:
 def __init__(self):
  self.v=[];self.t=[];self.ids={}
 def add(self,p):
  if p not in self.ids:self.ids[p]=len(self.v);self.v.append(p)
  return self.ids[p]
 def copy(self,v,t):
  for tri in t:self.t.append(tuple(self.add(v[j]) for j in tri))
 def sheet(self,pts,col='285c57',uv=None,flip=True):
  normal=unit(cross(sub(pts[1],pts[0]),sub(pts[2],pts[0])))
  if flip:normal=tuple(-x for x in normal)
  color=tint(col) if type(col)==str else col
  ix=[self.add((*p,*normal,color,*st))for p,st in zip(pts,uv or [(.5,0,0,1)]*len(pts))]
  for i in range(1,len(ix)-1):
   t=(ix[0],ix[i],ix[i+1])
   self.t.append(t[::-1]if flip else t)
 def write(self,name):
  with (out/(name+'.fit')).open('wb')as f:
   f.write(struct.pack('<2i',len(self.v),len(self.t)*3))
   for p in self.v:f.write(struct.pack('<6f4s4f',*p))
   for t in self.t:f.write(struct.pack('<3i',*t))
  return len(self.t)
def quay(name):
 v,t=read(name)
 k=272 if name=='Punt to Strand'else 0
 ring=[v[t[i][0]][:3]for i in range(k,k+56,2)]
 y=v[t[k+108][0]][1]
 # For feet use a solid cap, including the joints between decorative boards.
 cap=Surface()
 for i,tri in enumerate(t[k:]):
  if 108<=i<150:continue
  cap.copy(v,[tri])
 cap.v=[(*yset(p,y),*p[3:])if abs(p[1]-y)<.02 else p for p in cap.v]
 if not k:record(name,None,cap)
 return [yset(p,y) for p in ring],cap
def record(name,visible,contact):
 counts.append((name,visible.write(name+' timber') if visible else 0,contact.write(name+' footing')))
def join(name,end,node,limit):
 # Orient the opening in the local frame of the first straight span.
 def edge(i):
  t=tris[8*i if i<limit else 8*(i-1)]
  if i<limit:return verts[t[2]][:3],verts[tris[8*i+1][2]][:3]
  return verts[t[1]][:3],verts[t[0]][:3]
 def row(i):
  a,b=edge(limit-i if end else i)
  return (b,a) if end else (a,b)
 center=mid(*row(0))
 right=unit(sub(row(0)[1],row(0)[0]))
 axis=cross((0,1,0),right)
 w=dist(*row(0))/2
 def X(p):return dot(sub(p,center),right)
 def Z(p):return dot(sub(p,center),axis)
 def at(x,y,z):return center[0]+x*right[0]+z*axis[0],y,center[2]+x*right[2]+z*axis[2]
 assert Z(mid(*row(1)))>1
 ring=quays[node][0];Y=ring[0][1]
 R=max(Z(p) for p in ring)
 assert 4<R<5.81
 def boundary(x):
  return max(Z(p)+(Z(q)-Z(p))*(x-X(p))/(X(q)-X(p)) for p,q in zip(ring,ring[1:]+ring[:1]) if min(X(p),X(q))-.000001<=x<=max(X(p),X(q))+.000001 and abs(X(p)-X(q))>.000001)
 cuts=sorted([-w,w]+[X(p)for p in ring if -w+.00001<X(p)<w-.00001 and Z(p)>R-1])
 spans.setdefault(node,[]).append((name,{tuple(round(i,3)for i in at(x,Y,boundary(x)))for x in cuts}))
 B=R+.39
 j=2
 while min(Z(p)for p in row(j))<B+2.45:j+=1
 a,b=row(j);u,v=row(j+1)
 target=mid(a,b);d=Z(target)-B
 slope=(u[1]-a[1])/dist(yset(mid(u,v),0),yset(target,0))
 assert d>2 and abs(slope)<.25
 # Bearing and two brass strips cast to the 28-sided drum.
 def front(x,t):return at(x,Y,boundary(x)*(1-t)+B*t)
 for x,z in zip(cuts,cuts[1:]):
  for i,k,col in [(0,.08,'aa6a38'),(.08,.87,'2f625e'),(.87,.955,'d6974c'),(.955,1,'233c40')]:
   art.sheet([front(x,i),front(x,k),front(z,k),front(z,i)],col)
  foot.sheet([front(x,0),front(x,1),front(z,1),front(z,0)])
  p,q=front(x,0),front(z,0)
  art.sheet([p,q,drop(q,.027),drop(p,.027)],'785136')
  art.sheet([drop(front(x,0),.236),drop(front(z,0),.236),drop(front(z,1),.236),drop(front(x,1),.236)],'253938')
 for i in range(7):
  x=(i-3)*(w-.115)/3
  z=(boundary(x)+B)*.5
  # A bronze washer with a small hexagonal head, purely visual.
  def circle(r,h,n):return [at(x+r*cos(tau*k/n),Y+h,z-r*sin(tau*k/n)) for k in range(n)]
  for r,h,n,c in [(.048,.003,10,'a46131'),(.029,.009,6,'f3bf6f')]:
   L=circle(r,h,n);art.sheet(L,c)
   for p,q in zip(L,L[1:]+L[:1]):art.sheet([p,drop(p,h),drop(q,h),q],'825635')
 # Cubic rise matches a level threshold and the next board's grade.
 def section(t):
  y=Y+(a[1]-Y)*t*t*(3-2*t)+slope*d*t*t*(t-1)
  return [yset(tuple((1-t)*m+t*n for m,n in zip(front(x,1),p)),y) for x,p in [(-w,a),(w,b)]]
 def walls(r,s):
  for k in range(2):
   p=r[k];q=s[k]
   for surface in (foot,art):surface.sheet([p,q,drop(q,.236),drop(p,.236)],'433832',flip=k==1)
 walls([front(-w,0),front(w,0)],section(0))
 bands=max(6,round(d/.274))
 color=verts[tris[8*(limit-j if end else j-1)][0]][6]
 for i in range(bands):
  p,q=section(i/bands);r,s=section((i+1)/bands)
  uv=[(0,i,w*2,42),(0,i+1,w*2,42),(w*2,i+1,w*2,42),(w*2,i,w*2,42)]
  art.sheet([p,r,s,q],color,uv)
  foot.sheet([p,r,s,q])
  for surface in (art,foot):surface.sheet([drop(k,.236) for k in [p,q,s,r]],'253938')
  walls([p,q],[r,s])
 details.append((node,name,w,B,Y,d,a[1],slope,j))
 for off in (-.76,0,.76):
  points=[at(w*off,Y,R-1.1),at(w*off,Y,B)]
  for i in range(1,bands+1):
   aa,bb=section(i/bands)
   points.append(tuple((x*(1-off)+y*(1+off))*.5 for x,y in zip(aa,bb)))
  points.append(tuple((x*(1-off)+y*(1+off))*.5 for x,y in zip(u,v)))
  probes.append((f'{node} {name} {off}',points))
 return 8*j
counts=[];details=[];spans={};probes=[]
names=[l.split('\t')[0] for l in (here/'Inventory.tsv').read_text(encoding='utf-8-sig').splitlines()]
quays={n.split()[0]:quay(n) for n in names if n.endswith(' quay')}
quays['Strand']=quay('Punt to Strand')
for name in names:
 if ' to 'not in name:continue
 start,finish=name.split(' to ')
 verts,tris=read(name)
 limit=34 if finish=='Strand'else len(tris)//8
 art=Surface();foot=Surface()
 lo=join(name,False,start,limit)if start in quays else 0
 hi=8*limit-join(name,True,finish,limit)
 for surf in [art,foot]:surf.copy(verts,tris[lo:hi])
 if finish=='Strand':
  art.copy(verts,tris[272:])
  cap=quays['Strand'][1];foot.copy(cap.v,cap.t)
 record(name,art,foot)
for n,entries in spans.items():
 for a,(road,s)in enumerate(entries):
  for b,w in entries[:a]:
   if w&s:print('Check shared rim',n,b,road,w&s)
# Bring the top of each striped slip flush underfoot. Quiet shares a
# corner with the Flume bridge. Pivot the slip and all markers at the toe.
sliplines=[];original=[]
for name in names:
 if not name.startswith('Striped return '):continue
 node=name.split()[-1]
 v,t=read(name)
 ring=quays[node][0]
 Y=ring[0][1]
 assert len(t)==78
 toe=mid(*[v[j][:3] for j in t[2][:2]])
 def rotate(p):
  if node!='Quiet':return p
  x,y,z=sub(p,toe);angle=.048
  return toe[0]+cos(angle)*x-sin(angle)*z,p[1],toe[2]+sin(angle)*x+cos(angle)*z
 def move(p):
  # Keep the underwater extension and the lowest end of the descent fixed.
  q=rotate(p)
  return drop(q,.013*max(0,min(1,(p[1]+1.287)/(Y+.016+1.287))))
 def shifted(data):
  vs,ts=data
  s=Surface();s.t=ts;s.v=[(*move(p[:3]),*p[3:])for p in vs]
  return s
 art=shifted((v,t))
 if node=='Quiet':
  markers=shifted(read('Slip markers Quiet'))
  counts.append(('Slip markers Quiet',markers.write('Slip markers Quiet timber'),0))
 foot=Surface();foot.copy(art.v,t[:4]+t[52:54])
 foot.v=[(*yset(p,Y),*p[3:])if p[1]>Y-.02 else p for p in foot.v]
 # Keep contact with the lower edge timbers, where a swimmer may climb up.
 foot.copy(art.v,t[16:28]+t[40:52]+t[54:])
 record(name,art,foot)
 for offset in [-.65,0,.65]:
  pts=[]
  for idx in [0,2,52]:
   a,b=[v[j][:3] for j in t[idx][:2]]
   if not idx:
    p,q=v[t[1][2]][:3],v[t[0][2]][:3]
    top=mid(p,q);d=unit(sub(top,mid(a,b)))
    pts.append(tuple(x+dx*1.25+offset*(x1-x2)/2 for x,dx,x1,x2 in zip(top,d,a,b)))
   pts.append(tuple((x*(1+offset)+y*(1-offset))/2 for x,y in zip(a,b)))
  # Stop below water, ahead of the submerged toe and mud bed.
  alpha=(pts[1][1]+.78)/(pts[1][1]-pts[2][1])
  pts=pts[:2]+[tuple(x+(y-x)*alpha for x,y in zip(pts[1],pts[2]))]
  original.append((node+' slip '+str(offset),pts))
  sliplines.append((node+' slip '+str(offset),[rotate(p)for p in pts]))
for name in ['Flume fixtures','Flume instruments','Across - Flume instruments']:
 v,t=read(name)
 table=Surface();table.v=[(p[0],p[1],p[2]-.46,*p[3:]) for p in v];table.t=t
 counts.append((name,table.write(name+' timber'),table.write(name+' footing') if name=='Flume fixtures' else 0))
assert len(counts)==43 and len(details)==36

for dest,table in [('Fitted',counts),('Approaches',details),('Uncut',[(n,' '.join(','.join('%.6f'%x for x in p)for p in pts)) for n,pts in probes+original]),('Sides',[(n,' '.join(','.join('%.6f'%x for x in p)for p in pts)) for n,pts in probes+sliplines])]:
 (out/(dest+'.tsv')).write_text(''.join('\t'.join(map(str,row))+'\n' for row in table))
print(len(details),'sills',len(probes),'lanes',sum(a for n,a,b in counts),sum(b for n,a,b in counts))
