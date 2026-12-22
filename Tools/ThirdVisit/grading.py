"""Replace six bowls by gauges and removable shell trays in the existing Sorting draw."""
import sys
from pathlib import Path
common=Path(__file__).with_name('chord.py').read_text(encoding='utf-8-sig')
exec(common.split('# Local crane datum')[0])
D=O/'GradeFind'
f=open(D/'Sort.bin','rb')
n,k=map(int,np.fromfile(f,'<i',2))
v=np.fromfile(f,'<f',3*n).reshape(-1,3)
nn=np.fromfile(f,'<f',3*n).reshape(-1,3)
c=np.fromfile(f,'B',4*n).reshape(-1,4)
tt=np.fromfile(f,'<i',k).reshape(-1,3)
uv=np.fromfile(f,'<f',n*4).reshape(-1,4)
pilot='--pilot' in sys.argv
id0=(abs(v[:,0]-1067)<1.06)
if pilot:id0 &= v[:,2]>-1430
assert np.all(id0[tt].all(1)==id0[tt].any(1))
ret=~id0
V=list(v[ret].astype(float));C=list(c[ret]);N=list(nn[ret])
T=list((ret.cumsum()-1)[tt[ret[tt[:,0]]]])
U=list(uv[ret])
def tag(i):U.extend([[0,0,0,i]]*(len(V)-len(U)))
def scallop(a,r,s,tint):
 # fan rib corrugations, facing upward and angled toward the sorter
 def point(i,j):
  t=(i-6)*.146
  depth=.045+.955*j/3
  w=.93+.07*cos(pi*i)
  return a+(X*sin(t)+Z*s*cos(t))*r*depth*w+Y*r*(.14*sin(pi*depth)+.115*(i%2)*depth+.08*depth)
 for i in range(12):
  for j in range(3):
   pts=[point(i,j),point(i+1,j),point(i+1,j+1),point(i,j+1)]
   face(pts[:: -s],color(tint,.83+.11*j+.09*(i%2)))
   if j==2:face([pts[2],pts[3],pts[3]-Y*.009,pts[2]-Y*.009][::s],'ffe3c1')
 tag(10)
def gauge(o,s,i):
 rad=[.069,.102,.143][i]
 trim=['189892','d9912f','cd5032'][i]
 # Brass aperture between stanchions sits at hand height over a removable sorting tray.
 a=o+Y*.327+Z*s*.226
 for side in (-1,1):
  q=o+side*X*.294+Z*s*.225
  box(q+Y*.018,X*.039,Y*.018,Z*.079,steel)
  bar(q,q+Y*.544,.041,.042,green,X)
  stack(q+.538*Y,.032,.043,bronze,8)
  pipe(a+X*side*(rad+.008),a+X*side*.299,.023,bronze,7)
  stack(q+Y*.336,.041,.082,trim,8)
  for j in [-1,1]:stack(q+Z*j*.058+Y*.037,.012,.01,yellow,7)
 tag(1)
 loop(a,X*(rad+.021),Y*(rad+.021),.021,yellow,26,8)
 loop(a+Z*s*.012,X*(rad+.036),Y*(rad+.036),.011,trim,26,6)
 for j in range(i+1):
  u=a+X*(j-.5*i)*.041
  pipe(u+Y*(rad+.029),u+Y*(rad+.067),.009,trim,6)
 tag(7)
 b=o-Z*s*.111
 box(b+Y*.031,X*.266,Y*.031,Z*.192,'6c412c')
 for z in [-1,1]:
  box(b+Z*z*.178+Y*.095,X*.265,Y*.034,Z*.014,'a16637')
 for side in [-1,1]:
  box(b+side*.25*X+Y*.094,X*.015,Y*.033,Z*.161,'986330')
 tag(0)
 for j in range(i+1):
  box(b+X*.061*(j-i*.5)-Z*s*.193+Y*.094,X*.02,Y*.026,Z*.003,trim)
 for j in range(7):
  pipe(b+Z*s*.171+Y*.071+X*.055*(j-3),b+Z*s*.174+Y*.151+X*.055*(j-3),.006,bronze,5)
 tag(7)
 count=3 if i==0 else 2
 for j in range(count):
  x=(j-(count-1)*.5)*(.157 if i==0 else .227)
  for side in [-1,1]:
   q=b+X*x+Z*side*.009+Y*.067
   scallop(q,rad*1.08,side,['e4b083','dcbca0','ee946b'][(i+j+side)%3])
