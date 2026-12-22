from pathlib import Path
import numpy as np,sys
o=Path('Tools/ThirdVisit/Output')
def read(file):
 b=file.read_bytes()
 n,k=np.frombuffer(b,'<i',2)
 v=np.frombuffer(b,'<f',3*n,8).reshape(-1,3)
 c=np.frombuffer(b,'B',4*n,8+n*24).reshape(-1,4)
 t=np.frombuffer(b,'<i',k,8+n*28).reshape(-1,3)
 uv=np.frombuffer(b,'<f',-1,8+n*28+k*4).reshape(-1,4)
 return v,t,c,uv

src=o/'GraftBefore'
def fetch(index):
 v,t,c,_=read(src/f'Base{index}.bin')
 return v.astype(float)-[632,104,-952],t,c

from math import sin,cos,pi
import random
TAU=2*pi
E,U,N=np.eye(3)
def P(x,y,z):return x*E+y*U+z*N
def R(a):return E*cos(a)+N*sin(a)
def unit(p):return p/max(1e-9,np.linalg.norm(p))
def color(code,g=1):
 if isinstance(code,str):code=[*bytes.fromhex(code),255]
 return (*np.clip(np.rint(np.asarray(code[:3])*g),0,255).astype(int),255)
def start(idx,keep):
 global pts,tri,col,track,base
 v,t,c=fetch(idx);t=t[keep]
 sel,inv=np.unique(t.ravel(),return_inverse=True)
 pts=list(v[sel]);col=list(c[sel]);tri=list(inv.reshape(-1,3))
 base=np.frombuffer((src/f'Base{idx}.bin').read_bytes(),'<f',3*len(v),8+12*len(v)).reshape(-1,3)[sel]
 track=[('static',0,len(tri))]
def section(key):
 a=track[-1][-1]
 if len(tri)>a:track.append((key,a,len(tri)))
def vert(v,k):
 pts.append(v);col.append(k if not isinstance(k,str) else color(k));return len(pts)-1
def quad(a,b,c,d):
 tri.extend([(a,b,c),(a,c,d)])
def sew(p,q,skip=()):
 for j in range(len(p)):
  if j not in skip:quad(p[j],q[j],q[(j+1)%len(p)],p[(j+1)%len(p)])
def disc(r,p,k,up=True):
 j=vert(p,k)
 for i,a in enumerate(r):tri.append((j,r[i-1],a) if not up else (j,a,r[i-1]))
def tube(path,radii,k,n=7,cap=False,ridges=0):
 path=np.asarray(path)
 last=None;zero=None
 for i,(p,r) in enumerate(zip(path,radii)):
  axis=unit(path[min(i+1,len(path)-1)]-path[max(i-1,0)])
  if zero is None:zero=E if abs(axis[0])<.9 else N
  side=unit(np.cross(zero,axis));zero=np.cross(axis,side)
  ring=[]
  for j in range(n):
   a=TAU*j/n+.08*i*ridges
   d=cos(a)*zero+sin(a)*side
   ring.append(vert(p+r*d*(1+ridges*.065*cos(a*5+i*.31)),color(k,1+ridges*(.241*sin(j*36.1)+.082*cos(i*1.1+j)))))
  if last is not None:sew(last,ring)
  elif cap:disc(ring,p,k,False)
  last=ring
 if cap:disc(last,p,k)
 return last
def twig(a,b,r,k,n=5):
 tube([a,b],[r,r*.84],k,n,True)
