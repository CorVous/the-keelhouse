from pathlib import Path
import sys
sys.path.insert(0,'Tools/Lockwater/lockwater')
from menders import *
import menders as m
m.home=Path('Tools/Evenfall/Output')
begin()
for s in sides:
 p=V(1243.50,28.50,786+1.15*s);q=V(1243.38,28.50,786+2.15*s)
 rod(p-Y*.26,p+Y*1.174,.081,'184446',10)
 for h,r,k in [(-.04,.154,.192),(.412,.097,.17),(.977,.108,.159),(1.15,.134,.064)]:
  rod(p+Y*h,p+Y*(h+k),r,brass,10)
 frustum(p+Y*1.214,p+Y*1.30,.131,.035,gold,10)
 for h,r in [(.49,.031),(1.06,.052)]:rod(p+Y*h,q+Y*h,r,'20484a',8)
 # Bearing shoe underneath the end of the stringer.
 beam(p-Y*.31+Z*.02*s,q-Y*.31-Z*.035*s,.158,.23,'984423',X)
 rod(p-Y*.13,p+X*.46-Y*.44,.069,brass)
finish('Landing trim',O)
