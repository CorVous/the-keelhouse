"""Validate actual Unity mesh data before saving and after loading."""
from gallery_fit import *
from PIL import Image
import shutil
t=o.parent.parent
base=o.parent/'GalleryAll'
before=o.parent/'FinBefore'
saved=o.name=='FinSaved'
assert o.name in ('FinTrial','FinSaved')
def rows(path):return [s.split('\t') for s in path.read_text(encoding='utf-8-sig').splitlines()]
roster={x[0]:x for x in rows(base/'Roster.tsv')}
plan={x[0]:list(map(int,x[1:10])) for x in rows(base/'JointRules'/'Test.tsv')}
assert len(roster)==len(plan)==160 and not (base/'JointRules'/'Reject.tsv').read_text()
if saved:assert (o/'Report.tsv').read_bytes()==(o.parent/'FinTrial/Report.tsv').read_bytes()
assert set(roster)==set(r[0] for r in rows(o/'Report.tsv'))
report=[]
for key,job in sorted(plan.items()):
    after=read(key)
    prev=np.fromfile(base/(key+'.bin'),after.dtype).reshape(-1,3)
    for field in ('n','id','rgba'):assert np.array_equal(prev[field],after[field])
    assert np.array_equal(prev['uv'][:,:,[0,1,3]],after['uv'][:,:,[0,1,3]])
    if saved:assert (o/(key+'.bin')).read_bytes()==(o.parent/'FinTrial'/(key+'.bin')).read_bytes()
    a=prev['pos'].astype(float);b=after['pos'].astype(float)
    ch=(a!=b).any(2);active=ch.any(1)
    dy=(after['uv'][:,:,2]-prev['uv'][:,:,2])
    assert np.max(abs((b-a)[:,:,1]-dy))<.000002
    if not job[0]:
        assert np.array_equal(prev,after)
        report.append([key,0,0,0,0,0,0])
        continue
    assert not ch[prev['uv'][:,:,2]<.4].any()
    rule=np.loadtxt(base/'JointRules'/(key+'.tsv'),delimiter='\t',ndmin=2)
    vi=rule[:,0].astype(int)
    assert np.array_equal(np.sort(vi),np.unique(prev['id'][ch]))
    assert len(vi)==job[0]
    ideal=np.zeros((prev['id'].max()+1,3));ideal[vi]=rule[:,5:8]
    assert np.max(abs(b-a-ideal[prev['id']]))<.000002
    # Compare top walkable lane and two side aprons by colour, height and normal.
    lane=paint(prev,[169,153,124,8])
    edge=paint(prev,[130,133,134,6])
    assert (edge & (prev['uv'][:,:,2]>.01795)).sum()>=40
    assert not ch[lane].any() and not ch[edge & (prev['uv'][:,:,2]>.01795)].any()
    # The previous bench correction must remain on all uprights and seats.
    assert not ch[(prev['uv'][:,:,2]<-.001)].any()
    na,fa=facing(a[active]);nb,fb=facing(b[active])
    assert (fb>1e-8).all() and ((na*nb).sum(1)>.99).all()
    def clashes(p):
        ids=np.flatnonzero(active)
        return {tuple(sorted((ids[i],j))) for i,j in pairs(p[active],p) if ids[i]!=j}
    was=clashes(a);now=clashes(b)
    assert len(was)==job[1] and not now,(key,len(was),len(now))
    # The eight gallery series use unrotated, unit-scale transforms.
    translation=np.fromstring(roster[key][10].strip('()'),sep=',',dtype=np.float32)
    world=clashes((after['pos']+translation).astype(float))
    report.append([key,len(vi),int(active.sum()),len(was),len(now),len(world),round(float(fb.min()),8)])
    if world:print('World-space check',key,len(world),list(world)[:3])
print('groups, vertices, affected faces, source pairs, local pairs, world candidates',len(report),*np.sum([v[1:6] for v in report],0))
assert len(report)==160
view={row[0]:row for row in rows(before/'Views.tsv')}
images=[]
for label,flip,repeat,visible,*coords in rows(o/'Views.tsv'):
    pre=view[label]
    assert coords==pre[4:] and int(repeat)==0 and int(pre[2])==0
    def pixels(folder):
        return np.array(Image.open(folder/(label+'.jpg')),int)
    diff=np.abs(pixels(o)-pixels(before)).sum(2)
    images.append([label,int(pre[1]),int(flip),int(pre[3]),int(visible),int((diff>60).sum())])
assert len(images)==len(view)==144
print('views, order delta, exposed, changes',len(images),np.sum([r[1:3] for r in images],0),sum(r[4]>120 for r in images),sorted([(r[-1],r[0]) for r in images],reverse=True)[:6])
def write(f,head,rr):
    f.write_text(head+'\n'+''.join('\t'.join(map(str,r))+'\n' for r in rr),encoding='utf-8')
write(o/'CameraCheck.tsv','label\toriginalOrderDelta\torderDelta\toriginalExposed\texposed\tjpegDelta60',images)
write(o/'VerifiedJoints.tsv','name\tchanges\ttriangles\toldPairs\tnewPairs\troundedPairs\tminimumArea2',report)
if not saved:sys.exit()
e=t/'Evidence'/'GalleryJoints'
for folder,files in [(o,['CameraCheck.tsv','VerifiedJoints.tsv','Views.tsv','Report.tsv']),(before,['Views.tsv']),(base,['Roster.tsv','FirstReject.tsv','JointRules/Test.tsv']),(o.parent/'GalleryOuter',['Roster.tsv','Outer.tsv'])]:
    sub=e/folder.name
    sub.mkdir(exist_ok=True,parents=True)
    for file in files:
        if file!="FirstReject.tsv" or (folder/file).is_file():shutil.copyfile(folder/file,sub/Path(file).name)
    if folder in (o,before):
        names={r[0] for r in sorted(images,key=lambda r:-r[-1])[:4]}|{'DRAFT10Keel','DRAFT10Aisle','DRAFT10Sill','DRAFT10High','DRAFT10Below','DRAFT11Below','DRAFT12Aisle','REEF10Below','POOLS11Below','DRAFT50Rim'}
        for name in names:shutil.copyfile(folder/(name+'.jpg'),sub/(name+'.jpg'))

