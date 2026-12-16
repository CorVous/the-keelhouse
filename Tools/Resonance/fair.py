from routes import *
# The old path was cut to the high ramp. Remove its remaining gold
# kickboard and cut post in the lowered opening in all three meshes.
def stub(pts):
 x,y,z=[sum(a)/3 for a in list(zip(*pts))[:3]]
 return (-161.63<x<-157.873 and abs(z+211.16-.157*(x+159.71))<.29
         and max(p[1] for p in pts)>2.16 and min(p[1] for p in pts)>1.93)
for i in (116,118):
 b=Body()
 b.retain(i,stub)
 b.save(i)
# Ease the sharp breaks in slope on the two steep walks. Keep the exact planar
# widths and all rail, post, understructure and side-access geometry.
def crown(i):
 rows=stations(i-1)
 c=list(map(mid,rows))
 length=[math.hypot(a[0]-b[0],a[2]-b[2]) for a,b in zip(c,c[1:])]
 grade=[(b[1]-a[1])/d for a,b,d in zip(c,c[1:],length)]
 rounds={}
 for j in range(1,len(grade)):
  change=grade[j]-grade[j-1]
  if abs(change)<.042 or (i==117 and j>=9):continue
  # Integrate linear grade variation. Keep the departure below 16 mm.
  radius=min(.47*min(length[j-1:j+1]),.064/abs(change))
  rounds[j]=(radius,change)
 b=Body()
 b.v,original=raw(i)
 omit=set()
 large=list(tops(i,1))
 for j,d in enumerate(length):
  if not (j in rounds or j+1 in rounds):continue
  if i==117 and j>=5:
   # Four by four patch of triangles on the old inside bend.
   start=[826,1098,1490,1762][j-5]
   assert math.dist(b.v[original[start][0]][:3],rows[j+1][0])<.0002
   assert min(math.dist(b.v[a][:3],rows[j][0])for a in original[start+25])<.0002
   omit.update(range(start,start+32))
  else:
   k=2*j
   assert large[k][3][0]==rows[j][0]
   omit.update((large[k][0],large[k+1][0]))
  knots={0.,d}
  for at,sign in [(j,1),(j+1,-1)]:
   if at in rounds:
    r,change=rounds[at]
    knots.add((0 if sign>0 else d)+sign*r)
  prior=None
  for x in sorted(knots):
   t=x/d
   height=0
   for k,s in [(j,x),(j+1,d-x)]:
    if k in rounds:
     r,change=rounds[k]
     height+=max(0,r-s)**2*change/(4*r)
   assert abs(height)<.0161
   u,v=[a*(1-t)+z*t+Y*height for a,z in zip(rows[j],rows[j+1])]
   if prior:b.quad(prior[0],u,v,prior[1],oak,Y)
   prior=u,v
 b.t.extend(t for j,t in enumerate(original)if j not in omit and (i!=117 or not stub([b.v[k]for k in t])))
 print('rounded',len(rounds),i)
 b.save(i)
for i in (112,117):crown(i)

# Match the top of the stage beams to the existing pile heads.
landing=Body()
v,landing.t=raw(212)
landing.v=[(x,2.5,z,*rest) if z<-190 and abs(y-2.489)<.001 else (x,y,z,*rest) for x,y,z,*rest in v]
landing.save(212)
frame,solid,timber=Body(),Body(),Body()
source,_=raw(218)
count=20
def section(t,u):return ramp(t,u)+Y*(.022-.004*t)
for j in range(count):
 a,b=j/count,(j+1)/count
 # The nosings are dark teak with flush brass pins.
 lo,hi=a+.00074,b-.00074
 color=source[24*j][6].hex()[:6]
 seed=source[24*j][8]
 for k in [-1,0]:
  corners=[(a,k),(a,k+1),(b,k+1),(b,k)]
  face=[ramp(t,u)for t,u in corners]
  bottom=[p-Y*.22 for p in face]
  for body in (frame,):
   body.face(face,chest,Y)
   body.face(bottom,chest,Y*-1)
   for h,n in [(0,Z),(1,X*-1),(2,Z*-1),(3,X)]:
    if h==1 and k==-1 or h==3 and k==0:continue
    if h==0 and j>0 or h==2 and j<count-1:continue
    m=(h+1)%4
    body.quad(face[h],face[m],bottom[m],bottom[h],chest,n)
  plate=[section(t,u)for t,u in [(lo,k),(lo,k+1),(hi,k+1),(hi,k)]]
  width=math.dist(section(a,-1),section(a,1))
  uv=[(width*(1+u)*.5,seed+q,width,41)for u,q in ((k,.97),(k+1,.97),(k+1,0),(k,0))]
  timber.face(plate,color,Y,uv)
  for h,n in [(0,Z),(1,X*-1),(2,Z*-1),(3,X)]:
   if h==1 and k==-1 or h==3 and k==0:continue
   m=(h+1)%4
   timber.quad(plate[h],plate[m],plate[m]-Y*.04,plate[h]-Y*.04,oak,n)
  for u in [k+.5]:
   p=section((a+b)*.5,u)
   frame.rod(p-Y*.023,p+Y*.004,.014,gold if j in [0,count-1]else chest,5)
 if j%4:continue
 b=(j+4)/count
 for side in [-1,1]:
  p,q=[ramp(t,side*.965)for t in [a,b]]
  for h,w,c in [(-.22,.195,chest),(.08,.093,teal),(.525,.032,gold),(.97,.088,oak)]:
   frame.bar(p+Y*h,q+Y*h,w,.34 if h<0 else w,c)
  solid.bar(p+Y*.96,q+Y*.96,.088,.095,oak)
  solid.bar(p+Y*.52,q+Y*.52,.045,.065,oak)

