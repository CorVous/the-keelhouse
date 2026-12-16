"""Permanent switchbacks for the fly loft. Both the walk survey and the metalwork use the same rail endpoints."""
import sys,csv
from pathlib import Path
home=Path(__file__).resolve().parent
sys.path.insert(0,str(home.parent))
from menders import *
import menders as m
out=Path(__file__).resolve().parent
m.home=out
levels=[0,5.72,11.09,16.46,21.83]
turn=72.9;landing=78.55
left=25.81;right=29.59
mid=(left+right)/2
west=mid-.945;east=mid+.945
boxes=[];route=[]
def contact(name,p,size,pitch=0):boxes.append([name,*p,*size,pitch])
def plate(a,b,width,thick,color,offset=0):
 d=b-a
 u=Y.cross(d).unit()
 v=d.unit().cross(u)
 box((a+b)*.5+v*offset,u*(width/2),v*(thick/2),d*.5,color)
def rail(a,b,barrier=True):
 length=dist(a,b)
 count=ceil(length/1.88)
 for j in range(count+1):
  v=a+(b-a)*(j/count)
  rod(v-Y*.067,v+Y*.982,.043,blue,7)
  rod(v+Y*.051,v+Y*.112,.066,brass,7)
  rod(v+Y*.86,v+Y*.925,.061,copper,7)
 for y,w,c in [(.129,.04,blue),(.53,.022,brass),(.986,.055,teak)]:
  rod(a+Y*y,b+Y*y,w,c,8)
 if barrier:
  d=b-a
  if abs(d[0])>.01:contact('Rail',(a+b)*.5+Y*.51,(length,1.05,.103))
  else:contact('Rail',(a+b)*.5+Y*.51,(.105,1.052/cos(atan(d[1]/d[2])),length),-degrees(atan(d[1]/d[2])))
def flat(z0,z1,y,i,atback):
 x=(left+right)*.5;w=right-left;z=(z0+z1)/2;length=z1-z0
 p=V(x,y,z)
 contact('Return' if atback else 'Turn',p-Y*.088,(w,.176,length))
 cube(p-Y*.122,w,.155,length-.006,blue)
 for j in range(7):
  q=p+Z*(j-3)*(length/7)
  cube(q-Y*.023,w-.014,.046,length/7-.011,wood[(i*4+j)%len(wood)])
 for s in sides:
  x0=x+s*(w*.5-.041)
  cube(V(x0,y-.128,z),.17,.303,length-.013,iron)
  cube(V(x0,y-.04,z),.183,.049,length-.024,brass)
 rail(V(right-.023,y,z0+.075),V(right-.023,y,z1-.08))
 if not atback:
  rail(V(left+.02,y,z0+.028),V(right-.108,y,z0+.028))
  # The tally increases by one on every return, visible from the ascending stair.
  v=V(mid,y+.631,z0+.115)
  cube(v,.761,.399,.057,brass)
  cube(v+Z*.029,.719,.359,.019,blue)
  for k in range(i+1):
   cube(v+Z*.042+X*(k-i*.5)*.131,.05,.204,.017,lit)
 if atback:
  # Continuous protection along the existing face of each service gallery.
  contact('Gallery rim',V(37.9,y+.408,80.50),(16.58,.885,.105))
def flight(a,b,k):
 d=b-a;t=d.unit();u=Y.cross(t).unit();normal=t.cross(u)
 pitch=-degrees(atan(d[1]/d[2]))
 contact('Incline',(a+b)*.5-normal*.079,(1.889,.158,dist(a,b)),pitch)
 plate(a,b,1.88,.098,blue,-.153)
 n=16
 for j in range(n):
  q=a+d*((j+.5)/n)
  cube(q-Y*.041,1.815,.077,abs(d[2])/n-.009,wood[(j+2*k)%len(wood)])
  cube(q-Y*.072-Z*(d[2]*.45/n),1.814,.191,.038,copper)
  cube(q-Y*.003-Z*(d[2]*.396/n),1.809,.016,.035,brass if j%4 else gold)
 for s in sides:
  shift=X*s*.904
  plate(a+shift,b+shift,.092,.232,iron,-.086)
  plate(a+shift,b+shift,.103,.032,brass,.039)
  rail(a+shift+t*.055,b+shift-t*.055)
def stepset(i):
 begin()
 low,high=levels[i:i+2];half=(low+high)*.5
 flat(71.09,turn,half,i,False)
 flat(landing,80.45,high,i,True)
 flight(V(east,low,landing),V(east,half,turn),i)
 flight(V(west,half,turn),V(west,high,landing),i)
 for x in (left+.04,right-.04):
  for z in (71.18,78.77):
   a=V(x,low,z)
   rod(a,a+Y*(high-low),.091,blue,8)
   for h in (.058,half-low-.19,high-low-.302):
    rod(a+Y*h,a+Y*(h+.098),.129,copper,8)
   if i==0:contact('Post',a+Y*1.27,(.177,2.54,.177))
  beam(V(x,half-.766,71.18),V(x,half-.19,72.61),.091,.127,blue,X)
  beam(V(x,high-.777,78.77),V(x,high-.18,80.255),.092,.122,blue,X)
  rod(V(x,half-.395,71.17),V(x,half-.395,71.881),.074,lit,7)
 # A return at the top closes the edge over the unused side of the stair.
 if i==3:rail(V(mid+.008,high,landing+.026),V(right-.16,high,landing+.026))
 finish('Vela - winding stair '+str(i+1),V(mid,low,76))
 route.extend([(east,low,79.43),(east,low,landing),(east,half,turn),(east,half,72.02),(west,half,72.02),(west,half,turn),(west,high,landing),(west,high,79.43),(east,high,79.43),(east,high,81.72),(45.55,high,81.72),(east,high,81.72)])
