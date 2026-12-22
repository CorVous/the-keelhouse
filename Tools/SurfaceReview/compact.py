"""Reproduce KeelDistant.Compact geometry and first-use ordering for surface tests."""
from pathlib import Path
import numpy as np
import struct,json,gzip,hashlib
root=Path('Tools/SurfaceReview')
out=root/'Output/current'
lookup={item['sha']:item for item in map(json.loads,open(out/'source.jsonl'))}
seen=0
with gzip.open(root/'Connected.indices.gz','rb') as f,open(out/'source.bin','rb') as source,open(out/'reduced.bin','wb') as archive,open(out/'reduced.jsonl','w') as info:
    assert f.read(4)==b'NJD1'
    count=struct.unpack('<I',f.read(4))[0]
    for k in range(count):
        n,m,q=struct.unpack('<III',f.read(12))
        key=f.read(32).hex()
        stride=2 if n<=65535 else 4
        ix=np.frombuffer(f.read(q*stride),dtype='<u2' if stride==2 else '<u4')
        if key not in lookup:continue
        s=lookup[key]
        source.seek(s['offset'])
        assert struct.unpack('<iii',source.read(12))==(s['n'],n,m)
        v=np.fromfile(source,'<f4',n*3).reshape(-1,3)
        selected,first,inverse=np.unique(ix,return_index=True,return_inverse=True)
        order=np.argsort(first)
        remap=np.empty(len(order),dtype='<u4')
        remap[order]=np.arange(len(order))
        pts=v[selected[order]]
        indices=remap[inverse]
        assert np.array_equal(pts[indices],v[ix])
        digest=hashlib.sha256(pts)
        digest.update(indices)
        offset=archive.tell()
        archive.write(struct.pack('<iii',k,len(pts),len(indices)))
        archive.write(pts.tobytes()+indices.tobytes())
        seen+=1
        info.write(json.dumps(dict(n=k,offset=offset,faces=q//3,sha=digest.hexdigest(),ids=s['ids']))+'\n')
print(seen,'matching compact replacements out of',count)

