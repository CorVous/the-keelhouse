"""Salt line. Grade-aware metal aprons and two continuous runs of handrail."""
import sys,csv
from pathlib import Path
here=Path(__file__).resolve().parent
sys.path.insert(0,str(here.parent/'Lockwater'/'lockwater'))
from menders import *
import menders
out=here/'Output'
out.mkdir(exist_ok=True)
menders.home=out
nodes=[V(*p) for p in [(302,92,-1720),(262,267,-1100),(258,429,-519),(285,619,90),(350,789,605),(455,932,1010),(461,993,1480),(410,988,1920),(407,928,2223),(393,792,2650),(466,707,2960)]]
def level(v):return V(v[0],0,v[2])
def dist(v):return hypot(*v)
run=[dist(level(b-a)) for a,b in pairwise(nodes)]
f=[level(b-a).unit() for a,b in pairwise(nodes)]
x=[Y.cross(k) for k in f]
lat=[11 if i<5 else 11.5 for i in range(10)]
start=[16 if i in [0,5] else 0 for i in range(10)]
end=[16 if i==4 else 0 for i in range(10)]
grade=[(b[1]-a[1])/(run[i]-start[i]-end[i]) for i,(a,b) in enumerate(pairwise(nodes))]
length=[0,6,6,6,10,5,5.8,6,5,11.6]
def road(i,u,d):
 return nodes[i]+x[i]*u+f[i]*d+Y*(grade[i]*max(0,min(d-start[i],run[i]-start[i]-end[i])))
def joint(i,u):
 # Offset roads meet on a bisector. u is the width fraction.
 h=(f[i]-f[i-1]).dot(x[i-1])/(1+f[i].dot(f[i-1]))
 a,b=lat[i-1]*u,lat[i]*u
 g=0 if end[i-1] else grade[i-1]
 k=0 if start[i] else grade[i]
 c=f[i-1].dot(f[i])
 left=road(i-1,a,run[i-1]-length[i])+Y*.033
 right=road(i,b,length[i])+Y*.033
 mid=nodes[i]+(x[i]+x[i-1])*((a+b)*.5/(1+c))
 if i==5:
  return [left,left*.35+mid*.65+Y*.041,mid+Y*.055,right*.35+mid*.65+Y*.041,right]
 d=h*a
 # Near the inside corner the new tread has to clear whichever span is higher.
 w=abs(d)/c+.155
 lo,hi=g*(-d-w),k*(d+w)
 if d>=0:
  lo=max(lo,k*(d-w*c))
  hi=max(hi,g*(w*c-d))
 pa=mid-f[i-1]*w+Y*(lo+.065)
 pb=mid+f[i]*w+Y*(hi+.065)
 return [left,pa,mid+Y*((lo+hi)/2+.065),pb,right]
def line(i,u):
 return joint(i,u)
def quad(a,b,c,d,clr,solid=False):
 if (c-a).cross(b-a)[1]<0:a,b,c,d=d,c,b,a
 face(clr,a,b,c);face(clr,a,c,d)
 if solid and not far:contact.extend([(a,c,b),(a,d,c)])
contact=[];checks=[];sites=[];shots=[];lengths=[]
def sample(label,pts,sep=.1):
 if far:return
 for a,b in pairwise(pts):
  n=ceil(dist(b-a)/sep)
  if n:
   for j in range(n):checks.append((label,*(a+(b-a)*(j/n))))
 checks.append((label,*pts[-1]))
def batch(label,o):
 finish(label+(' distant' if far else ''),o);begin()
teal='174653';orange='c75029';fog='789193';night='284556';wheat='ffb951';cream='ffe1a0'
def apron(i):
 # The Lantern apron already covers the positive half. Meet the original knuckle.
 lo=-1;hi=1 if i!=3 else .034
 count=round((hi-lo)*lat[i]/.642)
 for j in range(count):
  u=lo+(hi-lo)*j/count
  v=lo+(hi-lo)*(j+1)/count
  a=joint(i,u);b=joint(i,v)
  for t,(p,q) in enumerate(pairwise(a)):
   r=b[t];s=b[t+1]
   clr=[teal,'2e555f','335c63','29515c'][j%4]
   if j==0 or j==count-1 and i!=3:clr='df8833'
   elif t in (1,2):clr=night if j%2 else '3b5060'
   quad(p,q,s,r,clr,True)
   if not far:
    # Lap strips and paired brass rivets.
    if t==0 or t==3:
     v1=.08 if t==0 else .92
     anchor=p+(q-p)*v1
     other=r+(s-r)*v1
     pt=(anchor+other)*.5
     rod(pt-.018*Y,pt+.021*Y,.044,brass,6)
     run1=(q-p).unit()*.052
     quad(anchor+.013*Y,anchor+run1+.013*Y,other+run1+.013*Y,other+.013*Y,wheat if j%4==0 else copper)
   if t==0:face(iron,p,r,r-.146*Y,p-.146*Y)
   if t==3:face(iron,q,s,s-.146*Y,q-.146*Y)
   if j==0:face(iron,p,q,q-Y*.32,p-Y*.32)
   if j==count-1:face(iron,r,s,s-Y*.32,r-Y*.32)
   # A closed underside for views from beneath the road.
   quad(p-Y*.32,q-Y*.32,s-Y*.32,r-Y*.32,iron)
 for s in sides:
  if s>0 and i==3:continue
  for width in (1.25,3.55,5.95,7.65,8.62,9.12,9.57,9.98):
   u=width/lat[i]*s
   sample(str(i)+' '+str(round(width*s,2)),[road(i-1,u*lat[i-1],run[i-1]-length[i]-1.2)]+joint(i,u)+[road(i,u*lat[i],length[i]+1.2)],.077)
 if i!=3:sample(str(i)+' 0',joint(i,0),.077)
 batch('Salt apron '+str(i),nodes[i])
