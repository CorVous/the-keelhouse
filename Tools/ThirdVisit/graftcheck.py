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

d=o/'GraftTrial'
def readparts(j):return {q[0]:slice(int(q[1]),int(q[2])) for line in (d/f'Parts{j}.tsv').read_text().splitlines() if (q:=line.split('\t'))}
def data(j):
 v,t,c,uv=read(d/f'Fit{j}.bin')
 return v.astype(float)[t]-[632,104,-952],c[t],readparts(j)
def hit(tri,a,b):
 u,v,w=tri.transpose(1,0,2)
 ray=b-a
 e=v-u;f=w-u
 q=np.cross(ray,f)
 def dot(a,b):return np.einsum('ij,ij->i',a,b)
 det=dot(e,q)
 inv=1/np.where(abs(det)<1.e-9,1,det)
 rel=a-u
 i=dot(rel,q)*inv
 r=np.cross(rel,e)
 j=(r@ray)*inv
 t=dot(f,r)*inv
 return (abs(det)>1.e-9)&(i>=0)&(j>=0)&(i+j<=1)&(t>=0)&(t<=1)
def intersections(L):
 a,c,ix=data(3*L+2 if L<3 else 10)
 trees=np.concatenate([a[s] for k,s in ix.items() if k.startswith(('Canopy','Trunk','Graft'))])
 counts=[]
 for i in range(6):
  p=np.array([(-1 if i%2==0 else 1)*(4.44+.6*np.sin(i)),[1.3,5.1,3.72,-3.5,-1.5,2.47][i],6*(i//2-1)])
  count=0
  for x in [-1,1]:
   for z in [-1,1]:
    end=p+[x*1.63,15.08-p[1],0]
    start=p+[x*1.47/2**.5,.21,z*1.47/2**.5]
    for offset in [[0,0,0],[.051,0,0],[-.051,0,0],[0,0,-.051],[0,0,.051]]:
     count+=hit(trees,start+offset,end+offset).sum()
  counts.append(count)
 return counts

def layer(l,idx):return 3*l+idx if l<3 else (9 if idx==0 else 10)
def cells(a):
 a=a.reshape(-1,3)
 return a.min(0),a.max(0)

out=o/sys.argv[1]
assert out.name in ['GraftTrial','GraftSaved']
proof=['tier\tplant\tleafTris\tcanopyWidth\tcanopyHeight\tcanopyDepth\tsupports\tdrainDepthOrRootLow\tgraft\tpots']
# Check the exact bytes read back from the editor. Last two change pivot at import.
for i in range(11):
 final=out/f'Final{i}.bin'
 assert final.read_bytes()==(d/final.name).read_bytes()
 fit=d/f'Fit{i}.bin'
 if i<9:assert final.read_bytes()==fit.read_bytes()
 else:
  p,t,c,_=read(fit);a,b,g,_=read(final)
  pivot=np.array([float(x) for x in (out/'Mesh.tsv').read_text().splitlines()[i].split('\t')[6].strip('()').split(',')])
  assert np.max(abs(p-(a+pivot)))<.00016
  assert np.array_equal(t,b) and np.array_equal(c,g)
def first(mesh,a,b):
 a=np.asarray(a);b=np.asarray(b)
 q=mesh[hit(mesh,a,b)]
 if not len(q):return 1000
 n=np.cross(q[:,1]-q[:,0],q[:,2]-q[:,0])
 return min(np.sum((q[:,0]-a)*n,1)/(n@(b-a)))*np.linalg.norm(a-b)
def edgehit(one,two):
 # Broad phase by bounds, then check edges against actual triangles
 lo,hi=two.min(1),two.max(1)
 for r in one:
  k=((r.max(0)>=lo)&(r.min(0)<=hi)).all(1)
  if k.any() and any(hit(two[k],r[i],r[i-1]).any() for i in range(3)):return True
 return False
def contact(one,two):return edgehit(one,two) or edgehit(two,one)
extents={}
for l in range(4):
 assert not any(intersections(l))
 stage,_,frames=data(layer(l,0))
 table,inks,deck=data(layer(l,1))
 hanging,colors,group=data(layer(l,2))
 for tree in range(10):
  mesh,pal,parts=(table,inks,deck) if tree<4 else (hanging,colors,group)
  leaf=parts['Canopy'+str(tree)]
  branch=parts['Trunk'+str(tree)]
  verts=mesh[leaf];cc=pal[leaf]
  green=verts[(cc[:,:,1]>cc[:,:,0]).all(1)]
  assert len(green)>=190
  assert contact(verts,mesh[branch]),('canopy',tree,l)
  a,b=cells(green)
  if l==0:extents[tree]=(a,b)
  ma,mb=extents[tree]
  assert np.min((b-a)/(mb-ma))>.66,(l,tree,(b-a)/(mb-ma))
  count=0;graft=0;pots=0
  if tree<4:
   bed=stage[frames[f'Pot{tree}']]
   s=-1 if tree<2 else 1
   k=-1 if tree%2==0 else 1
   p=np.array([s*15.56,0,k*3.71])
   assert contact(bed,mesh[branch]),('trunk at soil',l,tree)
   assert abs(bed[:,:,1].min())<.001
   if l<=1:
    roots=mesh[parts[f'Roots{tree}']]
    seam=mesh[parts[f'Graft{tree}']]
    assert contact(mesh[branch],seam) and contact(mesh[branch],roots) and contact(roots,bed)
    graft=1
   for r in np.linspace(.17,6.2,12):
    u=p+[1.44*np.cos(r),0,1.44*np.sin(r)]
    assert abs(first(stage[frames['static']],u+[0,.06,0],u-[0,.115,0])-.06)<.035,(l,tree,r)
    count+=1
   drain=[]
   for z in [0,-.25,.25]:
    v=p+[-s*2,.247,z]
    drain.append(first(bed,v,v+[s*1.1,0,0]))
   depth=drain[0]-np.mean(drain[1:])
   if not l:assert .1<depth<.249,drain
   work=mesh[parts[f'Worktable{tree}']]
   for name,sl in parts.items():
    if not name.startswith(f'Nursery{tree}.'):continue
    pot=mesh[sl];base=pot[pot[:,:,1]<.806]
    assert len(base)>=4 and abs(pot[:,:,1].min()-.805)<.0002
    v=base.mean(0)
    assert abs(first(work,v+[0,.08,0],v-[0,.05,0])-.08)<.0002
    pots+=1
   assert pots==10
  else:
   j=tree-4
   cage=mesh[parts[f'Cage{j}']]
   mass=mesh[parts[f'Tassels{j}']]
   assert contact(mass,mesh[branch]) or (l==3 and contact(cage,mesh[branch])),('trunk at basket',tree,l)
   above=cage[cage[:,:,1].max(1)>14.8]
   # Count four independent rope runs at the beam, two on each fastener
   ropes=above[above[:,:,1].min(1)<7]
   assert len(ropes)>=20
   for end in [-1,1]:
    for side in [-1,1]:
     home=np.array([(-1 if j%2==0 else 1)*(4.44+.6*np.sin(j)),15.08,6*(j//2-1)])
     seg=ropes[((ropes.mean(1)[:,0]-home[0])*side>.4)&((ropes.mean(1)[:,2]-home[2])*end>.07)]
     assert len(seg)>=3 and contact(seg,stage[frames['static']]),('cable end',l,tree,side,end,len(seg))
     count+=1
   depth=mass[:,:,1].min()
   if j==3:assert depth>-6.35
   assert not np.any((mass[:,:,1]<-6.35)&(mass[:,:,0]>-2.2)&(mass[:,:,0]<6.25)&(mass[:,:,2]>-1.67)&(mass[:,:,2]<4.22))
   assert not np.any(((mass[:,:,0]+4.25)**2+(mass[:,:,2]-2.75)**2<.165**2)&(mass[:,:,1]<-6.4))
  proof.append('\t'.join(map(str,[l,tree,len(green),*(b-a).round(4),count,round(depth,4),graft,pots])))
 if l<2:
  dry,t,_,_=read(o/'GraftSurvey/Preserving day.bin');dry=dry[t]-[632,104,-952]
  bowl=table[deck['Picking']];packed=table[deck['Packing']]
  assert not contact(packed,dry)
  assert abs(bowl[:,:,1].min()-.805)<.0002 and abs(packed[:,:,1].min())<.0002
  assert not any(contact(bowl,table[sl]) for n,sl in deck.items() if n.startswith('Nursery0.'))
walk=[r.split('\t') for r in (out/'Walk.tsv').read_text().splitlines()]
assert len(walk)==30 and all(x[4:6]==['0','0'] and float(x[7])<.015 for x in walk)
assert (out/'Walk.tsv').read_bytes()==(o/'GraftControl/Walk.tsv').read_bytes()
ex=[x for x in walk if float(x[6])>=.005]
assert len(ex)==2 and all(x[0] in ['East','West'] and x[1:3]==['0.66','-1'] for x in ex)
print('Unresolved control deviations',ex)
print(len(proof)-1,'plant profiles,',sum(int(x[3]) for x in walk),'controller moves')
(out/'Check.tsv').write_text('\n'.join(proof)+'\n')