def apprentice():
 # A tiny kinetic study of the bird on the tide pile, put down at shift change.
 begin()
 p=V(44.56,21.83,82.479)
 contact('Repair bench',p+Y*.478,(1.788,.956,.559))
 for s in sides:
  a=p+X*.753*s
  for k in sides:
   cube(a+Y*.45+Z*k*.196,.096,.9,.084,blue)
   cube(a+Y*.038+Z*k*.196,.128,.076,.114,brass)
  cube(a+Y*.185,.096,.107,.479,blue)
  cube(a+Y*1.032+Z*.249,.082,.292,.047,brass)
 cube(p+Y*.184,1.462,.082,.096,oak)
 cube(p+Y*.81,1.684,.171,.485,oak)
 for s in sides:
  cube(p+Y*.81+X*s*.404-Z*.247,.777,.133,.032,teak)
  rod(p+Y*.81+X*s*.404-Z*.251,p+Y*.81+X*s*.404-Z*.304,.026,brass,8)
 for j in range(4):cube(p+Y*.925+Z*(j-1.5)*.139,1.788,.062,.135,wood[j])
 cube(p+Y*.986+Z*.257,1.691,.062,.047,copper)
 a=p+Y*.957-X*.246
 rod(a,a+Y*.042,.18,blue,18)
 rod(a+Y*.042,a+Y*.051,.158,brass,18)
 def q(x,y,z=0):return a+X*x+Y*y+Z*z
 for s in sides:
  t=q(s*.041,.051,s*.024)
  rod(t,t+Y*.194-X*.025,.009,brass,7)
  for j in [-1,1]:rod(t,t+X*.053+Z*.021*j,.005,iron,5)
  b=q(-.04,.253,s*.061)
  rod(b-Z*.016,b+Z*.016,.065,teak,12)
  for r in range(4):
   v=b+Y*(r-1)*.022
   frustum(v-X*.141-Y*.07,v+X*.047,.003,.021,edge if r%2 else brass,6)
  rod(b,b+Z*s*.034,.015,brass,9)
 frustum(q(-.204,.197),q(-.015,.235),.01,.082,oak,9)
 frustum(q(-.015,.235),q(.104,.27),.082,.039,teak,9)
 path([q(.074,.254),q(.126,.311),q(.094,.383),q(.031,.431),q(.05,.498),q(.101,.519)],.016,brass,8)
 rod(q(.101,.519,-.025),q(.101,.519,.025),.041,teak,11)
 rod(q(.108,.529,-.029),q(.108,.529,.029),.011,ink,8)
 frustum(q(.134,.518),q(.261,.499),.019,.0014,gold,6)
 # Pencil sketch showing the linkage and a loose pivot, set on the blotter.
 b=q(.641,.004)
 cube(b,.683,.007,.431,patina)
 cube(b+Y*.008,.463,.005,.337,'edd2a2')
 for k,r in enumerate([.081,.046]):
  cen=b+V(-.081+.137*k,.012,.026-.029*k)
  path(circle(cen,X,Z,r,16),.0027,ink,4)
  for j in range(6):
   v=X*cos(j*pi/3)+Z*sin(j*pi/3)
   rod(cen,cen+v*r,.002,ink,4,False)
  rod(cen,cen+Y*.002,.017,red,8)
 rod(b-X*.288+Y*.02-Z*.108,b-X*.256+Y*.02+Z*.12,.011,red,6)
 frustum(b-X*.288+Y*.02-Z*.108,b-X*.292+Y*.02-Z*.143,.011,.0015,ink,6)
 for i in range(3):
  c=b+V(.261+i*.023,.009,-.104+i*.071)
  rod(c,c+Y*.019,.032,copper,9)
  rod(c,c+Y*.034,.013,brass,7)
 finish('Vela - brass fledgling',p)
def write(name,rows):
 with (out/(name+'.tsv')).open('w',encoding='utf8',newline='')as f:csv.writer(f,delimiter='\t',lineterminator='\n').writerows(rows)
if __name__=='__main__':
 route.extend([(26.87,0,67.65),(26.87,0,72.12),(27.087,0,74.39),(27.087,0,79.36)])
 for i in range(4):stepset(i)
 apprentice()
 write('Models',models);write('Hide',[]);write('Boxes',boxes);write('Route',route)

