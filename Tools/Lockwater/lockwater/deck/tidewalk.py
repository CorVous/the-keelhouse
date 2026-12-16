"""All remaining meshes in Mender's slip. Positions in metres, Unity Y up."""
from pathlib import Path
import sys
directory=Path(__file__).resolve().parent
sys.path.insert(0,str(directory.parent))
import menders
from menders import *
menders.home=directory
planks=['84573e','916349','916044','84543c','795039','7d503b','835941']
weather=['695047','735648','795a49','694d43','805f4c','765445','855e46']
def floor(p,width,direction,rows,columncuts,colors,detail=False):
 # p is centre of the near top edge. The local tangent follows the old walkway.
 tang=direction.unit()
 normal=tang.cross(X).unit()
 length=direction.dot(tang)
 step=length/rows
 box(p+direction*.5-normal*.207,X*(width*.5-.002),normal*.113,direction*.49995,shade)
 for i in range(rows):
  u=p+tang*((i+.5)*step)
  for j,(a,b) in enumerate(pairwise(columncuts(i))):
   assert -width/2<=a<b<=width/2
   center=u+X*((a+b)/2)
   col=colors[(i*3+2*j+(i//3)*2)%len(colors)]
   # Slightly eased upper arrises let daylight pick out a board.
   w=(b-a-.007)*.5
   h=(step-.006)*.5
   ramp=.006
   box(center-normal*.055,X*w,normal*.046,tang*h,col)
   upper=[center+X*(w-ramp)*s+tang*(h-ramp)*k for s,k in [(-1,-1),(-1,1),(1,1),(1,-1),(-1,-1)]]
   lower=[center-normal*.011+X*w*s+tang*h*k for s,k in [(-1,-1),(-1,1),(1,1),(1,-1),(-1,-1)]]
   face(col,*upper[:-1][::-1])
   strip(upper,lower,col)
   if detail and (i+j)%2==0:
    for s in sides:
     q=center+X*s*(w-.094)
     rod(q-normal*.006,q+normal*.0019,.016,iron,6)
 # Copper-plated longitudinal ends carry the end grain.
 for s in sides:
  box(p+direction*.5+X*s*(width*.5-.026)-normal*.193,X*.025,normal*.064,direction*.4998,blue)
  box(p+direction*.5+X*s*(width*.5-.016)-normal*.112,X*.016,normal*.016,direction*.4999,brass)
def pile(x,z):
 p=V(x,0,z)
 rod(p-Y*2.54,p-Y*.375,.191,oak,8)
 for h in [.632,.813]:
  rod(p-Y*h,p-Y*(h+.09),.21,iron,8)
def aprons():
 begin()
 floor(V(14.5,0,36),15,Z*4,14,lambda i:[-7.5,-3.5+(i%3)*.633,1.38+(i%3)*.66,7.5],planks,True)
 floor(V(2,0,40),2,Z*16,49,lambda i:[-1,1],weather)
 floor(V(5,0,51),4,Z*5,16,lambda i:[-2,2],weather)
 floor(V(20.5,0,51),7,Z*5,16,lambda i:[-3.5,(i%3)*.811-.78,3.5],weather)
 floor(V(22.9,0,44),2.2,Z*7,22,lambda i:[-1.1,1.1],weather)
 floor(V(19.4,0,50),4.8,Z,3,lambda i:[-2.4,2.4],weather)
 for x,z,w in [(14.5,36.245,15),(14.5,39.73,15),(2,40.298,2),(2,44.644,2),(2,48.925,2),(4,51.276,6),(4,55.692,6),(22.9,44.355,2.2),(22.9,48.17,2.2),(20.5,51.294,7),(20.5,55.673,7)]:
  cube(V(x,-.465,z),w-.023,.293,.302,blue)
  for s in sides:pile(x+s*(w/2-.296),z)
  if w>5:pile(x,z)
 # Exposed sill behind the foreground rail. No raised threshold.
 for x,z,w in [(14.5,36,15),(5,51,4),(22.9,44,2.2)]:
  cube(V(x,-.228,z+.027),w-.016,.17,.052,blue)
  cube(V(x,-.129,z+.011),w-.019,.039,.024,brass)
  for i in range(round(w)):
   p=V(x-w*.5+.5+i,-.217,z)
   rod(p-Z*.012,p+Z*.021,.024,copper,6)
 finish('Mero - freight aprons',V(12,0,46),Freight_apron=1,West_quay=1,Mooring_wall=1,Rear_quay=1,Alongside=1,Lower_exit=1,Underpass=1)
def ramp():
 begin()
 incline=V(0,5,16)
 floor(V(19.5,0,40),4.6,incline,52,lambda i:[-2.3,2.3],planks,True)
 normal=incline.unit().cross(X)
 for s in sides:
  p=V(19.5+2.18*s,0,40)
  box(p+incline*.5,X*.069,normal*.009,incline*.5,copper)
  box(p+incline*.5-X*.046*s+normal*.008,X*.013,normal*.003,incline*.5,brass)
  # The underside stays above the original clearance over z=50..51.
  box(p+incline*.5-normal*.26-X*s*.014,X*.128,normal*.059,incline*.499,iron)
 for z in [43,46,49]:
  y=(z-40)*.3125-.39
  cube(V(19.5,y-.116,z),4.35,.232,.369,blue)
  for s in sides:
   x=19.5+1.95*s
   root=V(x,-.66,z)
   rod(V(x,-2.71,z),root+Y*.049,.181,blue,8)
   cube(V(x,(y-.66)*.5,z),.292,y+.66,.29,teak)
   for h in [-.57,y-.321]:
    cube(V(x,h,z),.355,.139,.344,iron)
    rod(V(x,h,z-.181),V(x,h,z+.181),.046,brass,7)
   beam(root+Y*.14,V(19.5+.04*s,y-.18,z),.153,.166,oak)
  cube(V(19.5,-.618,z),4.341,.084,.339,ink)
 # Diagonal heel tied into the court wall without encroaching on headroom.
 for s in sides:
  x=19.5+s*1.88
  cube(V(x,3.661,55.9),.249,1.811,.194,blue)
  beam(V(x,2.91,55.873),V(x,3.796,53.24),.209,.245,oak,X)
  for y in [2.91,4.312]:
   rod(V(x,y,55.75),V(x,y,55.929),.07,brass,8)
 finish('Mero - tide incline',V(19,2,48),Ramp_trestle=3,Promenade=1,Edge_stripe=2)
def railing(start,end,placed,lamp=False):
 span=end-start;count=ceil(dist(start,end)/2.6)
 side=Y.cross(span).unit(); rise=span.unit().cross(side)
 for i in range(count+1):
  p=start+span*(i/count)
  if any(dist(p,q)<.116 for q in placed):continue
  placed.append(p)
  rod(p+Y*.052,p+Y*.983,.052,blue,8)
  frustum(p+Y*.026,p+Y*.208,.078,.056,iron,8)
  for h,r in [(.047,.084),(.206,.068),(.424,.064),(.963,.074)]:
   rod(p+Y*(h-.022),p+Y*(h+.022),r,brass,8)
  cube(p+Y*.017,.165,.034,.165,blue)
  if i in [0,count]:
   rod(p+Y*.951,p+Y*1.113,.076,iron,9)
   frustum(p+Y*1.107,p+Y*1.155,.084,.041,copper,9)
 for h,r,col in [(.42,.033,iron),(.966,.026,copper),(1.04,.053,teak)]:
  rod(start+Y*h,end+Y*h,r,col,9)
 for i in range(count):
  p=start+span*((i+.5)/count)
  # A shallow, continuous catenary between the pressed rail eyes.
  if i%2==0:
   path([p+span*((j/6-.5)/count)+Y*(.973-.221*sin(j*pi/6)) for j in range(7)],.015,warm,5)
  else:
   s=span.unit()
   path([p+Y*.439,p+Y*.691+s*.189,p+Y*.967,p+Y*.691-s*.189,p+Y*.439],.022,copper,6)
   rod(p+Y*.691-side*.023,p+Y*.691+side*.023,.088,blue,9)
   rod(p+Y*.691-side*.028,p+Y*.691+side*.028,.052,gold,9)
def rails():
 begin();placed=[]
 for start,end in [((11,0,36.15),(21.8,0,36.15)),((21.85,0,36.15),(21.85,0,40)),((21.86,0,44.1),(24,0,44.1)),((23.91,0,48),(23.91,0,56)),((17.32,0,40),(17.32,5,56)),((21.68,0,40),(21.68,5,56))]:
  railing(V(*start),V(*end),placed)
 finish('Mero - copper handrails',V(18,2,46),Handrail=6,Rail_infill=6,Stanchion=32)
if __name__=='__main__':
 aprons();ramp();rails()
 (directory/'original.tsv').write_text('\n'.join(s for s in (directory.parent/'original.tsv').read_text(encoding='utf8').splitlines()if s.startswith("Mender's house")),encoding='utf8')
 export()
 ids=lambda path:{s.split('\t')[3] for s in path.read_text().splitlines()}
 a,b,c=[ids(p/'Hide.tsv')for p in (directory.parent,directory.parent/'interior',directory)]
 assert len(a|b|c)==len(a)+len(b)+len(c)==133