for s in ([1] if pilot else [1,-1]):
 for i in range(3):gauge(p(1067+.684*(i-1),2.807,-1430+s*6.3),s,i)
assert len(V)==len(U)<65535
with open(D/'Fit.bin','wb') as f:
 for vec,fmt in [([len(V),3*len(T)],'<i'),(V,'<f'),(N,'<f'),(C,'B'),(T,'<i'),(U,'<f')]:f.write(np.array(vec,fmt).tobytes())
print(n,k//3,'->',len(V),len(T))

# Match the grading trays on both dock tables without adding a new renderer.
for j in range(6):
 f=open(O/f'PressCheck/Rack{j}.bin','rb')
 n,k=map(int,np.fromfile(f,'<i',2))
 v=np.fromfile(f,'<f',3*n).reshape(-1,3)
 nn=np.fromfile(f,'<f',3*n).reshape(-1,3)
 c=np.fromfile(f,'B',4*n).reshape(-1,4)
 tt=np.fromfile(f,'<i',k).reshape(-1,3)
 uv=np.fromfile(f,'<f',n*4).reshape(-1,4)
 f.close()
 origin=p(1058.17,2.841,-1411) if j<3 else p(1057.98,2.841,-1449.78)
 ret=v[:,2]>origin[2]+.58
 assert (~ret).sum()==[648,232,12,648,232,23][j]
 assert np.all(ret[tt].all(1)==ret[tt].any(1))
 V=list(v[ret].astype(float));C=list(c[ret]);N=list(nn[ret])
 T=list((ret.cumsum()-1)[tt[ret[tt[:,0]]]])
 U=list(uv[ret])
 L=j%3
 def crate(b,i):
  trim=['189892','d9912f','cd5032'][i]
  if L==2:
   box(b+Y*.064,X*.192,Y*.064,Z*.266,'985830');tag(0);return
  box(b+Y*.031,X*.192,Y*.031,Z*.266,'6c412c')
  for z in [-1,1]:
   box(b+X*z*.178+Y*.095,Z*.265,Y*.034,X*.014,'a16637')
  for side in [-1,1]:
   box(b+side*.25*Z+Y*.094,Z*.015,Y*.033,X*.161,'986330')
  tag(0)
  for h in range(i+1):
   for side in [1,-1]:
    box(b+Z*.061*(h-i*.5)+X*side*.193+Y*.094,Z*.02,Y*.026,X*.003,trim)
  tag(7)
 if j<3:
  for i in range(3):crate(origin+Y*(.031+.131*i),i)
  if not L:
   for h in [-1,1]:
    q=origin+Y*.362+Z*h*.18
    scallop(q,.134,-h,'e4b083')
   for sign in [-1,1]:
    q=origin+Z*sign*.209
    for s in [-1,1]:
     eye=q+X*.214*s+Y*.43
     pipe(q+X*.214*s+Y*.021,eye,.012,steel,6)
     pipe(eye,q+Y*.541,.014,steel,6)
     pipe(eye-Z*.021,eye+Z*.021,.027,bronze,9)
     pipe(eye-Z*.025,eye+Z*.025,.011,yellow,7)
    bar(q-X*.218+Y*.016,q+X*.218+Y*.016,.033,.031,steel)
    for h in [-1,1]:
     for y in [.161,.292]:box(q+X*h*.189+Y*y,X*.026,Y*.006,Z*.022,bronze)
   pipe(origin+Y*.541-Z*.221,origin+Y*.541+Z*.221,.029,bronze,10)
   tag(1)
 else:
  for h in [-1,1]:
   b=origin+X*.221*h
   crate(b,0 if h==1 else 1)
   if L==0 and h<0:
    for a in [-1,1]:
     for s in [-1,1]:
      scallop(b+Y*.067+X*.072*a+Z*.022*s,.094,s,'e4b083')
 assert len(V)==len(U)<65535
 with open(D/f'Fit{j}.bin','wb') as f:
  for vec,fmt in [([len(V),3*len(T)],'<i'),(V,'<f'),(N,'<f'),(C,'B'),(T,'<i'),(U,'<f')]:f.write(np.array(vec,fmt).tobytes())
 print(j,n,k//3,'->',len(V),len(T))

