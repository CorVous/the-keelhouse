"""Actual path graph of the beds, including the two offset T junctions in the old garden."""
from routes import *
from collections import defaultdict
from heapq import heappush,heappop
graph=defaultdict(dict)
locations=dict(centres)
soil=[paths['Soil '+str(i)] for i in range(6)]
locations.update(Bird=(683.06,.62,-523.28),Crab=(690.79,.62,-592.72),Gate=soil[0][-1],Wood=soil[0][0],Basket=soil[1][-1],Mud=soil[3][-1],Heron=soil[2][-1],Fiddler=soil[4][-1])
def link(a,b,pts):
 pts=[locations[a]]+list(pts)+[locations[b]]
 pts=[p for i,p in enumerate(pts)if i==0 or math.dist(p,pts[i-1])>.002]
 graph[a][b]=pts
 graph[b][a]=pts[::-1]
for label,pts in paths.items():
 if ' to ' in label:link(*label.split(' to '),pts)
link('Wood','Gate',soil[0])
link('Gate','Basket',soil[1])
link('Basket','Heron',soil[2])
link('Heron','Bird',soil[3][:3])
link('Bird','Mud',soil[3][2:])
link('Mud','Crab',soil[4][:-2]+[(690.79,.62,-593)])
link('Crab','Fiddler',[(690.79,.62,-593)]+soil[4][-2:])
link('Fiddler','Gate',soil[5])
def distance(pts):return sum(math.dist(a,b)for a,b in zip(pts,pts[1:]))
def solve(origin,target):
 queue=[(0,[origin])];used=set()
 while queue:
  cost,path=heappop(queue)
  n=path[-1]
  if n in used:continue
  if n==target:return cost,path
  used.add(n)
  for v,walk in graph[n].items():heappush(queue,(cost+distance(walk),path+[v]))
 raise ValueError(origin+' cannot reach '+target)
def course(path):
 pts=[locations[path[0]]]
 for a,b in zip(path,path[1:]):pts.extend(graph[a][b][1:])
 return pts
markers=[n for n in graph if n not in ('Sound','Wood')]
directions={n:{k:solve(n,k)[1][1] for k in ['Sound','Wood']}for n in markers}
def bearing(n,k):
 start=locations[n]
 p=along(graph[n][k],3.1 if n=='Nest' or n in ('Bird','Crab') else 4.5)
 return math.atan2(p[0]-start[0],p[2]-start[2])
def views():
 yield from route_views()
 for n in markers:
  p=locations[n];r=scale(n)
  yield ['Dial'+n,*up(p,4.55*r),p[0],p[1],p[2]+.001,65]
  dest=directions[n]['Sound']
  z=along(graph[n][dest],3.05*r)
  yield ['Read'+n,*up(z,1.36),*p,72]
 for n in ('Bird','Crab','Gate','Coils','Nest','Spore','Winnowing','Punt'):
  z=along(graph[n][directions[n]['Wood']],2.56*scale(n))
  yield ['Short'+n,*up(z,.80),*locations[n],72]
def scale(n):
 if n in ('Bird','Crab'):return .32
 if n in ('Basket','Gate','Heron','Fiddler','Mud'):return .78
 if n=='Nest':return .83
 if n in ('Punt','Inlet','Quiet','Plume','Flume','Corks','Strand'):return .91
 return 1.1
def tests():
 complete=dict(paths)
 for n in markers:
  for e in ['Sound','Wood']:
   dist,path=solve(n,e)
   complete[n+' via '+e]=course(path)
 for name,traverse in [('Northern circuit','Wood Gate Basket Heron Bird Winnowing Corks Rookery Plume Flume Coils Nest Sound'),('Southern circuit','Wood Gate Fiddler Crab Punt Sorting Inlet Coils Nest Sound'),('Outer inlet','Punt Strand Punt Spore Quiet Rookery Corks Winnowing Spore Sorting'),('Old channel','Heron Bird Mud Crab Fiddler'),('Crossover','Coils Flume Quiet Spore Coils')]:
  complete[name]=course(traverse.split())
 put('Lanes.tsv',[(k,' '.join(map(line,v)))for k,v in complete.items()])
 put('Views.tsv',views())
 put('Waypoints.tsv',[(k,*p) for k,p in locations.items()])
 print('Markers',len(markers),'routes',len(complete),'test metres',round(sum(distance(p) for p in complete.values())))
 print(solve('Sound','Wood'))
if __name__=='__main__':tests()

