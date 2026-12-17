from pathlib import Path
import struct,math
D=Path('Tools/Railspan/Output')
def tab(s):return [r.split('\t')for r in (D/(s+'.tsv')).read_text(encoding='utf-8-sig').splitlines()]
rows=tab("List")
def src(i):
 a=(D/(str(i)+'.v')).read_bytes();b=(D/(str(i)+'.i')).read_bytes()
 return list(struct.iter_unpack('<6f4s',a)),[v[0]for v in struct.iter_unpack('<H',b)]

import sys,shutil
sys.path.insert(0,'Tools/Lark')
import build as b
from build import V,X,Y,Z,orange,ink,pine,teak,brass,iron,rust,deep,lit,cube,sides,pairwise
import loft,menders
b.out=menders.home=D
original_rod=b.rod
def rod(a,c,r,col,n=8,caps=True):
 original_rod(a,c,r,col, min(n, 8 if r>.55 else 6 if r>.22 else 4),caps)
def ring(p,u,v,r):
 for i,(a,c) in enumerate(pairwise(b.circle(p,u,v,r,10))):
  rod(a,c,.19*r,b.cream if i%5==0 else orange,4,False)
def lantern(p,sz=1):
 cube(p+.20*Y*sz,.26*sz,.40*sz,.26*sz,lit)
def rail(a,c,lights=False):
 d=c-a;n=math.ceil(math.sqrt(d.dot(d))/2.6)
 for k in range(n+1):
  p=a+d*(k/n)
  if p in b.posts:continue
  b.posts.add(p)
  cube(p+Y*.46,.106,1.14,.106,b.blue)
  if lights and (k==0 or k==n or k%6==0):lantern(p+Y*1.025,.83)
 for y,w,col in [(1,.085,teak),(.54,.042,b.patina),(.19,.037,b.blue)]:
  b.span(a+Y*y,c+Y*y,w,w,col)
def flat(x,u,z,v,y,along=False):
 p=V((x+u)*.5,y,(z+v)*.5)
 cube(p-Y*.224,u-x,.21,v-z,deep)
 cube(p-Y*.063,u-x,.126,v-z,'874b35')
 if x==8 and u==23:cube(p-Y*.009,u-x-.21,.022,14,'673628')
def pier(x,y,z,w=.43):
 p=V(x,y,z)
 rod(V(x,-37,z),p-Y*.22,w,deep,6)
 rod(p-Y*1.04,p-Y*.75,w*1.28,rust,6)
def flight(x,a,c,y,v,n=20):
 p=V(x,y,a);q=V(x,v,c)
 b.span(p-Y*.102,q-Y*.102,.21,3,'865237')
 for s in sides:
  u=p+X*(s*1.408);w=q+X*(s*1.408)
  rail(u,w)
  b.span(u-.32*Y,w-.32*Y,.38,.2,rust)
  b.span(u-.51*Y,w-.51*Y,.056,.28,orange)
def path(ps,r,col,n=6):
 for a,c in pairwise(ps):rod(a,c,r,col,4,False)
b.flat=flat;b.pier=pier;b.flight=flight;b.rail=rail;b.ring=ring;b.lantern=lantern
b.rod=loft.rod=rod;b.path=loft.path=path
b.begin()
b.crossing();b.dock(b.descent());b.gate();loft.furnish(b)
def record(i,v,t,err):
 near=len(src(i)[1])//3
 assert len(t)%3==0 and len(t)//3<near
 for ext,buf in [('v',b''.join(struct.pack('<6f4s',*p)for p in v)),('i',struct.pack('<%dH'%len(t),*t))]:
  (D/f'{i}far.{ext}').write_bytes(buf)
 return [i,rows[i][1],near,len(v),len(t)//3,err]
out=[];checks={}
for i,r in enumerate(rows):
 assert r[4]=='Position.Float32.3,Normal.Float32.3,Color.UNorm8.4' and r[5:7]==['28','UInt16'] and r[15]=='False'
 if "conductor" not in r[1]:
  spec=next(s for s in b.models if s[0]==r[1])
  a=(D/(spec[0]+'.bin')).read_bytes()
  v=list(struct.iter_unpack('<6f4s',a[:spec[5]*28]))
  t=[j[0]for j in struct.iter_unpack('<H',a[spec[5]*28:])]
  n=src(i)[0]
  err=max(abs(f(p[j]for p in v)-f(p[j]for p in n))for f in (min,max)for j in range(3))
  out.append(record(i,v,t,err));continue
 v,t=src(i)
 assert len(t)%24==0
 # Reconstruct the four cross section paths from triangle corners, including
 # the two Gale sections with shared vertices. Retain all breaks in colour.
 n=len(t)//24
 def row(j,end):
  return tuple(v[t[24*j+6*k+(5 if end else 0)]][:3]for k in range(4))
 q=[row(j,False)for j in range(n)]+[row(n-1,True)]
 colors=[v[t[6*k]][6]for k in range(4)]
 for j in range(n):
  assert row(j,True)==q[j+1]
  for k in range(4):
   u=t[24*j+6*k:24*j+6*k+6];a,b1,c,d=q[j][k],q[j][(k+1)%4],q[j+1][(k+1)%4],q[j+1][k]
   assert [v[m][:3]for m in u]==[a,b1,c,a,c,d]
   assert all(v[m][6]==colors[k]for m in u)
 line,num=r[1].split(' conductor ')
 checks[line,int(num)]=q[0],q[-1]
 def deviation(lo,j,hi):
  s=(j-lo)/(hi-lo)
  return max(math.dist([mix+(end-mix)*s for mix,end in zip(a,c)],p)for a,c,p in zip(q[lo],q[hi],q[j]))
 def reduce(lo,hi):
  if hi<=lo+1:return [lo]
  err,j=max((deviation(lo,h,hi),h)for h in range(lo+1,hi))
  if err<=.028 and hi-lo<=24:return [lo]
  if hi-lo>24:j=(lo+hi)//2
  return reduce(lo,j)+reduce(j,hi)
 keep=reduce(0,n)+[n]
 err=max(deviation(a,j,c)for a,c in pairwise(keep)for j in range(a,c+1))
 assert err<=.028
 far=[];ids=[]
 for a,c in pairwise(keep):
  for k in range(4):
   # Preserve the normals at each end of every face along the sweep.
   fst=t[24*a+6*k:24*a+6*k+6];last=t[24*(c-1)+6*k:24*(c-1)+6*k+6]
   ids.extend(len(far)+u for u in [0,1,2,0,2,3])
   far.extend(v[j]for j in [fst[0],fst[1],last[2],last[5]])
 out.append(record(i,far,ids,err))
for name,n in [('Sound',16),('Salt',12),('Gale',16)]:
 for j in range(1,n+1):
  assert checks[name,j][1]==checks[name,j%n+1][0]
(D/'Cost.tsv').write_text(''.join('\t'.join(map(str,l))+'\n'for l in out))
for pref in ['conductor','station']:
 s=[r for r in out if ('conductor' in r[1])==(pref=='conductor')]
 print(pref,len(s),sum(r[2]for r in s),sum(r[4]for r in s),max(r[5]for r in s))
