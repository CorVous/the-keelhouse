"""Assemble the original footpaths and the Seedfall approach for current-scene review."""
from pathlib import Path
import math
here=Path(__file__).resolve().parent
out=here/'Output'
out.mkdir(exist_ok=True)
def read(s):
 return [tuple(map(float,p.split(','))) for p in s.split()]
def put(name,rows):
 (out/name).write_text(''.join('\t'.join(map(str,r))+'\n'for r in rows))
def line(p):return ','.join(str(round(v,4)) for v in p)
def along(pts,d):
 for p,q in zip(pts,pts[1:]):
  n=math.dist(p,q)
  if n>=d:return tuple(a+(b-a)*d/n for a,b in zip(p,q))
  d-=n
 return pts[-1]
src=here.parents[1]/'Concepts/Keelhouse'
paths={};centres={}
for l in (here/'Western.tsv').read_text(encoding='utf-8-sig').splitlines()[:19]:
 name,s=l.split('\t');p=read(s);paths[name]=p
 a,b=name.split(' to ')
 centres[a]=p[0];centres[b]=p[-1]
for j,l in enumerate((here/'Original.tsv').read_text().splitlines()):
 paths['Soil '+str(j)]=read(l)
import sys
sys.path.insert(0,str(here.parent/'Causeway'))
from build import point,start,end
paths['Sound to Nest']=[(189,25,-574),point(start)]+[point(x)for x in range(193,369)]+[point(end),centres['Nest']]
centres['Sound']=paths['Sound to Nest'][0]
def up(p,h):return (p[0],p[1]+h,p[2])
def route_views():
 for name,pts in paths.items():
  if ' to ' not in name:continue
  a,b=name.split(' to ')
  for tag,pos in [(a+b,pts[::-1]),(b+a,pts)]:
   yield [tag,*up(along(pos,7.6),1.61),*up(pos[0],1.12),68]
 for name,p in centres.items():
  yield [name+'Top',*up(p,13),p[0],p[1],p[2]+.001,70]
if __name__=='__main__':
 put('Lanes.tsv',[(k,' '.join(map(line,v)))for k,v in paths.items()])
 put('Places.tsv',[(k,*v)for k,v in centres.items()])
 put('Views.tsv',route_views())
 print(len(paths),len(centres),sum(math.dist(a,b)for v in paths.values()for a,b in zip(v,v[1:])))

