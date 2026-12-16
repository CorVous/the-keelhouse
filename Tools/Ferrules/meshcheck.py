from pathlib import Path
import math,struct,collections
here=Path('Tools/Ferrules/Output')
def load(path):
 b=path.read_bytes()
 n,l=struct.unpack_from('<ii',b)
 return list(struct.iter_unpack('<6f4s4f',b[8:8+n*44])),list(struct.iter_unpack('<3i',b[8+n*44:]))
def bad(path):
 v,t=load(path)
 items=0
 for row in t:
  a,b,c=[v[j][:3] for j in row]
  x,y,z=(b[i]-a[i] for i in range(3))
  u,w,s=(c[i]-a[i]for i in range(3))
  if math.hypot(y*s-z*w,z*u-x*s,x*w-y*u)<1e-9:items+=1
 return items
for path in here.glob('*.fit'):
 a=bad(path.with_suffix('.raw'));b=bad(path)
 if b!=a:print(path.name,a,b)
 assert b<=a
print('Mesh areas checked')
