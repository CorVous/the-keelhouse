from pathlib import Path
import numpy as np
from math import sin,cos,pi
O=Path('Tools/ThirdVisit/Output')
def load(l):
 f=open(O/f'FiddlerBefore/Crab{l}.bin','rb')
 n,k=map(int,np.fromfile(f,'<i',2))
 v=np.fromfile(f,'<f',3*n).reshape(-1,3).astype(float)
 nn=np.fromfile(f,'<f',3*n).reshape(-1,3)
 c=np.fromfile(f,'B',4*n).reshape(-1,4)
 tt=np.fromfile(f,'<i',k).reshape(-1,3)
 uv=np.fromfile(f,'<f',n*4).reshape(-1,4)
 f.close()
 return v,nn,c,tt,uv
def groups(data):
 tag=data[-1][:,3]
 for inds in np.split(np.arange(len(tag)),np.where(np.diff(tag)!=0)[0]+1):
  yield int(tag[inds[0]]),inds

common=Path(__file__).with_name('chord.py').read_text(encoding='utf-8-sig')
exec(common.split('# Local crane datum')[0])
import sys
pilot='--pilot' in sys.argv
d=O/'FiddlerBefore'
near=load(0);far=load(1)
short=list(groups(far));full=list(groups(near))
assert len(short)==len(full)==16
reset();U=[];report=[]
def keep(ids):
 remap=np.full(len(far[0]),-1)
 remap[ids]=np.arange(len(ids))+len(V)
 V.extend(far[0][ids]);N.extend(far[1][ids]);C.extend(far[2][ids]);U.extend(far[4][ids])
 t=remap[far[3]]
 assert np.all((t>=0).all(1)==(t>=0).any(1))
 T.extend(t[(t>=0).all(1)])
def claw(k,ids,src):
 a=far[0][ids]
 o=(a.min(0)+a.max(0))*.5;o[1]=a[:,1].min()
 phi=pi*.48+.97*sin(k);size=.718+.179*cos(k)
 f=p(cos(phi),0,sin(phi));r=np.cross(Y,f);s=1 if k%3==0 else -1
 def A(x,y,z):return o+size*(x*r+y*Y+z*f)
 vv=near[0][src];cols=near[2][src][:,0]
 feet=vv[cols==240];white=vv[cols==255]
 before=len(V)
 def band(z,w,h,y):
  return [A(-w,y,z),A(-.61*w,y-h,z),A(.61*w,y-h,z),A(w,y,z),A(.61*w,y+h,z),A(-.61*w,y+h,z)]
 lo=band(-.041,.036,.011,.043);mid=band(.001,.061,.024,.055);hi=band(.037,.048,.015,.06)
 face(lo[::-1],'9c3a23');wrap(lo,mid,'a03c24');wrap(mid,hi,'ae4626');face(hi,'9c3a23')
 err=[]
 for sign in (-1,1):
  for j in range(4):
   knee=A(sign*(.079+.015*cos(j)),.067-.008*j,(j-2.03)*.027)
   at=A(.031*sign,.041,(j-2)*.012)
   search=A(sign*(.111+.012*sin(j)),0,(j-1.76)*.045)
   diff=np.linalg.norm((feet-search)[:,[0,2]],axis=1)
   err.append(min(diff));toe=feet[diff.argmin()]
   pipe(at,knee,.008*size,'d76232',3,.007*size,False)
   pipe(knee,toe,.0075*size,'bc7139',3,.002*size,False)
  elbow=A(sign*.082,.033,.044)
  pipe(A(sign*.047,.053,.027),elbow,.012*size,'d76232',4,.009*size,False)
  if sign!=s:
   pipe(elbow,A(sign*.074,.054,.079),.009*size,'ffe5ac',4,.004*size)
  else:
   grip=A(s*.081,.077,.078)
   pipe(elbow,grip,.015*size,'d76232',4,.022*size)
   pipe(grip,A(.038*s,.10,.086),.031*size,'ffe5ac',5,.019*size)
   pipe(A(.038*s,.10,.086),A(0,.108,.086),.019*size,'ffe5ac',4,.003*size)
   pipe(grip,A(.01*s,.077,.086),.013*size,'f0aa4d',4,.003*size)
  pipe(A(sign*.027,.063,.021),A(sign*.035,.097,.031),.006*size,ink,4,.008*size)
 U.extend([[0,0,0,7]]*(len(V)-before))
 new=np.array(V[before:]);delta=np.max(abs(np.array([vv.min(0),vv.max(0)])-np.array([new.min(0),new.max(0)])))
 major=white[((white-o)@r)*s>0]
 clawError=np.linalg.norm(major.mean(0)-A(s*.058,.089,.082))
 report.append((k,len(V)-before,max(err),delta,clawError))
 print(*report[-1])
 assert max(err)<.002 and delta<.018 and clawError<.024
for i,((tag,indices),(t,source)) in enumerate(zip(short,full)):
 assert t==tag
 if tag==2 or pilot and i>1:keep(indices)
 else:claw(i//2,indices,source)
with (d/'Fit.bin').open('wb') as file:
 for vec,fmt in [([len(V),3*len(T)],'<i'),(V,'<f'),(N,'<f'),(C,'B'),(T,'<i'),(U,'<f')]:file.write(np.array(vec,fmt).tobytes())
(d/'Axes.tsv').write_text('Crab\tVertices\tMaxToeXZ\tBoundsDelta\tClawCentreDelta\n'+'\n'.join('\t'.join(map(str,line)) for line in report)+'\n')
print(len(V),len(T))

