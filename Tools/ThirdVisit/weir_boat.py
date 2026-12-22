"""Second Wash. One tethered boat beside the thinning boards. Metres, stem toward +Z."""
from pathlib import Path
common=Path(__file__).with_name('chord.py').read_text(encoding='utf-8-sig')
exec(common.split('# Local crane datum')[0])
import numpy as np
def deck(idx):
 f=open(O/f'WeirStock/Deck{idx}.bin','rb')
 n,k=map(int,np.fromfile(f,'<i',2))
 v=np.fromfile(f,'<f',3*n).reshape(-1,3)
 nn=np.fromfile(f,'<f',3*n).reshape(-1,3)
 c=np.fromfile(f,'B',4*n).reshape(-1,4)
 tt=np.fromfile(f,'<i',k).reshape(-1,3)
 uv=np.fromfile(f,'<f',n*4).reshape(-1,4)
 assert len(f.read())==0
 f.close()
 return v,nn,c,tt,uv

folder=O/'WeirStock'
origin=p(1020.66,0,-1441.68)
def at(x,y,z):return origin+p(x,y,z)
def tag(i):
 U.extend([[0,0,0,i]]*(len(V)-len(U)))
def wood():
 start=len(U)
 for pt in V[start:]:
  x,y,z=pt-origin
  U.append([z,(x+1.14)/.142,5.72,43])
def tube(a,b,r,col,n=7):
 pipe(a,b,r,col,n)
def cord(a,b,slack,r=.019):
 q=a
 for j in range(1,7):
  t=j/6;v=a*(1-t)+b*t-Y*slack*4*t*(1-t)
  pipe(q,v,r,'e4ba80',6,cap=False);q=v
def hull():
 stations=[(0,.905,0),(.39,1.05,0),(1.53,1.14,.01),(3.33,1.145,.05),(4.34,1.01,.13),(5.13,.63,.235),(5.65,.172,.37),(5.76,.065,.42)]
 rings=[]
 for z,w,h in stations:
  rings.append([at(w*x,y+rise*h,z) for x,y,rise in [(0,-1.137,.91),(.77,-.915,.72),(.93,-.488,.48),(.956,.12,.25),(.963,.195,.36),(1,.62,1),(1,.694,1),(.875,.694,1),(.844,.336,0)]])
 for side in [-1,1]:
  sidepts=[[origin+(a-origin)*p(side,1,1) for a in row] for row in rings]
  for j,(a,b) in enumerate(zip(sidepts,sidepts[1:])):
   for i,c in enumerate(['412f2c','953e2b','274245','e29340','136065','e8c487','94572e','246965']):
    face([a[i],a[i+1],b[i+1],b[i]][::side],c)
   tag(1)
   if L<2:
    bar(a[5],b[5],.047,.052,'182d31')
    bar(a[6]+Y*.012,b[6]+Y*.012,.034,.056,'e9b978')
    tag(0)
  for k,end in [(0,-1),(-1,1)]:
   a=sidepts[k]
   # Three nonoverlapping regions partition the end section.
   top=at(0,.336,stations[k][0])
   for i in range(4):face([a[i],a[i+1],top][::side*end],'295658')
   face([a[4],a[5],a[8],top][::side*end],'145457')
   face([a[5],a[6],a[7],a[8]][::side*end],'dfb775')
   tag(1)
 for a,b in zip(rings,rings[1:]):
  def opp(v):return v-X*2*(v[0]-origin[0])
  face([opp(a[8]),opp(b[8]),b[8],a[8]],'aa754e')
 wood()
 # Close the rising stem and cap the exposed rail ends.
 box(at(0,.719,5.747),X*.062,Y*.387,Z*.019,'235054')
 bar(at(0,.31,5.76),at(0,1.184,5.76),.062,.105,bronze,X)
 if L<2:
  for side in [-1,1]:
   for j in range(3):
    q=at(side*.448,.716,4.43+j*.222)
    stack(q,.021,.011,yellow,6)
  box(at(0,.651,4.258),X*.084,Y*.069,Z*.013,steel)
  tube(at(-.066,.678,4.236),at(.066,.678,4.236),.015,yellow)
  loop(at(0,.629,4.236),X*.046,Y*.048,.009,bronze,12,5)
 tag(7)
 # A flat transom step and low bow locker. No crosspiece in the landing.
 box(at(0,.301,-.055),X*.723,Y*.036,Z*.055,'ad7045')
 box(at(0,.502,4.65),X*.538,Y*.166,Z*.36,'915d35')
 box(at(0,.69,4.65),X*.558,Y*.022,Z*.389,'dba063')
 tag(0)
 if L<2:
  # Keel shoe and a gaff for reaching the lantern line from the deck.
  bar(at(0,-1.133,.14),at(0,-1.127,1.53),.086,.102,steel)
  bar(at(0,-1.127,1.53),at(0,-1.091,3.33),.086,.102,steel)
  tag(1)
  g=at(-1,.776,1.38);h=at(-1,.854,4.11)
  tube(g,h,.024,'874723')
  tube(h,h+.114*Z,.027,bronze)
  tube(h+.053*Z,h-.048*Z+X*.091,.014,bronze)
  tube(h-.048*Z+X*.091,h-.152*Z+X*.064,.013,bronze)
  for d in [.34,2.32]:
   loc=g+(h-g)*(d/2.73)
   bar(loc-Y*.11,loc,.061,.055,bronze)
   loop(loc,X*.035,Y*.035,.013,green,9,5)
  tag(7)
  for side in [-1,1]:
   a=at(side*.694,.533,.24)
   stack(a,.067,.409,steel,9)
   tube(a-X*.107+Y*.143,a+X*.107+Y*.143,.036,yellow)
   b=at(side*.714,.329,-.322)
   stack(b,.079,.21,steel)
   stack(b+Y*.103,.097,.039,bronze)
   cord(a+Y*.085,b+Y*.053,.036,.023)
   for j in range(3):
    q=at(side*(1.118+.018*j),.45,1.59+j*.79)
    loop(q,Y*.186,Z*.152,.061,'263138',12,5)
    pipe(q+Y*.146,q+Y*.253-X*side*.116,.016,'c19559',6)
   for z in [.96,1.8,3.95]:
    bar(at(side*.83,.343,z),at(side*.93,.689,z),.072,.063,'8b613b')
  tag(7)
  a=at(.974,.85,4.21);b=p(1022.32,.866,-1435.79)
  stack(a,.063,.33,bronze,8);cord(a,b,.134,.024)
  if L==0:
   loop(b,X*.178,Z*.178,.026,'e6c68e',14,5)
   for j in range(3):
    loop(at(-.705,.36+.024*j,.789),X*.143,Z*.272,.017,'deb880',18,6)
  tag(7)
