"""Secondary joinery for Mero. Run after ../inspect_scene.py."""
from pathlib import Path
import sys
directory=Path(__file__).resolve().parent
sys.path.insert(0,str(directory.parent))
import menders
from menders import *
menders.home=directory
def joinery():
 begin()
 # Old drawer fronts are kept inside the five original freestanding cabinets.
 for i in range(5):
  x=3+i*3
  trim=[blue,patina,oak,blue,patina][i]
  cube(V(x,1,55.058),2.7,1.888,.873,shade)
  for h in [.069,.948,1.939]:cube(V(x,h,55),2.745,.117,1,wood[i])
  for s in sides:
   cube(V(x+1.318*s,1,54.975),.101,1.84,.902,trim)
   for h in [.179,1.871]:
    cube(V(x+1.32*s,h,54.51),.095,.077,.031,brass)
  for k in range(3):
   for row in range(3):
    p=V(x+(k-1)*.84,.26+.249*row,54.564)
    cube(p,.819,.229,.098,wood[(i+k+row)%6])
    cube(p-Z*.051,.302,.095,.025,trim)
    cube(p-Z*.073,.203,.034,.058,brass)
  # Recessed pegboard, crossed sample wands and overhead task strip.
  cube(V(x,1.439,54.605),2.516,.871,.039,blue)
  cube(V(x,1.472,54.551),2.489,.092,.061,oak)
  cube(V(x,1.866,54.528),2.483,.034,.033,lit)
  for j in range(7):
   p=V(x+(j-3)*.315,1.491,54.489)
   if (i+j*3)%9==0:continue
   rod(p-Z*.036,p+Z*.078,.026,brass,6)
   if j in [1,5]:
    path(circle(p-Y*.139-Z*.014,X,Y,.136,10),.021,copper,5)
   else:
    h=.214+.058*((i+j)%3)
    rod(p-Y*h,p+Y*.082,.037,wood[(i+j)%6],7)
    rod(p+Y*.069,p+Y*.121,.048,brass,7)
    frustum(p+Y*.121,p+Y*(.172+.036*(i%3)),.033,.061,mint if j%2 else shell,7)
  # Cloth rolls stored in short pairs, with visible spirals at their ends.
  for j in range([2,0,3,1,2][i]):
   p=V(x-.88+.395*j,2.169,54.641)
   rod(p,p+Z*.697,.17,[patina,'ca7854','938268'][j],12)
   rod(p-Z*.003,p-Z*.014,.114,edge,12)
   rod(p-Z*.018,p-Z*.026,.062,shade,10)
   for k in [.108,.539]:rod(p+Z*k,p+Z*(k+.032),.178,brass,12)
  if i in [1,3]:
   for j in range(3):
    cube(V(x+.558,2.056+j*.114,55),.768-.079*j,.11,.65,[blue,teak,'b25e3f'][j])
    cube(V(x+.555,2.056+j*.114,54.672),.084,.107,.025,brass)
 finish('Mero - pattern cupboards',V(9,1,55),Parts_drawer=5,Tool_strip=5)
