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

import re
d=o/sys.argv[1]
tr=o/'WakeTrial'
def pt(a):return np.array(list(map(float,re.findall(r'-?\d+\.\d+',a))))
def lines(name):return [x.split('\t') for x in (d/(name+'.tsv')).read_text().splitlines()]
assert len(lines('Faces'))==15
report=['id\tprofile\tface\tvisibleInkVertices\tarrowDirection']
expected={'Library':[-1],'North':[0],'South':[0],'Turn':[1,-1],'Junction':[1,-1],'Aisle':[-1],'Desk':[1],'Stair':[0],'Outside':[-1],'Platform':[-1,1]}
for i in range(4):
 file=d/f'Final{i}.bin'
 assert file.read_bytes()==(tr/file.name).read_bytes()
 v,t,c,_=read(file)
 old,b,orig,_=read(tr/f'Base{i}.bin')
 assert np.array_equal(v[:len(old)],old) and np.array_equal(t[:len(b)],b) and np.array_equal(c[:len(orig)],orig)
 extra=t[len(b):]
 assert extra.min()>=len(old)
 xy=v[extra]
 assert np.min(np.linalg.norm(np.cross(xy[:,1]-xy[:,0],xy[:,2]-xy[:,0]),axis=1))>.00002
 va=v[len(old):];ca=c[len(old):]
 if i==2:station=va
 if i==3:assert np.array_equal(station,va)
 for key,part,side,q,normal,aim,arrow,count in lines('Faces'):
  if int(part)!=i:continue
  side=int(side);arrow=int(arrow)
  assert arrow==expected[key][0 if side==1 else 1]
  normal=pt(normal)
  delta=va-pt(q)
  plane=np.abs(delta@normal)<.0005
  count=np.sum(plane&(ca[:,3]==18)&(np.linalg.norm(delta,axis=1)<(2 if i>=2 else 1)))
  assert count>=144,(key,count)
  panel=delta[(ca==[31,54,99,255]).all(1)&(np.linalg.norm(delta,axis=1)<(2.3 if i>=2 else 1.15))]
  assert len(panel)==24 and abs(np.max(panel@normal)+(.018 if i>=2 else .009))<.0004
  report.append(f'{key}\t{part}\t{side}\t{count}\t{arrow}')
for key,pos,surf,dist,part in lines('Mounts'):
 assert surf!='-' and abs(float(dist)-(3.139 if key=='Platform' else .27))<.002
m=np.array([r[3:] for r in lines('Walk')],float)
assert len(m)==18 and m[:,1:4].max()==0 and m[:,4].max()<.03
assert (m[:,5]>919).sum()==6
assert len(list(d.glob('DarkRead*.jpg')))==10
print('crossings',len(m),'moves',m[:,0].sum(),'length',m[0,-1],'faces',len(report)-1)
(d/'Check.tsv').write_text('\n'.join(report)+'\n')
