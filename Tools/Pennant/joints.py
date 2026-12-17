"""Flush expansion joints. Each finger is cast on one side of the seam."""
import struct,math,sys
from pathlib import Path
sys.path.insert(0,'Tools/Spatway')
from shop import V,X,Y,Z,Body
D=Path('Tools/Pennant/Output')
ink='102f38';iron='283942';teal='185b61';edge='2b8380';brass='d89b50';cream='ffe7ad';red='a84229';copper='c06838'
def write(b,key):
 with (D/(key+'.dat')).open('wb')as f:
  f.write(struct.pack('<ii',len(b.v),len(b.t)*3))
  for v in b.v:f.write(struct.pack('<6f4s',*v[:6],v[6]))
  for t in b.t:f.write(struct.pack('<3i',*t))
 print(key,len(b.v),len(b.t))


def joint(b,p,u,v,w,detail=True):
 # The middle split separates the two floating leaves.
 b.box(p-Y*.014,u*w,Y*.031,v*.212,ink)
 for sign in [-1,1]:
  b.box(p+v*(.105*sign)+Y*.012,u*(w-.013),Y*.011,v*.090,iron)
  b.box(p+v*(.163*sign)+Y*.024,u*(w-.026),Y*.003,v*.009,brass)
 if not detail:return
 count=round(w*4)
 for j in range(count):
  q=p+u*((2*j+1-count)*(w-.05)/count)
  b.box(q+v*(.022*(1-2*(j%2)))+Y*.022,u*((w-.05)/count*.8),Y*.004,v*.079,teal if j%2 else '527176')
  for sign in [-1,1]:
   a=q+v*(sign*.118)
   b.rod(a+Y*.022,a+Y*.03,.024,brass,6)
for detail in (True,False):
 b=Body()
 for x,width in [(317.5,2.41),(487.5,1.84),(572.5,1.73)]:joint(b,V(x,150,2898),X,Z,width,detail)
 write(b,'Water' if detail else 'WaterFar')
 b=Body()
 joint(b,V(780,150,2846),Z,X,2.36,detail)
 write(b,'Turn' if detail else 'TurnFar')
