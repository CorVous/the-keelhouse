import bent as b
from bent import *
def loopform(mesh,rows,d,seed,n,rough):
 # Walk clockwise in XZ as the section rises. The ribs drift as it grows.
 side=d.cross(Y)
 for j,(p,w,h,k,colour)in enumerate(rows):
  points=[]
  for i in range(n):
   t=-tau*i/n
   f=1+rough*(cos(5*t+seed+k*.95)+.38*sin(3*t+k*1.7+seed*3)+.18*cos(9*t))
   points.append(p+(d*h*cos(t)+side*w*sin(t))*f)
  ring=mesh.loop(points,colour)
  if j:mesh.strip(prev,ring)
  else:mesh.cap(ring[::-1])
  prev=ring
 mesh.cap(prev)
def cluster(q,d,r,scheme):
 # Several porcelain fans grow out of the lee of a rib. Pale outer lip,
 # fine orange septa and a recessed, faintly luminous mouth.
 s=d.cross(Y)
 colors=[['953b49','f06e4d','ffc47a','ffe3ab','fb99400f'],
         ['286273','3cab9c','a2edbe','fff8d2','52e5d00e'],
         ['5c445e','a45a76','fb9187','ffe6c1','ee7c580f']][scheme]
 for j in range(4):
  k=[0,-1,1,.4][j]
  a=q+s*(k*r*.83)-Y*(r*[0,.62,.38,1.22][j])
  axis=(d*(.9+.3*j)+Y*(.85+.22*sin(q[0]+j))+s*(k*.84)).unit()
  u=axis.cross(Y).unit();v=axis.cross(u)
  size=r*[1,.64,.70,.45][j]
  coords=[u*(cos(i*tau/12)*size)+v*(sin(i*tau/12)*size)for i in range(12)]
  for l,(t,w)in enumerate([(-.82,.24),(.57,.42),(1.08,.99),(1.18,.94),(.72,.22)]):
   ring=b.art.loop([a+axis*(size*(t+(.10 if l in (2,3)and i%2 else 0)))+z*w for i,z in enumerate(coords)],colors[l])
   if l:b.art.strip(last,ring)
   last=ring
  b.art.cap(last)
def stalk(p,depth,seed,index):
 d=horizontal(seed)
 cap=above(p,-min(12.8,7.8+depth*.089))
 scale=min(1.55,.95+depth/94)
 root=ground(cap,5.3*scale,index)
 rows=[(root,4.2*scale,4.3*scale,0,'253945')]
 for k in range(1,8):
  t=k/8
  a=mix(root,cap,t)+horizontal(seed+t*4)*(sin(pi*t)*scale*.88)
  w=scale*(1.6+.29*sin(seed+t*8)+1.96*(1-t)**5+.84*t**5)
  rows.append((a,w*1.2,w,t*2,['334a50','415454','435e58','42706a','52807a','777c71','887664'][k-1]))
 rows+=[(cap-Y*.55,3.26,3.04,2.1,'b29275'),(cap,3.09,2.90,2.14,'d5af88'),(cap+Y*.52,1.4,1.5,2.18,'906458')]
 loopform(b.art,rows,d,seed,24,.145)
 loopform(b.col,rows[::2],d,seed,12,.084)
 return cap
def fluke(p,g,stem,idx,j,seed,large):
 # Use the lowest measured part of each foot as the bearing.
 base=min(g,key=lambda q:q[1])
 low=base[1];anchor=centre(g)
 anchor=V(*min(g,key=lambda q:dist(q,anchor)+2*(q[1]-low)))
 d=flat(anchor-p).unit();s=d.cross(Y)
 width=min(2.22,max(.72,max(abs((V(*q)-anchor).dot(s))for q in g)*.75))
 a=above(anchor,min(-.665,low+.27))
 phase=seed+j*1.87
 if stem is None:
  end=ground(a+d*.55,2.82,idx)
 else:end=stem+d*1.52-Y*1.12
 # Model flared lips, an undercut, then a rib which branches off the common base.
 w0=1.26 if large else .84
 w=width*.39+.63
 rows=[]
 for t,r,h,c in [(0,1.46,1.65,'45635d'),(.18,1.05,1.17,'568578'),(.42,.70,.75,'609783'),(.62,.75,.70,'a2977b'),(.78,.98,.76,'c98c71'),(.858,1.10,.86,'e7ad83'),(.89,1.135,.90,'ffe7b7'),(.913,1.06,.85,'d99976'),(.96,1.16,.91,'edcb98'),(1,1.25,1.01,'ffe5bf')]:
  pt=mix(end,a,t)
  pt+=s*(sin(t*pi)*sin(phase)*.79)
  pt+=d*(sin(t*pi)*(.44 if stem is None else 1.12))
  rows.append((pt,w*r,w0*h,t*2,c))
 loopform(b.art,rows,d,phase,18,.107)
 loopform(b.col,[rows[k]for k in (0,2,3,4,9)],d,phase,9,.068)
 contacts.append((idx,*anchor,.24))
 if j%2==0 or large:
  c=rows[3][0]+d*(w0*.60)
  cluster(c,d,.25+.105*cos(seed+j),int(phase*3)%3)
  if large or j==0:cluster(rows[2][0]-d*(w0*.55),d*-1,.36,int(seed*2)%3)
def reef():
 for idx in [1,7,13,19,275,278,281,284,287,191]:
  v,t=raw(idx)
  if idx!=191:g=clusters(idx,lambda q:q[1]<-.73)
  step=2520 if idx>=275 else len(v)
  for start in range(0,len(v),step):
   p=flat(centre(v[start:start+step]));depth=-bed(p)
   if idx==191:
    p=V(108,0,75);members=[]
    for j in range(8):
     r=[q[:3]for q in v if q[1]<-1.85 and abs(math.remainder(math.atan2(q[2]-75,q[0]-108)-j*pi/4,tau))<.13]
     members.append(r)
   else:members=[a for a in g if dist(centre(a),p)<9]
   if idx>=275:assert len(members)==4
   archive.append((idx,*p,depth,len(members)))
   chunk(p)
   seed=rng.random()*tau
   stem=stalk(p,depth,seed,idx)if depth>17.5 and idx!=191 else None
   for j,a in enumerate(members):fluke(p,a,stem,idx,j,seed,idx==191)
if __name__=='__main__':
 structure()
 reef()
 save()
