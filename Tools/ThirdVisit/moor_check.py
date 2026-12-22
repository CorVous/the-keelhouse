"""Check the 20 bidirectional station approaches and the two Gale sign profiles."""
from pathlib import Path
import csv,re,sys,hashlib,subprocess
import numpy as np
t=Path(__file__).resolve().parent
o=t/'Output'
tr=o/'MoorTrial'
d=o/sys.argv[1]
def rows(p,name):
 return list(csv.reader((p/(name+'.tsv')).open(encoding='utf-8-sig'),delimiter='\t'))
def pt(a):
 return np.array(list(map(float,re.findall(r'-?\d+\.\d+',a))))
def read(f):
 b=f.read_bytes()
 n,k=map(int,np.frombuffer(b,'<i',2))
 assert len(b)==8+n*28+k*4
 v=np.frombuffer(b,'<f',3*n,8).reshape(-1,3)
 normal=np.frombuffer(b,'<f',3*n,8+n*12).reshape(-1,3)
 c=np.frombuffer(b,'B',4*n,8+n*24).reshape(-1,4)
 idx=np.frombuffer(b,'<i',k,8+n*28).reshape(-1,3)
 return v,normal,c,idx
roles={l+s:r for l,s,r in rows(t,'StationCases')[1:]}
expected=set(k for k in roles if k.startswith('Gale'))
info={k:(pt(p),pt(f)) for k,p,f,bed,r in rows(d,'Stops')}
assert set(roles)==set(info) and len(info)==20
logs=rows(d,'Walk')
assert len(logs)==120 and {(k,float(off),int(i)) for k,off,i,*_ in logs}=={(k,j,i) for k in roles for j in (-.38,0,.38) for i in (-1,1)}
r=np.array([entry[3:] for entry in logs],float)
assert r[:,1:4].max()==0 and r[:,4].max()<.047 and r[:,6].max()<.12
assert logs==rows(o/'MoorBefore','Walk')==rows(tr,'Walk') and not rows(d,'Drifts')
assert len(rows(tr,'Faces'))==32 and len(rows(d,'Studs'))==162
assert rows(tr,'Studs')==rows(d,'Studs')
pins={(k,int(part)) for k,vec,name,dist,part in rows(d,'Mounts') if 'Pin' in k and name.endswith(' landing') and abs(float(dist)-3.139)<.002}
assert pins=={(k+'Pin'+str(i),part) for k in expected for i in [-1,1] for part in [2,3]}
out=['Profile\tOriginalVertices\tOriginalTris\tAddedTris\tCasterCount\tReturnFacesAdded\tLeastGapToStrapCentre']
near={}
for key,name,_,__,asset,stride in rows(d,'Mesh'):
 site=key[:-1]
 p,f=info[site]
 sign=np.sign(f[2]-p[2])
 v,n,c,tri=read(d/('Final'+key+'.bin'))
 assert (d/('Final'+key+'.bin')).read_bytes()==(tr/('Final'+key+'.bin')).read_bytes()
 v0,n0,c0,t0=read(tr/('Base'+key+'.bin'))
 for new,old in zip((v,n,c,tri),(v0,n0,c0,t0)):
  assert np.array_equal(new[:len(old)],old)
 extra=tri[len(t0):]-len(v0)
 assert extra.min()==0 and extra.max()==len(v)-len(v0)-1
 a=v[len(v0):];b=c[len(c0):]
 if key.endswith('2'):near[site]=(a,b,extra)
 else:assert all(np.array_equal(x,y) for x,y in zip(near[site],(a,b,extra)))
 polys=a[extra]
 norm=np.cross(polys[:,1]-polys[:,0],polys[:,2]-polys[:,0])
 assert np.min(np.linalg.norm(norm,axis=1))>.00002
 assert np.all(np.sum(norm*n[len(n0):][extra[:,0]],axis=1)>.00002)
 panels=0
 for k,part,side,q,normal,aim,arrow,count in rows(tr,'Faces'):
  if k+part!=key:continue
  panels+=1
  assert int(arrow)==-sign*int(side) and pt(aim)[2]==sign
  delta=a-pt(q)
  local=np.linalg.norm(delta,axis=1)<2.3
  ink=(delta@pt(normal))[local&(b[:,3]==18)]
  assert ink.size==320 and np.sum(abs(ink)<.0012)==160
  assert np.ptp(ink[abs(ink)<.0012])<.00025
  panel=delta[local&(b==[31,54,99,255]).all(1)]
  assert len(panel)==24 and abs(np.max(panel@pt(normal))-np.max(ink)+.018)<.0004
 assert panels==(0 if site=='GaleDRAFT' else 2)
 stamps=a[-9*78:].reshape(9,78,3)
 assert len(extra)==9*30+142*panels
 gap=np.abs((stamps[:,:,2].astype(float)+3312+1.64+9.84)%19.68-9.84)
 assert gap.min()>.16,(key,gap.min())
 marks=[(pt(center),pt(aim)) for k,i,center,aim,deck,depth in rows(d,'Studs') if k==key and deck.startswith('Sea walk') and abs(float(depth)-.3)<.001]
 assert len(marks)==9
 for i,(center,aim) in enumerate(marks):
  assert np.min(np.linalg.norm(stamps[i]-center-aim*.479-[0,.012,0],axis=1))<.001
  target=marks[i+1][0] if i<8 else np.array([p[0]-10,f[1],p[2]])
  assert np.dot(target-center,aim)>.38,(key,i,target-center)
  assert (stamps[i,:,1]<68.519).all() and (stamps[i,:,1]>68.497).all()
 out.append(f'{key}\t{len(v0)}\t{len(t0)}\t{len(extra)}\t{len(stamps)}\t{panels}\t{gap.min():.4f}')
if d.name=='MoorSaved':
 assert rows(d,'Joints')==rows(o/'MoorBefore','Joints')
assert len(out)==19 and set(near)==expected
print('Trips',len(r),'moves',r[:,0].sum(),'worst vertical move',r[:,4].max(),'near+far',len(out)-1)
(d/'Checked.tsv').write_text('\n'.join(out)+'\n')

