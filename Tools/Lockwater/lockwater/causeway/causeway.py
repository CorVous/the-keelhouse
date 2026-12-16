"""Last nine metres of the Wetland walk. The diagonal and turnout remain original."""
from pathlib import Path
from collections import Counter
import sys,re
dest=Path(__file__).resolve().parent
sys.path[:0]=[str(dest.parent),str(dest.parent/'deck')]
from tidewalk import *
menders.home=dest
def approach():
 begin()
 floor(V(9,0,27),3.6,Z*9,30,lambda i:[-1.8,1.8],planks)
 for s in sides:
  x=9+s*1.68
  cube(V(x,0,31.5),.14,.018,8.992,copper)
  cube(V(x-s*.047,.009,31.5),.02,.004,8.988,gold)
  # Stagger the inner rows of countersunk fasteners.
  for i in range(30):
   p=V(x-s*(.14+.027*(i%2)),0,27.15+.3*i)
   rod(p-Y*.005,p+Y*.002,.017,iron,6)
  cube(V(x-s*.12,-.441,31.5),.19,.249,8.98,oak)
  cube(V(x-s*.12,-.542,31.5),.202,.054,8.982,blue)
 for z in [30,35]:
  cube(V(9,-.468,z),3.674,.29,.42,teak)
  for s in sides:
   x=9+s*1.56
   p=V(x,0,z)
   rod(p-Y*2.36,p-Y*.505,.22,oak,10)
   for y in [-.85,-1.183]:
    rod(p+Y*y,p+Y*(y+.08),.232,blue,10)
   beam(p-Y*1.32,V(9+s*.61,-.507,z),.184,.192,oak)
   cube(V(x+s*.229,-.467,z),.089,.303,.432,blue)
   rod(V(x+s*.22,-.467,z),V(x+s*.287,-.467,z),.062,brass,7)
 finish('Mero - last causeway span',V(9,0,31),Promenade=1,Edge_stripe=2,Driven_pile=4,Sleeper=2)
 begin()
 for side in sides:
  x=9+side*1.68
  railing(V(x,0,27),V(x,0,36),[])
 # Lamp glass sits outboard of the carrying rail, inside a brass cage.
 for side,z in [(-1,27),(1,29.8),(-1,32.6),(1,35.4)]:
  support=V(9+side*1.68,0,z)
  p=support+X*side*.206
  if z!=27:
   rod(support,support+Y*.976,.037,blue,8)
   rod(support+Y*.014,support+Y*.129,.054,brass,8)
  rod(support+Y*.567,p+Y*.567,.041,copper)
  beam(support+Y*.309,p+Y*.566,.046,.048,blue)
  rod(p+Y*.542,p+Y*.599,.103,brass,10)
  frustum(p+Y*.595,p+Y*.695,.082,.128,blue,12)
  frustum(p+Y*.682,p+Y*.984,.098,.111,lit,12)
  rod(p+Y*.964,p+Y*1.004,.13,copper,12)
  for a in steps(5)[:-1]:
   q=p+.119*(X*cos(a)+Z*sin(a))
   rod(q+Y*.677,q+Y*.988,.012,brass,5)
  rod(p+Y*.991,p+Y*1.027,.146,brass,12)
  frustum(p+Y*1.023,p+Y*1.131,.148,.049,patina,12)
  rod(p+Y*1.123,p+Y*1.17,.046,brass,9)
 finish('Mero - tide lanterns',V(9,1,31),Handrail=2,Rail_infill=2,Stanchion=10,Lamp_standard=4,Porcelain_shade=4,Rain_cap=4)
def export_walk():
 rows=[]
 for r in (dest.parent/'original.tsv').read_text(encoding='utf8').splitlines():
  group,label,obj,rid,active,col,mesh,pos,*rest=r.split('\t')
  if group!='Wetland - causeway and passing place' or label not in hidden:continue
  x,y,z=map(float,re.findall(r': ([-.\d]+)',pos))
  if not (7.2<=x<=10.8 and 10<=z<=19):continue
  if active=='0':
   assert label=='Stanchion' and obj=='1757234983'
   continue
  assert active=='1'
  rows.append((hidden[label][0],label,obj,rid,col))
 assert Counter(row[1] for row in rows)==Counter({k:v[1]for k,v in hidden.items()})
 ids={r[3]for r in rows}
 assert len(ids)==35
 for d in [dest.parent,dest.parent/'interior',dest.parent/'deck']:
  assert not ids.intersection(r.split('\t')[3]for r in (d/'Hide.tsv').read_text().splitlines())
 for file,items in [('Hide',rows),('Models',models)]:
  (dest/(file+'.tsv')).write_text(''.join('\t'.join(map(str,r))+'\n' for r in items),encoding='utf8')
if __name__=='__main__':
 approach();export_walk()