def pottery(p,s,small=False,style=0):
 # Open vessel with a recessed water collector and a drain facing the aisle
 n=([14,10,7] if small else [48,28,16])[L]
 a=(pi if s>0 else 0)-pi/n
 def radial(j):return R(a+TAU*j/n)
 body=['b95d3c','b86b48','a95638','ca754d'][style%4]
 glaze=['338b83','e3b15d','257577','257279'][style%4]
 if small:glaze='eedaaa' if style%2==0 else '3a8e88'
 if small:
  prof=[(0,.13,'734333'),(.023,.15,'8e492d'),(.05,.144,body),(.247,.202,body),(.266,.218,glaze),(.308,.22,glaze),(.325,.207,'f2cc8c'),(.324,.183,glaze),(.284,.177,'6a3828'),(.283,.15,'4b3429')]
  if L==1:prof=[prof[j] for j in (0,2,3,4,6,7,9)]
  if L==2:prof=[prof[j] for j in (0,3,6,8)]
 else:
  prof=[(0,1.54,'6a4030'),(.024,1.687,'8a4a34'),(.135,1.73,'ab5636'),(.165,1.71,glaze),(.16,1.646,'66a794'),(.083,1.609,'264d47'),(.081,1.342,'283e39'),(.126,1.334,'633421'),(.182,1.366,'904527'),(.31,1.444,body),(.39,1.512,body),(.62,1.7,body),(.653,1.711,'7a352b'),(.691,1.733,'f7be69'),(.714,1.739,glaze),(.748,1.736,'9d4828'),(.758,1.793,'733d31'),(.802,1.84,glaze),(.859,1.851,glaze),(.901,1.826,'e5aa58'),(.925,1.746,'f2cc8c'),(.902,1.675,glaze),(.867,1.646,glaze),(.782,1.624,'613726'),(.795,1.541,'4e3425')]
  if L==1:prof=[prof[j] for j in (0,2,4,6,7,8,9,11,12,14,15,17,19,20,21,23,24)]
  if L==2:prof=[prof[j] for j in (0,2,6,9,11,14,17,20,21,24)]
 prev=None
 for i,(h,r,k) in enumerate(prof):
  cur=[]
  for j in range(n):
   flute=(.024 if (not small and .33<h<.64 and L==0) else 0)*cos(j*pi)
   tone=1+.052*sin(j*33.21+style)+.055*cos(j*2.1)
   cur.append(vert(p+U*h+radial(j)*(r+flute),color(k,tone)))
  if prev is not None:
   hole=h==.31 and not small and L==0
   sew(prev,cur,[0] if hole else [])
   if hole:
    rim=[prev[0],cur[0],cur[1],prev[1]]
    inside=[vert(pts[j]+E*s*.171,'291712') for j in rim]
    for j in range(4):quad(rim[j-1],rim[j],inside[j],inside[j-1])
    quad(*inside)
  prev=cur
 if small:
  disc(cur,p+U*.308,'614532')
 else:
  inner=[]
  for j in range(n):
   inner.append(vert(p+radial(j)*.88+U*(.874+.029*sin(j*2.7+style)),color('694a32',1+.18*cos(j*1.22))))
  sew(cur,inner);disc(inner,p+U*.918,'815537')
  if not L:
   for j in range(11):
    t=j*2.397+style
    center=p+radial(t*7)*(.95+.45*((j*7)%11)/11)+U*.832
    r=.04+.042*(.5+.5*sin(j*14))
    tube([center-U*.049,center,center+U*r*.65],[r,r*1.28,.51*r],['bd8960','908271','97835a'][j%3],6,True)
 return p+U*(.29 if small else .89)
def write(idx):
 v=np.array(pts);t=np.array(tri,int);c=np.array(col,'u1')
 assert len(v)<65535,(idx,len(v),len(t))
 a,b,d=v[t].transpose(1,0,2)
 norm=np.cross(b-a,d-a)
 m=np.linalg.norm(norm,axis=1)
 norm/=np.maximum(m[:,None],1e-10)
 ns=np.zeros_like(v)
 for j in range(3):np.add.at(ns,t[:,j],norm)
 ns/=np.maximum(np.linalg.norm(ns,axis=1)[:,None],1e-10)
 ns[:len(base)]=base
 nbad=(np.linalg.norm(ns[len(base):],axis=1)<.99).sum()
 assert not nbad,(idx,nbad)
 print(idx,len(v),len(t),'degenerate',np.sum(m[track[0][2]:]<1e-8))
 with (dest/f'Fit{idx}.bin').open('wb') as f:
  for x,kind in [([len(v),t.size],'<i'),(v+[632,104,-952],'<f'),(ns,'<f'),(c,'u1'),(t,'<i')]:f.write(np.asarray(x,kind).tobytes())
 (dest/f'Parts{idx}.tsv').write_text(''.join(f'{q}\t{a}\t{b}\n' for q,a,b in track))


