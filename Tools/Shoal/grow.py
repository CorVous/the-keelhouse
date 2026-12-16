from shore import *
from functools import lru_cache
# Interpolate the actual triangulated seabed. A small grid avoids a full
# search at each toe. Only the part beneath the Keelhouse is indexed.
grid=collections.defaultdict(list)
def terrain():
 b=(D/'Shelf.raw').read_bytes()
 n,nt=struct.unpack_from('<ii',b)
 v=list(struct.iter_unpack('<3f',b[8:8+12*n]))
 for face in struct.iter_unpack('<3i',b[8+12*n:]):
  (x,y,z),(a,h,c),(d,g,f)=[v[i]for i in face]
  det=(a-x)*(f-z)-(d-x)*(c-z)
  if abs(det)<.000001:continue
  for l in range(max(-35,int(min(x,a,d)//32)),min(60,int(max(x,a,d)//32))+1):
   for k in range(max(-120,int(min(z,c,f)//32)),min(113,int(max(z,c,f)//32))+1):
    grid[l,k].append((x,y,z,a-x,h-y,c-z,d-x,g-y,f-z,det))
def depth(pt):
 x,_,z=pt
 best=-999.
 for a,h,b,dx,dy,dz,ex,ey,ez,det in grid[int(x//32),int(z//32)]:
  u=((x-a)*ez-(z-b)*ex)/det
  v=((z-b)*dx-(x-a)*dz)/det
  if min(u,v,1-u-v)>=-1e-6:best=max(best,h+u*dy+v*ey)
 assert best>-98,pt
 return best
def color(lum,pane,id,glow=0):return bytes(round(max(0,min(255,a)))for a in (lum,pane,id,255-glow))
class Skin:
 def __init__(self):self.v=[];self.t=[]
 def add(self,p,c,g,n=(0,0,0)):
  self.v.append((*p,*n,c,g,3.4))
  return len(self.v)-1
 def span(self,s,t):connect(self.t,s,t)
 def cap(self,r):
  for j in range(1,len(r)-1):self.t.append((r[0],r[j],r[j+1]))
 def finish(self,k):write(k,self.v,self.t)
def bud(m,origin,fwd,h,r,shade,tag,side):
 # Folded capsules, opening at a slit. Goblets on the pipes project into
 # the current, while the fan larvae on the split lips hang underneath.
 u=fwd.cross(Y if abs(fwd[1])<.96 else X).unit();w=fwd.cross(u)
 typ=tag%4
 shape=[[(0,.4,112,0),(.36,.84,146,35),(.88,1.06,175,112),(1,.8,186,183),(.65,.38,127,25)],
 [(0,.41,135,0),(.69,.68,167,24),(.95,1,182,143),(1,.76,214,212),(.68,.32,122,63)],
 [(0,.46,93,0),(.44,1,144,16),(.85,.83,186,116),(1,.39,202,223),(1.04,.06,224,235)],
 [(0,.46,88,0),(.41,1,152,26),(.92,.74,183,111),(1,.4,205,205),(.92,.12,211,197)]][typ]
 prior=None
 for a,b,c,d in shape:
  row=[]
  for j in range(7):
   t=j*tau/7
   q=origin+fwd*(a*h)+u*(r*b*cos(t))+w*(r*b*sin(t)*side)
   row.append(m.add(q,color(c,shade,24+31*typ,d),a+.2*cos(t)))
  if prior is not None:m.span(prior,row)
  prior=row
 m.cap(prior)
def comb(m,first,lower,baseAngle,kind,seed,arm,tag,R):
 # Each frill springs from a root meridian. Offset successive plates
 # along that line, revealing the contrast between old and new tissue.
 n=len(first)
 count=[3,5,3,4][kind]
 step=[.53,.34,.41,.28][kind]
 mid=round((-baseAngle/tau)*n)
 a=[V(*m0[:3])for m0 in first]
 b=[V(*m0[:3])for m0 in lower]
 c=mean(a)
 for j in range(count):
  idx=mid+round(sin(seed+j*.55))
  frac=j*step/max(1,count-1)
  curve=[lerp(q,w,frac)for q,w in zip(a,b)]
  core=mean(curve)
  prior=None
  for band in range(4):
   indices=[]
   stretch=[-.095,.56,1,.947][band]
   for k in range(-2,3):
    d=curve[(idx+k)%n]
    line=flat(d-core).unit()
    spread=max(.15,1-.19*k*k)
    length=min(2.42,R*[.174,.12,.19,.22][kind])*(.82+.21*cos(j+seed))
    wing=(line+Y*[.19,.58,.33,-.27][kind])*spread*length
    offset=Y*((.095*(k+1)*sin(seed+j))+.16*cos(k*3+seed)*spread)*length
    p=d+wing*stretch+offset*max(0,stretch)-Y*length*[.13,.055,0,.12][band]
    indices.append(m.add(p,color([127,170,234,162][band],37,tag,[0,29,103,12][band]),-3.6-j*.2-band*.19+.1*k))
   if prior:
    for q in range(4):
     m.t.extend([(prior[q],prior[q+1],indices[q]),(indices[q],prior[q+1],indices[q+1])])
   prior=indices
groups={}
positions=[];feet=[];tops=[];colonies=[]
def grow(i,lip):
 r=trees[i];kind=['Spray','Pipes','Catchments','Split'].index(r[1].split()[0])
 pts=[V(*map(float,q[3:6]))for q in lip];p=mean(pts)
 R=sum(math.dist(q,p)for q in pts)/36
 id=int(lip[0][-1])
 key='s%02d%02d'%(int((p[0]+900)//195),int((p[2]+3620)//180))
 m,detail=groups.setdefault(key,(Skin(),Skin()))
 seed=i*3.5321+kind*.81
 bottom=depth(p)
 assert abs(float(r[7])-bottom)<.015
 # Allow room between neighbouring trunks, with a smaller root
 # radius in the densely planted join between Lockwater and White Forest.
 near=min(math.hypot(float(other[4])-p[0],float(other[6])-p[2])for other in trees if int(other[0])!=i)
 spread=max(.65,min(1.,near/(R*2.95)))
 if r[2]=='Join -1':spread*=.89
 arms=[3,4,3,2][kind]
 if kind==2 and R>10:arms=4
 if i in (138,142):arms=3
 if kind==0 and R>10 and i%3==0:arms=4
 arc=36//arms
 start=(7*i+3*kind)%36
 top=[]
 for j,q in enumerate(lip):
  top.append(m.add(pts[j],bytes([int(a)for a in q[11:14]]+[255]),float(q[9]),tuple(map(float,q[6:9]))))
  tops.append((i,j,*pts[j]))
 # All radial division lines are shared, including the keel of the arch.
 heart=m.add(p-Y*(.09*R),color(116,63,id),-3.54)
 inner=[]
 for arm in range(arms):
  a=pts[(start+arm*arc)%36]
  inner.append(m.add(lerp(a,p,.48)-Y*(.042*R),color(110,43,id),-3.35))
 positions.append((i,*p,R,arms,bottom,key))
 for arm in range(arms):
  j=start+arm*arc
  phase=seed+arm*(tau/arms)
  ray=flat(pts[(j+arc//2)%36]-p).unit()
  across=ray.cross(Y)
  rim=[top[k%36] for k in range(j,j+arc+1)]+[inner[(arm+1)%arms],heart,inner[arm]]
  # trunk diameter, not altitude, controls the baseline of the vault
  h=min(6.6,max(2.45,R*.63))
  if i in (138,142):h=1.65
  outward=[1.23,1.,.89,1.04][kind]*spread
  lean=[.39,.08,.18,.33][kind]*sin(phase*3.1+.31)
  pad=R*[.31,.245,.315,.36][kind]
  target=p+(ray*(outward+.12*sin(phase))+across*lean)*R
  limit=min(depth(target+axis(tau*k/14)*(pad*1.25))for k in range(14))
  length=max(1.3,p[1]-min(bottom,limit,depth(target))+1.5)
  # In shallow water each rib is allowed to descend into the local ledge.
  # The large central columns have different cross sections in each reach.
  rows=[
  [(0, .52,.27,.39,.54),(.52,.82,.52,.25,.34),(1,1,.71,.21,.225),(2,1.17,1.08,.16,.173)],
  [(0, .52,.28,.35,.44),(.52,.74,.55,.31,.284),(1,.94,.82,.2,.2),(2,.97,.79,.155,.155)],
  [(0,.51,.16,.39,.47),(.52,.82,.38,.32,.295),(1,.93,.62,.28,.245),(2,1.06,1,.21,.177)],
  [(0,.51,.19,.37,.67),(.52,.87,.62,.25,.59),(1,1,.87,.18,.47),(2,.86,1.14,.14,.31)]][kind]
  n=[9,8,10,12][kind]
  last=rim
  baseAngle=-.5*arc/(arc+4)*tau
  lipband=None
  for a,(d,span,tilt,width,wide) in enumerate(rows):
   drop=[min(.21*h,.105*length),min(.6*h,.23*length),min(h,.42*length),min(2*h,.55*length)][a]
   local=p+(ray*(span*outward)+across*(lean*tilt))*R-Y*drop
   row=[]
   for b in range(n):
    t=tau*b/n+baseAngle
    f=1+.182*cos(3*t+phase+.54*a)+.088*sin(4*t)
    point=local+(ray*(width*cos(t))+across*(wide*sin(t)))*(R*f)
    if a==0:
     old=V(*m.v[rim[int(b*len(rim)/n)]][:3])
     point=above(lerp(old,point,.46),local[1])
    lit=[149,186,162,137][a]+24*sin(3*t+phase)
    row.append(m.add(point,color(lit,45+29*cos(2*t+phase),id),-3.36-drop*.43+.11*f))
   m.span(last,row);last=row
   if a==2:lipband=row
  if length>h*2.45 and (i*4+arm)%5!=2:
   comb(detail,[m.v[q]for q in lipband],[m.v[q]for q in last],baseAngle,kind,phase,arm,id,R)
  # Vertical load is carried by a long tapered column and a splayed foot.
  # No open base floats in water even where the seabed falls away.
  endrings=[]
  for f in [.78,1]:
   mid=lerp(p,target,f)+across*(sin(phase)*R*.17 if f<1 else 0)
   mid=above(mid,p[1]-length*f)
   sz=pad*(.55 if f<1 else 1)
   points=[mid+axis(tau*b/n+baseAngle+math.atan2(ray[2],ray[0]))*sz for b in range(n)]
   if f==1:
    # Sample the complete polygon boundary, not only its centre.
    y=min(mid[1],min(depth(lerp(u,v,c/4))for u,v in zip(points,points[1:]+points[:1])for c in range(4))-1.08)
    points=[above(q,y)for q in points]
    feet.append((i,arm,mid[0],y,mid[2],sz))
   row=[m.add(q,color(122 if f<1 else 92,18,id),-3.36-(p[1]-q[1])*.43)for q in points]
   m.span(last,row);last=row
  m.cap(last)
  if ((i*3+arm*5)%7<3 or (arm==0 and i%9==0)) and length>h*2.4:
   # Attach to the actual visible face. The open centre stays free.
   count=[3,4,5,4][kind]
   for l in range(count):
    b=(round(n*arc/(arc+4)*.5)+l-count//2)%n
    q=V(*m.v[lipband[b]][:3])
    scale=min(1.55,R/6)
    direction=(ray*(.89+.23*cos(l))+across*((l-count*.5)*.53)-Y*[.45,.08,1.32,.73][kind]).unit()
    size=(.61+.19*sin(phase+l*3.7)+.23*(l%2))*scale
    bud(detail,q-direction*size*.18,direction,size*1.42,size*.49,197,kind,.5 if kind==3 else .83)
    colonies.append((i,arm,*q))
def main():
 terrain();rims=table('Rims')
 for i in range(len(trees)):
  q=rims[i*64:i*64+36]
  assert all(int(x[0])==i and x[1]=='Living shell'for x in q)
  grow(i,q)
 for key,(m,a) in groups.items():
  m.finish(key)
  if a.v:a.finish(key+'d')
 for name,data in [('Positions',positions),('Feet',feet),('Tops',tops),('Colonies',colonies),('Chunks',[(key,len(m.v),len(m.t),len(a.v),len(a.t))for key,(m,a)in groups.items()])]:
  (D/(name+'.tsv')).write_text(''.join('\t'.join(map(str,row))+'\n'for row in data))
 print('trunks, feet, colonies, groups',len(trees),len(feet),len(colonies),len(groups))
 print('visible, close',sum(len(m.t)for m,a in groups.values()),sum(len(a.t)for m,a in groups.values()))
if __name__=='__main__':refit();main()
