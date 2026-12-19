"""Extract the positions and topology shared by offline and build previews.
Requires numpy. Reads source assets without rewriting Unity serialization.
"""
import os
os.environ['OPENBLAS_NUM_THREADS']='1'
from pathlib import Path
import json, struct, re, hashlib, binascii, collections
import numpy as np
out=Path("Tools/SurfaceReview/Output")
assets=collections.defaultdict(dict)
for line in (out/'renderers.jsonl').read_text(encoding='utf8').splitlines():
    r=json.loads(line)
    if r['asset']:assets[r['asset']].setdefault(r['local'],[]).append(r['id'])
def parse(b):
    def get(name):
        start=b.index(name)+len(name)
        return b[start:b.index(b'\n',start)].strip()
    if int(get(b'm_MeshCompression:')):raise ValueError('packed')
    count=int(get(b'm_VertexCount:'))
    if not count:raise ValueError('empty')
    sub=b[b.index(b'm_SubMeshes:'):b.index(b'm_Shapes:')]
    if any(int(i) for i in re.findall(rb'(?:topology|baseVertex): (\d+)',sub)):raise ValueError('topology')
    dtype='<u4' if int(get(b'm_IndexFormat:')) else '<u2'
    ix=np.frombuffer(binascii.unhexlify(get(b'm_IndexBuffer:')),dtype=dtype).astype('<u4',copy=False)
    if len(ix)%3 or not len(ix) or int(ix.max())>=count or sum(map(int,re.findall(rb'indexCount: (\d+)',sub)))!=len(ix):raise ValueError('indices')
    channels=b[b.index(b'm_Channels:'):b.index(b'm_DataSize:')]
    attrs=[list(map(int,c)) for c in re.findall(rb'stream: (\d+)\s+offset: (\d+)\s+format: (\d+)\s+dimension: (\d+)',channels)]
    if not attrs or attrs[0]!=[0,0,0,3]:raise ValueError('position')
    sizes=(4,2,1,1,2,2,1,1,2,2,4,4)
    stride=max(offset+sizes[fmt]*dim for stream,offset,fmt,dim in attrs if not stream and dim)
    buf=binascii.unhexlify(get(b'_typelessdata:'))
    if len(buf)!=count*stride:raise ValueError('stride')
    xyz=np.ndarray((count,3),dtype='<f4',buffer=buf,strides=(stride,4)).copy()
    if not np.isfinite(xyz).all():raise ValueError('invalid coordinates')
    return xyz,ix
seen=0;triangles=0;skip=collections.Counter()
def source_order(p):
    return (not any(k in p for k in ('Market','Clock','Pier','Bridge','Zed/','Lockwater')),p)
with (out/'source.bin').open('wb') as w,(out/'source.jsonl').open('w',encoding='utf8') as index,(out/'skipped.tsv').open('w',encoding='utf8') as errs:
    for k,path in enumerate(sorted(assets,key=source_order)):
        requested=assets[path]
        found=set()
        with open(path,'rb') as f:
            key=None
            for line in f:
                if line.startswith(b'--- !u!'):
                    key=int(line.split(b'&')[-1]) if line.startswith(b'--- !u!43 &') else None
                    block=[]
                elif key in requested:
                    block.append(line)
                    if line.startswith(b'    _typelessdata:'):
                        found.add(key)
                        try:xyz,ix=parse(b''.join(block))
                        except (ValueError,IndexError,binascii.Error) as e:
                            skip[str(e)]+=1
                            print(path,key,e,sep='\t',file=errs)
                        else:
                            offset=w.tell()
                            digest=hashlib.sha256(xyz);digest.update(ix)
                            w.write(struct.pack('<iii',seen,len(xyz),len(ix)))
                            w.write(xyz);w.write(ix)
                            index.write(json.dumps(dict(n=seen,offset=offset,faces=len(ix)//3,sha=digest.hexdigest(),ids=requested[key],
                                lo=xyz.min(axis=0).tolist(),hi=xyz.max(axis=0).tolist()))+'\n')
                            seen+=1
                            triangles+=len(ix)//3
                        key=None;block=[]
                        if found==requested.keys():break
        for key in requested.keys()-found:
            skip['missing']+=1
            print(path,key,'missing',sep='\t',file=errs)
        if k%500==499:
            print(k+1,'files',seen,'meshes',triangles,'triangles',skip,flush=True)
            w.flush();index.flush()
print('total',seen,triangles,skip)

