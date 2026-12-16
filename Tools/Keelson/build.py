from shop import *
from paths import lane,lanes
def outside(u):return 3*u*u-2*u**3
def railway(s,k=0):
 t=max(0,min(1,s/16))
 w=1.47+1.03*outside(max(0,min(1,(s-11)/5)))
 return V(-39+s,5*(1-ease(s,16,1.55)),67.35+.65*outside(t)+k*w)
def road(s,k=0):return V(87+1.8*k,1.45*ease(s,3.32,.32),47.68+s)
def top(body,fun,k1,k2,ss,col,uv=False):
 for a,b in zip(ss,ss[1:]):
  points=[fun(x,k) for x,k in [(a,k1),(a,k2),(b,k2),(b,k1)]]
  body.face(points,col,Y,[(1.8*k,x-3.32,1.8,1) for x,k in [(a,k1),(a,k2),(b,k2),(b,k1)]]if uv else None)
def wall(body,fn,a,b,hi,lo,c,n):
 p=fn(a);q=fn(b)
 body.quad(p+Y*hi,q+Y*hi,q+Y*lo,p+Y*lo,c,n)
def sleepers(far):
 bed=Body();planks=Body()
 wood=raw(804)[0]
 def plank(s,u):return railway(s,u)+Y*.018
 for i in range(56):
  a=i*16/56+.003;b=(i+1)*16/56-.003
  pts=[plank(q,k)for q,k in [(a,-1),(a,1),(b,1),(b,-1)]]
  # Preserve the original wood shader's per-board material flag and grain direction.
  c=wood[(i*4)%360][6].hex()[:6]
  w=math.dist(*pts[:2])
  uv=[(u*w,6592+i+v,w,41)for u,v in [(0,.015),(1,.015),(1,.985),(0,.985)]]
  planks.face(pts,c,Y,uv)
  if not far:
   for j in range(4):
    p,q=pts[j],pts[(j+1)%4]
    planks.quad(p,q,q-Y*.086,p-Y*.086,oak,[X*-1,Z,X,Z*-1][j])
  bed.quad(*[railway(s,k)-Y*.082 for s,k in [(i*16/56,-1),(i*16/56,1),((i+1)*16/56,1),((i+1)*16/56,-1)]],chest,Y)
  bed.quad(*[railway(s,k)-Y*.16 for s,k in [(i*16/56,-1),(i*16/56,1),((i+1)*16/56,1),((i+1)*16/56,-1)]],oak,Y*-1)
 for k in [-1,1]:
  def edge(s):return railway(s,k)-Z*(k*.072)
  for i in range(32):
   a=i/2;b=a+.5
   bed.bar(edge(a)-Y*.215,edge(b)-Y*.215,.192,.31,iron)
   bed.bar(edge(a)+Y*1.054,edge(b)+Y*1.054,.108,.086,chest)
   bed.bar(edge(a)+Y*.62,edge(b)+Y*.62,.048,.047,iron)
   if not far:
    bed.bar(edge(a)+Y*.154,edge(b)+Y*.154,.059,.087,teal)
    bed.bar(edge(a)+Y*.993,edge(b)+Y*.993,.082,.034,gold)
  for i in range(9):
   s=i*2
   p=edge(s)
   bed.box(p+Y*.383,X*.055,Y*.653,Z*.055,teal)
   bed.box(p+Y*.936,X*.072,Y*.047,Z*.072,gold)
   if not far:
    bed.box(p+Y*.09,X*.077,Y*.079,Z*.077,iron)
    for h in [.155,.901]:bed.box(p+Y*h,X*.081,Y*.015,Z*.081,milk)
    if i<8:
     mid=edge(s+1)
     u=(edge(s+2)-p).unit()
     # A luggage tag in each bay, with a second band at the platform end.
     for dy,dx in [(1,1),(-1,1),(-1,-1),(1,-1)]:
      bed.bar(mid+Y*(.39+dy*.232),mid+Y*.39+u*(dx*.18),.033,.035,gold)
     if i in [0,7]:
      bed.bar(mid+Y*.168,mid+Y*.62,.034,.033,teal)
      bed.box(mid+Y*.39,X*.067,Y*.069,Z*.032,red)
      bed.rod(mid+Y*.39-Z*.039,mid+Y*.39+Z*.039,.032,gold)
   if i in (2,4,6):
    # Footings penetrate the surveyed silt shelf below y -11.9.
    foot=V(p[0],-12.7,p[2])
    bed.rod(foot,p-Y*.20,.19,chest,6 if far else 12)
    bed.rod(p-Y*.83,p-Y*.52,.235,teal)
    bed.rod(p-Y*.57,p-Y*.505,.24,gold)
    for d in [-1,1]:bed.bar(p-Y*1.65,edge(s+1.56*d)-Y*.28,.136,.18,iron)
 for i in [4,8,12]:
  p,q=railway(i,-1),railway(i,1)
  bed.bar(p-Y*.396,q-Y*.396,.23,.23,chest)
  for a,b in [(p,q),(q,p)]:bed.bar(a-Y*.55,b-Y*2.63,.115,.124,teal)
 # Fold the apron into the existing station rail posts.
 for k in [-1,1]:
  p=railway(16,k)-Z*(k*.072)
  bed.bar(p+Y*1.048,p+X*.14+Y*1.048+Z*(k*.072),.113,.095,oak)
 bed.save(803 if far else 801);planks.save(805 if far else 804)
