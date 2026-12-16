from pathlib import Path
import struct,math
from collections import Counter
root=Path('Tools/Keelson')
D=root/'Output'
def raw(i):
 b=(D/f'{i}.raw').read_bytes()
 nv,nt=struct.unpack_from('<2i',b)
 return list(struct.iter_unpack('<6f4s4f',b[8:8+nv*44])),list(struct.iter_unpack('<3i',b[8+nv*44:]))

class V(tuple):
 def __new__(cls,*a):return tuple.__new__(cls,a)
 def __add__(s,b):return V(*(i+j for i,j in zip(s,b)))
 def __sub__(s,b):return V(*(i-j for i,j in zip(s,b)))
 def __mul__(s,b):return V(*(i*b for i in s))
 def dot(s,b):return sum(i*j for i,j in zip(s,b))
 def unit(s):return s*(1/math.sqrt(s.dot(s)))
 def cross(s,b):
  x,y,z=s;a,c,d=b
  return V(y*d-z*c,z*a-x*d,x*c-y*a)
X=V(1,0,0);Y=V(0,1,0);Z=V(0,0,1)
teal='2a6661';oak='90674b';iron='354e52';gold='d59141';milk='fff8db';chest='644238';red='af492e'
class Body:
 def __init__(s):s.v=[];s.t=[]
 def face(s,points,c,normal=None,uv=None):
  a,b,d,*_=points
  n=(b-a).cross(d-a).unit()
  idx=list(range(len(points)))
  if normal and normal.dot(n)<0:
   idx.reverse();n=n*-1
  start=len(s.v)
  for i in idx:
   s.v.append((*points[i],*n,bytes.fromhex(c+'ff'),*(uv[i]if uv else (0,0,0,0))))
  for i in range(2,len(points)):s.t.append((start,start+i-1,start+i))
 def quad(s,a,b,c,d,col,n=None):s.face((a,b,c,d),col,n)
 def box(s,p,u,v,w,col):
  for _ in range(3):
   for k in [-1,1]:
    a=p+w*k
    s.quad(a-u-v,a+u-v,a+u+v,a-u+v,col,w*k)
   u,v,w=v,w,u
 def bar(s,a,b,width,depth,col):
  d=(b-a).unit()
  u=d.cross(Y if abs(d[1])<.999 else Z).unit()
  s.box((a+b)*.5,u*(width*.5),u.cross(d)*(depth*.5),(b-a)*.5,col)
 def rod(s,a,b,r,c,count=8):
  d=(b-a).unit()
  u=d.cross(Y if abs(d[1])<.999 else Z).unit()
  w=d.cross(u)
  ring=[(u*math.cos(i*math.tau/count)+w*math.sin(i*math.tau/count))*r for i in range(count)]
  for i,j in zip(ring,ring[1:]+ring[:1]):s.quad(a+i,a+j,b+j,b+i,c,i)
  for p,k in [(a,-1),(b,1)]:s.face([p+i for i in ring],c,d*k)
 def retain(s,i,drop):
  v,t=raw(i);idx={}
  for tri in t:
   if drop([v[j]for j in tri]):continue
   for j in tri:
    if j not in idx:idx[j]=len(s.v);s.v.append(v[j])
   s.t.append(tuple(idx[j]for j in tri))
  print(i,'cut',len(t)-len(s.t))
 def save(s,num):
  with (D/(str(num)+'.fit')).open('wb')as f:
   f.write(struct.pack('<2i',len(s.v),len(s.t)*3))
   for p in s.v:f.write(struct.pack('<6f4s4f',*p))
   for t in s.t:f.write(struct.pack('<3i',*t))
  print(num,len(s.v),len(s.t))
def ease(x,length,s):
 # Integral of a trapezoidal speed profile. Each end has a horizontal tangent.
 x=min(max(x,0),length)
 if x>length/2:return 1-ease(length-x,length,s)
 return (x*x/(2*s)if x<s else x-.5*s)/(length-s)
