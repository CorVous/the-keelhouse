"""Match KeelDistant input geometry and measure footprint loss in mesh-local space.
This estimates eligibility. Build hooks and visibility still require Unity verification.
"""
import os
os.environ['OPENBLAS_NUM_THREADS']='1'
from pathlib import Path
import csv,struct,collections,json,gzip,hashlib
import numpy as np
root=Path('Tools/SurfaceReview/Output')
table=Path('Tools/Seventh/Distant.indices.gz')
renders={r['id']:r for r in map(json.loads,open(root/'renderers.jsonl',encoding='utf8'))}
by_hash=collections.defaultdict(list)
for s in map(json.loads,open(root/'source.jsonl',encoding='utf8')):
    by_hash[s['sha']].append(s)
out=root/'distant'
out.mkdir(exist_ok=True)
records=total=matched=0
substitutes={}
with gzip.open(table,'rb') as f,open(root/'source.bin','rb') as source,open(out/'sub.bin','wb') as dest,open(root/'distance.tsv','w',encoding='utf8',newline='') as stats:
    w=csv.writer(stats,delimiter='\t')
    w.writerow(['id','level','triangles','kept','ratio','max_edge_loss_m','degenerate','asset','path'])
    assert f.read(4)==b'NJD1'
    records=struct.unpack('<I',f.read(4))[0]
    for i in range(records):
        n,count,length=struct.unpack('<III',f.read(12))
        key=f.read(32).hex()
        width=2 if n<=65535 else 4
        ix=np.frombuffer(f.read(length*width),dtype='<u2' if width==2 else '<u4').astype('<u4',copy=False)
        if key not in by_hash:continue
        matched+=1
        assert len(ix)==length and ix.max()<n and length%3==0
        s=by_hash[key][0]
        source.seek(s['offset'])
        assert struct.unpack('<III',source.read(12))==(s['n'],n,count)
        verts=source.read(12*n)
        original=source.read(count*4)
        assert hashlib.sha256(verts+original).hexdigest()==key
        xyz=np.frombuffer(verts,dtype='<f4').reshape(-1,3)
        old=xyz[np.frombuffer(original,dtype='<u4')]
        new=xyz[ix]
        edge=np.maximum(new.min(0)-old.min(0),old.max(0)-new.max(0))
        tri=new.reshape(-1,3,3)
        deg=int((np.sum(np.cross(tri[:,1]-tri[:,0],tri[:,2]-tri[:,0])**2,axis=1)<1e-15).sum())
        ids=[]
        for mesh in by_hash[key]:
            for rid in mesh['ids']:
                r=renders[rid]
                if r['zone']<0:level='distance'
                elif r['lod'] and all(l[1]>0 for l in r['lod']):level='native'
                else:continue
                m=np.array(r['matrix']).reshape(3,4)[:,:3]
                delta=float(np.max(edge*np.linalg.norm(m,axis=0)))
                w.writerow([rid,level,count//3,length//3,round(length/count,4),round(delta,5),deg,r['asset'],r['path']])
                ids.append(rid)
                total+=1
        if ids:
            offset=dest.tell()
            dest.write(struct.pack('<III',i,n,length))
            dest.write(verts)
            dest.write(ix)
            substitutes[i]=dict(n=i,offset=offset,faces=length//3,ids=ids,lo=new.min(axis=0).tolist(),hi=new.max(axis=0).tolist())
    assert not f.read(1)
(out/'sub.jsonl').write_text(''.join(json.dumps(s)+'\n' for s in substitutes.values()),encoding='utf8')
print(f'{matched}/{records} matched source shapes, {total} potential distant renderer instances')