def leaflet(p,D,length,width,rise,sag,k):
 # Folded leaves with asymmetrical hanging tips
 side=np.cross(D,U)
 a=vert(p,color(k,.78))
 b=vert(p+D*length+U*(rise-sag)*length,color(k,1.32))
 prev=None
 for t in ([.26,.59,.83] if L==0 else [.52]):
  center=p+length*(D*t+U*(rise*t-sag*t*t+.114*sin(t*pi)))
  w=width*sin(pi*t)**.74
  left=vert(center-w*side,color(k,.84))
  right=vert(center+w*side,color(k,1.05))
  if L<2:
   mid=vert(center+U*w*.27,color(k,1.22))
   if prev:
    l,m,r=prev;quad(l,left,mid,m);quad(m,mid,right,r)
   else:tri.extend([(a,left,mid),(a,mid,right)])
   prev=(left,mid,right)
  else:tri.extend([(a,left,b),(a,b,right)])
 if prev:
  l,m,r=prev;tri.extend([(l,b,m),(m,b,r)])
def fruit(p,t,scale):
 D=R(t)
 # Pendant pear, with the same proportions and colour as the drying rack
 h=p+scale*(D*.05-U*.131)
 twig(p,h-U*.021,.006*scale,'66562d',4)
 if not L:leaflet(h+U*.012,D,.09*scale,.029*scale,.5,.58,'60a74b')
 n=[7,5,4][L]
 last=None
 for y,r,k in ([(-.143,.008,'af3822'),(-.124,.044,'ee5822'),(-.083,.059,'fb743b'),(-.051,.043,'ff9f40'),(-.005,.018,'ffba48')] if L==0 else [(-.143,.008,'ba3920'),(-.092,.062,'fb743b'),(-.005,.016,'ffba48')]):
  ring=[vert(h+scale*(R(TAU*j/n)*r+U*y),k) for j in range(n)]
  if last:sew(last,ring)
  else:disc(ring,h-U*(.15*scale),k,False)
  last=ring
 disc(last,h,'7d572b')
def seedling(p,s,k,i,d,style):
 top=pottery(p,s,True,style)
 state=(i+k+d*s)%3
 if state!=0:
  end=top+U*(.28+i*.064)+N*(.031*d)+E*(.03*s)
  tube([top-U*.018,end],[.022,.012],'7b5834',5,True)
  for j in range(4 if not L else 3):
   a=1.43*j+style
   leaflet(top+(end-top)*(.51+.16*j),R(a),.197+.009*i,.072,.64+j*.143,.69,['387559','488a50','89bb4f','bfd85a'][j])
 elif L==0:
  for j in range(3):
   pt=top+R(j*2.094)*.073
   tube([pt-U*.015,pt+U*.019],[.022,.013],'cc7a3e',5,True)
 if L==2:return
 # Stakes face the aisle, with sprout or dormancy marks
 x=E*s
 a=top+x*.122-U*.016
 b=a+U*.255+x*.12
 twig(a,b-U*.019-x*.009,.009,'c68641',5)
 z=N*.073;u=U*.052
 center=b-U*.032-x*.011
 def paper(q,z,u,col):
  quad(*(vert(q+v,col) for v in (-z-u,z-u,z+u,-z+u)))
 paper(center,z,u,'26575d' if state else 'e5c478')
 if L==0:
  # Flat enamel tag riveted to a shallow socket on the rear.
  tube([center-x*.031,center+x*.001],[.014,.014],'ab6735',6,True)
  ink='e5d99b' if state else '703823'
  q=center+x*.009
  if state:
   paper(q-U*.016,N*.004,U*.019,ink)
   for j in (1,-1):
    tri.append(tuple(vert(q+v,ink) for v in [N*.005*j,N*.029*j+U*.032,N*.01*j+U*.026]))
  else:paper(q,(N+U)*.012,(N-U)*.012,ink)
