"""Portable objects and the people who look after them, at actual furniture scale."""
import numpy as np,struct,collections,math,re,pickle,csv
from pathlib import Path
from math import pi,cos,sin
here=Path('Tools/Visit');out=here/'Output'
groups=[];notes=[];points=[];labels=[]
A=np.array;Y=A([0.,1,0])
brass='C38A4D';bronze='785039';iron='354353';cream='F7DDAB';ink='152A36';green='488C78';red='B84730';wood='9A5230';yellow='F0B14B';blue='285673';light='B6E5D4';paper='FFF1D1';dark='4B3541'
pal=[red,blue,green,yellow,'534F84','E18257','338891','7E3849','69974A','C7703D']
def begin(label,center):
 global origin,V,T,C
 origin=A(center);V=[];T=[];C=[]
 assert label not in labels
 labels.append(label);groups.append((label,origin,V,C,T))
def face(pts,col):
 n=len(V);V.extend(pts);C.extend([col]*len(pts))
 for j in range(1,len(pts)-1):T.extend([n,n+j,n+j+1])
def hull(a,b,color):
 face(a[::-1],color);face(b,color)
 for i in range(len(a)):face([a[i-1],a[i],b[i],b[i-1]],color)
def bar(a,b,r,h,c,n=0,end=None):
 d=b-a;d/=np.linalg.norm(d)
 u=np.cross(d,Y if abs(d[1])<.97 else X);u/=np.linalg.norm(u);v=np.cross(d,u)
 if n==0:rim=[(u*i+v*j)*.5 for i,j in [(-1,-1),(1,-1),(1,1),(-1,1)]]
 else:rim=[u*cos(2*pi*i/n)+v*sin(2*pi*i/n) for i in range(n)]
 def ring(p,r,h):return [p+q*r+v*(h-r)*q.dot(v) for q in rim]
 hull(ring(a,r,h),ring(b,r if end is None else end,h if end is None else end),c)
def coord(p,front):
 global O,X,Z
 O=A(p)-origin; Z=A(front,dtype=float);Z/=np.linalg.norm(Z);X=np.cross(Y,Z)
def p(x,y,z):return O+X*x+Y*y+Z*z
def box(x,y,z,w,h,d,c,angle=0):
 l=X*cos(angle)+Z*sin(angle)
 bar(p(x,y,z)-l*w*.5,p(x,y,z)+l*w*.5,d,h,c)
def rod(a,b,r,c,n=7,end=None):bar(p(*a),p(*b),r,r,c,n,end)
def disk(x,y,z,r,h,c,end=None,n=10):rod((x,y,z),(x,y+h,z),r,c,n,end)
def rim(x,y,z,r,thick,col,N=12):
 for i in range(N):
  def at(j):return (x+r*cos(2*pi*j/N),y,z+r*sin(2*pi*j/N))
  rod(at(i),at(i+1),thick,col,5)
def mark(title,eye,aim,desc):
 notes.append([title,*[f'{n:.4f}' for n in [*eye,*aim]],47,desc]);points.append(A(aim))
def bend(nodes,r,col):
 rings=[]
 for i,a in enumerate(nodes):
  b=nodes[min(i+1,len(nodes)-1)]-nodes[max(i-1,0)]
  u=np.cross(Z,b);u/=np.linalg.norm(u)
  rings.append([a+r*(u*cos(t*pi/3)+Z*sin(t*pi/3)) for t in range(6)])
 face(rings[0][::-1],col);face(rings[-1],col)
 for a,b in zip(rings,rings[1:]):
  for i in range(6):face([a[i-1],a[i],b[i],b[i-1]],col)
def loop(cx,cy,cz,r,col):
 bend([p(cx+r*cos(j*pi/8),cy+r*sin(j*pi/8),cz) for j in range(9)],.006,col)
