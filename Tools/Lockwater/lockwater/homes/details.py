"""Handwoven lock gate panel and daily objects for houses.py."""
from menders import *
clay='b95a3d'; flax='efd097';night='1f3948';green='70a397'
def textile():
 # A relief tapestry laid out from the face of the divider. Body is woven
 # in three panels. The embroidery shows the gates before the evening tide.
 p=V(-7.843,7.204,53.553)
 def tile(x,y,w,h,c,off=0):
  cube(p+Z*x+Y*y+X*off,.012,h,w,c)
 def at(x,y,off=.023):return p+X*off+Z*x+Y*y
 def patch(col,coords,k):
  q=[at(x,y,k)for x,y in coords]
  for i in range(1,len(q)-1):
   if (q[i+1]-q[0]).cross(q[i]-q[0]).dot(X)>0:face(col,q[0],q[i],q[i+1])
   else:face(col,q[0],q[i+1],q[i])
 rod(at(-2.849,1.011),at(2.849,1.011),.043,brass)
 for s in sides:
  rod(at(2.673*s,1.013),at(2.673*s,1.013,-.061),.052,oak)
 for j in range(3):
  x=(j-1)*1.744
  tile(x,0,1.728,1.977,night)
  for h in [.958,-.948]:tile(x,h,1.718,.043,brass,.011)
  for s in sides:tile(x+s*.811,0,.048,1.882,clay,.012)
  for k in range(9):
   xx=x+(k-4)*.172
   tile(xx,-1.026,.038,.091,flax)
   if k%2==0:
    tile(xx,.989,.073,.126,copper,.021)
  # Jagged stepped waves pick up silk, with the brightest stitch at the crests.
  for n in range(4):
   path([at(x-.774+k*.086,-.37-n*.148+.055*sin(k*pi/6+n*.82),.026)for k in range(19)],.014,[green,patina,flax,green][n],4)
  for s in sides:
   for h in [.336,.539,.674]:
    patch(flax,[(x+s*.613,h),(x+s*.553,h+.024),(x+s*.465,h+.012),(x+s*.563,h-.016)],.028)
 for i in range(-2,3):
  x=i*.273
  tile(x,.234,.121,1.072,green,.021)
  tile(x,.408,.082,.644,mint,.032)
  tile(x,.703,.162,.087,brass,.047)
  tile(x,-.249,.187,.159,copper,.031)
 tile(0,.567,1.44,.08,clay,.049)
 for s in sides:
  x=s*1.745
  patch(clay,[(x-.626,.035),(x+.618,.035),(x+.396,-.189),(x-.357,-.189)],.021)
  tile(x,.352,.039,.891,brass,.039)
  patch(flax,[(x,.739),(x-.503*s,.14),(x+.021*s,.14)],.046)
  patch(green,[(x+.065*s,.544),(x+.42*s,.169),(x+.065*s,.169)],.044)
  for j in range(4):tile(x-.242+j*.161,-.057,.054,.052,flax,.055)
 # The bunk-side hooks carry small round travelling mirrors and combs.
 for z in [52.1,54.18,61.74]:
  p=V(-12.712,6.594,z+.022)
  rod(p-X*.034,p+X*.017,.263,oak,16)
  rod(p+X*.014,p+X*.026,.228,brass,16)
  rod(p+X*.023,p+X*.037,.193,mint,16)
  cube(p-Y*.38,.186,.047,.432,teak)
  for j in range(6):
   cube(p+V(.042,-.327,-.11+.037*j),.014,.072,.019,brass)
  cube(p+V(.042,-.287,-.017),.016,.027,.252,copper)
 # A basket of thread rests on the stitching bench.
 q=V(-11.715,5.908,57.045)
 for j in range(4):
  frustum(q+Y*(j*.044),q+Y*((j+1)*.044),.251+.021*j,.272+.021*j,teak if j%2 else warm,12,False)
 for j in range(5):
  t=j*tau/5
  p=q+V(cos(t),0,sin(t))*.177
  rod(p,p+Y*(.217+.013*j),.084,[night,clay,flax,green,patina][j],8)
  rod(p+Y*(.213+.013*j),p+Y*(.242+.013*j),.04,oak,8)
def supper():
 # Two recesses break up the tiled service counter. Each has a copper
 # samovar and a small stack of cups, one for each side of the kitchen.
 for x in [2.025,7.864]:
  p=V(x,6.08,76.824)
  rod(p,p+Y*.087,.261,iron,12)
  frustum(p+Y*.072,p+Y*.181,.213,.14,brass,12)
  frustum(p+Y*.174,p+Y*.477,.152,.227,copper,12,False)
  frustum(p+Y*.477,p+Y*.565,.227,.119,brass,12)
  rod(p+Y*.542,p+Y*.691,.046,blue,8)
  for s in sides:
   path([p+V(s*.192,.422,0),p+V(s*.275,.422,0),p+V(s*.275,.312,0),p+V(s*.159,.252,0)],.016,brass)
  path([p+V(0,.271,-.163),p+V(0,.271,-.341),p+V(0,.19,-.341)],.027,blue)
  rod(p+V(-.073,.296,-.284),p+V(.073,.296,-.284),.021,brass,7)
  for j in range(4):
   q=p+X*((j-1.5)*.22)-Z*.436
   frustum(q,q+Y*.126,.056,.079,mint if j%2 else clay,9)
   rod(q+Y*.123,q+Y*.133,.063,shade,9)
 # Six hanging serving paddles on a shared rail and four folded hand towels.
 for x in [3.149,6.83]:
  p=V(x,7.241,77.404)
  rod(p-X*.499,p+X*.499,.027,brass,8)
  for s in sides:rod(p+X*s*.428,p+X*s*.428+Z*.152,.024,oak,7)
  for j in range(3):
   q=p+X*(j-1)*.257
   path([q+Z*.044-Y*.059,q+Y*.054,q-Y*.07-Z*.044,q-Y*(.367+.041*j)-Z*.051],.023,teak)
   rod(q+V(0,-.41-.041*j,-.061),q+V(0,-.41-.041*j,-.091),.082,brass if j==1 else warm,9)

