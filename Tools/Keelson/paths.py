from pathlib import Path
import math
root=Path('Tools/Keelson')
flights=[
 ('Orchard',(84,0,45.5),(68,5,45.5),4),
 ('Mender',(19.5,0,40),(19.5,5,56),4.6),
 ('Loom',(-5.6,5,81.8),(10.4,9.8,81.8),3.14),
 ('Angler',(46,0,45.5),(62,5,45.5),4.38),
 ('Luggage',(-16,0,66),(0,5,66),4)]
route=[]
levels=[0,5.72,11.09,16.46,21.83]
for i,(a,b) in enumerate(zip(levels,levels[1:])):
 mid=(a+b)/2
 for x,z,h,Z,H in [(28.645,78.55,a,72.9,mid),(26.755,72.9,mid,78.55,b)]:
  flights.append(('Fly'+str(len(flights)-4),(x,h,z),(x,H,Z),1.889))
  route.extend([(x,h,z+(.88 if z>Z else -.88)),(x,h,z),(x,H,Z),(x,H,Z+(.88 if Z>z else -.88))])
def formatv(p):return ','.join(f'{x:.6f}'for x in p)
lanes=[]
def lane(n,pts):
 out=[pts[0]]
 for p,q in zip(pts,pts[1:]):
  k=round(math.dist(p[::2],q[::2])/.04)
  assert k
  out.extend(tuple(a+(b-a)*(i+1)/k for a,b in zip(p,q))for i in range(k))
 lanes.append(n+'\t'+' '.join(map(formatv,out)))
for k,(name,a,b,w) in enumerate(flights):
 d=math.dist(a[::2],b[::2])
 x,z=[(B-A)/d for A,B in zip(a[::2],b[::2])]
 extent=.92 if k>=5 else (1.2 if k==3 else 1.56)
 for i in range(-2,3):
  u=i*(w/2-.51)*.5
  lane(name+' '+str(i),[(p[0]+x*v-z*u,p[1],p[2]+z*v+x*u)for p,v in [(a,-extent),(a,0),(b,0),(b,extent)]])
lane('Tower',route)
(root/'Output').mkdir(exist_ok=True)
(root/'Output/Lanes.tsv').write_text('\n'.join(lanes)+'\n')
(root/'Flights.tsv').write_text(''.join(name+'\t'+formatv(a)+'\t'+formatv(b)+'\t'+str(w)+'\n'for name,a,b,w in flights))