def cup(x,z,c,k=0):
 disk(x,-.001,z,.034,.092,c,.048)
 disk(x,.091,z,.044,.002,brass);disk(x,.092,z,.039,.002,ink if k==0 else wood)
 bend([p(x+.038+.033*sin(n*pi/6),.052+.026*cos(n*pi/6),z) for n in range(7)],.006,cream)
def vial(x,z,h,c):
 disk(x,-.001,z,.037,.014,bronze)
 disk(x,.012,z,.036,.68*h,c,.04,8)
 disk(x,.013+.68*h,z,.04,.14*h,c,.019,8)
 disk(x,.012+.82*h,z,.02,.18*h,cream,.021,8)
 disk(x,.011+h,z,.016,.021,wood)
 disk(x,.04,z,.04,.019,paper)
def seed(x,y,z,c,h):
 disk(x,y,z,.011,h*.59,c,.021,6);disk(x,y+h*.57,z,.021,h*.43,c,.006,6)
def spool(x,z,h,c):
 disk(x,-.001,z,.045,.015,wood)
 disk(x,.012,z,.04,h,c,.039)
 disk(x,.011+h,z,.045,.013,wood)
 disk(x,.021+h,z,.017,.019,cream)
 for i in range(3):disk(x,.024+h*i*.26,z,.041,.007,cream if i==1 else brass)
def notebook(x,z,a,c):
 box(x,.007,z,.157,.017,.181,c,a)
 box(x,.021,z,.15,.014,.175,paper,a)
 box(x,.031,z,.158,.006,.182,c,a)
 box(x,.036,z,.019,.005,.188,ochre,a)
 box(x-.021*cos(a),.035,z-.021*sin(a),.008,.005,.194,brass,a)