def windows():
 begin()
 # Heavy wainscot broken by leaded, recessed sea windows.
 cube(V(.975,2.77,48),.19,5.54,16,blue)
 for j in range(55):
  cube(V(1.091,2.74,40.15+j*.29),.063,5.48,.281,wood[(j*5)%6])
 cube(V(9,2.718,55.825),16,5.436,.358,blue)
 for j in range(55):
  cube(V(1.146+j*.29,2.684,55.612),.283,5.368,.064,wood[(j*5+1)%6])
 for axis,base,count in [(X,V(1,0,55.528),3),(Z,V(1.162,0,40.02),4)]:
  n=Y.cross(axis)
  def pane(p,x,y,z,w,h,d,col):
   box(p+axis*x+Y*y+n*z,axis*w*.5,Y*h*.5,-n*d*.5,col)
  for h in [.192,2.679,4.698,5.227]:pane(base,8,h,0,16,.168,.15,oak)
  for i in range(count):
   center=base+axis*((3+4.2*i)if axis==X else (2.037+3.817*i))
   pane(center,0,3.712,.036,3.273,1.437,.136,ink)
   for k in range(6):
    for j in range(2):
     pane(center,(k-2.5)*.498,3.712+(j-.5)*.543,.122,.461,.493,.039,
          (['739e92','98b8a5','769b94'] if axis==Z else ['e6aa63','efc580','c49d6c'])[(i+j+k)%3])
   for s in sides:
    pane(center,1.581*s,3.712,.118,.11,1.366,.136,blue)
    pane(center,0,3.712+s*.664,.138,3.386,.12,.189,teak)
    pane(center,0,3.712+s*.664,.238,3.365,.048,.039,brass)
   pane(center,0,3.712,.163,.048,1.31,.072,brass)
   for s in sides:pane(center,s*1.78,2.692,.027,.133,5.381,.152,oak)
   if axis==Z:
    # Tapered mooring loops, hung from wall pegs away from the path.
    for j in range(3):
     p=center+axis*(j-.94)*.64+Y*2.331+n*.213
     rod(p+n*.04,p-n*.274,.046,copper,7)
     for k in range(2):
      pts=[p+n*(k*.047)+axis*(.191*cos(a))+Y*(.398+.055*j)*(sin(a)-1)-Y*.04 for a in steps(12)]
      path(pts,.029,warm if j==1 else 'b38755',5)
 # The high double task lamps match the two existing light sources.
 for x,y,z in [(8.5,3.91,45),(16,2.6,52.7)]:
  o=V(x,y,z)
  rod(o+Y*.241,V(x,5.454,z),.029,iron,7)
  frustum(o+Y*.175,o+Y*.329,.299,.105,blue,10)
  for a,b,r,col in [(-.208,-.163,.19,copper),(-.164,.169,.149,lit),(.16,.203,.311,brass)]:
   rod(o+Y*a,o+Y*b,r,col,10)
  for a in steps(4)[:-1]:
   p=o+.164*(X*cos(a)+Z*sin(a))
   rod(p-Y*.189,p+Y*.189,.017,iron,5)
 finish('Mero - leaded screens and lamps',V(9,3,48),Workshop_wall=1,Tool_storage=1,Loft_vent=3)
def boards():
 begin()
 # Same walking plane as the old deck. Stagger butt seams, no raised edges.
 cube(V(12,-.203,48),10,.234,16,shade)
 for i in range(32):
  x=7.15625+i*.3125
  cuts=[40,43+(i*3%5)*.5625,48+(i%4)*.6875,53+(i%3)*.623,56]
  for j,(a,b) in enumerate(pairwise(cuts)):
   cube(V(x,-.047,(a+b)*.5),.306,.094,b-a-.008,wood[(i*5+j+int(i/4))%6])
 for z in [40.27,44.13,48.16,52.47,55.72]:
  cube(V(12,-.453,z),9.98,.279,.34,blue)
  for x in [7.278,11.955,16.76]:
   rod(V(x,-2.233,z),V(x,-.449,z),.204,oak,9)
   rod(V(x,-.762,z),V(x,-.614,z),.223,iron,9)
 for z in [41,45.6,50.2]:
  p=V(7.15,.223,z)
  rod(p-Z*.523,p+Z*.523,.149,oak,10)
  for s in sides:
   cube(p+Z*.397*s-Y*.103,.236,.238,.177,blue)
   rod(p+Z*.343*s,p+Z*.454*s,.174,copper,10)
 # Four tall lanterns reuse the old centres and top heights.
 for x,y,z in [(7.3,0,40.3),(16.3,0,51.5),(17.5,0,39.8),(21.5,5,56.2)]:
  o=V(x,y,z)
  frustum(o,o+Y*.303,.13,.088,blue)
  rod(o+Y*.27,o+Y*2.108,.058,iron)
  for a,b,r,col in [(.244,.327,.103,brass),(1.952,2.064,.079,copper),(2.054,2.137,.171,blue),(2.128,2.534,.129,lit),(2.516,2.565,.229,brass)]:
   rod(o+Y*a,o+Y*b,r,col,9)
  frustum(o+Y*2.564,o+Y*2.701,.212,.048,patina)
  for a in steps(4)[:-1]:
   p=o+.135*(X*cos(a)+Z*sin(a))
   rod(p+Y*2.096,p+Y*2.566,.017,iron,5)
 finish('Mero - working deck and fenders',V(12,0,48),Repair_hall=1,Fender=3,Lamp_standard=4,Porcelain_shade=4,Rain_cap=4)
if __name__=='__main__':
 joinery();windows();boards()
 # The original snapshot is shared with the first pass, never overwritten here.
 (directory/'original.tsv').write_text('\n'.join(s for s in (directory.parent/'original.tsv').read_text(encoding='utf8').splitlines() if s.startswith("Mender's house")),encoding='utf8')
 export()
 ids=lambda path:{s.split('\t')[3]for s in path.read_text().splitlines()}
 assert ids(directory/'Hide.tsv').isdisjoint(ids(directory.parent/'Hide.tsv'))

