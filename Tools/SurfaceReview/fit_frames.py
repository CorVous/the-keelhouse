"""Fit the railings of the repaired approaches. Use the same baseline as fit_landings.
Run once from Nightjar, first without --apply. Requires NumPy and SurfaceReview.
"""
from frame_mesh import Mesh,scene,save,root,out,dump,np
import csv,sys,subprocess

iron='354e52'
cast='23383d'
brass='ce9959'
oak='ae5d3a'
def newel(m,x,y,z,level):
    # A buried shoe and ferrule, with a slightly tapered cast top over
    # both rail ends. Break the depth of every shoulder and cap.
    if level>1:return
    if level==1:
        m.box([x,y-.045,z],.118,1.17,.115,iron)
        return
    m.box([x,y-.086,z],.106,1.208,.103,iron)
    m.box([x,y-.023,z],.226,.169,.211,cast,flare=.69)
    m.box([x,y+.132,z],.159,.038,.152,brass)
    m.box([x,y+.871,z],.133,.068,.129,brass)
    m.box([x,y+1.097,z],.15,.058,.148,brass,flare=.72)

def join(m,a,b,level):
    d=b-a
    length=np.linalg.norm(d)
    for y,w,h,color in [(1.06,.084,.075,oak),(.49,.047,.044,iron)]:
        m.box((a+b)*.5+[0,y-h*.5,0],length,h,w,color,d/length)
    for t in range(1,int(np.ceil(length/3.4))):
        newel(m,*(a+d*(t/np.ceil(length/3.4))),level)

lamp=np.array([-352.51,68.588,-559.80])
def palms(m,level):
    x,y,z=m.v.T
    # Move both ends of the stringers, including the low-detail versions.
    tip=np.abs(x+352.5091)<.001
    shoulder=np.abs(x+348.3891)<.001
    for side,end in [(-560.12,(-352.751,-559.8884)),(-555.88,(-346.411,-554.9875))]:
        s=tip&(np.abs(z-side)<.2)
        x[s]=end[0]
        z[s]+=end[1]-side
        if level==2:continue
        pole=(np.abs(x+345.14)<.3)&(np.abs(z-side)<.2)&(y>68.35)
        x[pole]+=(345.23764 if side<-558 else 345.02902)-344
        z[pole]+=(-.00367 if side<-558 else .004)
        q=lamp if side<-558 else np.array([-346.411,68.588,-554.9875])
        join(m,np.array([-344.,68.588,side]),q,level)
    # Project the last straight rails a few millimetres into their posts.
    x[shoulder]=np.where(y[shoulder]>68.35,-344.013,-344.)
    # Avoid coincident beam endcaps where the girders meet.
    starts=([6448,6464],[3424,3436],[])[level]
    for t in starts:
        indices=np.unique(m.t[t:t+(16 if level==0 else 12)])
        mask=indices[shoulder[indices]]
        assert len(mask)>0 and y[mask].max()<68.35
        x[mask]+=.018
        y[mask]=67.878+(y[mask]-67.878)*.96

def relocate(m):
    v=m.v+m.origin
    p=np.array([-350.4491,68.588,-556.02])
    pick=np.all(abs(v-(p+[0,.77,0]))<[.29,.86,.29],axis=1)
    assert pick.sum() in (852,336)
    assert np.all(np.ptp(pick[m.t].astype(int),axis=1)==0)
    m.v[pick]+=lamp-p

def end_frame(m,level,is_kite):
    x,y,z=m.v.T
    tip=(abs(x-1517)<.01)&(y>145)
    x[tip]-=np.where(y[tip]>146.6,2.091,2.015)
    # Preserve one full bay before each end post.
    base,shift=(1514.491,1.07) if is_kite else (1514.632,1.055)
    pole=(abs(x-base)<.067)&(y>146)&(z>800)
    x[pole]-=shift
    z[pole]+=shift*(.00589 if is_kite else -.02333)
    for u in ([904.812,911.186] if is_kite else [828.571,833.451]):
        newel(m,1514.899,146.62,u,level)

def feeder(m,level,pools):
    x,y,z=m.v.T
    end=x.max()
    tip=(abs(x-end)<.002)
    assert len(np.unique(z))>1
    x[tip]-=np.where(y[tip]>68.45,1.196,1.116)
    center=(z.max()+z.min())/2
    for side in [-3.05,3.05]:
        newel(m,end-1.206,68.5,center+side,level)
    if pools:
        for side in [-835.05,-828.95]:
            a=(np.abs(x-876.629)<.1)&(np.abs(z-side)<.2)
            edge=885.989+(846.98047-885.989)*(side+959.60315)/(959.60315-369.47345)
            x[a]+=edge+.089-876.629

cases=[(1946381194,relocate),(153773906,relocate),(1873145784,relocate)]
for i,r in scene.items():
    name=r['path']
    level=r['lod'][0][1] if r['lod'] else 0
    if name.startswith('The Undermarket/Along the open palms frames'):
        cases.append((i,lambda m,l=level:palms(m,l)))
    if name.startswith(('Moth House/Kite bridge frames','Moth House/Paper stair around the rib frames')):
        cases.append((i,lambda m,l=level,k='Kite' in name:end_frame(m,l,k)))
    if any(name.startswith('Windward/Feeder '+part+' frames') for part in ['REEF','DRAFT','POOLS','CLAY','BELL']):
        cases.append((i,lambda m,l=level,p='POOLS' in name:feeder(m,l,p)))
assert len(cases)==27
with open(out/'rails-before.bin','wb') as before,open(out/'rails-after.bin','wb') as after:
    added=0
    for i,action in cases:
        m=Mesh(i)
        action(m)
        if not m.finish():continue
        dump(before,i,m.old,m.faces)
        dump(after,i,m.v,m.t)
        added+=len(m.t)-len(m.faces)
print('Added triangles across all levels',added)
def audit(stage):
    path=out/('rails-'+stage)
    subprocess.run(['dotnet',root/'bin/Release/net10.0/SurfaceReview.dll',path.with_suffix('.bin'),path.with_suffix('.tsv')],check=True)
    return {(int(row['mesh']),*sorted((int(row['face_a']),int(row['face_b'])))) for row in csv.DictReader(open(path.with_suffix('.tsv'),encoding='utf-8-sig'),delimiter='\t')}
old=audit('before')
new=audit('after')
print('New contacts',len(new-old),sorted(new-old)[:8])
assert not new-old
save('--apply' in sys.argv)