def winch():
 # A stayed iron post carries a timber boom and a hand-cranked drum.
 a=at(.677,.336,2.176);b=a+Y*2.41
 end=at(1.835,2.69,2.176)
 stack(a+Y*.063,.213,.126,steel,10)
 pipe(a+Y*.105,b,.116,'9b3725',10,.078)
 bar(b-Y*.326,end,.152,.127,'da6530')
 bar(a+Y*1.273,end-X*.245-Y*.109,.088,.081,'b24927')
 for side in [-1,1]:bar(a+Z*.716*side+X*.079,b-Y*1.35,.067,.064,steel)
 tag(1)
 if L>=2:
  pipe(end,at(1.835,.47,2.176),.032,'d6b87e',5)
  stack(at(1.835,.797,2.176),.245,.709,'99633b',7);tag(7);return
 for y in [.25,.743,1.272,2.07,2.39]:stack(a+Y*y,.129,.087,bronze,9)
 for pt in [end,b-Y*.326]:
  for sign in [-1,1]:
   box(pt+Z*.081*sign,X*.083,Y*.153,Z*.018,steel)
   pipe(pt+Z*.093*sign,pt+Z*.12*sign,.036,yellow)
  pipe(pt-Z*.052,pt+Z*.052,.114,bronze,12)
 c=a+Y*.772+X*.244
 pipe(c-Z*.275,c+Z*.275,.136,'b59460',14)
 for side in [-1,1]:
  box(c-X*.143+Z*.205*side,X*.218,Y*.052,Z*.023,steel)
  pipe(c+Z*side*.119,c+Z*side*.154,.193,green,14)
 if L==0:
  for k in range(7):loop(c+Z*(k-3)*.032,X*.14,Y*.14,.017,'f3ca8a',14,5)
  stack(a+Y*.116,.182,.052,bronze,10)
  bar(c-Z*.267,c-Z*.267+X*.12-Y*.148,.035,.035,bronze)
  tube(c-Z*.262+X*.12-Y*.148,c-Z*.416+X*.12-Y*.148,.039,'68371b')
  tube(c-Z*.409+X*.12-Y*.148,c-Z*.439+X*.12-Y*.148,.034,yellow)
 tube(c-X*.13, b+Y*(-.24)+X*.069,.019,'f5d196')
 tube(b-Y*.226,end+Y*.108,.02,'f5d196')
 q=at(1.935,1.749,2.176)
 tube(end+X*.101,q,.021,'f6cd89')
 loop(q,X*.057,Y*.078,.02,bronze)
 tag(7)
 # Lifted grow-out lantern with open slats, radial stays and shell samples.
 for i in range(8):
  d=X*cos(i*pi/4)+Z*sin(i*pi/4)
  if i%2==0:tube(q-Y*.067,q+d*.247-Y*.345,.013,'ebae66',5)
  tube(q+d*.245-Y*.344,q+d*.245-Y*1.39,.011,'c49759',5)
 for j in range(4):
  b=q-Y*(.345+j*.349)
  loop(b,X*.246,Z*.246,.027,green if j<3 else yellow,14,5)
  if j>0:
   stack(b,.236,.024,'79502c',12)
   if L==0:
    for k in range(7):
     d=p(sin(k*2.4),0,cos(k*2.4))
     v=b+Y*.049+d*(.144 if k<5 else .055)
     pipe(v-d*.054,v+d*.051,.043,['e7b590','6e6d85','c89b83'][k%3],6,.023)
 tag(7)
