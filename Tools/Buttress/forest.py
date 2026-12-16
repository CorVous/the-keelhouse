from loom import *
chunks={};feet=[];links=[];trees=[];edges=[]
def select(p):
 global high,low
 k='grove%d%d'%(int((p[0]+335)//88),int((p[2]+309)//92))
 high,low=chunks.setdefault(k,(Mesh(),Mesh()))
def foot(p,r,label):
 q=above(p,toe(p,r))
 feet.append((label,*q,r))
 return q
def both(a,b,r,col,n=8,r2=None,top=None):
 rod(high,a,b,r,col,n,r2,top)
 rod(low,a,b,r,col,max(5,n//2),r2,top)
def blend(a,b,t):
 return bytes(round(x+(y-x)*t)for x,y in zip(bytes.fromhex(a),bytes.fromhex(b))).hex()
def palette(tag,z):
 if tag==73 or z<-215:return ['699892','9dd3be','e8d395','ce846b','74565b','3d6565']
 if z>-120:return ['54867d','a2bc87','efd287','93a16f','466560','214553']
 return ['618e85','8bc4b9','e0dace','a991ad','55688b','2b5262']
def lower(label,ring):
 p=centre(ring)
 select(p)
 points=[flat(q-p)for q in ring]
 radius=sum(dist(a,p)for a in ring)/30
 roots=5 if radius>7.6 and label%3!=0 else 3
 # The thirty original boundary vertices stay bit-identical at both levels.
 # Each wedge shares its radial edges with its neighbours. Folding the
 # wedges downward opens passages between the fluted legs.
 trees.append((label,*p,radius,roots))
 for q in ring:edges.append((label,*q))
 seed=label*.944
 arc=30//roots
 rot=round(8*sin(seed)) if label!=73 else 2
 crown=3.35+.46*cos(seed)+radius*.23
 for j in range(roots):
  start=rot+j*arc
  d=flat(points[(start+arc//2)%30]).unit()
  s=d.cross(Y)
  dr=seed+j*2.34
  colors=palette(label,p[2]+23*cos(seed))
  top=[ring[k%30]for k in range(start,start+arc+1)]
  top+=[mix(p,top[-1],.46)-Y*.28,p-Y*.35,mix(p,top[0],.46)-Y*.28]
  # The outside of each rib grows more slowly than its two soft flanks.
  count=len(top)
  profile=[tau*(k-.5*arc)/count for k in range(count)]
  def section(rise,spread,width,tilt,t,weight):
   center=p-Y*rise+d*(spread*radius)+s*(tilt*radius)
   return [mix(q,center+(d*(1.03*cos(a))+s*(.95*sin(a)))*(width*radius*(1+.15*cos(4*a+dr+t)+.06*sin(3*a-dr+t))),weight)for q,a in zip(top,profile)]
  spread=1.02+.16*sin(dr)
  shift=sin(dr*2)*.24
  depth=abs(bed(p))
  base=foot(p+d*(radius*(spread+.19))+s*(radius*shift),radius*.45,'T'+str(label))
  row=[top,
       section(1.3,.58,.50,.01,0,.66),
       section(crown*.64,.69,.43,.03,0,1),
       section(crown,.81,.315,.045,.28,1),
       section(crown+2.3,spread-.014,.248,shift*.55,1,1),
       section(12.5+1.3*cos(dr),spread+.12,.175,shift,1.7,1),
       section(min(20.,depth*.42),spread+.13,.157,shift+.06,2,1),
       section(depth*.76,spread-.08,.216,-shift,2.45,1),
       section(p[1]-base[1]-3.3,spread+.13,.29,shift,2.55,1),
       section(p[1]-base[1],spread+.19,.375,shift,2.55,1)]
  tones=[colors[0],colors[1],colors[2],colors[1],colors[3],colors[4],colors[5],'30515c','42555a','394555']
  for m,indices in [(high,range(len(row))),(low,[0,2,3,4,5,6,7,9])]:
   prior=None
   for h in indices:
    tone=blend(tones[h],colors[min(5,h//2)],.22+.17*sin(dr))
    palette0=[blend(tone,'fcf3c7' if k%3==1 else '304151',(.33 if k%3==1 else .15)*(1 if h>0 else .2)) for k in range(count)]
    rim=m.loop(row[h],palette0)
    if prior:m.strip(prior,rim)
    prior=rim
   m.cap(prior)
  # Shelf colonies along the shoulders. Their bases taper into the parent rib.
  if (label*13+j*7)%6==0 or label==73:
   for step in range(4+(label%3)):
    k=(arc//2+step)%arc
    f=.17*step
    a=mix(row[3][k],row[4][k],f)
    axis=(flat(a-p).unit()+Y*.33).unit()
    fan(a,axis,(.62+.21*cos(step+seed))*radius/5.8,(label+1)%3)
  # In the lee of the fork, shell colonies collect in bands facing the current.
  if (label+j)%3==0 or label==73:
   for h in range(3):
    k=arc//2+h-1
    a=mix(row[4][k],row[5][k],.18+.13*h)
    axis=(d+s*(h-1)*.64+Y*.45).unit()
    fan(a,axis,.34+.18*sin(dr+h),label%3)
def fan(a,d,r,kind):
 u=d.cross(Y).unit();v=d.cross(u)
 colors=[['673f5e','b95f6a','ffaa77','ffd692','a44d50'],['366473','6a9886','a2cdc0','cdf2ce','4cb193'],['6d5645','c27a41','f6bc65','fff1a9','ad613a']][kind]
 last=None
 for j,(t,h)in enumerate([(-.44,.26),(.44,.63),(.77,1.03),(.91,.92),(.55,.27)]):
  ring=high.loop([a+d*(r*(t+.11*(k%2)))+(u*cos(phi)+v*(.65*sin(phi)))*(h*r)for k,phi in enumerate([tau*k/10 for k in range(10)])],colors[j])
  if last:high.strip(last,ring)
  last=ring
 high.cap(last)
def forest():
 total=0
 for i in range(17,26):
  v,t=raw(i)
  ps=[V(*q[:3])for q in v if q[1]==-2.]
  assert len(ps)%30==0
  for j in range(0,len(ps),30):
   ring=ps[j:j+30]
   assert max(map(math.dist,ring,ring[1:]+ring[:1]))<8
   lower(total,ring)
   total+=1
 assert total==84
# The bronze mouths use the opening of Forewake, A B D E G E C# D.
# A visual relic, with no audio source or runtime script.
def refrain():
 p=V(*trees[73][1:4])
 select(p)
 center=above(p,-6.75)
 bronze='ca8844';gold='ffd179';copper='934b35';sea='14555d'
 both(center-Y*.03,p-Y*.14,.069,sea,9)
 both(center+Y*2.94,p-Y*.12,.16,bronze,12,.68)
 def lathe(m,q,rows,n):
  old=None
  for h,r,col in rows:
   ring=m.loop([q+horizontal(tau*i/n)*r+Y*h for i in range(n)],col)
   if old is not None:m.strip(old,ring)
   old=ring
 def tire(q,r,w,clr):
  lathe(high,q,[(w,r-w,clr),(w,r+w,clr),(-w,r+w,clr),(-w,r-w,clr),(w,r-w,clr)],32)
  lathe(low,q,[(0,r-w,clr),(w,r,clr),(-w,r,clr),(0,r-w,clr)],16)
 tire(center,1.43,.053,bronze)
 tire(center+Y*.19,1.43,.031,gold)
 tire(center+Y*.02,.43,.044,gold)
 both(center+Y*.14,center-Y*.21,.19,bronze,12,.24)
 for i,note in enumerate([69,71,74,76,79,76,73,74]):
  u=horizontal((i+.38)*pi/4)
  end=center+u*1.43
  # Four paired stays attach the wheel to the hanging spine.
  if i%2==0:
   both(end,center+Y*2.91,.032,bronze,6)
   both(center,end,.042,sea,7)
  length=2.31*2**((69-note)/12)
  tip=end-Y*length
  both(end+Y*.243,end-Y*.26,.053,gold)
  rod(high,end+Y*.08,end+Y*.195,.09,sea)
  for m,n in [(high,18),(low,10)]:
   rows=[(.13,.04,bronze),(.03,.175,gold),(-.08,.197,sea),(-.37,.212,sea),
         (-.66,.255,bronze),(-.83,.354,bronze),(-.93,.39,gold),(-1,.39,bronze),
         (-1,.337,'754233'),(-.81,.25,'593336'),(-.21,.12,'44272c'),(-.2,.001,'331c20')]
   lathe(m,end-Y*.26,[(h*(length-.26),r*(length/2)**.41,c)for h,r,c in rows],n)
  for dr in [.10,.19,.23]:
   q=end-Y*(.26+dr*(length-.26))
   rod(high,q-Y*.018,q+Y*.018,.228*(length/2)**.41,gold,18)
  rod(high,tip-Y*.18,tip+Y*.37,.03,copper)
  rod(high,tip-Y*.21,tip-Y*.11,.051,gold,9,.106)
  rod(high,tip-Y*.11,tip-Y*.03,.106,gold,9,.046)
  for j in range(5):
   a=(i+.38+.2*j)*pi/4
   q=center+horizontal(a)*1.43
   rod(high,q,q+Y*.2,.016,sea,5)
 for i in range(8):
  d=horizontal(i*pi/4)
  for j in range(6):
   def curve(t):return center-Y*(.05+1.45*t)+d*(.135+.34*sin(t*pi))
   rod(high,curve(j/6),curve((j+1)/6),.024,gold,6)
 lathe(high,center-Y*.85,[(.385*cos(t*pi/12),max(.002,.38*sin(t*pi/12)),'f6ffbe39')for t in range(13)],20)
 both(center-Y*1.41,center-Y*1.71,.171,bronze,8,.023)

def support(rows,name,style=0):
 ps=[p for pair in rows for p in pair]
 p=sum(ps,V(0,0,0))*(1/len(ps))
 select(p)
 gap=p[1]-bed(p)
 width=max(dist(p,q) for q in ps)
 hub=p-Y*min(.56*gap,3.7+width*.58)
 if style==1:hub=p-Y*min(.57*gap,6.2)
 r=.38+.055*width
 root=foot(hub,r*2.72,name)
 both(root,hub,r*1.7,'284454',8,r,'688784')
 both(root,root+Y*min(2.9,gap*.23),r*2.53,'294351',8,r*1.65,'526a69')
 both(hub-Y*.19,hub+Y*.27,r*1.15,'47746c')
 rod(high,hub+Y*.095,hub+Y*.21,r*1.20,'e2b16d',8)
 # An inverted fan braces two or three pairs of piles. A crosshead under
 # each pair lets the posts carry the deck without a row of full-depth legs.
 for pair in rows:
  a,b=pair
  side=(b-a).unit()
  for q in pair:
   links.append((name,*q))
   both(q-Y*.34,q+Y*.22,.238,'34636a',8)
   rod(high,q+Y*.13,q+Y*.19,.256,'d99e5c',8)
  a-=Y*.22;b-=Y*.22
  both(a-side*.38,b+side*.38,.206,'715249',6)
  if width>4.8 or style:
   for q in [a,b]:both(hub,q,.218,'72918b',6,.151,'aaa288')
  else:
   q=(a+b)*.5
   both(hub,q,.265,'708580',7,.18,'a1a28e')
   for pt in [a,b]:rod(high,mix(hub,q,.57),pt,.09,'2b5f61',5)
 # Head collars and a growth line below the last brace.
 for j in range(1,4 if gap>25 else 1):
  f=j*.045
  c=mix(hub,root,f)
  rod(high,c,c+Y*.085,(1+f*.7)*r+.066,'45706d' if j!=1 else 'ad8359',8)
def bridges():
 for i in [*range(50,61),69,70]:
  a=[centre(c)for c in clusters(i,lambda p:p[1]<-3.51)]
  pairs=list(zip(a[::2],a[1::2]))
  assert len(pairs)*2==len(a)and all(abs(dist(p,q)-2.816)<.01 for p,q in pairs)
  # The two headstocks at the rain seat already exist.
  for run in ([pairs[:14],pairs[16:]] if i==58 else [pairs]):
   n=math.ceil(len(run)/3)
   for j in range(n):support(run[round(j*len(run)/n):round((j+1)*len(run)/n)],str(i))
 for i,start,end in [(30,24,52),(68,0,8)]:
  a=[centre(c)for c in clusters(i,lambda p:p[1]<-3.51)]
  for j in range(start,end,4):
   support([(a[j],a[j+1]),(a[j+2],a[j+3])],str(i),1)
 # Carry the circular listening platform on a flared corbel.
 v,t=raw(27)
 ring=[V(*q[:3])for q in v if abs(q[1]+3.08)<.001]
 p=centre(ring)
 select(p)
 for q in sorted(set(ring)):links.append(('27',*q))
 q=foot(p,3.4,'27')
 for a,b,r,s,col,finish in [(q,p-Y*8,1.92,1.11,'264651','47847b'),(p-Y*8.1,p-Y*3.2,1.15,2.78,'42696a','d4aa72'),(p-Y*3.23,p+Y*.07,2.78,5.32,'8e825a','e3c291')]:
  both(a,b,r,col,24,s,finish)
 for i in range(3):
  c=p-Y*(.18+.72*i)
  rod(high,c-Y*.23,c,5.24-i*.54,'296665',32,5.32-i*.54)
  rod(high,c-Y*.04,c+Y*.02,5.38-i*.54,'e2b266',32)
def write():
 for k,(h,l) in chunks.items():
  assert max(len(h.p),len(l.p))<65535
  h.write(k);l.write(k+'C')
 print(len(chunks),'groups',len(trees),'trees',len(feet),'feet',len(links),'links')
 print('triangles',sum(len(h.t)for h,l in chunks.values()),sum(len(l.t)for h,l in chunks.values()))
 (D/'Chunks.txt').write_text('\n'.join(chunks)+'\n')
 for k,data in [('Feet',feet),('Contacts',links),('Trees',trees),('Edges',edges)]:
  (D/(k+'.tsv')).write_text(''.join('\t'.join(map(str,row))+'\n'for row in data))
if __name__=='__main__':
 forest()
 bridges()
 refrain()
 write()
