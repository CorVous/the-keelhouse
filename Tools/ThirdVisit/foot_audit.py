"""Validate preview and saved branch meshes in production space."""
from pathlib import Path
import sys, csv, re, shutil
import numpy as np
t=Path(__file__).resolve().parent
o=t/'Output'
after=sys.argv[1]
def read(dir,key):
    return [r.split('\t') for r in (o/dir/(key+'.tsv')).read_text(encoding='utf-8-sig').splitlines()]
def load(tag):
    m=np.memmap(o/tag/'Tree.bin',dtype='<f4',mode='r').reshape(-1,3,3)
    at=0;out={}
    for r in read(tag,'Tree'):
        if r[0].endswith('.0'):key=r[1]
        n=int(r[3])
        if not r[0].startswith('D'):out.setdefault(key,[]).append(m[at:at+n])
        at+=n
    assert at==len(m)
    return out
def check(tag):
    line=(o/(tag+'.txt')).read_text(encoding='utf-8-sig')
    assert all(k in line for k in ['same = True','isDirty = False','restored = True'])
    assert re.search(r'activeUndo = (\d+), afterUndo = \1,',line)
for tag in ('Roots','FootView',after):check(tag)
before=load('Boughs')
result=load(after)
assert len(read(after,'Rims'))==949
minimum=min(float(x[7]) for x in read(after,'Rims')[1:])
assert minimum>.115 and not read(after,'Changes')
assert (o/'FootTrial.tsv').read_bytes()==(o/'FootPreview.tsv').read_bytes()
def section(mesh,h):
    ix,iy=np.nonzero((mesh[:,:,1]<h)!=(np.roll(mesh[:,:,1],-1,axis=1)<h))
    a,b=mesh[ix,iy].astype(float),mesh[ix,(iy+1)%3].astype(float)
    return (a+(b-a)*((h-a[:,1])/(b[:,1]-a[:,1]))[:,None])[:,::2].reshape(-1,2,2)
def width(ar,h,axis,centre):
    seg=(section(ar,h)-centre)@axis
    assert (seg[:,0]*seg[:,1]>0).all()
    return seg[seg>0].min()-seg[seg<0].max()
sizes=[]
targets={}
for g,j,k,end,i,x,y,z,nx,nz in read('Boughs','Changes'):
    targets[g,int(j),int(k),int(end),int(i)]=np.array([nx,y,nz],dtype=np.float32)
for name,meshes in before.items():
    if name.startswith('Bloom White trunks '):
        for a,b in zip(meshes,result[name],strict=True):assert np.array_equal(a,b)
    if not name.startswith('Bloom Joined branches '):continue
    g=name.split()[-1]
    for k,(a,b) in enumerate(zip(meshes,result[name],strict=True)):
        shape=(-1,[18,10][k],[12,6][k],2,3,3)
        for j,(v,w) in enumerate(zip(a.reshape(shape),b.reshape(shape),strict=True)):
            points=v.reshape(-1,3);out=w.reshape(-1,3)
            expected=points.copy()
            for end,leg in enumerate([v[0,:,0,0],v[-1,:,1,2]]):
                for i,pt in enumerate(leg):
                    key=(g,j,k,end,i)
                    if key in targets:
                        expected[np.all(points==pt,axis=1)]=targets.pop(key)
            assert np.max(abs(expected-out))<.00011
            x,z=v[0,:,0,0].mean(0)[::2],v[-1,:,1,2].mean(0)[::2]
            heading=(z-x)/np.linalg.norm(z-x)
            for frac in [.001,.025,.06,.12,.30,.50,.70]:
                h=8+frac*(points[:,1].max()-8)
                dims=[width(p.reshape(-1,3,3),h,heading,(x+z)*.5) for p in (v,w)]
                sizes.append([g,j,k,frac,*dims,dims[1]-dims[0]])
assert not targets and len(sizes)==79*2*7
print('Rim clearance minimum',minimum,'min opening',min(v[5] for v in sizes),'worst opening delta',min(v[-1] for v in sizes))
assert min(v[-1] for v in sizes)>-.002
(o/after/'Openings.tsv').write_text('group\tindex\tlevel\theight\tbefore\tafter\tdelta\n'+''.join('\t'.join(map(str,v))+'\n' for v in sizes),encoding='utf-8')
for tag in ['FootView',after,'Roots']+(['FootReview'] if after=='FootSaved' else []):
    check(tag)
    r=read(tag,'Feet')
    assert len(r)==48 and all(int(v[5])==0 for v in r)
    print(tag,'visible',sum(int(v[4])>120 for v in r),'arch delta',sum(int(v[2]) for v in r),'max',max(int(v[2]) for v in r))
if after!='FootSaved':sys.exit()
assert (o/'FootTrial.tsv').read_bytes()==(o/'FootSave.tsv').read_bytes()
for folder in ('FootReview','FootPreview'):
    ref=load(folder)
    for name,meshes in result.items():
        if name.startswith(('Bloom White trunks ','Bloom Joined branches ')):
            for a,b in zip(meshes,ref[name],strict=True):assert np.array_equal(a,b)
e=t/'Evidence'/'BranchEnds'
e.mkdir(exist_ok=True)
for tag in ['FootView','FootSaved','Roots','FootReview','FootPreview','Boughs']:
    dest=e/tag
    dest.mkdir(exist_ok=True)
    shutil.copyfile(o/(tag+'.txt'),dest/'Run.txt')
    for f in (o/tag).iterdir():
        if f.name in ('Feet.tsv','Tree.tsv','Rims.tsv','Openings.tsv','Arches.tsv','ArchesFull.tsv','Changes.tsv','PilotRims.tsv') or (f.name in ('Base0V2T0A.jpg','Base0V2T1B.jpg','Base4V3T0A.jpg','Base4V3T1B.jpg','Base3V1T0A.jpg','Base1V1T0A.jpg','Base2V2T0A.jpg','Base3V3T2B.jpg') and tag!='FootPreview'):
            shutil.copyfile(f,dest/f.name)
for key in ['FootTrial','FootSave','BaseMeshes','FootPreview']:
    shutil.copyfile(o/(key+'.tsv'),e/(key+'.tsv'))

