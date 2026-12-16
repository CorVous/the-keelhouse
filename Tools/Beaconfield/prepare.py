from pathlib import Path
from collections import Counter,defaultdict
import math,random,re,itertools
out=Path('Tools/Beaconfield/Output')
def tab(name):
 with (out/(name+'.tsv')).open(encoding='utf-8-sig')as f:
  for row in f:yield row.rstrip().split('\t')
def points(name):
 for x,y,z,s in tab(name):yield (float(x),float(y),float(z)),s
names=list(tab('Names'))
def grade(root,name):
 if root.startswith("Nightjar - Lockwater"):return 0
 if root.startswith(('The Exchange','The cloth district','The Spare Room','Lockwater night')):return 1
 if root.startswith('Keelhouse - ') and 'Walking network' not in name and not 'arcade' in name:return 5
 if re.search(r'bents|shale|cliff|fittings|lining|supports|fenders|Mending shell|Outer reefs|Pipe shoes|First tufts|Tide stone|[Rr]ing frames',name):return 4
 if re.search(r'[Dd]eck|[Ww]alk|[Ff]loor|[Pp]latform|[Ss]tairs|[Pp]orch|[Tt]read|[Pp]assage|[Ll]anding|[Bb]ridge|[Qq]uay|[Gg]allery|[Pp]ier|[Tt]errace|[Hh]ouse|[Rr]amp|[Rr]oad|[Pp]ath|[Gg]ate|[Ww]ay|[Ss]tation|[Ff]oot|[Ll]oft|[Rr]oom|[Ss]eat',name):return 2
 if root in ('The Gills','The eight galleries','The eleven voices','The shell passage','The Borrowed Sun','The Return Post','The coast archive'):return 2
 return 3
grades=[grade(a[1],a[2]) for a in names]
# Deterministic anisotropic thinning. Keep stacked decks independent.
neighbors=list(itertools.product((-1,0,1),repeat=3))
class Space:
 def __init__(self,r,h):
  self.r=r;self.h=h;self.grid=defaultdict(list)
 def put(self,p,force=False):
  x,y,z=p[0]/self.r,p[1]/self.h,p[2]/self.r
  i,j,k=math.floor(x),math.floor(y),math.floor(z)
  g=self.grid
  if not force:
   for u,v,w in neighbors:
    for a,b,c in g.get((i+u,j+v,k+w),()):
     if (x-a)**2+(y-b)**2+(z-c)**2<1:return False
  g[i,j,k].append((x,y,z))
  return True
def build():
 rand=random.Random(576)
 candidates=[];audit=[];sub={}
 def add(p,t,dx=0,dy=0,dz=0):
  x,y,z=p;candidates.append((x+dx,y+dy,z+dz,t))
 for p,s in points('Lamps'):
  audit.append((*p,'Lights'))
  for i in range(6):
   a=i*math.pi/3
   add(p,'Light',math.cos(a)*1.13,.59 if i%2 else -.94,math.sin(a)*1.13)
 track=Space(44,26)
 for p,s in points('Motion'):
  t='Car' if s.startswith('Rail')else 'Lift'
  audit.append((p[0],p[1]+1.3,p[2],t))
  if track.put(p):
   side=rand.choice([-1,1]);add(p,t,-1.19*side,.48+rand.random()*.25,-.74);add(p,t,1.19*side,2.1+rand.random()*.3,.74)
 # Retain test samples on all named walking surfaces. Reduce shell candidates in memory.
 kinds=['Lockwater','Homes','Paths','Banks','Rock','Hull']
 spacings=[(3.85,2.5),(7,3.6),(24,8),(39,16),(85,39),(210,98)]
 decks=[{} for _ in kinds]
 for p,s in points('Decks'):
  g=grades[int(s)];r,h=spacings[g];x,y,z=p
  if g<3:audit.append((x,y+1.38,z,kinds[g]))
  cell=math.floor(3*x/r),math.floor(3*y/h),math.floor(3*z/r)
  decks[g].setdefault(cell,p)
 prior=[]
 for g,group in enumerate(decks):
  r,h=spacings[g];space=Space(r,h)
  for p in prior:space.put(p,True)
  ps=list(group.values());rand.shuffle(ps)
  for p in ps:
   if not space.put(p):continue
   prior.append(p);t=kinds[g]
   add(p,t,dy=.47+rand.random()*.24 if g<4 else 1.06+rand.random()*.6)
   if g<4 or rand.random()<.2:
    a=rand.random()*6.28;d=[.48,.67,1.25,1.65,3,8][g]
    add(p,t,math.cos(a)*d,[2.12,2.19,3.1,4.3,7,18][g]+rand.random()*.27,math.sin(a)*d)
 # Sample in actual water inside the hull. Test the tide and seabed in Unity.
 sea=Space(85,60)
 for p in prior:
  if -5<p[1]<9 and sea.put(p):
   add(p,'Shore',rand.uniform(-6,6),-p[1],rand.uniform(-6,6))
 for z in range(-3450,3230,180):
  for x in range(-615,1750,180):
   p=(x+rand.uniform(-45,45),0,z+rand.uniform(-45,45))
   if sea.put(p):add(p,'Sea')
 def save(name,rows):
  print(name,len(rows),Counter(q[-1] for q in rows))
  (out/(name+'.tsv')).write_text(''.join('%.3f\t%.3f\t%.3f\t%s\n'%r for r in rows))
 save('Sites',candidates);save('Audit',audit)
if __name__=='__main__':build()
