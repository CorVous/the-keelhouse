from sound import *
from math import sin,cos,pi,tau
import random
rng=random.Random(349)
def above(p,y):return V(p[0],y,p[2])
def flat(p):return above(p,0)
def horizontal(a):return X*cos(a)+Z*sin(a)
def dist(a,b):return math.dist(flat(a),flat(b))
def bed(p):
 x,_,z=p
 a=int(x//4)*4;b=int(z//4)*4
 return sum(grid[a+i,b+j]*(1-abs(x-a-i)/4)*(1-abs(z-b-j)/4)for i in (0,4)for j in (0,4))
def toe(p,r):return min(bed(p+horizontal(k*pi/4)*r)for k in range(8))-.67
def mix(a,b,t):return a+(b-a)*t
class Mesh:
 def __init__(self):
  self.p=[];self.t=[]
 def loop(self,points,color):
  n=len(self.p)
  for i,v in enumerate(points):
   c=color[i]if isinstance(color,list)else color
   if len(c)==6:
    depth=max(0,min(1,(-v[1]-1)/21))
    shade=(.98-.22*depth,.99-.11*depth,1-.035*depth)
    color4=bytes([round(x*y)for x,y in zip(bytes.fromhex(c),shade)]+[255])
   else:color4=bytes.fromhex(c)
   self.p.append((*v,color4))
  return list(range(n,len(self.p)))
 def strip(self,s,t):
  for i in range(len(s)):
   self.t.extend([(s[i-1],s[i],t[i]),(s[i-1],t[i],t[i-1])])
 def cap(self,s):
  self.t.extend((s[0],s[j-1],s[j])for j in range(2,len(s)))
 def write(self,k):
  assert self.p and self.t
  with (D/(k+'.dat')).open('wb')as f:
   f.write(struct.pack('<2i',len(self.p),len(self.t)*3))
   for v in self.p:f.write(struct.pack('<3f4s',*v))
   for t in self.t:f.write(struct.pack('<3i',*t))
chunks={}
feet=[];contacts=[];archive=[]
def chunk(p):
 global art,col
 name='bank%d%d'%(max(0,int((p[0]-70)//93)),int((p[2]+50)//74))
 art,col=chunks.setdefault(name,(Mesh(),Mesh()))
def rod(m,a,b,r,c,n=7,r2=None,cc=None):
 # Ring coordinates follow a right-handed frame about the axis.
 d=(b-a).unit();u=d.cross(Y if abs(d[1])<.97 else X).unit();v=d.cross(u)
 radial=[u*cos(tau*i/n)+v*sin(tau*i/n)for i in range(n)]
 x=m.loop([a+q*r for q in radial],c);y=m.loop([b+q*(r2 or r)for q in radial],cc or c)
 m.strip(x,y);m.cap(x[::-1]);m.cap(y)
def pole(a,b,r,c,n=7,r2=None,cc=None):
 rod(art,a,b,r,c,n,r2,cc)
 rod(col,a,b,r*.99,c,max(6,n//2),r2*.99 if r2 else r,cc)
def socket(p,r,h,c):
 rod(art,p-Y*h,p,r,c,10)
def ground(p,r,code):
 q=above(p,toe(p,r))
 feet.append((code,*q,r))
 return q
def pile(p,r,code,style=0):
 chunk(p)
 contacts.append((code,*p,r))
 t=p+Y*min(r,.12)
 gap=p[1]-bed(p)
 if gap<-.08:return
 s=r*(1.19+min(1.6,gap/27))
 q=ground(p,s*1.8,code)
 if gap<.85:
  pole(q,t,s,'33565a',8,r*1.1,'777e6d')
  return
 top=['624139','2a555b','847457','aba182'][style]
 pole(q,t,s,'223c46',8,r*1.1,top)
 socket(t,r*1.38,min(.39,r*1.6),'347571' if style!=3 else '777964')
 socket(t+Y*.009,r*1.40,.053,'df9952')
 if gap>3.5:
  pole(q,q+Y*min(gap*.32,1.12+s*2.5),s*1.79,'385457',8,s*1.15,'647167')
 if gap>14:
  for k in range(1,1+int(gap/12)):
   a=k/(1+int(gap/12))
   socket(mix(p,q,a),mix(r*1.1,s,a)*1.19,.29,'456560')
def trestle(a,b,i):
 # Two timber ends bear on a single forked bent in deep water.
 centre0=(a+b)*.5
 depth=centre0[1]-bed(centre0)
 if depth<10:
  for p in [a,b]:pile(p,.132,i)
  return
 chunk(centre0)
 mid=centre0-Y*min(4.4,depth*.26)
 for p in (a,b):
  contacts.append((i,*p,.13))
  pole(mid-Y*.23,p+Y*.09,.197,'365156',7,.14,'704634')
  socket(p+Y*.108,.19,.31,'39726a')
  socket(p+Y*.114,.195,.052,'dfae72')
 u=(b-a).unit()
 pole(a-u*.28-Y*.24,b+u*.28-Y*.24,.166,'715440',6)
 bottom=.55+min(1.3,depth*.021)
 q=ground(mid,bottom*1.44,i)
 pole(q,mid,bottom,'1e414e',10,.42,'3c6160')
 pole(q,q+Y*(2+bottom),bottom*1.44,'36515a',9,bottom*1.03,'5a6e67')
 socket(mid+Y*.087,.49,.45,'31746c')
 socket(mid+Y*.095,.50,.072,'c68b54')
 for j in range(int(depth/15)):
  e=(j+1)/(int(depth/15)+1)
  socket(mix(mid,q,e),mix(.42,bottom,e)*1.135,.40,'4e756c')
def strong(p,r,code):
 chunk(p)
 if bed(p)>p[1]+.05:return
 contacts.append((code,*p,r))
 w=r*1.65
 q=ground(p,w,code)
 pole(q,p+Y*.14,w,'2d464f',14,r*.88,'797569')
 for j in range(6):
  u=horizontal(j*tau/6)
  rod(art,q+u*w*.9,p+Y*.04+u*r*.79,.28*r,'3c5d62',6,r*.15,'6a7770')
 socket(p+Y*.15,r*1.06,.71,'315257')
 socket(p+Y*.059,r*1.075,.12,'c38e60')
 if p[1]-q[1]>5:socket(p-Y*.72,r*1.01,.175,'e3c782')
def structure():
 for i in (313,317,*range(321,382,5)):
  ps=[centre(a) for a in clusters(i,lambda p:p[1]<-3.48)]
  while ps:
   p=ps.pop(0)
   if ps and 2.72<dist(p,ps[0])<2.92 and abs(p[1]-ps[0][1])<.04:
    trestle(p,ps.pop(0),i)
   else:pile(p,.132,i)
 for i,y,r in [(296,-3.75,.175),(299,-3.75,.175),(209,-3.03,.22),(212,-3.89,.147),(392,-3.82,.08)]:
  for a in clusters(i,lambda p:p[1]<y):pile(centre(a),r,i,int(i<296))
 for i in (*range(215,261,3),272):
  g=clusters(i,lambda p:p[1]<-1.8 and p[6].hex()[:6]in ('153439','217572'))
  g=[a for a in g if len(a)in (7,10,14) and dims(a)[0]>.125 and bounds(a)[1][0]<-2.25]
  assert len(g)==8,(i,[(len(a),dims(a))for a in g])
  for a in g:pile(above(centre(a),bounds(a)[1][0]),.148 if len(a)==10 else .103,i,1)
 for i in [194,197]:
  for a in clusters(i,lambda p:p[1]<-1.62 and (i==197 or p[6].hex()[:6]=='bfb29b')):
   pile(centre(a),(.41 if centre(a)[1]>-3 else .36) if i==194 else .18,i,3 if i==194 else 1)
 for i in (0,4,10,16):
  p=above(centre(raw(i)[0]),-1.5)
  strong(p,1.41,i)
 for i in (400,402,404,406):
  for a in clusters(i,lambda p:p[1]<-3.55):strong(centre(a),1.24,i)
 for a in clusters(290,lambda p:p[1]<-2.95):strong(centre(a),3.29,290)
 for a in clusters(500,lambda p:p[1]<-8 and 77<p[0]<355 and -53<p[2]<157):
  if dims(a)[2]>1:strong(centre(a),dims(a)[0]*.5,500)
 for i in (22,23,42,43,51,52,60,61,74,75,92,93,106,119,120,133,134,147):
  v,t=raw(i);p=above(centre(v),-.32)
  w,h,d=dims(v)
  for k in [-1,1]:
   for s in [-1,1]:
    a=p+X*((w/2-.53)*s)+Z*((d/2-.53)*k)
    pile(a,.21,i,2)
def save():
 for name,(a,c) in chunks.items():
  print(name,len(a.p),len(a.t),len(c.p),len(c.t))
  a.write(name);c.write(name+'C')
 for label,rows in [('Feet',feet),('Contacts',contacts),('Shells',archive)]:
  (D/(label+'.tsv')).write_text(''.join('\t'.join(map(str,row))+'\n'for row in rows))
 (D/'Chunks.txt').write_text('\n'.join(sorted(chunks))+'\n')
 print(len(feet),'foundations',len(contacts),'bearings',len(archive),'shells')
if __name__=='__main__':
 structure()
 save()