def tree(p,seed,size,hung=False):
 rng=random.Random(16381+seed)
 turn=seed*1.888
 def C(h):
  return p+size*(U*h+R(turn)*(.15*sin(h*2.04)+.02*h)+R(turn+1.57)*(.078*sin(3*h)+.062*h))
 bark=['8a4a32','75442e','905435','834329'][seed%4]
 def thickness(h):return size*(.227-.032*h+.146*max(0,1-h/.51))
 heights=([-.135,0,.14,.28,.54,.86,1.19,1.53,1.84,2.21,2.72,3.19,3.61,4.02,4.51,4.97] if L==0 else [-.135,.17,.61,1.19,1.84,2.72,3.61,4.51,4.97])
 tube([C(h) for h in heights],[thickness(h) for h in heights],bark,[15,9,6][L],True,1)
 section(f'Trunk{seed}')
 if L!=2:
  for j in range(7 if L==0 else 5):
   t=turn+j*TAU/(7 if L==0 else 5)
   length=(.98 if hung else 1.45)*rng.uniform(.73,1)
   path=[C(.34),p+R(t)*.196*size+U*.266*size,p+R(t+.07)*.29*size+U*.151*size,p+R(t+.17)*(.52*length)+U*.078,p+R(t+.09)*(.74*length)+U*.021,p+R(t)*length-U*.132]
   tube(path,[size*.084,size*.096,size*.106,.087,.069,.013],bark,7 if not L else 4,False,1)
   if not L:
    tube([path[3],path[3]+R(t+1.1)*.176-U*.026,path[3]+R(t+1.27)*.42-U*.204],[.053,.031,.008],'815038',5)
  section(f'Roots{seed}')
 if not hung and L!=2:
  # Scion angled back into the trunk. Braided wraps bind both at the union.
  a=C(.57)
  side=R(turn+.83)
  end=a+side*(.38*size)+U*.558*size
  twig(a,end,.061*size,bark,7)
  for j in range(4):
   leaflet(end-U*(.075*j),R(turn+j*1.26),.246+.027*j,.101,.94,.69,['90b74a','337552'][j%2])
  a0=C(.54);a1=C(.86)
  axis=unit(a1-a0)
  across=unit(np.cross(axis,side));along=np.cross(across,axis)
  for i in range(4 if not L else 2):
   path=[]
   for j in range(19):
    t=j/18
    h=.57+(i+t)*(.046 if not L else .073)
    path.append(C(h)+(along*cos(TAU*t)+across*sin(TAU*t))*(thickness(h)*1.019+.006))
   tube(path,[.024*size]*len(path),['dca257','c1793f','e7b05f','428578'][i],5 if not L else 3)
  section(f'Graft{seed}')
 # Keep branch and tip coordinates independent of the number of leaf faces
 for j in range(16):
  rng=random.Random(seed*419+j*449)
  h=1.87+j*.197+rng.uniform(-.035,.035)
  t=turn+j*2.398+rng.uniform(-.18,.18)
  D=R(t);side=R(t+1.57)
  span=size*(1.84-.27*(h-1.87))*rng.uniform(.78,1.09)
  base=C(h)
  bend=base+.44*span*D+size*(U*.316+side*.12)
  fork=base+.78*span*D+size*(U*.593-side*.08)
  end=base+span*D+size*U*(.79+.19*sin(j*2.12+seed))
  if hung:
   def train(q):
    q=q.copy();q[0]=p[0]+.672*np.tanh((q[0]-p[0])/.97)
    return q
   bend,fork,end=map(train,(bend,fork,end))
  tube([base,bend,fork,end],[r*size for r in (.086,.068,.041,.013)],bark,[7,5,4][L],False,.55)
  for b in range(3):
   t1=t+(b-1)*.965
   node=end if b==1 else fork
   tip=node+size*(R(t1)*(.23+.114*b)+U*(.13+.036*b))
   if hung:tip=train(tip)
   if L!=2:twig(node,tip,.024*size,'805631',4)
   else:tip=node
   for m in range(3 if L==0 else 2):
    k=['287665','519c69','4cb185','91be54','bad766'][max(0,min(4,int(j/5)+m-1))]
    head=t1+(.77*(m-1) if not L else (m-.5)*1.14)
    first=len(pts)
    leaflet(tip,R(head),size*(.66+.32*abs(sin(m*3.7+j+b))),size*(.161 if not L else .226),.32+.11*m+.15*cos(j),.57+.24*sin(m+j+b),k)
    if hung:
     for q in pts[first:]:
      x=q[0]-p[0]
      if abs(x)>.67:q[0]=p[0]+np.sign(x)*(.67+.34*np.tanh((abs(x)-.67)/.45))
  if (j+seed)%3==0:
   for f in range(3 if L==0 else (2 if L==1 else 0)):
    fruit([end,fork,(end+fork)*.5][f],t+f,1+.14*cos(j+f))
 section(f'Canopy{seed}')

