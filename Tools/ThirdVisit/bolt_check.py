"""Compare the saved level meshes, scene bindings and the normal/reversed forced draws."""
from bolt_plan import *
import shutil,collections
E=T/'Evidence/Bolt'
E.mkdir(exist_ok=True,parents=True)
def rows(stage,k):
 return list(csv.reader((O/('Bolt'+stage)/(k+'.tsv')).open(encoding='utf-8-sig'),delimiter='\t'))
def log(key,values):
 with (E/(key+'.tsv')).open('w',encoding='utf-8',newline='') as f:csv.writer(f,delimiter='\t',lineterminator='\n').writerows(values)
for tag in ('Set','Check'):
 for k in ('Changes','Shots','Swaps','Views'):
  assert rows(tag,k)==rows('Trial',k),(tag,k)
 for s,p,b in zip(rows(tag,'Items'),rows('Trial','Items'),rows('Cross','Items')):
  assert s[:6]==p[:6]==b[:6] and s[7:]==p[7:]
  if tag=='Check':assert s[6]==b[6]
a,b=rows('Cross','Shots'),rows('Check','Shots')
assert len(a)==len(b)==768
assert all(x[:5]==y[:5] and int(y[9])==0 and int(y[7])<=int(x[7]) for x,y in zip(a,b))
assert all(x[10]==y[10] and x[5]==y[5] for x,y in zip(a,b) if x[0][5]=='2')
report=[['level','subset','pairs','old','new','worst old','worst new','coverage mask changes','largest net pixel change']]
for level in range(3):
 for hold in (False,True):
  r=[(x,y) for x,y in zip(a,b) if int(x[0][5])==level and x[0].endswith(('Aisle','Side'))==hold]
  report.append([level,'Extra' if hold else 'Original',len(r),sum(int(x[7]) for x,y in r),sum(int(y[7]) for x,y in r),max(int(x[7]) for x,y in r),max(int(y[7]) for x,y in r),sum(x[10]!=y[10] for x,y in r),max(abs(int(x[5])-int(y[5])) for x,y in r)])
log('Results',report)
def by_source(stage):
 result=collections.Counter()
 names={r[2]:r[4] for r in rows(stage,'Items')}
 for r in rows(stage,'Swaps'):
  pair=tuple(sorted({names[r[1]],names[r[3]]}))
  result[' + '.join(pair)]+=int(r[-1])
 return result
old=by_source('Cross');new=by_source('Check')
assert sum(old.values())==sum(int(r[7]) for r in a) and sum(new.values())==sum(int(r[7]) for r in b)
log('Attribution',[['mesh','old','saved']]+[[k,old[k],new[k]] for k in sorted(old.keys()|new.keys(),key=lambda k:-old[k])])

audit=[]
def ops_by_name():
 ops=collections.defaultdict(list)
 for r in csv.reader((T/'BoltBeforeOperations.tsv').open(encoding='utf-8'),delimiter='\t'):
  ops[r[0]].append((r[1],int(r[2]),int(r[3])))
 return ops
ops=ops_by_name()
assert len(ops)==47
seq=lambda stage:[r[0] for r in rows(stage,'Manifest')]
assert seq('Before')==seq('Cross')==seq('Check') and len(seq('Before'))==56
for key in seq('Before'):
 v,n,col,ix=geo(key,'Before')
 u,m,c,j=geo(key,'Check')
 assert np.array_equal(col,c) and np.array_equal(u[:,[0,2]],v[:,[0,2]]) and u.shape==v.shape
 allowed=set();normals=set();removed=[];expected=ix.copy()
 def box(k,length):
  p=u[j[k:k+length]]
  return p.min((0,1)),p.max((0,1))
 for role,start,end in ops.get(key,[]):
  if role=='redundant':
   removed.append(start)
   continue
  if role=='leaf':
   normals.update(ix[start:start+4].ravel())
   for slot in (start,start+2):
    p,q,r=ix[slot];s=ix[slot+1,2]
    expected[slot:slot+2]=[[p,q,s],[q,r,s]]
    assert len(np.unique(j[slot:slot+2]))==4
   # Two halves meet only on the stem-to-ridge and ridge-to-tip edges.
   a,b=u[j[start:start+2]].reshape(-1,3),u[j[start+2:start+4]].reshape(-1,3)
   assert len(set(map(tuple,a))&set(map(tuple,b)))==3
   continue
  if role in ('leg','end'):
   low,high=box(start,12)
   bot,top=box(end,12)
   assert abs(high[1]-bot[1]-.016)<.00001 and high[1]<top[1]-.06
   assert abs(low[1]-2)<.0001
   count=12
  elif role=='spool':
   core,top=box(start,40);low,a=box(start+40,32);b,high=box(start+72,32)
   assert core[1]>low[1]+.018 and top[1]<high[1]-.018 and core[1]<a[1] and top[1]>b[1]
   count=136
  elif role=='sail':
   cloth=u[j[start:end]]
   assert cloth[:,:,1][cloth[:,:,1]>2.7].min()>2.7879
   lo,hi=box(len(j)-384,12)
   assert abs(lo[1]-2.79)<.00001
   # Trace along both long edges and centre of the ruler to the cloth.
   t=cloth[:,:,[0,2]];a=t[:,0];d=t[:,1]-a;e=t[:,2]-a
   cross=lambda x,y:x[:,0]*y[:,1]-x[:,1]*y[:,0]
   det=cross(d,e)
   for x in np.linspace(lo[0],hi[0],3):
    for z in np.linspace(lo[2],hi[2],49):
     h=[x,z]-a
     with np.errstate(divide='ignore',invalid='ignore'):
      b=cross(h,e)/det;g=cross(d,h)/det
     hits=(b>=-1e-6)&(g>=-1e-6)&(b+g<=1.000001)
     assert hits.any()
     assert np.max(abs(cloth[hits,:,1]-lo[1]))<.00001
   count=len(ix)-start
  else:raise ValueError(role)
  allowed.update(ix[start:start+count].ravel())
 assert np.array_equal(j,np.delete(expected,removed,axis=0))
 moved=set(np.flatnonzero(u[:,1]!=v[:,1]))
 assert moved<=allowed and set(np.flatnonzero(np.any(n!=m,axis=1)))<=normals
 if normals:assert np.max(abs(np.linalg.norm(m[list(normals)],axis=1)-1))<.0001
 audit.append([key,len(moved),len(normals),len(ix),len(j)])
log('Audit',[['mesh','moved','leaf vertices','old faces','saved faces']]+audit)
for stage in ('Find','Pilot','Test','Before','Cross','Initial','Trial','Set','Check'):
 src=O/('Bolt'+stage)
 dst=E/stage
 dst.mkdir(exist_ok=True)
 for f in src.glob('*.tsv'):shutil.copyfile(f,dst/f.name)
 if stage in ('Find','Pilot','Test','Cross','Check'):
  for f in src.glob('*.jpg'):shutil.copyfile(f,dst/f.name)
print(*report,sep='\n')
print(np.sum([r[1:] for r in audit],0))

