from mesh import *
# The gauge reads in 10 cm steps, with alternating half-metre marks.
ink='253b40';paint='24736b';ochre='df993b';patina='509a88';chalk='fff1cc'
rust='b74b25';safety='ef5524';light='ffe28e05';glass='a4d9d905'
locations=[];views=[];names=[]
ramps=table('Ramps')
slopes=table('BeforeSlopes')
seats=table('Anchor')
def hoop(m,p,u,v,r,t,n,k,rim):
 axis=u.cross(v)
 rows=[]
 for j in range(n):
  a=j*tau/n
  normal=u*cos(a)+v*sin(a)
  face=[p+normal*(r+t*cos(i*tau/k))+axis*(t*sin(i*tau/k))for i in range(k)]
  rows.append(m.loop(face,rim(j,n)))
 for a,b in zip(rows,rows[1:]+[rows[0]]):m.strip(b,a)
def make(idx,row,low):
 name=row[0];m=Mesh()
 ax,ay,az,bx,by,bz,w,L=map(float,row[1:9])
 grade=float(slopes[3*idx+1][2])
 F=V(bx-ax,0,bz-az).unit()
 U=Y.cross(F);C=V(bx,0,bz)-F*(L*.25)
 def pos(x,y,z=0):return C+U*x+Y*y+F*z
 def beam(a,b,r,c,n=9,r2=None):
  rod(m,a,b,r,c,5 if low else n,r2)
 def post(x,y0,y1,r,c,n=10,r2=None,z=0):
  beam(pos(x,y0,z),pos(x,y1,z),r,c,n,r2)
 radius=w+.39
 head=by+grade*L*.25
 points=[]
 # The two castings pick up the side rails at the first quarter landing.
 for j in (-1,1):
  x=radius*j
  anchor=seats[2*idx+(j+1)//2]
  assert anchor[0]==name and int(anchor[1])==j
  h=float(anchor[-1].split('|')[0].split()[-1])
  h=h-(1.5 if h< -10 else .8)
  heel= min(-4.42,h+2.3)
  knee=max(heel+.48,-10.5)
  points.extend([h])
  if name not in ('Wash Lace 0 returns','Wash Lace 1 returns','Wash Molt wade returns'):
   post(x,h,heel,.85,ink,10,.63)
   post(x,heel-.17,knee,.61,'516668',10,.405)
   post(x,heel-.30,heel+.18,.7,paint)
   if not low:
    post(x,heel+.12,heel+.27,.715,ochre)
    for y in range(-17,int(heel+1),-14):
     r=.48+(.15*(y-knee)/(heel-knee))
     post(x,y-.23,y+.23,r,ink)
     post(x,y+.22,y+.28,r+.005,patina)
  else:knee=h
  post(x,knee-.09,-2.67,.42,paint,10,.26)
  post(x,knee-.21,knee+.03,.49,ink)
  post(x,-2.9,head+.12,.27,ink)
  if h< -10:
   beam(pos(x,knee+.7),pos(-x,-4.15),.105,patina)
   if j==1:beam(pos(x,-4.15),pos(-x,-4.15),.16,ink)
  # The five existing rail piles extend 1.36 m below the deck.
  def tie(t):return pos(j*w,head-1.33-grade*t,t)
  beam(tie(-L*.75),tie(L*.25),.106,ink,7)
  for t in (-L*.75,-L*.50,-L*.25,0,L*.25):
   if not low:
    beam(tie(t)-Y*.04,tie(t)+Y*.21,.13,ochre,8)
  beam(tie(0),pos(x,head-1.33),.155,patina)
  for along in (-min(3.2,L*.26),L*.25-.08):
   # Rake up to the underside of the ramp, leaving the centre clear.
   beam(pos(x,-3.47),pos((w-.13)*j,head-.17-grade*along,along),.117,patina,7)
  beam(pos(x,head-.34),pos(j*w,head-.1),.122,ochre)
  high=2.41 if j<0 else 1.3
  post(x,head-.23,high,.167,paint,10)
  post(x,head-.34,head+.16,.24,rust)
  post(x,head+.1,head+.22,.247,ochre)
  # Painted water marks and enamel graduations, facing incoming swimmers.
  for k in range(5 if j<0 else 3):
   y=-.608+k*.5
   post(x,y,y+.5,.176 if k%2 else .178,chalk if k%2 else rust,10)
   if not low:
    for i in range(5):
     wid=(.105 if i==0 else .052)
     cube(m,pos(x+wid-.1,y+.022+i*.1,.173),U*wid,Y*.014,F*.014,ink if k%2 else chalk)
  post(x,1.89 if j<0 else .89,high,.185,paint)
  post(x,high-.15,high,.229,ink)
  if j<0:
   # Broad rain cap and a warm cylindrical Fresnel lens.
   post(x,2.40,2.56,.24,paint,12,.39)
   post(x,2.55,2.63,.42,ochre,12)
   post(x,2.63,3.26,.301,light,16)
   post(x,3.255,3.34,.44,ink,12)
   post(x,3.33,3.56,.407,rust,12,.105)
   post(x,3.55,3.66,.114,ochre,10)
   if not low:
    for i in range(8):
     a=tau*i/8;u=cos(a)*.34;v=sin(a)*.34
     post(x+u,2.61,3.28,.022,ink,6,z=v)
    for i in range(5):post(x,2.7+i*.12,2.727+i*.12,.314,ochre,16)
    hoop(m,pos(x,3.735),U,Y,.09,.022,12,6,lambda i,n:ink)
    for s in (-1,1):beam(pos(x,2.12),pos(x+.33*s,2.55),.045,ochre)
  else:
   # A cork life ring on a bracket, with its retrieval line.
   ring=pos(x,.79,.337)
   hoop(m,ring,U,Y,.407,.093,12 if low else 32,4 if low else 8,lambda i,n:chalk if (i*4/n+.15)%1<.31 else safety)
   if not low:
    post(x,1.25,1.36,.234,ochre)
    beam(pos(x,1.22,.1),pos(x,1.22,.46),.041,ink)
    beam(pos(x,1.22,.46),pos(x,1.35,.46),.042,ink)
    hoop(m,ring,U,Y,.536,.019,24,5,lambda i,n:'dfb888')
    for i in range(4):
     a=i*pi/2
     beam(ring+(U*cos(a)+Y*sin(a))*.475,ring+(U*cos(a)+Y*sin(a))*.548,.036,chalk)
    for i in range(4):
     hoop(m,pos(x,.68,-.24-i*.036),U,Y,.263+i*.004,.023,18,5,lambda j,n:'cca66a')
    beam(pos(x,.90,-.41),pos(x,1.02,-.08),.035,ink)
 # Transom seated on the uprights, just below the steel stringers.
 beam(pos(-radius,head-.25),pos(radius,head-.25),.187,paint)
 if not low:
  positions=[name[5:-8],*pos(-radius,2.945),*pos(radius,0),*points]
  locations.append('\t'.join(map(str,positions)))
  view=pos(0 if idx==7 else 3.5,-.38,L*.25+(4 if idx==7 else 8))
  views.append('\t'.join(map(str,[f'Post{idx}',*view,*pos(0,1.35),64])))
 return m
stats=[0,0]
for i,r in enumerate(ramps):
 for low in (0,1):
  m=make(i,r,low)
  stats[low]+=len(m.t);m.write(f'Post{i}'+('C' if low else ''))
(D/'Locations.tsv').write_text('\n'.join(locations)+'\n')
(D/'Extra.tsv').write_text('\n'.join(views)+'\n')
print(stats)
