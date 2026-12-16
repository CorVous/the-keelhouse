from pathlib import Path
import struct
D=Path('Tools/Rivetwork/Output')
for j in range(4):
 dat=(D/f'head{j}.raw').read_bytes()
 n,nt=struct.unpack_from('<ii',dat)
 v=list(struct.iter_unpack('<9f4s',dat[8:8+40*n]))
 t=list(struct.iter_unpack('<3i',dat[8+n*40:]))
 center=784.85 if j<2 else 715.2
 def diff(a):
  h=21.25 if j<2 else 41.5
  return a[1]-h+(a[2]-center)*(7.5/33.7 if j<2 else .3125)
 def top(a):
  return abs(a[0]-1471.52)<.21 and .25<diff(a)<1.28
 new=[];cuts=0
 for tri in t:
  points=[v[k] for k in tri]
  if j<2 and all(1471.23<a[0]<1471.86 and abs(a[2]-784.58)<.21 for a in points):continue
  if not (min(a[2]for a in points)<center+1.414 and max(a[2]for a in points)>center-1.414 and all(top(a)for a in points)):
   new.append(tri);continue
  cuts+=1
  for s in (-1,1):
   edge=center+1.414*s
   out=[]
   for l,k in enumerate(tri):
    a,b=points[l-1],points[l]
    if ((a[2]-edge)*s>=0)!=((b[2]-edge)*s>=0):
     f=(edge-a[2])/(b[2]-a[2])
     out.append(len(v))
     v.append(tuple(x+(y-x)*f for x,y in zip(a[:9],b[:9]))+(bytes(round(x+(y-x)*f)for x,y in zip(a[9],b[9])),))
    if (b[2]-edge)*s>=0:out.append(k)
   new.extend((out[0],out[u],out[u+1])for u in range(1,len(out)-1))
 print(j,cuts)
 assert cuts>=8
 with (D/f'head{j}.dat').open('wb')as w:
  w.write(struct.pack('<ii',len(v),len(new)*3))
  for a in v:w.write(struct.pack('<6f4s',*a[3:]))
  for tri in new:w.write(struct.pack('<3i',*tri))
