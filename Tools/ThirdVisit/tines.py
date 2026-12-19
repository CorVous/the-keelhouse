"""Compare cooked Unity output to the v6-derived trees and the planned additions."""
from folds import *
import csv
folder=O/sys.argv[1]
def read(base):
 a=np.memmap(base/'Tree.bin','<f4','r').reshape(-1,3,3)
 rows=[];i=0
 for r in (base/'Tree.tsv').read_text().splitlines():
  r=r.split('\t');j=i+int(r[3]);rows.append((r[0],a[i:j],r[4],r[8]));i=j
 assert i==len(a)
 return rows
before=read(O/'ReefOld');after=read(folder)
assert len(before)==len(after)==1682
entries=collections.Counter()
ref={};new={};delta={};err=0
for (name,oldmesh,src,static),(tag,current,target,now) in zip(before,after):
 assert name==tag
 keyname,level=(name,4) if name.startswith('D') else name.rsplit('.',1)
 level=int(level)
 original=oldmesh
 ix,b,_,m=groups[keyname][level][entries[name]]
 entries[name]+=1
 if level==0:
  plus=np.empty((0,3,3))
 else:
  v,t=replacements[ix]
  plus=v['p'][t[len(meshes[ix][1]):]].astype(float)@m[:,:3].T+m[:,3]
 # Moving the bounds makes this one member cross KeelDistant's 50 m protection.
 if name=='Long view 1532.1' and src=='Shoal c31' and len(current)==930:
  raw=geo(groups[keyname][level][entries[name]-1])
  assert len(raw)==738 and np.abs(raw-current[:len(raw)]).max()<.002
  assert len(index[key(*meshes[ix])][2])==len(oldmesh)
  assert np.abs(raw[0]-current[0]).max()<.002
  assert np.abs(model(groups[keyname][level][entries[name]-1])[0][index[key(*meshes[ix])][2]]-oldmesh).max()<.002
  oldmesh=current[:len(raw)]
 if len(current)!=len(oldmesh)+len(plus):
  print('Count',name,src,target,info[ix][1],static,len(current),len(oldmesh),len(plus))
  raise ValueError
 assert np.array_equal(oldmesh,current[:len(oldmesh)]), (name,src,static)
 if level:
  e=np.abs(plus-current[len(oldmesh):]).max()
  err=max(err,e)
  assert e<.002,(name,e)
 for table,value in [(ref,original),(new,current),(delta,current[len(oldmesh):])]:
  table.setdefault(name,[]).append(value)
print('Matched',len(before),'world space parts, maximum position error',round(err,6))
ref={k:np.concatenate(v) for k,v in ref.items()};new={k:np.concatenate(v) for k,v in new.items()}
meta={}
for r in csv.DictReader((folder/'Trees.tsv').open(),delimiter='\t'):
 meta[r['id'] if r['id'].startswith('D') else r['id']+'.'+r['level']]=r

# Test both sets of edges against opposite faces, including the coarse district triangles.
def cuts(a,b):
 p=a[:,[0,1,2]];q=a[:,[1,2,0]]
 v=q-p
 f,g,h=b.transpose(1,0,2)
 e=g-f;w=h-f
 r=np.cross(v,w[:,None,:])
 det=(e[:,None,:]*r).sum(2)
 diff=p-f[:,None,:];u=(diff*r).sum(2)
 s=np.cross(diff,e[:,None,:])
 z=(v*s).sum(2);t=(w[:,None,:]*s).sum(2)
 sign=np.sign(det);det=abs(det)
 return ((det>1e-10)&(u*sign>=0)&(z*sign>=0)&((u+z)*sign<=det)&(t*sign>=0)&(t*sign<=det)).any(1)
def touch(leaf,base):
 low=base.min(1);high=base.max(1)
 out=[]
 for a in leaf:
  b=base[((a.min((0,1))<=high)&(a.max((0,1))>=low)).all(1)]
  i,j=np.where(((a.min(1)[:,None]<=b.max(1))&(a.max(1)[:,None]>=b.min(1))).all(2))
  out.append(len(i)>0 and (cuts(a[i],b[j]).any() or cuts(b[j],a[i]).any()))
 return out
result=[]
for name,parts in delta.items():
 keyname,level=(name,4) if name.startswith('D') else name.rsplit('.',1)
 l=int(level)
 if not l:continue
 for (ix,b,_,m),plus in zip(groups[keyname][l],parts):
  head=0
  for tree,level,mat,src in unique[ix]:
   fam=int(info[tree][1][-2:])//9
   feet=(5,7,4,6)[fam] if l<3 else 0
   curls=(3,5,8,12)[fam] if l!=1 else (0,0,4,6)[fam]
   for kind,n,sz in [('feet',feet,8 if l==1 else 4),('curl',curls,12 if l>=3 else 24)]:
    if not n:continue
    gg=plus[head:head+n*sz].reshape(n,sz,3,3).astype(float);head+=n*sz
    nearby=ref[name]
    if l==4:
     nearby=plus[head:head+36]
     head+=36
    mask=((nearby.max(1)>=gg.min((0,1,2)))&(nearby.min(1)<=gg.max((0,1,2)))).all(1)
    flags=touch(gg,nearby[mask].astype(float))
    result.append([name,l,src,info[tree][1],kind,n,flags.count(False),','.join(str(i) for i,f in enumerate(flags) if not f)])
  assert head==len(plus)
