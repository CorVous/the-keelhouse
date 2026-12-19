import collections, numpy as np
from pathlib import Path
O=Path(__file__).parent/'Output'
d=O/'TineBase'
fmt=np.dtype([('p','<f4',3),('n','<f4',3),('c','u1',4),('uv','<f4',2)])
info=[l.split('\t') for l in (d/'Shell.tsv').read_text().splitlines()]
meshes=[]
with (d/'Shell.bin').open('rb') as f:
 for ix,name,v,t,stride,sub,*_ in info:
  assert stride=='36' and sub=='1'
  meshes.append((np.fromfile(f,fmt,int(v)),np.fromfile(f,'<i4',int(t)*3).reshape(-1,3)))
 assert f.read()==b''
groups=collections.defaultdict(lambda:collections.defaultdict(list))
for line in (d/'Roster.tsv').read_text().splitlines():
 g,k,name,parent,ix,bucket,*a=line.split('\t')
 groups[g][int(k)].append((int(ix),int(bucket),parent,np.array(a,float).reshape(3,4)))
def model(obj):
 ix,b,parent,m=obj;v,t=meshes[ix]
 return v['p'].astype(float)@m[:,:3].T+m[:,3],t
def geo(obj):
 v,t=model(obj);return v[t]
def iof(s):return next(int(q[0]) for q in info if q[1]==s)

import gzip,struct,hashlib
path=Path('Tools/SurfaceReview/Connected.indices.gz')
def records(data):
 assert data[:4]==b'NJD1'
 count=struct.unpack_from('<I',data,4)[0];begin=8; chunks={}
 for _ in range(count):
  n,m,k=struct.unpack_from('<III',data,begin); h=data[begin+12:begin+44]
  begin+=44;fmt='<u2' if n<=65535 else '<u4'
  idx=np.frombuffer(data,fmt,k,begin).reshape(-1,3)
  assert h not in chunks and idx.max()<n
  chunks[h]=(n,m,idx)
  begin+=idx.nbytes
 assert begin==len(data)
 return chunks
def key(v,t):
 return hashlib.sha256(v['p'].tobytes()+t.astype('<i4').tobytes()).digest()
initial=d/'Before.indices.gz'
old=gzip.decompress((initial if initial.exists() else path).read_bytes())
index=records(old)

def form(tree,level):
 # Copy the real shell colours, normals, growth lines and bent edges.
 v,t=meshes[tree]
 family=int(info[tree][1][-2:])//9
 feet=(5,7,4,6)[family]
 count=(3,5,4,6)[family]
 n=2 if family>=2 else 1
 assert len(v)==576+90*(feet+count*n)+feet*40
 verts=[];tri=[]
 def add(ix,p=None):
  a=v[ix].copy()
  if p is not None:a['p']=p
  verts.append(a)
  return len(verts)-1
 for j in range(feet+count*n):
  base=576+90*j
  foot=j<feet
  low=not foot and (j-feet)%n==1
  if not foot and not low and level==1:continue
  if foot and level>=3:continue
  if foot:
   # Small wedge of fluted buttress where the root breaks water.
   front=[add(base+10*k+i) for k in ((0,4,7) if level==1 else (0,6)) for i in [0,2,5]]
   for lo in ([0,3] if level==1 else [0]):
    for i in [0,1]:
     a=lo+i
     tri.extend([[front[a],front[a+1],front[a+4]],[front[a],front[a+4],front[a+3]]])
   continue
  last=None
  for k in (0,2,4,6,8):
   off=base+10*k
   p=v['p'][off:off+10]
   if k==0 or k==8:
    # Both points terminate inside the stem.
    point=p.mean(0)
    row=[add(off,point)]
   elif level>=3:
    row=[add(off+i) for i in [0,2,5]]
   else:
    row=[add(off+i) for i in [0,2,5,7]]
   if last:
    for i in range(2 if level>=3 else 4):
     a=last[i%len(last)];b=last[(i+1)%len(last)]
     c=row[(i+1)%len(row)];d=row[i%len(row)]
     if a!=b:tri.append([a,b,c])
     if c!=d:tri.append([a,c,d])
   last=row
 if level==4:
  # Stable shaft and flared rim even if district reduction left only one blade.
  previous=None
  for rowindex,fac in [(0,.89),(6,1.04),(9,.96),(12,.92)]:
   ring=v['p'][36*rowindex:36*(rowindex+1)]
   center=ring.mean(0)
   row=[add(rowindex*36+i,center+(ring[i]-center)*fac) for i in range(1,36,6)]
   if previous:
    for i in range(6):
     j=(i+1)%6
     tri.extend([[previous[i],row[j],previous[j]],[previous[i],row[i],row[j]]])
   previous=row
 return np.array(verts,dtype=fmt),np.array(tri,dtype=np.int32).reshape(-1,3)

