"""Nine station thresholds, a branch to the archive and ten promenade shelters."""
import csv,sys,json
from pathlib import Path
here=Path(__file__).resolve().parent
sys.path.insert(0,str(here.parent/'Lockwater'/'lockwater'))
from menders import *
import menders
out=here/'Output'
out.mkdir(exist_ok=True);menders.home=out
tiles=json.loads((here/"Enamel.json").read_text())
marks=[]
for row in (here/'Marks.txt').read_text().splitlines():
 name,word,color,*rest=row.split(' ',3)
 art=rest[0] if rest else '00'
 assert terms[name.lower()]==word
 marks.append((name,word,color,[[((int(x)-4)/8,(int(y)-4)/8) for x,y in l.split()] for l in art.split('/')]))
navy='192F4A';teal='154e56';redlead='a64326';sun='ffae45';bone='ffedb8';pale='86ccc2';lamp='ffb85c05'
views=[];walk=[];solid=[];sites=[]
def block(n,p,w,h,d):
 if not far:solid.append((name,n,*p,w,h,d))
def probe(n,a,b):
 if far:return
 count=ceil(hypot(*(a-b))/.12)
 for i in range(count+1):walk.append((name,n,*(a+(b-a)*(i/count))))
def see(n,a,b,f=59):
 if not far:views.append((name,n,*a,*b,f))
def sign(p,normal,i,size,script=False):
 u=normal.cross(Y)
 def cv(x,y):return p+size*(x*u+y*Y)
 if script:
  for x,y,a,b in strokes(marks[i][1]):rod(cv(x,y),cv(a,b),size*.041,bone,5)
 else:
  for l in marks[i][3]:
   pts=[cv(x,y)for x,y in l]
   for a,b in pairwise(pts):rod(a,b,size*.043,bone,5)
def arrow(p,w,d,r):
 for a,b in [(p-w*r,p+w*r),(p+w*r,p+r*(w*.19+d*.73)),(p+w*r,p+r*(w*.19-d*.73))]:
  rod(a,b,r*.142,bone,6)
def enamel(p,u,v,w,scale,i):
 for col,*tri in tiles[marks[i][0].upper()]:
  face(col,*(p+scale*(u*x+v*y)+w*(d*1.7) for x,y,d in tri))
def button(p,r,col):
 face(col,*circle(p,X,Z,r,32 if not far else 14)[:-1])
def arrowhead(p,u,v):
 for a,b in [(p+u*.434,p+v*.36),(p-u*.434,p+v*.36)]:
  beam(a,b,.114,.005,sun,Y)
def seal(i,entry):
 # Each approach gets an upright copy. The last arrow turns in to the foot of the incline.
 for s in sides:
  p=V(.83,.033,s*18)
  rod(p-.042*Y,p,.974,brass,24 if far else 36)
  button(p+Y*.004,.892,navy)
  enamel(p+Y*.008,-X*s,-Z*s,Y,1.565,i)
  arrowhead(p-Z*s*1.13+.009*Y,X,-Z*s)
  probe('Advance',p-Y*.033-Z*2,p-Y*.033+Z*2)
  see(marks[i][0]+(' south' if s<0 else ' north'),p+V(.06,1.59,s*2.67),p-Z*s*.865,61)
 p=V(-2.57,.032,entry*1.46)
 rod(p-.039*Y,p,1.043,brass,28)
 button(p+.004*Y,.946,navy)
 enamel(p+.008*Y,X*entry,-Z*entry,Y,1.655,i)
 for k in [-1,1]:
  arrowhead(p+X*k*1.37+.008*Y,Z,-X*k)
 for s in sides:
  probe('Lane',V(1.48,0,s*20),V(1.48,0,0))
 probe('Approach',V(1.48,0,entry*1.46),V(-2.57,0,entry*1.46))
 see(marks[i][0],V(-1.3,1.64,entry*5.12),V(-2.44,1.863,-entry*4.04),73)
 see(marks[i][0]+' return',V(1.64,1.2,-entry*10),V(-1.83,2.5,-entry*3.92),58)