# Openings measured in the current editor scene. Each interval runs along a
# local edge. Keep the existing Crown return and weather gallery railings.
gaps={}
for l in (here/'Ports.tsv').read_text().splitlines():
 i,s,a,b,tag=l.split('\t')
 gaps.setdefault((int(i),int(s)),[]).append((float(a),float(b),tag))
def cutbox(p,q,s):
 # Narrow solid on both faces. One box per straight stretch.
 u=level(q-p).unit().cross(Y)*.05
 h=Y*1.12
 a,b,c,d=p+u,q+u,q-u,p-u
 for w,v in [(a,b),(b,c),(c,d),(d,a)]:contact.extend([(w,v,v+h),(w,v+h,w+h)])
 contact.extend([(a+h,b+h,c+h),(a+h,c+h,d+h),(a,d,c),(a,c,b)])
def guard(p,q,side,tip0,tip1):
 v=q-p
 length=dist(v)
 if length<.025:return
 tangent=level(v).unit()
 n=Y.cross(tangent)*side
 if not far:
  cutbox(p-Y*.033,q-Y*.033,side)
  lengths.append((side,*p,*q))
 # Oiled hardwood cap, continuous cables and kick strip.
 if far:
  for h,t,c in [(1.055,.146,'dfa454'),(.5,.045,'274954')]:
   face(c,p+Y*h,q+Y*h,q+Y*(h-t),p+Y*(h-t))
  face('de9140',p+Y*1.071+n*.077,q+Y*1.071+n*.077,q+Y*1.071-n*.077,p+Y*1.071-n*.077)
 else:
  for h,w,t,c in [(1.026,.143,.108,'d68a41'),(.104,.084,.125,teal),(.46,.043,.043,iron),(.728,.043,.043,iron)]:
   beam(p+h*Y,q+h*Y,w,t,c,Y)
 for k in range(ceil(length/3.24)+(1 if tip1 else 0)):
  t=k/ceil(length/3.24);b=p+t*v
  turn=(k==0 and tip0) or (k>=ceil(length/3.24) and tip1)
  if far:
   a=b-tangent*.071;d=b+tangent*.071
   face(teal,a,d,d+Y*1.054,a+Y*1.054)
   if turn:face(cream,a+Y*1.055,d+Y*1.055,d+1.405*Y,a+1.405*Y)
   continue
  w=.17 if turn else .097
  box(b+Y*.48,n*w*.5,Y*.524,tangent*w*.5*side,teal)
  if k%3==0 or turn:
   box(b+Y*.168,n*.09,Y*.097,tangent*.103*side,orange)
   box(b+Y*.924,n*.071,Y*.046,tangent*.07*side,brass)
  if turn:
   rod(b+Y*.99,b+Y*1.28,.122,orange,8)
   rod(b+Y*1.28,b+Y*1.439,.104,'ffdb8b05',8)
   frustum(b+Y*1.438,b+Y*1.494,.134,.087,brass,8)
   rod(b+Y*1.486,b+Y*1.515,.066,ink,8)