# Resolve by the physical tree even when groups have been joined at different levels.
replacements={};applications=[];unique=collections.defaultdict(list)
for group,g in groups.items():
 for src in g[0]:
  tree,q,name,m=src
  for level in [1,2,3,4]:
   options=groups['D'+str(q)][4] if level==4 else g[level]
   if not options:continue
   if len(options)==1:dst=options[0]
   else:
    fits=[x for x in options if x[2]==name]
    if not fits:fits=[x for x in options if info[x[0]][1].startswith('Bank ')]
    assert len(fits)==1
    dst=fits[0]
   ix,qq,_,matrix=dst
   assert q==qq and info[ix][6]=='0'
   shared=info[ix][1].startswith('Shoal ')
   if shared:
    assert np.allclose(matrix,m) and int(info[ix][1][-2:])==int(info[tree][1][-2:])+level
    change=np.eye(4)[:3]
   else:change=np.linalg.inv(matrix[:,:3])@(m-np.column_stack((np.zeros((3,3)),matrix[:,3])))
   if not shared or ix not in unique:
    unique[ix].append((tree,level,change,name))
   applications.append((group,name,q,level,info[tree][1],info[ix][1],ix))
assert len(unique)==212 and len(applications)==605*3+7
plan=['mesh\tname\tlevel\ttrees\toriginal\tadded\tvertices\tindices\told\tnew']
# The new index table is additive. Old unmodified meshes still resolve exactly as before.
extra=[];extraKeys=set()
with (d/'Folds.bin').open('wb') as f:
 for ix,ops in sorted(unique.items()):
  v,t=meshes[ix];seq=[v];frags=[t];offset=len(v)
  for tree,level,m,name in ops:
   band,tris=form(tree,level)
   a=m[:,:3];assert np.linalg.det(a)>0
   band['p']=band['p']@a.T+m[:,3]
   ns=band['n']@np.linalg.inv(a)
   band['n']=ns/np.linalg.norm(ns,axis=1)[:,None]
   seq.append(band);frags.append(tris+offset);offset+=len(band)
  vv=np.concatenate(seq);tt=np.concatenate(frags)
  assert len(vv)<65535 and np.isfinite(vv['p']).all() and np.isfinite(vv['n']).all()
  a,b,c=vv['p'][tt[len(t):]].transpose(1,0,2)
  assert np.linalg.norm(np.cross(b-a,c-a),axis=1).min()>1e-8
  before=key(v,t);after=key(vv,tt)
  if before in index:
   n,s,ids=index[before];assert (n,s)==(len(v),t.size)
   new=np.concatenate((ids,tt[len(t):])).astype('<u2')
   assert new.size<=tt.size and after not in extraKeys
   if after in index:assert np.array_equal(new,index[after][2])
   else:
    extra.append(struct.pack('<III',len(vv),tt.size,new.size)+after+new.tobytes())
    extraKeys.add(after)
  plan.append('\t'.join(map(str,[ix,info[ix][1],level,len(ops),len(t),len(tt)-len(t),len(vv),tt.size,before.hex(),after.hex()])))
  vv[len(v):].tofile(f);tt[len(t):].tofile(f)
  replacements[ix]=(vv,tt)