def archive():
 i=9;c=marks[i][2]
 # Fluted iron foot and two rails carry a broad enamel station mark.
 cube(Y*.12,.81,.24,.76,iron)
 cube(Y*.324,.597,.193,.581,copper)
 for s in sides:
  rod(X*s*.184+Y*.414,X*s*.184+Y*4.84,.083,teal)
  if not far:
   for h in [.54,1.93,2.63]:rod(X*s*.184+Y*h,X*s*.184+Y*(h+.09),.098,brass)
 block('Foot',Y*.22,.8,.44,.74)
 block('Standard',Y*2.84,.542,4.85,.24)
 block('Face',Y*3.87,1.868,2.78,.31)
 cube(Y*2.89,1.87,.724,.199,navy)
 for y in (2.51,3.26):cube(Y*y,1.97,.079,.24,brass)
 p=Y*4.193
 rod(p-Z*.114,p+Z*.114,1.042,brass,24 if not far else 12)
 rod(p-Z*.13,p+Z*.13,.976,c,24 if not far else 12)
 for s in sides:
  sign(p+s*Z*.151,Z*s,i,1.34)
  if not far:
   sign(Y*2.885+Z*.119*s,Z*s,i,.485,True)
   for t in sides:rod(X*t*.824+Y*2.89+Z*.102*s,X*t*.824+Y*2.89+Z*.135*s,.037,brass)
 cube(Y*5.235,.506,.111,.493,iron)
 rod(Y*5.285,Y*5.592,.162,lamp)
 frustum(Y*5.592,Y*5.766,.305,.045,teal)
 # Both arrows point into the same physical turn, also when seen from behind.
 cube(Y*1.412,.801,.78,.26,c)
 block('Pointer',Y*1.412,.8,.78,.29)
 for s in sides:arrow(1.41*Y+Z*s*.156,X,Y,.28)
 if not far:
  for a in sides:
   beam(Y*1.905+X*a*.183,Y*2.505+X*a*.864,.069,.098,teal)
   for h in (1.024,1.806):cube(Y*h,.875,.058,.303,brass)
 probe('Bypass',-X*1.61-Z*7,-X*1.61+Z*7)
 probe('Archive turn',X*-1.61-Z*2.6,X*.78-Z*2.6)
 see('Sill south',V(-1.42,1.62,-26),V(1,2,3))
 see('Sill north',V(-1,1.13,26),V(0,2,0))
 see('Archive turn',V(-3,1.5,-5),V(2.6,2.2,0),69)
