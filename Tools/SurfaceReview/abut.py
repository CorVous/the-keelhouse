"""Join the flat outer span to the matching caisson sill, including collider vertices.
Only the five known, level Windward ends use this construction. Refuse other formats.
Run from Nightjar. Keep the pre-edit inventory until the comparison finishes.
"""
from pathlib import Path
import binascii,struct,sys,re,json,hashlib
out=Path('Tools/SurfaceReview/Output')
data={i:s for s in map(json.loads,open(out/'source.jsonl')) for i in s['ids']}
names={r['path']:r for r in map(json.loads,open(out/'renderers.jsonl'))}
edits={}
def read(asset):
    raw=asset.read_bytes()
    def item(field):
        return re.search(rb'(?m)^ +'+field+rb': ([^\r\n]+)',raw)[1]
    assert item(b'm_IndexFormat')==b'0'
    n=int(item(b'm_VertexCount'))
    idx=[v[0] for v in struct.iter_unpack('<H',binascii.unhexlify(item(b'm_IndexBuffer')))]
    buf=bytearray(binascii.unhexlify(item(b'_typelessdata')))
    stride=len(buf)//n
    assert n*stride==len(buf) and stride>=12
    xyz=[struct.unpack_from('<fff',buf,i*stride) for i in range(n)]
    return raw,idx,buf,stride,xyz
def write_dump(f,rid,points,idx):
    f.write(struct.pack('<iii',rid,len(points),len(idx)))
    for p in points:f.write(struct.pack('<fff',*p))
    f.write(struct.pack('<%dI'%len(idx),*idx))
with open(out/'joins-before.bin','wb') as before,open(out/'joins-after.bin','wb') as after:
    for tag in ['REEF','DRAFT','POOLS','CLAY','BELL']:
        a=names['Windward/Feeder '+tag+' deck']
        b=names['Windward/'+tag+' passage deck']
        assert a['matrix']==b['matrix']==[1,0,0,0,0,1,0,0,0,0,1,0]
        assert a['asset'].endswith('/Feeder '+tag+' deck.asset')
        assert data[a['id']]['ids']==[a['id']]
        path=Path(a['asset'])
        raw,idx,buf,stride,xyz=read(path)
        _,other,_,_,pts=read(Path(b['asset']))
        edge=min(x for x,y,z in pts)
        end=max(x for x,y,z in xyz)
        assert len(xyz)==176 and stride==28 and len(idx)==240
        assert len(pts)==96 and len(other)==120
        if abs(end-edge-.025)<.00025:
            assert max(x for x,y,z in xyz if y==68.5)==edge
            write_dump(after,a['id'],xyz+pts,idx+[i+len(xyz) for i in other])
            continue
        assert abs(end-edge-1.1)<.001 or end==edge
        tip=[i for i,p in enumerate(xyz) if p[0]==end]
        sill=[p for p in pts if p[0]==edge]
        assert len(tip)==24 and max(xyz[i][1] for i in tip)==max(p[1] for p in sill)==68.5
        assert min(p[2] for p in sill)<min(xyz[i][2] for i in tip)
        assert max(p[2] for p in sill)>max(xyz[i][2] for i in tip)
        assert max(x for x,y,z in xyz if x!=end)<edge
        # The deck and its MeshCollider share this asset. Every split normal at
        # the end must move by the same amount. Keep the XYZ of the sill bit exact.
        joined=[i+len(xyz) for i in other]
        write_dump(before,a['id'],xyz+pts,idx+joined)
        updated=xyz.copy()
        for i in tip:
            # A small bevel carries the hidden end 25 mm under the sill.
            # This prevents the two internal vertical caps sharing a plane.
            x=edge+.025*(68.5-xyz[i][1])/1.1
            x=struct.unpack('<f',struct.pack('<f',x))[0]
            updated[i]=(x,xyz[i][1],xyz[i][2])
            struct.pack_into('<f',buf,i*stride,x)
        write_dump(after,a['id'],updated+pts,idx+joined)

        sha=hashlib.sha256(b''.join(struct.pack('<fff',*p) for p in xyz)+struct.pack('<240I',*idx)).hexdigest()
        assert sha==data[a['id']]['sha']
        revised,n=re.subn(rb'(_typelessdata: )[0-9a-fA-F]+',lambda m:m[1]+binascii.hexlify(buf),raw)
        assert n==1
        # Round the new AABB outward by one float unit at this map scale.
        left=min(p[0] for p in updated)
        right=max(p[0] for p in updated)
        for key,val in [('Center',(left+right)*.5),('Extent',(right-left)*.5+.00013)]:
            revised,n=re.subn(rb'(m_'+key.encode()+rb': \{x: )[^,]+',lambda m:m[1]+format(val,'.10g').encode(),revised)
            assert n==2
        edits[path]=revised
        print(tag, 'final x',edge,'trim',end-edge)
if '--apply' in sys.argv:
    for path,content in edits.items():path.write_bytes(content)
    print('Wrote',len(edits),'assets')
else:print('Would update',len(edits),'assets')

