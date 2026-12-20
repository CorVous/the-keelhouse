"""Verify Cape's crossfall, road and apron seats, deck, handrail sockets and sign clearance."""
from pathlib import Path
import csv,re,sys,hashlib,subprocess
import numpy as np
t=Path(__file__).resolve().parent
o=t/'Output'
tr=o/'FairTrial'
d=o/sys.argv[1]
def rows(p,name):
 return list(csv.reader((p/(name+'.tsv')).open(encoding='utf-8-sig'),delimiter='\t'))
def pt(a):
 return np.array(list(map(float,re.findall(r'-?\d+\.\d+',a))))
def read(f):
 b=f.read_bytes()
 n,k=map(int,np.frombuffer(b,'<i',2))
 if len(b)==8+n*12+k*4:return np.frombuffer(b,'<f',3*n,8).reshape(-1,3),None,None,np.frombuffer(b,'<i',k,8+n*12).reshape(-1,3),None
 uv=np.frombuffer(b,"<f",-1,8+n*28+k*4).reshape(-1,4)
 v=np.frombuffer(b,'<f',3*n,8).reshape(-1,3)
 normal=np.frombuffer(b,'<f',3*n,8+n*12).reshape(-1,3)
 c=np.frombuffer(b,'B',4*n,8+n*24).reshape(-1,4)
 idx=np.frombuffer(b,'<i',k,8+n*28).reshape(-1,3)
 return v,normal,c,idx,uv


before=o/'FairBefore'

base=Path.cwd()
names=rows(d,"Mesh")
assert len(names)==11
if d==tr:
 for name,_,__,___,path,*rest in names:
  lfs=subprocess.check_output(['git','show','6b971b29:'+path]).decode()
  assert hashlib.sha256(Path(path).read_bytes()).hexdigest() in lfs,path

for log in ('Gates','Ground','Walk','Ends','Joints','Drifts'):
 assert rows(d,log)==rows(tr,log)
mesh=lambda p,i:read(p/f'P{i}.bin')
summary=['Mesh\tBefore\tAfter\tMoved']
for i in range(11):
 f=f'P{i}.bin'
 assert (d/f).read_bytes()==(tr/f).read_bytes(),f
 v,n,c,j,u=mesh(d,i)
 a,b,h,k,y=mesh(before,i)
 assert np.array_equal(j[:len(k)],k)
 assert np.isfinite(v).all() and j.min()>=0 and j.max()<len(v)
 if n is not None:
  assert np.array_equal(u,y)
  assert np.array_equal(c[:len(h)],h)
  assert np.isfinite(n).all()
 changed=np.any(v[:len(a)]!=a,axis=1)
 summary.append(f'{i}\t{len(k)}\t{len(j)}\t{changed.sum()}')
 if i<5:
  s=-3417-a[:,2]
  assert not changed[(s>=60)&(s<=129)].any()
  def area(v,j):
   q=v[j];return np.linalg.norm(np.cross(q[:,1]-q[:,0],q[:,2]-q[:,0]),axis=1)
  ar=area(v,j)
  assert (ar[:len(k)]>.45*area(a,k)).all() and (ar[len(k):]>0.0001).all()
 if 5<=i<=8:
  assert changed.sum()==[216,144,80,216][i-5]
  assert np.max(abs(v[changed]-a[changed]-[.203,0,0]))<.0001
 if i in (9,10):
  src=0 if i==9 else 4
  start=344 if i==9 else 1342
  sv,sn,sc,sj,su=mesh(d,src)
  index=j[start:start+len(sj)]
  assert np.array_equal(v[index],sv[sj]) and np.array_equal(n[index],sn[sj]) and np.array_equal(c[index],sc[sj])
  if i==9:assert np.array_equal(u[index],su[sj])
  rest=np.concatenate([j[:start],j[start+len(sj):]])
  assert not changed[rest].any() and np.array_equal(n[rest],b[rest])
for name in ('Before',sys.argv[1][4:]):
 p=o/('Fair'+name)
 g=np.array(rows(p,'Ground'),float)
 for s in (55,134):
  r=g[g[:,0]==s]
  assert len(r)==4930
  peak=max(abs(r[r[:,3]>0,4]))
  print(name,s,'miss',(r[:,3]==0).sum(),'max',peak)
  if name!='Before':
   assert (r[:,3]>0).all() and peak<.00005 and (r[r[:,3]>1,2]==0).all()
 w=rows(p,'Walk')
 assert len(w)==66
 print(name,'moves',sum(int(a[3]) for a in w),'lost',sum(int(a[4]) for a in w),'stalls',sum(int(a[5]) for a in w))
 print('under',max(float(a[7]) for a in w if a[0]=='Under'))
 if name!='Before':
  assert all(float(a[4])==float(a[5])==0 and float(a[7])<.034 for a in w)
  assert max(float(a[6]) for a in w if a[0]=='Under')<.047
  assert all(float(a[6])==0 for a in w if a[0]=='Ring')
  assert all(a==b for a,b in zip(w,rows(before,'Walk')) if a[0] not in ('Ring','Under'))
  assert rows(p,'Gates')==rows(before,'Gates')
  assert len(rows(p,'Ends'))==36 and all(a[-1]=='1' for a in rows(p,'Ends'))
  assert all(-3615<float(pt(a[4])[2])< -3509 for a in rows(p,'Joints') if a[0] in ('Under','Return'))
(d/'Checked.tsv').write_text('\n'.join(summary)+'\n')
print('\n'.join(summary))
