"""Pack a reproducible KeelDistant table. Retain the original for A/B tests."""
import csv, gzip, hashlib, json, struct, array, sys
from pathlib import Path
assert sys.byteorder=='little'
base=Path('Tools/SurfaceReview')
out=base/'Output'
original=Path('Tools/Seventh/Distant.indices.gz')
target=base/'Connected.indices.gz'
def records(path):
    with gzip.open(path,'rb') as f:
        assert f.read(4)==b'NJD1'
        result={}
        for _ in range(struct.unpack('<I',f.read(4))[0]):
            n,m,k=struct.unpack('<III',f.read(12))
            sha=f.read(32)
            ids=array.array('H' if n<=65535 else 'I')
            ids.frombytes(f.read(k*ids.itemsize))
            assert len(ids)==k and k%3==0 and max(ids)<n and sha not in result
            result[sha]=(n,m,ids)
        assert not f.read()
    return result
source={bytes.fromhex(x['sha']):x for x in map(json.loads,open(out/'source.jsonl'))}
orig=records(original)
revised=dict(orig)
added=0
with (out/'islands.bin').open('rb') as f,(out/'source.bin').open('rb') as meshes:
    while key:=f.read(32):
        n,m,k=struct.unpack('<III',f.read(12))
        ids=array.array('I')
        ids.fromfile(f,k)
        a,b,before=orig[key]
        assert (n,m)==(a,b) and len(before)<k<=m and k%3==0
        assert before==ids[:len(before)] and max(ids)<n
        meshes.seek(source[key]['offset']+12)
        geometry=meshes.read(12*n+4*m)
        assert hashlib.sha256(geometry).digest()==key
        faces=set(struct.iter_unpack('<III',memoryview(geometry)[12*n:]))
        extra=ids[len(before):]
        assert all(t in faces for t in struct.iter_unpack('<III',extra))
        assert set(extra).isdisjoint(before)
        revised[key]=(n,m,array.array(before.typecode,ids))
        added+=len(extra)//3
assert added>0
with open(out/'candidate.gz','wb') as stream,gzip.GzipFile(fileobj=stream,filename='',mode='wb',mtime=0,compresslevel=6) as f:
    f.write(b'NJD1'+struct.pack('<I',len(revised)))
    for sha,(n,m,t) in sorted(revised.items()):
        f.write(struct.pack('<III',n,m,len(t))+sha+t.tobytes())
assert records(out/'candidate.gz')==revised
target.write_bytes((out/'candidate.gz').read_bytes())
print('records',len(revised),'changed',sum(v!=orig[k] for k,v in revised.items()),'added triangles',added,'size',target.stat().st_size)

