"""Fit five known approaches to the surveyed landing boundaries, from Nightjar.
Run with the original survey. --apply is gated on a before/after triangle audit.
"""
from pathlib import Path
import re, json, struct, csv, subprocess, sys
import numpy as np

root = Path('Tools/SurfaceReview')
out = root/'Output'
sources = {i:s for s in map(json.loads,open(out/'source.jsonl')) for i in s['ids']}
scene = {r['id']:r for r in map(json.loads,open(out/'renderers.jsonl'))}
pairs = {471770451:1671877454, 347838439:2141038854, 495600663:2141038854,
         2117433724:2141038854, 1854969466:962694163}
edits = {}
limits = {}

def survey(i):
    assert scene[i]['matrix']==[1,0,0,0,0,1,0,0,0,0,1,0]
    with open(out/'source.bin','rb') as f:
        f.seek(sources[i]['offset'])
        _,n,m=struct.unpack('<iii',f.read(12))
        return np.fromfile(f,'<f4',3*n).reshape(-1,3), np.fromfile(f,'<u4',m).reshape(-1,3)

def fit(i, v, pts, tris):
    # Copy both ends of the actual slant at the palms, starting the
    # fan earlier so the short side still has a full panel of boards.
    x,y,z=v.T
    if i==2117433724:
        assert np.sum(z==843)==24 and np.max(y[z==843])==np.float32(146.62)
        y[z==843]-=.055  # buried starter plate, flush at the toe of the climb
        return
    if i==471770451:
        a,b=pts[tris[669,[0,2]]].astype(float)
        shoulder=(x==np.float32(-348.3891))
        assert shoulder.sum()==16 and a[2]<b[2]
        x[shoulder]=-344
        end=(x==np.float32(-352.5091))
        sign=-1
    elif i==1854969466:
        a,b=pts[tris[10978,[0,2]]].astype(float)
        end=(x==np.float32(876.629))
        sign=-1
    else:
        end=(x==1517)&(y>145)
        edge=pts[(pts[:,0]==1515)&(pts[:,1]==np.float32(146.62))]
        a,b=edge[edge[:,2].argmin()].astype(float),edge[edge[:,2].argmax()].astype(float)
        sign=1
    assert end.sum()==24 and a[1]==b[1]==y[end].max()
    zz=z[end].astype(float)
    if i==471770451:
        zz=a[2]+(b[2]-a[2])*(zz-zz.min())/np.ptp(zz)
        z[end]=zz
    t=(zz-a[2])/(b[2]-a[2])
    assert min(t)>=0 and max(t)<=1
    bearing=(y[end].max()-y[end])/np.ptp(y[end])
    line=a[0]+(b[0]-a[0])*t
    if i==1854969466:
        # Round toward the approaching span so the arterial never loses
        # a sliver of its surface at float32 precision (one ULP < 0.07 mm).
        f=line.astype('<f4')
        line=np.where(f<line,np.nextafter(f,np.float32(np.inf)),f)
    x[end]=line+sign*.025*bearing

def adjust_attributes(i, before, a, ix):
    v=a[:,:3]
    changed=np.any(v!=before,axis=1)
    def normals(q):
        p,q,r=q[ix].astype(float).transpose(1,0,2)
        n=np.cross(q-p,r-p)
        return n/np.linalg.norm(n,axis=1)[:,None]
    old,new=normals(before),normals(v)
    faces=np.any(changed[ix],axis=1)
    assert np.all(np.sum(old[faces]*new[faces],axis=1)>.23)
    for tri,n in zip(ix[faces],new[faces]):
        a[tri,3:6]=n
    if a.shape[1]!=11 or i==2117433724:
        return
    # Retain the board count at the unchanged section. Project the last
    # boards along the run so diagonal end cuts cross the timber cleanly.
    sign=-1 if i==471770451 else 1
    anchor=len(a)-(80 if i==471770451 else 64)
    anchor+=10
    x0=before[anchor,0]
    q0=a[anchor,8]
    for s in range(len(a)-64,len(a)-32,16):
        for k in (s+4,s+12):
            if changed[k:k+4].any():
                assert np.all(a[k:k+4,10]==43)
                length=np.linalg.norm(v[k+2]-v[k+1])
                a[k:k+4,9]=length
                a[k+2:k+4,7]=length
        ids=np.arange(s+8,s+12)[changed[s+8:s+12]]
        assert np.all(a[ids,10]==42)
        a[ids,8]=q0+sign*(v[ids,0]-x0)/.258
        if i==471770451:
            a[ids,7]=-555.88-v[ids,2]
            a[ids,9]=4.24
            last=ids[v[ids,0]<-345]
            if not len(last): continue
            a[last,7]=v[last,2].max()-v[last,2]
            a[last,9]=np.ptp(v[last,2])

def bounds(updated,new):
    lo,hi=new.min(0).astype(float),new.max(0).astype(float)
    for key,values in [(b'Center',(lo+hi)/2),(b'Extent',(hi-lo)/2+.00013)]:
        vec=(', '.join(f'{k}: {val:.10g}' for k,val in zip('xyz',values))).encode()
        updated,n=re.subn(rb'(m_'+key+rb': \{)[^}]+',lambda m:m[1]+vec,updated)
        assert n==2
    return updated