def rails():
 for i in range(10):
  for side in sides:
   u=side*(lat[i]-.182)
   lo=0 if i==6 and side==1 else length[i] if i else 3.4
   hi=run[i] if i==5 and side==1 else run[i]-length[i+1] if i<9 else run[i]-4.5
   # Return the post just inside the measured deck at each edge.
   stops=[]
   for a,b,t in gaps.get((i,side),[]):
    if b<=lo or a>=hi:continue
    if t.startswith(('Crown','Weather')):pass
    elif t=='Head sluice':
     if i==5:a=run[i]-2.93
    elif t=='Wind reader deck':a+=.25;b-=.25
    else:
     allowance=min(.73,(b-a-2.65)*.5)
     a+=allowance;b-=allowance
    stops.append((a,b,t))
   cuts=[];cursor=lo
   for a,b,t in stops:
    if a>cursor:cuts.append((cursor,min(a,hi)))
    cursor=max(cursor,b)
   if cursor<hi:cuts.append((cursor,hi))
   # Include the true landings in the centreline, and follow the new aprons at bends.
   for a,b in cuts:
    if b-a<.25:continue
    pts=[road(i,u,d)+Y*.022 for d in [a]+[d for d in (start[i],run[i]-end[i]) if a+.06<d<b-.06]+[b]]
    if a==lo and i:
     if not(i==3 and side>0):pts[0]=joint(i,u/lat[i])[-1]
    if b==hi and i<9:
     if not(i==2 and side>0):pts[-1]=joint(i+1,u/lat[i])[0]
    for j,(p,q) in enumerate(pairwise(pts)):
     guard(p,q,side,j==0 and (a>lo or i==0),j==len(pts)-2 and (b<hi or i==9))
   if i and not(i==6 and side>0):
    jointpath=joint(i,u/lat[i])
    if i==3 and side==1:
     # The theatre-side apron already exists. Stop at the door.
     jointpath=jointpath[:3]+[road(3,u,5.02)+Y*.022]
     jointpath[0]=road(2,u,run[2]-6)+Y*.022
    for j,(p,q) in enumerate(pairwise(jointpath)):guard(p,q,side,False,i==3 and side==1 and j==2)
   batch(('East' if side>0 else 'West')+' verge '+str(i+1),nodes[i]*.5+nodes[i+1]*.5)
 if not far:
  # Main walks under the trolley and extra clearance on both sides of the apron.
  for i in range(10):
   for s in (-1,1):
    d=s*2.73
    a=length[i] if i else 15
    b=run[i]-length[i+1] if i<9 else run[i]-3
    sample('Spine '+str(i)+' '+str(s),[road(i,d,t)for t in [a]+[m for m in (start[i],run[i]-end[i]) if a<m<b]+[b]],.11)

  for u in [-3.65,-1.8]:
   track=[]
   for i in range(10):
    if i:track+=joint(i,u/lat[i])
    a=length[i] if i else 16
    b=run[i]-length[i+1] if i<9 else run[i]-3
    track+=[road(i,u,t)for t in [a]+[m for m in (start[i],run[i]-end[i]) if a<m<b]+[b]]
   sample('Through '+str(u),track if u< -2 else track[::-1],.14)
  sample('Gate to fish',[V(285,640,90),V(285,640,99),V(293.6,633.567,134),road(3,2.61,48),road(3,2.61,205),road(3,7.5,223.69),road(3,10.75,223.69)],.108)
def views():
 # Gates on separately supported bridges only. Survey the three Weather entrances by hand.
 for (i,s),a in gaps.items():
  for lo,hi,name in a:
   if name.startswith(('Weather','Crown')) or i==6:continue
   o=road(i,(lat[i]-.18)*s,(lo+hi)/2)
   if name=='Head sluice':o=V(472.205,993,1480)
   sites.append((name,*o,*(x[i]*s)))
 for k in [410,702,1002]:
  sites.append(('Weather '+str(k),*road(2,-10.82,k*run[2]/1278),*(-x[2])))
 def view(n,o,t,fov=66):shots.append([n,*o,*t,fov])
 for i in range(1,10):
  a=nodes[i];s=1 if i in (5,6) else -1
  view('Bend '+str(i),road(i-1,s*7.8,run[i-1]-length[i]-3)+Y*1.57,a+X*s*8.6-Y*.49)
  view('Cross '+str(i),a+Y*(8 if i in (3,6,9) else 12)-f[i-1]*4+X*(s*5),a+X*s*4,71)
 for name,i,s,d in [('Slings',0,1,202),('Swifts',1,-1,282),('Gallery',2,-1,101),('Lantern',3,1,37),('Mouth',3,1,214),('Tail',3,1,305),('Roof',4,-1,75),('Silk',5,-1,376),('Sun',5,1,452),('Cords',6,-1,180),('Stacks',7,1,163),('Basket',8,1,366)]:
  a=road(i,lat[i]*.58*s,d)
  m=-1 if name in ('Tail','Lantern')else 1
  view(name,a+Y*1.6,a+x[i]*s*5+f[i]*m*9+Y*(1.07+grade[i]*m*9))
 view('Crossover',V(293.3,635.14,135.5),V(306.43,662.5,220),60)
 view('Road',road(3,1.5,115)+Y*1.23,road(3,7,156)+Y*1.54,67)
 view('Below',V(467,893,925),V(449,948,1095),63)
 view('Ridge',V(409,813,2626),V(401,792,2650),54)
 view('At the rail',road(4,8.6,45)+Y*1.18,road(4,11,47)+Y*.93,59)
 view('Joint',road(8,-6,run[8]-5)+Y*1.17,nodes[9]-X*8.21,61)
def save():
 for name,data in [('Specs',models),('Samples',checks),('Views',shots),('Lengths',lengths),('Gates',sites)]:
  with (out/(name+'.tsv')).open('w',newline='')as f0:
   csv.writer(f0,delimiter='\t',lineterminator='\n').writerows(data)
 with (out/'Surface.bin').open('wb')as f0:
  for tri in contact:
   for p in tri:f0.write(struct.pack('<fff',*p))
 print(len(models),'meshes',len(checks),'positions',len(contact),'triangles in contact mesh')
if __name__=='__main__':
 for far in [False,True]:
  begin()
  for i in range(1,10):apron(i)
  rails()
 views()
 save()