(d/'Plan.tsv').write_text('\n'.join(plan)+'\n')
(d/'Assignments.tsv').write_text('stand\ttree\tdistrict\tlevel\tprofile\tmesh\tid\n'+''.join('\t'.join(map(str,a))+'\n' for a in applications))
if extra:
 out=old[:4]+struct.pack('<I',len(index)+len(extra))+old[8:]+b''.join(extra)
 assert len(records(out))==len(index)+len(extra)
 packed=gzip.compress(out,6,mtime=0)
print(len(applications),'tree assignments',len(unique),'meshes',len(extra),'additional simplification entries')
for level in [1,2,3,4]:
 print(level,sum(len(replacements[i][1])-len(meshes[i][1]) for i in replacements if unique[i][0][1]==level))

import sys
if __name__=='__main__' and sys.argv[1:]==['install'] and extra:
 original=path.read_bytes()
 candidate=d/'Connected.indices.gz'
 assert (gzip.decompress(original)==old or (initial.exists() and candidate.read_bytes()==original)) and len(extra)==208 and out[8:len(old)]==old[8:]
 backup=d/'Before.indices.gz'
 if backup.exists():assert gzip.decompress(backup.read_bytes())==old
 else:backup.write_bytes(original)
 candidate.write_bytes(packed)
 assert gzip.decompress(packed)==out
 path.write_bytes(packed)
 print('Installed',len(records(gzip.decompress(path.read_bytes()))),'records')

covered=path.with_name("Covered.indices.gz")
orig=d/"CoverBefore.gz"
cover=gzip.decompress((orig if orig.exists() else covered).read_bytes())
assert cover[:4]==b'NJC1'
n=struct.unpack_from('<I',cover,4)[0];start=8;hidden={};more=[]
for _ in range(n):
 n1,n2,n3=struct.unpack_from('<III',cover,start)
 h=cover[start+12:start+44];start+=44
 hidden[h]=cover[start:start+n3*4];start+=n3*4
assert start==len(cover)
def compact(v,t):
 ids,first,back=np.unique(t.ravel(),return_index=True,return_inverse=True)
 order=first.argsort()
 return v[ids[order]],order.argsort()[back].reshape(-1,3)
for ix,(vv,tt) in replacements.items():
 v,t=meshes[ix]
 raw=key(v,t)
 variants=[(v,t,vv,tt)]
 if raw in index:
  ids=index[raw][2]
  variants.append((*compact(v,ids),*compact(vv,np.concatenate([ids,tt[len(t):]]))))
 for a,b,c,e in variants:
  k=key(a,b)
  if k not in hidden:continue
  assert np.array_equal(a,c[:len(a)]) and np.array_equal(b,e[:len(b)])
  mask=hidden[k]
  assert np.frombuffer(mask,'<u4').max()<len(b)
  more.append(struct.pack('<III',len(c),e.size,len(mask)//4)+key(c,e)+mask)
print('additional cover',len(more),sum((len(u)-44)//4 for u in more))

if __name__=='__main__' and sys.argv[1:]==['install']:
 assert len(more)==73 and len({u[12:44] for u in more})==73 and all(u[12:44] not in hidden for u in more)
 dest=cover[:4]+struct.pack('<I',n+len(more))+cover[8:]+b''.join(more)
 prior=d/'PreviousCover.gz'
 current=gzip.decompress(covered.read_bytes())
 assert current in (cover,dest) or (orig.exists() and prior.exists() and current==gzip.decompress(prior.read_bytes()))
 prior.write_bytes(gzip.compress(dest,6,mtime=0))
 if not orig.exists():orig.write_bytes(covered.read_bytes())
 covered.write_bytes(gzip.compress(dest,6,mtime=0))