def dump(f,i,v,ix,p,t):
    f.write(struct.pack('<iii',i,len(v)+len(p),ix.size+t.size))
    f.write(v.astype('<f4').tobytes()+p.tobytes()+ix.tobytes()+(t+len(v)).astype('<u4').tobytes())

with open(out/'fit-before.bin','wb') as before, open(out/'fit-after.bin','wb') as after:
    for i,j in pairs.items():
        v,ix=survey(i)
        p,t=survey(j)
        assert sources[i]['ids']==[i] and str(scene[i]['local'])=='4300000'
        path=Path(scene[i]['asset'])
        raw=path.read_bytes()
        assert scene[i]['guid'] in Path(str(path)+'.meta').read_text()
        assert raw.count(b'--- !u!')==1 and b'--- !u!43 &4300000' in raw
        idx=np.frombuffer(bytes.fromhex(re.search(rb'm_IndexBuffer: (\w+)',raw)[1].decode()),'<u2')
        assert np.array_equal(idx,ix.ravel())
        h=re.search(rb'_typelessdata: (\w+)',raw)
        a=np.frombuffer(bytearray.fromhex(h[1].decode()),'<f4').reshape(len(v),-1)
        assert a.shape[1] in (7,11)
        if i==1854969466:
            far=v[:,0]>1445
            assert far.sum()==24 and np.all(np.abs(a[far,0]-v[far,0])<1.11)
            v[far,0]=a[far,0] # preserve the separate Windward bearing
        new=v.copy()
        fit(i,new,p,t)
        if np.array_equal(a[:,:3],new):
            print(i,'already fitted')
            continue
        assert np.array_equal(a[:,:3],v),path
        a[:,:3]=new
        adjust_attributes(i,v,a,ix)
        # Restrict the arterial test to the joint plus a generous margin.
        near=(v[:,0]<900) if i==1854969466 else np.ones(len(v),bool)
        clip=np.all((p[t].max(1)>=v[near].min(0)-10)&(p[t].min(1)<=v[near].max(0)+10),axis=1)
        assert clip.any()
        limits[i]=len(ix)
        dump(before,i,v,ix,p,t[clip])
        dump(after,i,new,ix,p,t[clip])
        updated=raw[:h.start(1)]+a.tobytes().hex().encode()+raw[h.end(1):]
        updated=bounds(updated,new)
        edits[path]=(raw,updated)
# The eased grades retain a different, denser triangulation along slopes.
# Remap only those vertices literally shared with the affected deck ends.
grades=Path('Assets/Nightjar/Keelhouse/Evenfall/Grades.asset')
original=grades.read_bytes()
result=original
for i,local,count in [(471770451,-3916587811750985238,40),
                      (495600663,1643183355574579460,24),
                      (2117433724,-7439636331532108492,24)]:
    deck,_=survey(i)
    new=deck.copy()
    fit(i,new,*survey(pairs[i]))
    lut={tuple(a):b for a,b in zip(deck,new) if not np.array_equal(a,b)}
    marker=b'--- !u!43 &'+str(local).encode()+b'\n'
    assert original.count(marker)==1
    part=original.split(marker)[1].split(b'--- !u!')[0]
    assert b'm_IndexFormat: 0' in part and b'm_BakedTriangleCollisionMesh: \n' in part
    h=re.search(rb'_typelessdata: (\w+)',part)
    v=np.frombuffer(bytearray.fromhex(h[1].decode()),'<f4').reshape(-1,3)
    assert len(v)==int(re.search(rb'm_VertexCount: (\d+)',part)[1])
    ix=np.frombuffer(bytes.fromhex(re.search(rb'm_IndexBuffer: (\w+)',part)[1].decode()),'<u2').reshape(-1,3)
    moved=np.array([lut.get(tuple(x),x) for x in v],dtype='<f4')
    n=np.sum(np.any(moved!=v,axis=1))
    if not n:
        final=set(map(tuple,lut.values()))
        assert sum(tuple(x) in final for x in v)==count
        continue
    assert n==count
    def area(q):
        a,b,c=q[ix].astype(float).transpose(1,0,2)
        return np.cross(b-a,c-a)
    affected=np.any(np.any(moved!=v,axis=1)[ix],axis=1)
    assert np.all(np.sum(area(v)*area(moved),axis=1)[affected]>0)
    body=bounds(part[:h.start(1)]+moved.tobytes().hex().encode()+part[h.end(1):],moved)
    result=result.replace(marker+part,marker+body,1)
    print('Matched grade',local,n)
if original!=result:
    edits[grades]=(original,result)
if limits:
    for stage in ['before','after']:
        name=out/('fit-'+stage)
        subprocess.run(['dotnet',root/'bin/Release/net10.0/SurfaceReview.dll',name.with_suffix('.bin'),name.with_suffix('.tsv')],check=True)
        counts=dict.fromkeys(limits,0)
        for row in csv.DictReader(open(name.with_suffix('.tsv'),encoding='utf-8-sig'),delimiter='\t'):
            i=int(row['mesh'])
            if min(int(row['face_a']),int(row['face_b']))<limits[i]:
                counts[i]+=1
        print(stage,counts)
        if stage=='after':
            assert not any(counts.values())
        else:
            assert all(counts.values())
if edits and '--apply' in sys.argv:
    assert all(path.read_bytes()==old for path,(old,new) in edits.items())
    for path,(old,new) in edits.items():
        path.write_bytes(new)
        print('Fitted',path)

