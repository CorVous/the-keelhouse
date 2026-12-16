"""Matching metalwork for the slip road and the archive."""
from pathlib import Path
import sys
sys.path.insert(0,'Tools/Lockwater/lockwater')
from menders import *
import menders as m
m.home=Path("Tools/Sills/Output")
def collar(p,r,style):
 rod(p-Y*.4,p+Y*1.14,r,style,10)
 for y,w,h in [(-.05,1.55,.125),(.421,1.16,.14),(.94,1.19,.20)]:
  rod(p+Y*y,p+Y*(y+h),r*w,brass,10)
 frustum(p+Y*1.14,p+Y*1.21,r*1.19,r*.6,gold,10)
def sill():
 begin()
 # A shallow bevel rises from the road across the painted curb into the slope.
 span=[(206.666,25.000),(207.14,25.020),(207.5,25.020)]
 for j in range(14):
  lo=-3199.955+3.91*j/14
  hi=lo+3.91/14
  for i in [0,1]:
   a,b=span[i];c,d=span[i+1]
   face(('996139'if j%2 else '845032')if i==0 else 'ab7937',V(a,b,lo),V(a,b,hi),V(c,d,hi),V(c,d,lo))
  # Small drain slots and paired bronze studs in a cast frame.
  for x in [207.207,207.433]:
   rod(V(x,25.018,lo+.133),V(x,25.025,lo+.133),.024,edge,6)
  for z in [.049,.134,.219]:cube(V(207.32,25.021,lo+z),.094,.004,.034,ink)
 for s in sides:
  p=V(207.5,25.02,-3198+s*1.955)
  collar(p,.090,'153e4a')
  beam(p-Y*.37,p+X*.97-Y*.581,.265,.17,copper)
  beam(p-Y*.51,p-X*.34-Y*.32,.21,.165,brass)
  rod(p-Y*.19-Z*s*.149,p-Y*.19+Z*s*.149,.071,copper,8)
 finish('Slip',O)
def archive():
 begin()
 # The dark ledger is fastened to the deck beneath the threshold. A
 # pair of capitals receives each handrail at the change in material.
 mid=V(-61.9582,35,2355)
 cube(mid-Y*.355,2.97,.207,.32,'72371d')
 cube(mid-Y*.442,2.94,.043,.35,brass)
 for s in sides:
  p=mid+X*1.34*s
  collar(p,.081,iron)
  beam(p-Y*.30,p+Z*.64-Y*.244,.14,.152,copper,X)
  for i in range(3):
   q=p-X*(.289+i*.331)*s
   rod(q-Y*.336+Z*.155,q-Y*.336+Z*.183,.042,brass,8)
 # A row of punched paired dots, with a central lozenge, like the archive dial.
 cube(mid+Y*.0005,2.442,.006,.151,'634030')
 for sign in sides:
  cube(mid+Y*.003+Z*.063*sign,2.445,.005,.017,edge)
  for j in range(9):
   q=mid+X*sign*(.199+j*.117)
   rod(q+Y*.002,q+Y*.006,.024 if j%3==0 else .013,brass,8)
 for i in range(2):
  c=mid+Y*(.005+i*.002)
  r=.047-i*.019
  face(gold if i==0 else patina,c+X*r*2.35,c-Z*r,c-X*r*2.35,c+Z*r)
 finish('Archive',O)
if __name__=='__main__':sill();archive()
