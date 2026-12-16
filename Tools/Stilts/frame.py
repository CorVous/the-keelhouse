from hull import *
rng=random.Random(9425)
paint='39706d'; patina='54a08c';foot='375262';band='d48744';tile='d3c5a6';seal='304651'
def chunk(key):
 global art,low
 art,low=chunks.setdefault(key,(Mesh(),Mesh()))
def pipe(p,q,r,c,s=None,end=None,n=8):
 rod(art,p,q,r,c,n,s,end)
 rod(low,p,q,r,c,min(n,7),s,end)
def ring(p,r,h,c):
 rod(art,p-Y*h,p+Y*h,r,c,12)
def group(p,region):
 chunk(region+str(int(p[0]//64))+'_'+str(int(-p[2]//70)))
def footpoint(tag,p,r):
 y=min(bed(p+horizontal(j*tau/16)*r)for j in range(16))-1.6
 q=above(p,y)
 feet.append((tag,*q,r))
 return q
def leg(tag,p,r,c):
 b=footpoint(tag,p,r*1.82)
 pipe(b,p+Y*.1,r*1.35,foot,r,c,10)
 pipe(b,b+Y*4,r*1.82,'333e45',r*1.31,'475b5a')
 for h in (-23,-42,-61,-80):
  if h<p[1]-.7:
   ring(above(p,h),r*(1.23+(p[1]-h)*.004),.2,paint)
def boss(p,r):
 ring(p+Y*.13,r*1.28,.199,paint)
 ring(p+Y*.28,r*1.32,.032,band)
 ring(p-Y*.11,r*1.27,.062,seal)
def fan(i,A):
 p=sum((a for a,r in A),V(0,0,0))*(1/len(A))
 group(p,'w' if i<53 else 's')
 span=max(dist(p,a) for a,r in A)
 r=max(r for a,r in A)
 main=.29+1.08*r+.11*span+.10*math.sqrt(len(A))
 top=above(p,min(a[1] for a,r in A)-max(2.05,span*.88+1.1))
 color=paint if i<53 else '8f816d'
 leg(i,top,main,color)
 pipe(top-Y*(main*.8),top+Y*.48,main*1.108,'366061',main*1.21,paint,12)
 ring(top+Y*.23,main*1.255,.084,band)
 ring(top-Y*.41,main*1.22,.057,'92b495')
 if (i==53 or i==36 or i==26) and r>.32:
  # Fluted jackets on the heaviest pier heads. The tide leaves vertical
  # colonies of mussels down the upstream side.
  for k in range(8):
   d=horizontal(k*pi/4)
   knee=top-Y*(main*.8)+d*(main*1.05)
   rod(art,knee,top-Y*(main*3.7)+d*(main*.94),.088*main,'437471',6,.053*main)
   rod(art,top+d*main*1.18+Y*.013,top+d*main*1.28+Y*.013,.058*main,'a78455',6)
  if int(abs(p[2]))%3!=1:
   for j in range(36):
    angle=1.3+.51*sin(j*.145)+rng.uniform(-.32,.32)
    d=horizontal(angle);along=horizontal(angle+pi/2)
    base=top+d*(main*(1.01+.017*j/35))-Y*(main*.91+.088*j)
    size=rng.uniform(.08,.19)
    u=base+d*(size*.73)+along*(size*.45)
    v=u+Y*size+d*size*.41
    rod(art,base,u,.044,'2a393d',6,size*.66,'365964')
    rod(art,u,v,size*.67,'365963',6,size*.21,'d7a373')
 for a,r in A:
  contacts.append((i,*a,r))
  pipe(a+Y*.17,a-Y*.45,r*1.12,seal,r*1.18,color)
  boss(a,r)
  pipe(a-Y*.32,top,r*1.12,color,r*1.45,'345056')
  if dist(a,p)>1.6:
   pipe(a-Y*.41,top-Y*(main*2.7),r*.36,band,r*.47,paint,6)
 return top
def truss(a,b,r):
 if dist(a,b)<2:return
 p=above(a,min(a[1],b[1])-1.5);q=above(b,p[1])
 pipe(p,q,r,paint)
 pipe(p-Y*1.5,q-Y*1.5,r*.77,seal)
 n=max(2,round(dist(a,b)/1.52))
 for j in range(n):
  rod(art,mix(p,q,j/n)-Y*(1.5*(j%2)),mix(p,q,(j+1)/n)-Y*(1.5*((j+1)%2)),r*.48,band,6)
def plank(i,A):
 last=None
 for j in range(0,len(A),2):
  t=fan(i,A[j:j+2])
  if last and dist(last,t)<20:truss(last,t,.146)
  last=t
def wood():
 A=rows(0)
 for i in range(0,36,4):fan(0,A[i:i+4])
 for i in [2,4,7,10,11,14,17,20,23,26,28,31]:
  A=rows(i)
  prev=None
  while A:
   g=[A.pop(0)]
   if A and dist(g[0][0],A[0][0])<8.6:g.append(A.pop(0))
   t=fan(i,g)
   if prev and dist(prev,t)<18:truss(prev,t,.124)
   prev=t
 for i in [36,40]:
  A=rows(i)
  for p,r in A:fan(i,[(p,r)])
  for j in range(2,len(A)):
   p=A[j][0];q=A[j-2][0]
   if i==36:
    group(p,'w');truss(p-Y*3,q-Y*3,.31)
def wash():
 A=rows(53)
 for x in [1052.46,1058.54,1065.90,1071.56]:
  a=[(p,r)for p,r in A if abs(p[0]-x)<.01]
  # Each three-pile cap leaves a continuous lane down the salting hall.
  last=None
  m=3 if len(a)==25 else 2
  for j in range(0,len(a),m):
   t=fan(53,a[j:j+m])
   if last:truss(last,t,.148)
   last=t
 fan(53,A[-4:])
 for i in [58,59,61,62]:plank(i,rows(i))
 for i in [63,66,68,71,74,77]:
  for p,r in rows(i):fan(i,[(p,r)])
 A=rows(82)
 fan(82,A[8:])
 for j in [0,4]:fan(82,A[j:j+4])
 for g in range(4):
  a=rows(56)[5*g:5*g+5];fan(56,a[:3]);fan(56,a[3:])
 # Crossbeams carry the two edges of the slab between the ramps.
 for j in range(9):
  z=-1464+8*j
  a=V(1036.55,-2.02,z);b=V(1052,-2.02,z)
  group(a,'s');pipe(a-Y*.22,b-Y*.22,.31,'756a50')
  fan(55,[(a-Y*.33,.28),(b-Y*.33,.28)])
def tide():
 for i,g in enumerate(clusters(data[39],lambda p:p[1]<-3.28)):
  p=V(*next(p for p in g if p[0]%1==0 and p[2]%1==0))
  group(p,'w')
  rim=sorted([V(*q) for q in g if dist(p,q)>.1],key=lambda q:math.atan2(q[2]-p[2],q[0]-p[0]))
  assert len(rim)==26
  contacts.append((39,*p,1.0))
  # The iron basket flares around the bottom of each individual silt bed.
  neck=p-Y*4.5
  leg(39,neck,1.4,'495951')
  for m in [art,low]:
   prev=None
   for h,scale,c in [(.16,1.0,'73614a'),(-.27,1.005,'945440'),(-.42,.99,'c59355'),(-.85,.93,'605647'),(-1.64,.69,'4f5242'),(-2.7,.35,'434f4a'),(-4,.12,seal)]:
    loop=m.loop([p+(a-p)*scale+Y*h for a in rim],c)
    if prev:m.strip(prev,loop)
    prev=loop
   m.cap(loop)
  for k,q in enumerate(rim):
   if k%2==0:continue
   pipe(q-Y*.16,neck,.126,'ae7147',.3,paint,6)
   for u in range(2):
    # Fine roots escape between staves, clutch a nearby brace and hang free.
    pos=q+Y*.12+(p-q)*.11
    length=rng.uniform(1.7,6.8);turn=horizontal(k+u)*rng.uniform(.2,.68)
    prev=None
    for j in range(11):
     f=j/10
     end=pos-Y*(length*f)+turn*(sin(f*4+u)-sin(u))+(p-q)*(.06*f)
     loop=art.loop([end+horizontal(t*tau/6)*(.143-.134*f)for t in range(6)],['654730','8e6843','9b5837','6c4038','433f34'][min(4,j//2)])
     if prev:art.strip(prev,loop)
     if j in (4,6):
      rod(art,end,end-Y*(.21*length)+turn*(1.15-f),.048,'875c47',5,.009)
     prev=loop
    art.cap(loop)
 # Gauge spindle is set into the north basket.
 p,r=rows(52)[0];group(p,'w')
 contacts.append((52,*p,r));pipe(p+Y*.12,V(756,-6,-530),.21,band,.29,paint)