# Decouple collision from individual boards.
for j in range(8):
 for k in [-1,0]:
  a,b=j/8,(j+1)/8
  f=[ramp(t,u)for t,u in [(a,k),(a,k+1),(b,k+1),(b,k)]]
  solid.face(f,chest,Y)
  solid.face([p-Y*.22 for p in f],chest,Y*-1)
  h=3 if k==-1 else 1
  p,q=f[h],f[(h+1)%4]
  solid.quad(p,q,q-Y*.22,p-Y*.22,chest,X if k==-1 else X*-1)
# A rain gauge pattern in the side frames. A falling drop in each bay
# sits between two sounding lines, visible below the seated sightline.
for side in [-1,1]:
 for j in range(5):
  t=.018+.241*j
  p=ramp(t,side*.965)
  for body in [frame,solid]:body.rod(p-Y*.29,p+Y*1.07,.096,teal)
  for h,r,c in [(.155,.116,gold),(.89,.112,gold),(1.043,.118,gold),(1.079,.103,milk)]:
   frame.rod(p+Y*(h-.036),p+Y*h,r,c,9)
  if j==4:continue
  a,b=p,ramp(t+.241,side*.965)
  center=(a+b)*.5+Y*.51
  along=(b-a).unit()
  def bead(x,y):return center+along*x+Y*y
  outline=[bead(.234*math.sin(k*math.tau/16)*(1-.48*math.cos(k*math.tau/16)),.415*math.cos(k*math.tau/16)) for k in range(16)]
  for v,w in zip(outline,outline[1:]+outline[:1]):frame.bar(v,w,.033,.036,teal)
  normal=along.cross(Y).unit()
  frame.rod(center-normal*.038,center+normal*.038,.113,gold,12)
  frame.rod(center-normal*.046,center+normal*.046,.084,teal,12)
  frame.rod(center-normal*.052,center+normal*.052,.048,milk,10)
 for t in (.18,.78):
  p=ramp(t,side*.9)
  foot=V(p[0],-3.52,p[2])
  for body in (frame,solid):body.rod(foot,p-Y*.12,.152,oak,10)
  for h in [-.45,-.68]:frame.rod(p+Y*h,p+Y*(h+.09),.17,teal,10)
  frame.bar(p-Y*1.55,ramp(t,-side*.8)-Y*.25,.13,.16,oak)
# Tie the existing straight handrails into the new corner posts.
for n,side in [(0,-1),(2,1)]:
 p=lip[n]+Z*.06-X*.012
 frame.rod(p-Y*.13,p+Y*1.09,.091,teal,10)
 frame.rod(p+Y*1.054,p+Y*1.109,.105,gold,10)
 q=ramp(.018,side*.965)
 for h,c,w in [(1.015,oak,.091),(.57,gold,.042),(.145,teal,.09)]:
  frame.bar(p+Y*h,q+Y*h,w,w,c)
# The listening walk and stage sit over a 92 m deep silt shelf.
# Splayed roots pick up the twelve local timbers through crossheads.
def bed(x,z,y=-3.52):return V(x,y,z)
pieces=[
 (bed(-164.12,-209.02),bed(-163.57,-211.79)),
 (bed(-158.15,-208.08),bed(-157.8,-210.83))]
for t in (.18,.78):
 pieces.append(tuple(bed(p[0],p[2])for p in [ramp(t,.90),ramp(t,-.90)]))
for z in [-217.54,-224.49]:
 pieces.append((bed(-162.08,z,-3.8),bed(-155.08,z,-3.8)))
def foundation(body,detail):
 for index,(a,b)in enumerate(pieces):
  axis=(b-a).unit()
  waist=bed(-160.05,-211.9,-9) if index<3 else bed(-158.81,-220,-10)
  body.bar(a-axis*.39,b+axis*.39,.55,.42,iron)
  for p in [a,b]:
   body.rod(p-Y*.2,p+Y*.35,.32,teal,8)
   body.rod(waist,p-Y*.18,.225,'a29e82',8)
   if detail:
    body.rod(p+Y*.265,p+Y*.33,.34,gold,8)
    body.rod(p+Y*.035,p+Y*.11,.336,'678780',8)
 for p in [bed(-160.05,-211.9,-9),bed(-158.81,-220,-10)]:
  rings=[(p[1]+.13,.74),(p[1]-.25,1.08),(p[1]-1.3,.82),(-18,.54),(-67,.85),(-89,1.85),(-94.5,2.5)]
  def point(y,r,j):
   angle=j*math.tau/12+.13
   return V(p[0]+math.cos(angle)*r,y,p[2]+math.sin(angle)*r)
  for k,((y,r),(h,s)) in enumerate(zip(rings,rings[1:])):
   for j in range(12):
    a,b,c,d=point(y,r,j),point(y,r,j+1),point(h,s,j+1),point(h,s,j)
    body.quad(a,b,c,d,['81958a','a3a994','95a69a'][j%3],a-bed(p[0],p[2],y))
    if detail and k<4 and j%2==0:body.rod(a,d,.067,'c8c4a1',5)
  body.rod(p-Y*.51,p-Y*.28,1.12,teal,12)
  if detail:body.rod(p-Y*.49,p-Y*.43,1.14,gold,12)
  body.rod(p-Y*.04,p+Y*.14,.76,'8fa096',12)
foundation(frame,True)
foundation(solid,False)
frame.save(216)
solid.save(217)
timber.save(218)