def railway_contact():
 c=Body()
 ss=[i/8 for i in range(129)]
 top(c,railway,-1,1,ss,oak)
 # Bring the recessed pier collision level with its two existing 5 m pier paths.
 c.quad(V(-47,5,62),V(-47,5,70),V(-39,5,70),V(-39,5,62),iron,Y)
 for k in [-1,1]:
  for a,b in zip(ss,ss[1:]):
   wall(c,lambda s:railway(s,k)-Z*(k*.127),a,b,1.086,-.365,iron,Z*-k)
   wall(c,lambda s:railway(s,k)+Z*(k*.015),a,b,1.086,-.365,iron,Z*k)
   c.quad(*[railway(q,k)+Y*1.086+Z*(k*f)for q,f in [(a,-.127),(b,-.127),(b,.015),(a,.015)]],iron,Y)
  for a,b in zip(ss,ss[1:]):
   c.quad(*[railway(q,k)-Y*f for q,f in [(a,0),(b,0),(b,.365),(a,.365)]],iron,Z*k)
 for i in [4,8,12]:
  for k in [-1,1]:
   p=railway(i,k)-Z*(k*.072)
   c.rod(V(p[0],-12.7,p[2]),p-Y*.20,.19,chest)
 for a,b in zip(ss,ss[1:]):
  c.quad(*[railway(q,k)-Y*.16 for q,k in [(a,-1),(a,1),(b,1),(b,-1)]],iron,Y*-1)
 c.save(802)
 for i in (790,791):
  m=Body()
  m.retain(i,lambda pts:max(p[0]for p in pts)<-22.55 and 65.60<sum(p[2]for p in pts)/3<70.40)
  m.save(i)
def steel(i):
 m=Body()
 def cut(P):
  return all(84<p[0]<90 and 43.7<p[2]<51.1 and -.8<p[1]<1.56 for p in P)and min(p[2]for p in P)<50.9
 m.retain(i,cut)
 ss=[j*.04 for j in range(84)]
 top(m,road,-1,1,ss,'cebea2',True)
 for a,b in zip(ss,ss[1:]):
  m.quad(*[road(x,k)-Y*.14 for x,k in [(a,-1),(a,1),(b,1),(b,-1)]],iron,Y*-1)
  for k in [-1,1]:
   wall(m,lambda s:road(s,k),a,b,0,-.14,iron,X*k)
   p,q=road(a,k)-X*(k*.18),road(b,k)-X*(k*.18)
   if i==794:
    m.quad(p-X*.16+Y*.013,q-X*.16+Y*.013,q+X*.16+Y*.013,p+X*.16+Y*.013,'f0aa4d',Y)
   for sign in [-1,1]:
    wall(m,lambda s:road(s,k)-X*(k*.19)+X*(sign*.32),a,b,-.14,-.58,'993b2c',X*sign)
   m.quad(p-X*.33-Y*.58,q-X*.33-Y*.58,q+X*.31-Y*.58,p+X*.31-Y*.58,iron,Y*-1)
 for k in [-1,1]:
  for x in [0,3.32]:
   p=road(x,k)-X*(k*.19)
   m.quad(p-X*.32-Y*.14,p+X*.32-Y*.14,p+X*.32-Y*.58,p-X*.32-Y*.58,iron,Z*(1 if x else -1))
  # Stanchions sit on the orange curb at both bearings.
  for s in [.12,1.66,3.20]:
   p=road(s,k)-X*(k*.072)
   m.box(p+Y*.486,X*.055,Y*.505,Z*.051,iron)
   if i==794:
    m.box(p+Y*.12,X*.069,Y*.10,Z*.069,red)
    m.box(p+Y*.883,X*.069,Y*.04,Z*.069,milk)
  for a,b in zip([0,.16,.32,1.66,3,3.16],[.16,.32,1.66,3,3.16,3.32]):
   for h in [.54,.99]:
    m.bar(road(a,k)-X*(k*.072)+Y*h,road(b,k)-X*(k*.072)+Y*h,.083,.081,'f0aa4d' if h>.9 else iron)
 m.save(i)