def harvest(p,packed=False):
 # Split-cane picking trug. A pair of hoops and a bowed handle attach to its lip.
 n=[24,14][L];last=None
 for h,ra,rb,k in [(0,.32,.154,'77492c'),(.023,.342,.165,'e2a458'),(.069,.378,.19,'a6643c'),(.084,.388,.197,'f4bc67'),(.125,.409,.208,'955933'),(.146,.418,.219,'eeba71'),(.158,.404,.211,'c6864f'),(.146,.381,.194,'815132'),(.031,.318,.14,'693922')]:
  ring=[vert(p+P(ra*cos(j*TAU/n),h,rb*sin(j*TAU/n)),color(k,1+.125*(-1)**j)) for j in range(n)]
  if last:sew(last,ring)
  last=ring
 disc(last,p+U*.034,'884f31')
 for s in [-1,1]:
  for j in range(3):
   q=p+P((j-1)*.191,.034,.073*s)
   tube([q,q+.024*U,q+.071*U,q+.119*U,q+.139*U],[.018,.051,.061,.034,.015],'fc7a37',7,True)
   twig(q+.137*U,q+.166*U,.005,'4c562b',4)
   if j!=1 and not L:leaflet(q+U*.153,R(j+s*.54),.076,.023,.49,.69,'679344')
 if not packed:
  arch=[p+U*(.131+.294*sin(i*pi/14))+N*.209*cos(i*pi/14) for i in range(15)]
  tube(arch,[.016]*15,'b67343',6)
  tube(arch[5:10],[.022]*5,'267465',6,True)
  for s in [-1,1]:twig(p+N*s*.19+U*.113,p+N*s*.22+U*.113,.018,'624330',6)
 else:
  # Reusable crock padded for the trip from the drying table to the loft
  q=p+E*.72
  hs=[0,.05,.278,.318,.349,.372,.389,.418,.434]
  rs=[.122,.169,.165,.136,.122,.133,.122,.132,.119]
  tube([q+h*U for h in hs],rs,'b44932',15,True)
  for h,r,k in [(.312,.152,'efb151'),(.388,.134,'e6e1b6'),(.425,.132,'784636')]:tube([q+h*U,q+(h+.015)*U],[r,r-.002],k,15,True)
  tube([q+.431*U,q+.461*U,q+.471*U],[.12,.049,.032],'dd8547',12,True)


