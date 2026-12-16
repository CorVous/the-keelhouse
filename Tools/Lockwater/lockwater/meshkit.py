# Geometry helpers from Nightjar/Concepts/Keelhouse/Carriage/cast.py (no staging or scene access)
import struct
from math import *
from itertools import pairwise
class V(tuple):
 def __new__(cls,*args):return tuple.__new__(cls,args)
 def __add__(a,b):return V(*(x+y for x,y in zip(a,b)))
 def __sub__(a,b):return V(*(x-y for x,y in zip(a,b)))
 def __mul__(a,k):return V(*(x*k for x in a))
 __rmul__=__mul__
 def __neg__(a):return a*-1
 def __truediv__(a,k):return a*(1/k)
 def dot(a,b):return sum(x*y for x,y in zip(a,b))
 def cross(a,b):return V(*(a[i-2]*b[i-1]-b[i-2]*a[i-1] for i in range(3)))
 def unit(a):return a*(1/sqrt(a.dot(a)))
O=V(0,0,0)
X,Y,Z=V(1,0,0),V(0,1,0),V(0,0,1)
sides=(-1,1)
ink='102930'; iron='293e41'; shade='361e1e'; oak='733e27'; teak='aa5d33'; warm='d38745'; edge='e5ad59'; gold='ffd68a'; shell='fff1cf'; mint='93cab8'; patina='307671'; glass='ffce7305'; red='cc4727'
paints={'Gale':('30406c','202440','96c4de'),'Salt':('a63621','541f1b','ffb14b'),'Sound':('10635f','0d313d','8cdbbe'),'Tern':('13645f','103539','99dec6'),'Oyster':('a03424','501f24','f4b788')}
def steps(n):return [i*tau/n for i in range(n+1)]
def circle(o,u,v,r,n):return [o+r*(cos(t)*u+sin(t)*v) for t in steps(n)]
def rgb(c):return bytes.fromhex(c+'ff' if len(c)==6 else c)
def vertex(*rec):
 key=struct.pack('<6f4s',*rec)
 if key not in lookup:
  lookup[key]=len(verts);verts.append(key)
 return lookup[key]
def face(c,*points,normal=None):
 a,b,d=points[:3]
 norm=normal or (d-a).cross(b-a).unit()
 ix=[vertex(*p,*norm,rgb(c)) for p in points]
 for j in range(1,len(ix)-1):tris.append((ix[0],ix[j],ix[j+1]))
def strip(a,b,c):
 for j in range(len(a)-1):face(c,a[j],a[j+1],b[j+1],b[j])
def frustum(a,b,r,s,c,n=10,caps=True):
 w=(b-a).unit();u=w.cross(X if abs(w[0])<.8 else Z).unit();v=w.cross(u)
 f=circle(a,u,v,r,n);g=circle(b,u,v,s,n)
 strip(g,f,c)
 if caps:face(c,*f[:-1]);face(c,*g[-1:0:-1])
def rod(a,b,r,c,n=8,caps=True):frustum(a,b,r,r,c,n,caps)
def box(o,u,v,w,c):
 f=[o+w*k+u*i+v*j for k in sides for i,j in [(-1,-1),(-1,1),(1,1),(1,-1),(-1,-1)]]
 strip(f[:5],f[5:],c)
 face(c,*f[:4][::-1]);face(c,*f[5:9])
def cube(o,x,y,z,c):box(o,X*(x*.5),Y*(y*.5),Z*(z*.5),c)
def rim(p,u,v,r,width,c,n=20):strip(circle(p,u,v,r,n),circle(p,u,v,r-width,n),c)
def ribbon(points,axis,c):
 strip([q-axis for q in points],[q+axis for q in points],c)
def band(p,u,v,coords,t,c):
 pts=[p+u*x+v*y for x,y in coords]
 def off(a,b):
  x,y=(b-a).dot(u),(b-a).dot(v)
  return (y*u-x*v).unit()
 norms=[off(a,b) for a,b in pairwise(pts)]
 shifts=[(a+b)*(t/(1+a.dot(b))) for a,b in zip([norms[0]]+norms,norms+[norms[-1]])]
 strip([a+b for a,b in zip(pts,shifts)],[a-b for a,b in zip(pts,shifts)],c)
def tip(p,w,r,c,n=7):
 rod(p,p+w*r*.39,r,c,n)

