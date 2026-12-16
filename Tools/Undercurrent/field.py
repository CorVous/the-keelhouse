"""Bake the local bed elevation and influence of the measured foundation toes."""
from pathlib import Path
import math,struct
from collections import Counter
here=Path(__file__).resolve().parent
out=here/'Output'
W,H=1024,768
def uv(x,z):
 return (x+384)*4/3-.5,(z+352)*4/3-.5
def shelf():
 b=(out/'Shelf.raw').read_bytes()
 n,t=struct.unpack_from('<ii',b)
 vertices=[(*uv(x,z),y)for x,y,z in struct.iter_unpack('<3f',b[8:8+12*n])]
 heights=[-200.0]*(W*H)
 for face in struct.iter_unpack('<3i',b[8+12*n:8+12*n+4*t]):
  (a,b,y),(c,d,g),(e,f,h)=[vertices[k]for k in face]
  x0=max(0,math.ceil(min(a,c,e)))
  x1=min(W,1+math.floor(max(a,c,e)))
  z0=max(0,math.ceil(min(b,d,f)))
  z1=min(H,1+math.floor(max(b,d,f)))
  det=(c-a)*(f-b)-(e-a)*(d-b)
  if abs(det)<1e-8 or x0>=x1:continue
  for z in range(z0,z1):
   for x in range(x0,x1):
    u=((x-a)*(f-b)-(z-b)*(e-a))/det
    v=((z-b)*(c-a)-(x-a)*(d-b))/det
    if min(u,v,1-u-v)>=-1e-6:
     j=z*W+x
     heights[j]=max(heights[j],y+(g-y)*u+(h-y)*v)
 assert min(heights)>-102 and max(heights)<0,(min(heights),max(heights))
 return heights
def toes():
 for line in (here/'Feet.tsv').read_text(encoding="utf-8-sig").splitlines():
  area,i,x,y,z,r=line.split('\t')
  yield area,i,float(x),float(y),float(z),float(r)
def field():
 heights=shelf()
 mask=[0.]*(W*H)
 counts=Counter()
 for area,code,x,y,z,r in toes():
  cx,cz=uv(x,z)
  assert 0<cx<W and 0<cz<H
  counts[area]+=1
  # Softer, longer deposit on the downstream side of each toe.
  radius=max(.42,.78*r)
  reach=math.ceil(radius*5+6)
  for a in range(max(0,int(cx)-reach),min(W,int(cx)+reach+1)):
   for b in range(max(0,int(cz)-reach),min(H,int(cz)+reach+1)):
    dx,dz=(a-cx)*.75,(b-cz)*.75
    dy=heights[b*W+a]-y
    if dy<-.8:continue
    across=dx*.8+dz*.6
    along=-dx*.6+dz*.8
    dist=math.hypot(across,along*(.74 if along>0 else 1))
    fac=math.exp(-max(0.,dist-radius*.71)**2/(.46+radius*.68)**2)
    mask[b*W+a]=max(mask[b*W+a],fac)
 print(counts,min(heights),max(heights))
 data=bytearray(W*H*2)
 for i,(y,shadow) in enumerate(zip(heights,mask)):
  data[2*i]=round(shadow*255)
  data[2*i+1]=round(-y*2.5)
 (out/'Shelf.rg').write_bytes(data)
 print('texels',sum(q>.1 for q in mask),'covered centres',sum(mask[round(uv(x,z)[1])*W+round(uv(x,z)[0])]>.3 for _,_,x,y,z,r in toes()))
if __name__=='__main__':field()