def existing():
 for i,l in enumerate((root/'Flights.tsv').read_text().splitlines()):
  n,A,B,W=l.split('\t')
  a,b=[V(*map(float,t.split(',')))for t in (A,B)]
  length=math.dist(a[::2],b[::2])
  width=float(W);d=(b-a)*(1/length);u=Y.cross(d).unit()
  m=Body()
  shoulder=.365 if i>=5 else .24
  def curve(s):
   # Distribute the offset over the first and last metres.
   x=min(s,length-s)
   value=max(0,1-max(0,(x-shoulder)/1.84))
   delta=(x-x*x/(2*shoulder) if x<shoulder else shoulder*.5*outside(value))
   return s+(-delta if s<length*.5 else delta)
  def path(s,k):return a+d*s+Y*((curve(s)-s)*d[1])+u*(k*width*.5)
  edge=[j*shoulder/10 for j in range(10)]+[shoulder+1.84*j/16 for j in range(17)]
  ss=edge+[length-s for s in reversed(edge)]
  top(m,path,-1,1,ss,oak)
  depth=(.158 if i>=5 else .32)*math.hypot(1,d[1])
  for a0,b0 in zip(ss,ss[1:]):
   m.quad(*[path(q,k)-Y*depth for q,k in [(a0,-1),(a0,1),(b0,1),(b0,-1)]],iron,Y*-1)
   for k in [-1,1]:wall(m,lambda s:path(s,k),a0,b0,0,-depth,iron,u*k)
  for s,k in [(0,-1),(length,1)]:
   p=path(s,-1);q=path(s,1)
   m.quad(p,q,q-Y*depth,p-Y*depth,iron,d*k)
  m.save(i)
def beds():
 for num in range(796,801):
  v,t=raw(num)
  m=Body();m.t=t
  tilt=(v[0][0]-90)/(v[0][2]-45.5) if num in (796,797) else .1329
  for x,y,z,nx,ny,nz,*attr in v:
   s=x-90-tilt*(z-45.5)
   if s<1.89:
    k=max(s/1.89,0)
    weight=1-outside(k)
    slope=-6*k*(1-k)/1.89
    dx=1-tilt*(z-45.5)*slope
    dz=-tilt*weight+tilt*tilt*(z-45.5)*slope
    x-=tilt*(z-45.5)*weight
    if num in (796,797) and abs(x-90)<.00002:x=90
    if num in (799,800) and abs(x-90)<.007:x=90.002
    if num in (799,800):y-=.011*weight
    nx,ny,nz=V(nx/dx,ny,nz-nx*dz/dx).unit()
   m.v.append((x,y,z,nx,ny,nz,*attr))
  if num in (796,797):assert m.v[0][0]==m.v[3][0]==90
  m.save(num)
def added():
 for k in range(-2,3):
  lane('Beds '+str(k),[V(87,0,45.5+k*.46),V(90,0,45.5+k*.46),V(92,.04,45.24+k*.46),V(94,.08,45+k*.46)])
  lane('Crane '+str(k),[V(87+k*.58,0,z) for z in [28,41,45.5]])
  lane('Railway '+str(k),[railway(-2,k*.285)]+[railway(i*.25,k*.285)for i in range(65)]+[railway(18,k*.285)])
  lane('Steel '+str(k),[road(-1.75,k*.335)]+[road(i*.166,k*.335)for i in range(21)]+[road(5.16,k*.335)+Y*.0595])
 lane('Connection',[railway(-3),railway(0)]+[railway(i*.25)for i in range(1,65)]+[V(-20,0,68),V(-18,0,66),V(-16,0,66),V(0,5,66),V(3,5,66)])
 lane('Wharf',[V(81,.9375,45.5),V(84,0,45.5),V(86,0,45.5),V(87,0,46.5),road(0)]+[road(i*.166)for i in range(1,21)]+[road(5.16)+Y*.0595])
 (D/'Lanes.tsv').write_text('\n'.join(lanes)+'\n')
if __name__=='__main__':
 existing();beds();railway_contact();sleepers(False);sleepers(True)
 steel(794);steel(795);added()