ochre='DF9B3D'
def bundle(kind,serial):
 if __name__=='__main__' and len(notes)+1 in stages:
  make(sys.modules[__name__],len(notes)+1)
  return
 c=pal[serial%len(pal)];u=pal[(serial+3)%len(pal)]
 flip=1 if serial%2 else -1
 if kind=='pair':
  cup(-.07,-.049,c,0);cup(.04,.05,u,1)
  rod((-.122,.004,.029),(-.03,.006,.111),.005,brass)
 elif kind=='pigment':
  vial(-.069,-.031,.114,c);vial(.017,-.055,.174,u);disk(.061,-.001,.046,.047,.023,cream,.063)
  disk(.061,.021,.046,.049,.004,c)
  rod((.065,.021,.059),(-.121,.066,.08),.007,wood)
 elif kind=='spindles':
  spool(.063,-.012,.098,c);spool(-.043,.036,.134,u)
  for a,b in [((-.05,.03,.062),(-.101,.002,.097)),((-.101,.002,.097),(-.125,.002,-.003)),((-.125,.002,-.003),(.045,.018,-.029))]:rod(a,b,.003,c,4)
 elif kind=='letters':
  notebook(.018,-.012,flip*.12,c)
  for j in range(3):
   rod((-.126+.014*j,.005,-.085),(-.115+.014*j,.005,.081-.02*j),.005,brass if j==0 else wood,5)
 elif kind=='tea':
  cup(-.056,.022,c,1);vial(.062,-.038,.138,green)
  disk(.074,-.001,.058,.028,.013,brass)
 elif kind=='reed':
  box(0,.012,-.018,.228,.026,.163,wood)
  for j in range(6):
   x=-.088+.035*j;h=.109+.024*(5-j)+.008*(serial%3)
   disk(x,.023,-.019,.014,h,cream if j%3 else c,.013,7)
   disk(x,.022+h,-.019,.011,.003,ink,None,7)
  box(0,.08,.003,.223,.023,.022,brass)
 elif kind=='seeds':
  disk(0,-.001,0,.084,.046,wood,.111,12)
  disk(0,.043,0,.103,.006,bronze)
  for j in range(7):
   seed(.069*sin(j*2.4),.047,.069*cos(j*2.4),c if j%2 else yellow,.053+.011*(j%3))
  seed(0,.047,0,cream,.084)
 elif kind=='shuttle':
  for j in range(3):box(0,.016+.033*j,0,.192,.0335,.171,cream if j==1 else c,.11*flip*(j-1))
  for j in [-1,1]:
   box(.038*j,.102,0,.018,.009,.172,brass)
   for k in [-1,1]:box(.038*j,.054,k*.087,.016,.093,.009,brass)
  rod((-.075,.116,0),(.08,.116,0),.011,wood,6)
 elif kind=='lamp':
  disk(0,-.001,0,.079,.037,iron,.068)
  disk(0,.035,0,.054,.122,cream,.044)
  for i in [-1,1]:disk(i*.06,.03,0,.007,.134,bronze)
  disk(0,.155,0,.071,.032,c,.029);disk(0,.186,0,.027,.027,iron)
  loop(0,.157,0,.067,bronze)
 elif kind=='bread':
  box(0,.009,0,.244,.02,.175,wood,flip*.07)
  for j in range(4):
   x=(j-1.5)*.046
   rod((x-.021,.052,0),(x+.022,.052,0),.045,yellow if j==3 else cream,9)
  rod((.11,.026,.068),(-.106,.026,.069),.007,iron)
 elif kind=='coil':
  disk(-.023,-.001,0,.102,.024,bronze,.103)
  for j in range(4):disk(-.023,.022+j*.017,0,.082 if j%2 else .086,.018,cream if j!=1 else c,.081,12)
  disk(-.023,.087,0,.1,.013,wood);disk(-.023,.098,0,.033,.006,iron)
  rod((-.031,.102,-.055),(.117,.102,.043),.009,brass)
 elif kind=='shell':
  base=ink if serial%2 else wood
  box(0,.013,0,.22,.028,.144,base)
  for j in range(5):
   a=(j-2)*.49
   rod((0,.057,.017),(.097*sin(a),.062+.047*cos(a),-.049),.029,light if j%2 else paper,6,.024)
  box(0,.036,.041,.11,.021,.035,brass)
 elif kind=='chart':
  for j in range(3):
   rod((-.11+.004*j,.026,.064*(j-1)),(.11-.009*j,.026,.064*(j-1)),.027,cream,9)
   rod((-.029,.026,.064*(j-1)),(-.008,.026,.064*(j-1)),.029,c,8)
   rod((-.112+.004*j,.026,.064*(j-1)),(-.109+.004*j,.026,.064*(j-1)),.014,wood)
 elif kind=='cuttings':
  disk(0,-.001,0,.059,.107,c,.079)
  disk(0,.098,0,.083,.014,brass)
  disk(0,.11,0,.069,.005,dark)
  for j in range(7):
   a=2.4*j;z=.08*sin(a);x=.08*cos(a);y=.158+j*.021
   rod((0,.113,0),(x,y,z),.004,green,4)
   rod((x*.56,.113+(y-.113)*.56,z*.56),(x*1.38,y+.013,z*1.38),.024,light if j%3==0 else green,5,.002)
 elif kind=='weights':
  for j in range(4):
   x=.057*(j-1.5);h=.042+.027*j
   disk(x,-.001,0,.027,h,iron,.022,8);disk(x,h-.003,0,.018,.012,brass)
   disk(x,h+.007,0,.013,.017,cream,.019)
  box(0,.011,.057,.233,.023,.022,c)
 elif kind=='fishing':
  for j in range(3):
   x=.071*(j-1);z=.051*(j%2)-.032
   disk(x,-.001,z,.012,.039,wood,.034,8)
   disk(x,.037,z,.034,.039,red if j==1 else cream,.013,8)
   disk(x,.075,z,.006,.049+.017*j,brass,None,6)
  rod((-.104,.005,.078),(.103,.005,.078),.006,bronze)
 elif kind=='repair':
  box(.035,.009,-.031,.15,.021,.136,wood)
  box(.041,.041,-.036,.125,.049,.122,iron)
  box(.03,.071,-.046,.122,.017,.045,brass)
  for j in range(2):
   rod((-.118+.031*j,.011,-.102),(-.084+.031*j,.011,.097),.012,c if j else brass,6)
  rod((-.035,.015,.083),(.11,.014,.074),.011,iron,6)
 elif kind=='game':
  box(0,.01,0,.204,.021,.202,wood)
  for j in range(3):
   for i in range(3):
    x=(j-1)*.062;z=(i-1)*.062
    box(x,.023,z,.059,.008,.059,cream if (i+j)%2 else brass)
    if (i*3+j+serial)%4<2:disk(x,.026,z,.022,.017,c if i==2 or j==0 else ink,None,8)
 else:raise ValueError(kind)