def cargo():
 # Same enamel count as the grading tables, in a timber rack.
 for row in range(3):
  a=at(-.704,.336,1.611+row*.581)
  trim=['189892','d9912f','cd5032'][row]
  box(a+Y*.159,X*.19,Y*.159,Z*.268,'75472c')
  if L<2:
   for j in range(4):
    box(a+Y*(.047+j*.084),X*.202,Y*.022,Z*.275,'ae6837')
   for j in [-1,1]:
    for k in [-1,1]:box(a+X*.194*j+Z*.258*k+Y*.173,X*.023,Y*.173,Z*.025,'e5b070')
   tag(0)
   for j in range(row+1):
    box(a+X*.214+Y*.215+Z*.065*(j-row*.5),X*.01,Y*.062,Z*.021,trim)
   tag(1)
   if L==0:
    for j in range(2):
     for k in range(3):
      center=a+Y*.329+X*(j-.5)*.153+Z*(k-1)*.155
      for step in range(10):
       def fan(h,r):
        theta=.18*(h-5)
        return center+X*(sin(theta)*.083*r)+Z*(cos(theta)*.123*r-.059)+Y*(r*(.006+.012*(h%2))+.031*sin(pi*r))
       for index in range(2):
        m=index*.5
        points=[fan(step,m+.5),fan(step+1,m+.5),fan(step+1,m)]
        if index>0:points.append(fan(step,m))
        face(points,color(['eab28d','f0d3ac','db8466'][row],.9+.1*(step%2)))
    tag(10)
  tag(0)
# Held-out pilot originally uses only the detailed local hull.
for L,j in enumerate([0,1,2,9]):
 if '--pilot' in sys.argv and L:break
 v,n,c,tr,u=deck(j)
 reset();U=[]
 hull();winch();cargo()
 verts=np.array(V,dtype=np.float32)
 assert len(U)==len(V) and len(V)+len(v)<65535 and np.isfinite(verts).all()
 if j==9:
  # Recover the precise centre from the repeated low and high vertices in Unity.
  shift=np.loadtxt(folder/'Pivot.tsv',delimiter='\t')
  verts-=shift
 faces=np.array(T)
 cross=np.cross(verts[faces[:,1]]-verts[faces[:,0]],verts[faces[:,2]]-verts[faces[:,0]])
 assert np.min(np.linalg.norm(cross,axis=1))>1.e-7
 assert len({tuple(sorted(map(tuple,f))) for f in verts[faces]})==len(faces)
 with open(folder/f'Boat{j}.bin','wb') as file:
  for vec,fmt in [([len(v)+len(V),3*(len(tr)+len(T))],'<i'),(np.vstack([v,verts]),'<f'),(np.vstack([n,N]),'<f'),(np.vstack([c,C]),'B'),(np.vstack([tr,faces+len(v)]),'<i'),(np.vstack([u,U]),'<f')]:
   file.write(np.asarray(vec,fmt).tobytes())
 print(j,len(V),len(T),verts.min(0),verts.max(0))

