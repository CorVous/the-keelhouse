"""Look for coplanar overlaps in both levels of the actual packed triangle buffers."""
from routes import out
import struct
def inside(a,b,p):
 return (b[0]-a[0])*(p[1]-a[1])-(b[1]-a[1])*(p[0]-a[0])
def overlaps(a,b):
 for l,r in ((a,b),(b,a)):
  for i in range(3):
   p,q=l[i-1],l[i]
   epsilon=1.5e-6*max(abs(q[0]-p[0]),abs(q[1]-p[1]))
   if all(inside(p,q,c)<=epsilon for c in r):return False
 return True
def scan(name,n):
 raw=(out/(name+'.bin')).read_bytes()
 v=[(x,z) for x,y,z in struct.iter_unpack('<3f16x',raw[:28*n])]
 faces=[]
 for i,j,k in struct.iter_unpack('<HHH',raw[28*n:]):
  tri=[v[i],v[k],v[j]]
  assert inside(*tri)>0,(name,tri)
  x,z=zip(*tri)
  faces.append((min(x),max(x),min(z),max(z),tri))
 active=[];count=0
 for a,b,c,d,tri in sorted(faces):
  active=[p for p in active if p[0]>a+1e-7]
  for _,u,v,t in active:
   if u<d-1e-7 and v>c+1e-7 and overlaps(t,tri):
    if count==0:print(name,tuple(round(x,4) for x in t[0]),tuple(round(x,4)for x in tri[0]))
    count+=1
  active.append((b,c,d,tri))
 return count
if __name__=='__main__':
 errs=0;total=0
 for l in (out/'Specs.tsv').read_text().splitlines():
  a=l.split('\t')
  errs+=scan(a[0],int(a[5]));total+=int(a[6])
 print(total,'triangles,',errs,'overlap pairs')
 assert not errs

