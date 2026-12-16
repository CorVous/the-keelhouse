from index import *
from math import atan2
from random import Random
rng=Random(3821)
caps=[]
piers=[]
excluded=[]
def bay(i,p):
 global art,col
 # Large groups for distant structure, small enough for frustum rejection.
 key=('Orchard'if i<20 else 'Buoy%d'%(int(-p[2]//520)) if 378<=i<=392 else 'Pier%d_%d'%(math.floor(p[0]/450),math.floor(p[2]/540)))
 art,col=chunks.setdefault(key,(Mesh(),Mesh()))
def joint(i,a,r):
 contacts.append((i,*a,r))
def plant(i,a,r):
 p=above(a,min(bed(a+horizontal(j*tau/20)*r)for j in range(20))-1.36)
 feet.append((i,*p,r))
 return p
def rail(a,b,r,c,s=None,c2=None,n=8):
 rod(art,a,b,r,c,n,s,c2)
 rod(col,a,b,r,c,min(n,7),s,c2)
def collar(p,r,h,c,sections=14):
 rod(art,p-Y*h,p+Y*h,r,c,sections)
def form(m,n,axis,series,fold=0,stretch=1):
 # Cross sections sit normal to gravity. A wave in their radius gives the
 # plates shallow flutes while retaining the circular head.
 unit=[axis*cos(tau*j/n)+Y.cross(axis)*(stretch*sin(tau*j/n))for j in range(n)]
 prev=None
 for p,r,c in series:
  nxt=m.loop([p+v*(r*(1+(fold if j%2==0 else 0)))for j,v in enumerate(unit)],c)
  if prev:m.strip(prev,nxt)
  else:m.cap(nxt[::-1])
  prev=nxt
 m.cap(nxt)
def shellarm(i,p,r,dir,h,lip):
 # The raised transverse arches give swimmers an entrance on either side.
 d=h[0]-p[1]
 t=p-Y*min(d-2,max(4.8,min(11.0,r*.87+2.1)))
 half=max(2.42,min(13.1,r*.55+2.2))
 w=max(.87,r*.226)
 for sign in [-1,1]:
  s=dir*sign
  tip=p+s*min(r*.46,half*.58)-Y*.18
  base=p+s*half
  foot=plant(i,base,w*2.18)
  root=above(base,t[1]-1.98)
  flare=above(p+s*(half*.92),t[1]+.2)
  shoulder=mix(tip,flare,.52)+Y*.33
  seq=[(foot,w*2.04,'273841'),(foot+Y*2.32,w*1.46,'365258'),(mix(foot,root,.44),w*1.16,'304852'),(root,w,'3c6668'),(flare,w*.93,h[1]),(shoulder,w*1.13,h[1]),(tip,w*1.5,lip),(tip+Y*.56,w*1.52,lip)]
  form(art,12,s,seq,.068,1.23)
  form(col,8,s,[seq[j]for j in [0,1,3,4,5,7]],0,1.23)
  if d>20:
   rod(art,flare+s*.87*w,tip+s*(w*1.18),w*.158,'a77447',6,w*.272,lip)
   collar(above(root,root[1]-.15),w*1.391,.15,h[1])
def buoy(i,p,r,d,dir,style,colours):
 # Exposed side of the railway. Four fanned fins brace a bottle-shaped core.
 mid=above(p,p[1]-min(12,d*.35))
 a=plant(i,p,r*1.44)
 series=[(a,1.34,'283f48'),(a+Y*5,.94,'314556'),(mix(a,mid,.69),.57,'325057'),(mid,.51,'466761'),(p-Y*7,.63,colours[0]),(p-Y*3,.96,colours[0]),(p-Y*.63,1.077,'3c595a'),(p+Y*.08,1.09,colours[1])]
 seq=[(q,r*w,c) for q,w,c in series]
 form(art,24,dir,seq,.017)
 form(col,12,dir,[seq[j] for j in (0,1,3,4,5,7)])
 for j in range(4):
  u=horizontal(j*tau/4+style)
  toe=mid+u*(.43*r)-Y*.75
  top=p+u*.95*r-Y*.64
  rail(toe,top,.49,'526567',.79,colours[1],6)
 collar(p-Y*1.16,r*1.114,.21,colours[1],20)
 collar(p-Y*1.54,r*1.1,.13,'345058',20)
def pier(i,j,p,r):
 # A few already buried sockets need no new geometry.
 bay(i,p)
 d=p[1]-bed(p)
 if d<=0 or (i==182 and j in (12,14)):
  excluded.append((i,j,*p,r,'silt' if d<=0 else 'Holdfast'));return
 angle=0 if i<100 or 378<=i<=392 else .5*pi*(j%2)
 direction=horizontal(angle)
 sep=i in (20,23,26,29,32,368,393,411) or (i==182 and r>=5.9) or (i==254 and j in [0,2,10])
 if i==249:sep=True
 if i>=257 and i<=279 and j%4==1:sep=True
 if i in (720,723,727,730,733)and j%3==1:sep=True
 if d<23 or (i,j) in {(254,0),(254,10),(257,1),(273,5),(723,4)}:sep=False
 paint,lip=('35636a','d39756')
 if 257<=i<=279:paint,lip='497771','d9c695'
 if i in [238,241,222,249,254,32]:paint,lip='6b5652','eca453'
 if i==182:paint,lip=('55706b','ce965d')if j%3 else ('76644f','d8c8a3')
 if i>=720:paint,lip='565576','ba9269'
 if 386<=i<=392:paint,lip='435d61','ad6139'
 if i==29:paint,lip='914c35','ecd795'
 joint(i,p,r)
 tag='Branch' if sep else 'Socket'
 if 386<=i<=392:
  tag='Swell';buoy(i,p,r,d,direction,j*.77,[paint,lip])
 elif d<3:
  t=plant(i,p,r*1.22);rail(t,p+Y*.15,r*1.14,'536863',r*1.12,lip)
 elif sep:
  h=max(.8,min(2.03,r*.253+.62));w=r*(.946 if i==182 and j in (0,6,187) else 1.075)
  # A single thick head carries the actual post into the paired knees.
  neck=p-Y*h
  rail(neck-Y*.28,p+Y*.27,w*.91,paint,w*1.03,'4d5a56',14)
  collar(p-Y*(h*.31),w*1.07,.112,lip,18)
  collar(p+Y*.10,w*1.054,.095,paint,18)
  collar(neck,w,.15,paint,16)
  # Align the throat along the flow. Deliberately keep its centre open.
  shellarm(i,neck,r,direction,(neck[1]+d,paint),lip)
  piers.append((i,j,*p,r,*direction))
 else:
  r0=r*1.16;toe=plant(i,p,r0*1.52)
  scale=min(1,d*.102)
  seq=[(toe,r0*1.47,'2f4549'),(toe+Y*min(2.4,d*.21),r0*1.13,'344950'),(mix(toe,p,.55),r0*.91,'344950'),(p-Y*3.25*scale,r0*.76,paint),(p-Y*1.15*scale,r0*.996,'596761'),(p-Y*.88*scale,r0*1.035,lip),(p-Y*.61*scale,r0*1.035,paint),(p+Y*.19,r0*.98,paint)]
  form(art,12,direction,seq,.032)
  form(col,8,direction,[seq[j]for j in [0,1,3,4,7]])
  if d>10:
   for k in range(4):
    u=horizontal(k*tau/4)
    rod(art,p-Y*4+u*(r0*.74),p-Y*.95+u*r0,.078*r0,'496461',5,.124*r0,lip)
 caps.append((i,j,*p,r,tag))
def run():
 for a in table('Caps'):
  i,j,x,y,z,r,b=map(float,a);pier(int(i),int(j),V(x,y,z),r)
def save():
 for name,(a,b)in chunks.items():a.write(name);b.write(name+'C')
 (D/'Chunks.txt').write_text(''.join(k+'\n'for k in chunks))
 for k,rows in [('Heads',caps),('Contacts',contacts),('Feet',feet),('Arches',piers),('Existing',excluded)]:out(k,rows)
 print(len(chunks),len(caps),len(contacts),len(feet),len(piers),len(excluded))
 print('Tri and verts',[(sum(len(pair[k].t)for pair in chunks.values()),max(len(pair[k].p)for pair in chunks.values()))for k in [0,1]])
if __name__=='__main__':run();save()