def shelter(index,j):
 # Central windbreak, two benches. The street faces west, sea east.
 skin=[teal,redlead,'375478','8c4027','14695c'][j%5]
 lip=[sun,brass,'e5b077'][j%3]
 profile=[
 [(-2.03,2.48),(-1.88,2.72),(-1.4,3.01),(-.9,3.24),(0,3.47),(.9,3.24),(1.4,3.01),(1.88,2.72),(2.03,2.48)],
 [(-2.01,3.55),(-1.55,3.09),(-.68,2.84),(0,2.8),(.68,2.84),(1.55,3.09),(2.01,3.55)],
 [(-2.025,2.56),(-1.18,2.83),(-.48,3.29),(-.20,3.51),(.2,3.51),(.48,3.29),(1.18,2.83),(2.025,2.56)]
 ][j%3]
 line=[V(x,y,0)for x,y in profile]
 for k,(a,b) in enumerate(pairwise(line)):
  mat=skin if (k+j)%3 else copper
  beam(a,b,7.71,.095,mat,Y)
  if k:rod(a-Z*3.86,a+Z*3.86,.068,lip,6)
  for s in sides:
   beam(a+Z*s*3.859,b+Z*s*3.859,.136,.166,lip,Y)
  if not far:
   for z in [-3.05,-1.57,0,1.57,3.05]:
    beam(a+Z*z-Y*.079,b+Z*z-Y*.079,.096,.13,teal,Y)
 block('Roof',Y*2.896,3.99,.905,7.725)
 top=profile[len(profile)//2][1]
 cube(Y*top,.145,.134,8.02,lip)
 for side in sides:
  p=V(side*profile[-1][0],profile[-1][1],0)
  cube(p,.126,.151,7.98,teal)
  if not far:
   for z in [-3.05,0,3.05]:
    beam(Y*1.886+Z*z,p*.79+Y*(p[1]*.21-.066)+Z*z,.11,.087,teal)
 # Lower louvres and closed chart keep the wind off both seats.
 for z in [-3.05,0,3.05]:
  cube(Y*(top*.5)+Z*z,.246,top,.198,iron)
  cube(Y*.143+Z*z,.372,.286,.332,copper)
  for h in [.32,top-.36]:cube(Y*h+Z*z,.313,.073,.243,brass)
 cube(Y*.929,.148,1.28,6.065,skin)
 block('Wall',Y*1.292,.293,2.574,6.31)
 for side in sides:
  v=X*side
  for h in [1.25,2.339]:
   cube(v*.147+Y*h,.135,.071,6.324,lip)
  # Panels for the previous and following stops. Do not mirror their names.
  for signum,i in [(-1,index),(1,index+1)]:
   p=v*.154+Y*1.797+Z*signum*1.524
   cube(p,.073,1.018,2.764,navy)
   c=p+v*.049-Z*signum*.812
   rod(c-v*.02,c+v*.024,.468,'202440',16 if not far else 8)
   if not far:enamel(c+v*.028,v.cross(Y),Y,v,.81,i)
   if not far:arrow(p+v*.06+Z*signum*1.038,Z*signum,Y,.241)
   if not far:sign(p+v*.049+Z*signum*.21,v,i,.375,True)
  for z in ([-2.587,-.976,.976,2.587] if not far else [-2.2,2.2]):
   p=v*.507+Z*z
   cube(p+Y*.213,.509,.426,.134,teal)
   cube(p+Y*.043,.678,.086,.23,iron)
  for z in [-1.588,1.588]:
   p=v*.505+Z*z
   for k in range(4 if not far else 1):
    cube(p+v*((k-1.5)*.134 if not far else 0)+Y*.471,.121 if not far else .53,.099,2.916,wood[(k+j)%6])
   for k in range(3 if not far else 1):
    cube(p-v*.327+Y*(.72+k*.172 if not far else .89),.095,.149 if not far else .49,2.85,wood[(k+j+2)%6])
   if not far:
    for t in sides:
     a=p+Z*t*1.302
     rod(a+v*.148+Y*.51,a+v*.148+Y*.728,.033,brass)
     cube(a+Y*.73,.77,.064,.083,copper)
  block('Slats',v*.459+Y*.261,.646,.522,6.109)
  # Lamps at the two ends. Their tapered shields hold the station colours.
  for s in ([] if far else sides):
   p=Z*3.528*s+v*.632
   rod(p+Y*2.29,p+Y*2.58,.14,lamp,9)
   frustum(p+Y*2.58,p+Y*2.73,.229,.057,marks[index+(1 if s==1 else 0)][2],10)
   rod(p+Y*2.71,p+Y*([3.297,2.84,3.196][j%3]),.032,iron,6)
  for dist in [1.43,2.34]:
   probe('Bench aisle',v*dist-Z*5.27,v*dist+Z*5.27)
  probe('Round end',Z*side*4.29-X*2.532,Z*side*4.29+X*2.532)
  probe('From walk',V(-5.8,0,4.4*side),V(-1.5,0,4.4*side))
 see('Rest '+str(j+1),V(-6.72,1.57,-5.43),V(0,1.48,-.44),54)
 see('Directions '+str(j+1),V(-4.197,1.53,0),V(0,1.52,0),58)
 if j in [1,3,7]:see('Sea '+str(j+1),V(1.27,1.27,-3.77),V(1.01,1.43,1.08),64)
def generate():
 global far,name
 options={k:set()for k in ['seat','mast']}
 for t,k in csv.reader((here/'Free.tsv').read_text().splitlines(),delimiter='\t'):options[k].add(int(t))
 data=[list(map(float,l.split()))for l in (here/'Track.tsv').read_text().splitlines()]
 entries=[1,1,1,-1,1,1,-1,1,-1]
 stops=[0,230,656,827,1071,1321,1406,1693,2114]
 positions=[]
 for i,(q,d) in enumerate(zip(stops,entries)):
  positions.append((q+d*16,2.57,'seal',marks[i][0],i,d))
 positions.append((448,5.56,'mast','Archive',9,1))
 for j,q in enumerate([112,331,550,749,949,1198,1363,1550,1830,1977]):
  i=sum(t<q for t in stops)-1
  positions.append((q,10.8,'seat','Leeward '+str(j+1),i,j))
 for far in (False,True):
  for q,off,kind,name,i,j in positions:
   assert q in options['mast' if kind=='seal' else kind]
   n,x,y,z,dx,_,dz=data[q];assert n==q
   l=hypot(dx,dz)
   if not far:sites.append((name,q,kind,i,j,x+off*dz/l,y,z-off*dx/l,degrees(atan2(dx,dz))))
   begin()
   if kind=='seal':seal(i,j)
   elif kind=='mast':archive()
   else:shelter(i,j)
   finish(name+(' far'if far else ''),O)
 for title,rows in [('Sites',sites),('Specs',models),('Solids',solid),('Walk',walk),('Cameras',views)]:
  with (out/(title+'.tsv')).open('w',newline='')as f:csv.writer(f,delimiter='\t',lineterminator='\n').writerows(rows)
 print(len(sites),'sites',len(walk),'checks',len(solid),'colliders',len(views),'cameras')
if __name__=='__main__':generate()