(folder/'Contacts.tsv').write_text('id\tlevel\ttree\tprofile\tkind\tpieces\tmiss\twhich\n'+''.join('\t'.join(map(str,r))+'\n' for r in result))
for l in range(1,5):
 for kind in ['feet','curl']:
  rr=[r for r in result if r[1]==l and r[4]==kind]
  print(l,kind,sum(r[5] for r in rr),'no hit',sum(r[6] for r in rr))

assert sum(r[6] for r in result)==0 and sum(r[5] for r in result)==15476
from PIL import Image,ImageDraw
def screen(g,eye,aim,width=640,height=360,fov=70):
 eye=np.array(eye,dtype=float)
 def unit(x):return x/np.linalg.norm(x)
 f=unit(np.array(aim)-eye);side=unit(np.cross([0,1,0],f));up=np.cross(f,side)
 q=(g-eye)@np.stack([side,-up,f],axis=-1)
 q=q[(q[:,:,2]>.05).all(axis=1)]
 q=q[:,:,:2]/q[:,:,2:]*height/(2*np.tan(np.deg2rad(fov)*.5))+[width/2,height/2]
 q=q[((q.max(1)>=0)&(q.min(1)<[width,height])).all(1)]
 im=Image.new('L',(width,height))
 dr=ImageDraw.Draw(im)
 for t in np.rint(q).astype(int).reshape(-1,6).tolist():dr.polygon(t,fill=255)
 return np.asarray(im)>0

samples=[]
outlines=['name\tlevel\tfamily\theld\tview\tbefore\tafter\tchange_pp\tpixels']
for name,row in meta.items():
 district=name.startswith('D')
 if district:
  parts=[k+'.0' for k,g in groups.items() if g[0] and g[0][0][1]==int(name[1:])]
  assert parts
  detail=np.concatenate([ref[k] for k in parts])
  level=4;family='District';held='all'
 else:
  base,lv=name.rsplit('.',1);level=int(lv)
  if not level:continue
  detail=ref[base+'.0']
  family=base.rsplit(' ',1)[0]
  held='pilot present' if any(info[i][1]=='Shoal c18' for i,*_ in groups[base][0]) else 'held'
 center=np.array([float(row[key]) for key in 'xyz'])
 dist=float(row['size' if district else 'range'])
 for angle in range(19,379,60) if not district else range(7,367,60):
  a=np.deg2rad(angle)
  axis=np.array([np.cos(a),0.,np.sin(a)])
  eye=center+dist*axis;eye[1]=max(1.65,center[1]-dist*.25)
  eye=center+(eye-center)*(dist/np.linalg.norm(eye-center))
  target=screen(detail,eye,center)
  if not target.any():continue
  def error(v):return 100*np.count_nonzero(target^v)/np.count_nonzero(target|v)
  x=error(screen(ref[name],eye,center));y=error(screen(new[name],eye,center))
  samples.append((level,family,held,x,y))
  outlines.append('\t'.join(map(str,[name,level,family,held,angle,round(x,4),round(y,4),round(y-x,4),int(target.sum())])))
(folder/'Shapes.tsv').write_text('\n'.join(outlines)+'\n')
report=['level\tfamily\tcohort\tviews\told_pct\tnew_pct\tworse_views\tmax_regression_pp']
for l,f,h in sorted({(l,f,h) for l,f,h,*_ in samples}):
 x,y=np.array([[a,b] for k,s,g,a,b in samples if (k,s,g)==(l,f,h)]).T
 report.append('\t'.join(map(str,[l,f,h,len(x),round(x.mean(),3),round(y.mean(),3),int((y>x).sum()),round(max(0,(y-x).max()),3)])))
print('\n'.join(report))
(folder/'Summary.tsv').write_text('\n'.join(report)+'\n')

assert len(samples)==5346 and all(b<=a for *_,a,b in samples)
def digest(p):return hashlib.sha256(p.read_bytes()).hexdigest()
verified=['file\tsha256']
for p in (folder/'Tree.bin',folder/'Tree.tsv',folder/'Trees.tsv',folder/'Shapes.tsv',folder/'Contacts.tsv',d/'Folds.bin',d/'Plan.tsv',path,covered,O/'ReefPreview.tsv'):
 verified.append(p.name+'\t'+digest(p))
(folder/'Verified.tsv').write_text('\n'.join(verified)+'\n')
print('All comparisons passed')