def v3(d):return A([float(d[q]) for q in ('x','y','z')])
def tsv(f):return list(csv.DictReader(open(f,encoding='utf-8-sig'),delimiter='\t'))
def transfers():
 # The bench backs carry the outgoing shift's station trays. Last-call articles at the opposite end.
 lines=tsv('Concepts/Keelhouse/Beacon/Controls/Lines.tsv')
 freight={'Sound':['fishing','chart','spindles','tea','reed','weights','repair'],
          'Gale':['coil','shell','reed','shuttle','pigment','cuttings','spindles','weights','seeds'],
          'Salt':['chart','letters','pigment','letters']}
 seen=set()
 for row in lines:
  label=row['system']+' '+row['stop']
  if label in seen:continue
  seen.add(label)
  i=int(row['line']);track=freight[row['system']]
  c=A(list(map(float,re.findall(r'-?[\d.]+',row['position']))))
  s=np.sign(float(row['access'].split(',')[-1][:-1])-c[2]);front=A([0.,0,s])
  begin(label,c)
  for side in [-1,1]:
   # Bench back extends from .704 to 1.024 high. Hook under it, with no intrusion on seats.
   pos=c+A([side*1.96,1.024,-s*(6.48+.28)])
   coord(pos,-front)
   k=side*(.66 if i%2==0 else -.66)
   box(k,-.051,0,.41,.123,.122,bronze)
   box(k,-.016,.181,.436,.056,.367,wood)
   for a in [-.144,.144]:
    bar(p(k+a,-.065,.321),p(k+a,-.246,.052),.024,.027,brass)
    box(k+a,-.174,.057,.039,.193,.024,bronze)
    disk(k+a,.009,.063,.012,.012,brass,None,7)
   # An enamel rim keeps a round article from rolling off on a departure.
   box(k,.023,.356,.427,.028,.015,pal[(i+(1 if side>0 else 0))%10])
   for j in [-1,1]:box(k+j*.208,.021,.202,.014,.022,.297,brass)
   spot=origin+p(k,.012,.191)
   kind=track[i] if side<0 else track[i+1 if i+1<len(track) else i-1]
   coord(spot,-front);bundle(kind,len(seen)+(side+1)//2)
   mark(label+(' local' if side<0 else ' next'),spot+Y*.51-front*1.21+X*.16,spot+Y*.056,kind+' on the clipped shelf behind the bench')
 assert len(seen)==20
 for rec in tsv(out/'all.tsv'):
  if not re.fullmatch('Gale - bench stations/Cushions [0-9]+',rec['path']):continue
  j=int(rec['path'].split()[-1]);c=v3(rec);axis=A([float(rec['fx']),0,float(rec['fz'])]);axis/=np.linalg.norm(axis)
  begin('Weather break '+str(j),c)
  for sign in [-1,1]:
   front=sign*np.cross(Y,axis);coord(c,front)
   box(0,.724,.308,.415,.058,.394,wood)
   for h in [-.143,.143]:
    box(h,.634,.168,.043,.219,.116,bronze)
    bar(p(h,.574,.195),p(h,.703,.448),.031,.035,brass)
   pos=origin+p(0,.753,.354)
   kind=['game','letters','tea','spindles','fishing','chart','bread','cuttings','repair','shell'][j-1] if sign<0 else ['pair','chart','bread','shuttle','coil','weights','tea','seeds','lamp','fishing'][j-1]
   coord(pos,front);bundle(kind,j+sign)
   mark('Gale '+str(j)+(' road' if sign<0 else ' sea'),pos+front*1.07+Y*.64+X*.31,pos+Y*.063,kind+' between the seats, reachable from either side')
def hearths():
 for i,kind in enumerate(['shell','reed','pigment','pair','seeds','fishing','bread','spindles','letters','shuttle']):
  s=(1 if i%5%2==0 else -1)*(1 if i<5 else -1)
  # rear window sill, clear of the two planted pots and its rail
  pos=A([[-35,-21,-1,11,22][i%5]+(i%3-1)*.419,5.960,(104 if i<5 else 135)+s*11.672])
  begin('Window '+str(i+1),pos);coord(pos,[0,0,-s])
  bundle(kind,i)
  mark('Hearth '+str(i+1),pos+Y*.53+Z*1.52+X*.31,pos+Y*.05,kind+' brought home from the workshop')
 for i,kind in enumerate(['shell','weights','pigment','tea','spindles','coil','shuttle','cuttings']):
  s=1 if i<4 else -1
  begin('Cloth market '+str(i+1),A([33.76+8.62*(i%4),5,104 if i<4 else 135]))
  for d in [-1,1]:
   # The empty slot in the full-size row is the open sample that visitors can handle.
   m=next(j for j in range(7) if (j*3+i+d+8)%7==0)
   pos=origin+A([2.18*d,1.03,s*(4.581+.878*m)])
   coord(pos,[-d,0,0]);art=kind if d<0 else ['letters','chart','cuttings','pair','shuttle','fishing','spindles','seeds'][i]
   start=len(V)
   bundle(art,i+2*d)
   # Enlarge the merchant's demonstration samples inside the vacant 878 mm pitch.
   scale=1.55 if art not in ['tea','pair'] else 1.23
   for a in range(start,len(V)):V[a]=O+(V[a]-O)*scale
   for side in [-1,1]:
    box(side*.322,.006,-.02,.014,.015,.432,brass)
    disk(side*.322,.013,.164,.013,.007,bronze,None,7)
   mark('Counter '+str(i+1)+(' in' if d<0 else ' out'),pos+Z*1.07+Y*.58+X*.12,pos+Y*.061,art+' in the open stock bay')
def fixtures():
 hits=pickle.load(open(out/'room.pkl','rb'))
 rules=[
 ('DRAFT','chart reed weights chart repair'),('Gallery NORTH','seeds fishing cuttings coil shell'),
 ('Gallery REEF','shell coil repair fishing'),('Gallery CLAY','pigment weights vial shell'),
 ('Gable windows','cuttings letters lamp shuttle spindles coil tea seeds fishing'),
 ('Mess hall windows','cuttings'),('Spindle Refectory','pair'),('Watch bunks','letters shuttle game coil'),
 ('Seed collection','cuttings seeds pigment cuttings seeds'),('Striped parasols','game tea fishing bread pair letters'),
 ('Eight dressing bays','shuttle coil tea pair fishing letters game repair'),
 ('Sorting tables','weights fishing coil repair'),('Cherry seats','letters fishing shell chart'),
 ('dinner and','pigment shuttle spindles letters'),('market late dinner','bread pair'),('supper kiosk','tea'),
 ('Wash Harp watch','fishing tea'),('Lash house','coil repair'),('Watch bench','chart'),
 ('Observation house','shell cuttings'),('Mixing tables','pigment weights'),('Lunch for five','bread'),
 ('Wind seats','letters'),('Cape Return loft','coil letters'),('Retur[n]ing crew','shuttle'),
 ('Lace .*Offcuts','spindles shuttle'),('Lace .*Winter store','bread seeds'),('Pilots table','chart'),
 ('Knot locker','repair coil'),('Sampling ledge','shell'),('Tea break outside','pair'),
 ('Weather log','chart'),('Low bench','fishing'),('Tea in the lee','bread'),('Strip desk','chart'),
 ('sample station','shell weights'),('Brine pumps','repair weights pigment shell fishing coil'),('Drafting tables','pigment chart'),
 ]
 order=collections.Counter();groupCenters=[];candidates=[]
 for i,(r,pos) in sorted(hits.items(),key=lambda t:t[1][0]['path']):
  name=r['path'];rule=next(((a,b) for a,b in rules if re.search(a,name,re.I)),None)
  if not rule:continue
  if any(np.linalg.norm(p-pos)<(3.6 if 'Gallery' in name else 1.37) for p in candidates):continue
  if 'Seed collection' in name and any(np.linalg.norm(p-pos)<5 for p in candidates):continue
  front=np.cross([float(r['ax']),0,float(r['az'])],Y)*float(r['sign'])
  # Use a place on the near edge, out of the centre of seating and the reach of the aisle.
  if float(r['height'])<.65 and float(r['width'])<1.4:continue
  if 'Weather' in name and 'Weather log' not in name:continue
  if 'Gantry' in name or 'Gale - bench' in name:continue
  choices=rule[1].replace('vial','tea').split();seq=order[rule[0]];order[rule[0]]+=1
  kind=choices[seq%len(choices)]
  candidates.append(pos)
  d=next((k for k,v in enumerate(groupCenters) if np.linalg.norm(v-pos)<8),None)
  if d is None:groupCenters.append(pos);d=len(groupCenters)-1
  eye=A([float(r['stand'+c]) for c in 'xyz'])+Y*1.55
  yield d,pos,front,kind,i,name,eye
def finish():
 with open(here/'Freight.bin','wb') as w:
  def pack(fmt,*v): w.write(struct.pack('<'+fmt,*v))
  pack('i',len(groups))
  for label,org,v,c,t in groups:
   assert len(v)==len(c) and len(v)<65535 and max(t)<len(v) and len(label)<127
   vs=A(v);tr=vs[A(t).reshape(-1,3)]
   assert np.isfinite(vs).all() and np.linalg.norm(np.cross(tr[:,1]-tr[:,0],tr[:,2]-tr[:,0]),axis=1).min()>1e-9
   pack('B',len(label));w.write(label.encode('ascii'));pack('3fii',*org,len(v),len(t))
   w.write(vs.astype('<f4').tobytes());w.write(bytes.fromhex(''.join(c)));w.write(A(t,dtype='<u2').tobytes())
 with open(here/'Views.tsv','w',encoding='utf8',newline='') as w:
  outw=csv.writer(w,delimiter='\t',lineterminator='\n');outw.writerow('site eyeX eyeY eyeZ aimX aimY aimZ fov what'.split());outw.writerows(notes)
 print(len(groups),'groups',len(notes),'settings',sum(len(g[-1])//3 for g in groups),'triangles')
if __name__=='__main__':
 import sys
 from trades import stages,make
 transfers();hearths()
 by=collections.defaultdict(list)
 for d,*item in fixtures():by[d].append(item)
 for k,items in by.items():
  begin('On duty '+str(k),items[0][0])
  for pos,front,kind,i,name,eye in items:
   if i in (30955,30449,58761,657):pos=pos+A([0,0,.174])
   coord(pos,front);bundle(kind,i)
   mark(str(i)+' '+name,eye,pos+Y*.058,kind)
 assert len(notes)==253
 for index,(route,step,desc) in stages.items():
  notes[index-1][-1]=f'{route} {step} · {desc}'
 finish()