pilot=sys.argv[1]=='pilot'
dest=o/('GraftPilot' if pilot else 'GraftTrial')
dest.mkdir(exist_ok=True)
sites=[(-1,-1),(-1,1),(1,-1),(1,1)]
for L in range(1 if pilot else 3):
 idx=3*L
 v,t,c=fetch(3 if L==2 else idx)
 pos=v[t].mean(1)
 pot=np.zeros(len(t),bool)
 for i,(s,k) in enumerate(sites):
  if pilot and i!=3:continue
  p=P(15.56*s,0,3.71*k)
  mask=(np.linalg.norm((pos-p)[:,[0,2]],axis=1)<1.94)&(pos[:,1]>.001)&(pos[:,1]<1.06)
  # Include flat undersides at the surface. Protect the large upward triangles of the deck itself.
  mask|=(np.linalg.norm((v[t]-p)[:,:,[0,2]],axis=2).max(1)<1.94)&(abs(v[t][:,:,1]).max(1)<.001)
  pot|=mask
  print('pot',L,i,sum(mask),np.unique(c[t[mask,0],0]))
 start(3 if L==2 else idx,~pot)
 for i,(s,k) in enumerate(sites):
  if pilot and i!=3:continue
  pottery(P(15.56*s,0,3.71*k),s,False,i)
  section(f'Pot{i}')
 write(idx)
 idx+=1
 v,t,c=fetch(idx)
 start(idx,np.arange(len(t))<13626 if pilot else np.zeros(len(t),bool))
 for i,(s,k) in enumerate(sites):
  if pilot and i!=3:continue
  tree(P(s*15.56,.89,k*3.71),i,1.11+.21*s+.31*k)
  bed=P(s*8.41,0,k*4.84)
  def box(o,w,h,d,k):
   for a,b,axis in [(E*w,U*h,N*d),(U*h,N*d,E*w),(N*d,E*w,U*h)]:
    for t in [1,-1]:
     quad(*(vert(o+(t*axis+off)*.5,k) for off in (-t*a-b,t*a-b,t*a+b,-t*a+b)))
  for side in (-1,1):
   for end in (-1,1):box(bed+P(side*.645,.365,end*2.265),.117,.73,.12,'644238')
  box(bed+U*.652,1.39,.146,4.63,'946d50')
  box(bed+U*.763,1.51,.084,4.75,'ac764b')
  section(f'Worktable{i}')
  for j in range(5):
   for d in (-1,1):
    p=bed+P(.28*d,.805,(j-2)*.705)
    seedling(p,s,k,j,d,2*i+j+d)
    section(f'Nursery{i}.{j}.{d}')
  if not pilot and L<2 and i==0:
   harvest(bed+P(0,.805,-2.043))
   section('Picking')
   harvest(P(-5.349,0,-14.61),True)
   section('Packing')
 write(idx)


 if pilot:continue
 idx+=1
 v,t,c=fetch(idx)
 start(idx,np.zeros(len(t),bool))
 for i in range(6):
  side=(-1 if i%2==0 else 1)
  p=P(side*(4.44+.6*sin(i)),[1.3,5.1,3.72,-3.5,-1.5,2.47][i],6*(i//2-1))
  # A slatted root cage suspended in four legs from two yokes
  def point(j,h):return p+R(j*pi/6+pi/4)*(.56+.91*h)+U*(1.61*h-1.4)
  for j in range(12):
   twig(point(j,0),point(j,1),.083,'a76136',5 if not L else 4)
   for h in ([.02,.26,.5,.74,1] if not L else [.02,.5,1]):
    r=.089 if h==1 else .05
    tube([point(j,h),point(j+1,h)],[r,r],('347770' if h==1 else 'b38656'),5 if not L else 4,False)
   if j%3==0:
    a=point(j,1)
    b=P(p[0]+(1.63 if a[0]>p[0] else -1.63),15.08,p[2])
    twig(a,b,.046,'d29847',6 if not L else 4)
    if L!=2:
     tube([a-U*.1,a,a+unit(b-a)*.237],[.11,.127,.066],'bf7a44',7,True)
     if j in (0,3):
      tube([b-U*.266,b+U*.19],[.146,.178],'784735',8,True)
      tube([b-U*.267,b-U*.203],[.154,.146],'e3ab52',8,True)
  section(f'Cage{i}')
  tube([p-U*1.32,p-U*.71,p-U*.157,p+U*.02],[.57,.955,1.21,1.287],'704831',12,True,1)
  for j in range(12 if L!=2 else 7):
   a=j*2.399+i
   # Short, newly trimmed root tassels above the water-sampling landing
   depth=min(3+4*abs(sin(j*83+i)),p[1]+5.86 if i==3 else 8.1)
   path=[p+R(a+.22*sin(j+k))*([.37,.527,.43,.369,.25,.21,.24][k]+.18*cos(i+k+j))-U*(1.09+(depth-1.09)*k/6) for k in range(7)]
   if not L:
    for h in (2,4):
     u=path[h]
     tube([u,u+.15*R(a+h)-.133*U,u+.21*R(a+1)-.266*U,u+.24*R(a+2)-.426*U],[.035,.029,.017,.006],'56877a',4)
   tube(path,[.105,.091,.074,.067,.054,.043,.015],'37615b' if j%3 else '875134',5 if not L else 3)
  section(f'Tassels{i}')
  tree(p+U*.033,i+4,.71+.051*i,True)
 write(idx)


if not pilot:
 # Distant groups have a different pivot. Convert world vertices in the editor before saving.
 for out in (9,10):
  start(6,np.zeros(len(fetch(6)[1]),bool))
  def adopt(index,keys):
   v,t,c,_=read(dest/f'Fit{index}.bin')
   for line in (dest/f'Parts{index}.tsv').read_text().splitlines():
    name,a,b=line.split('\t')
    if not name.startswith(keys):continue
    sel,inv=np.unique(t[int(a):int(b)].ravel(),return_inverse=True)
    tri.extend(inv.reshape(-1,3)+len(pts));pts.extend(v[sel]-[632,104,-952]);col.extend(c[sel])
    section(name)
  if out==9:
   adopt(6,('static','Pot'))
  else:
   adopt(7,('Worktable','Trunk'))
   for i,(s,k) in enumerate(sites):
    for j in range(5):
     for side in [-1,1]:
      p=P(8.41*s+.28*side,.805,4.84*k+(j-2)*.705)
      tube([p,p+U*.308],[.14,.213],'c9824c',4,True)
      if (j+k+side*s)%3!=0:
       tube([p+U*.306,p+U*(.49+.044*j),p+U*(.55+.07*j)],[.02,.144,.024],'639564',4)
      section(f'Nursery{i}.{j}.{side}')
   adopt(8,('Trunk',))
   for i in range(6):
    p=P((-1 if i%2==0 else 1)*(4.44+.6*sin(i)),[1.3,5.1,3.72,-3.5,-1.5,2.47][i],6*(i//2-1))
    tube([p-U*1.37,p+U*.185],[.56,1.45],'946437',9,True)
    for s in [-1,1]:
     for k in [-1,1]:
      tube([p+P(s*1.035,.161,k*1.035),P(p[0]+s*1.63,15.08,p[2])],[.056,.051],'d39a45',3)
    section(f'Cage{i}')
    for j in (0,4,8):
     tube([p-U*1.28+R(j*2.399+i)*.31,p-U*min(3+4*abs(sin(j*83+i)),p[1]+5.86 if i==3 else 8.1)],[.16,.034],'38645f',4)
    section(f'Tassels{i}')
   for i in range(10):
    index=7 if i<4 else 8
    v,t,c,_=read(dest/f'Fit{index}.bin')
    line=next(r for r in (dest/f'Parts{index}.tsv').read_text().splitlines() if r.startswith(f'Canopy{i}\t'))
    name,a,b=line.split('\t')
    top=t[int(a):int(b)]
    # Keep each actual fork and both leaf fans on each side of the crown
    for j in range(16):
     seg=top.reshape(16,-1,3)[j]
     assert len(seg)==36
     sel,inv=np.unique(seg.ravel(),return_inverse=True)
     tri.extend(inv.reshape(-1,3)+len(pts));pts.extend(v[sel]-[632,104,-952]);col.extend(c[sel])
    section(name)
  write(out)

