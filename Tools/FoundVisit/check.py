"""Validate placements against source mesh data and read the complete installer buffer."""
import numpy as np, csv,re,struct,json
from pathlib import Path
base=Path('Tools/FoundVisit')
def rd(p):return list(csv.reader(open(p,encoding='utf-8-sig'),delimiter='\t'))
def readmodel():
 views=rd(base/'Views.tsv')[1:]
 assert len(views)==61
 trades=rd('Tools/Emblems/Trades.tsv')
 with open(base/'Found.bin','rb') as f:
    assert struct.unpack('<i',f.read(4))[0]==len(views)
    for i,row in enumerate(views):
        name=f.read(f.read(1)[0]).decode()
        *p,n,k=struct.unpack('<3fii',f.read(20))
        v=np.fromfile(f,'<f4',3*n).reshape(-1,3)
        f.seek(3*n,1)
        t=np.fromfile(f,'<u2',k).reshape(-1,3)
        assert n<65536 and t.max()<n and np.isfinite(v).all()
        a,b,c=v[t].transpose(1,0,2)
        assert (np.linalg.norm(np.cross(b-a,c-a),axis=1)>1e-9).all(),name
        if i<32:
            assert row[0]==trades[i][0] and row[-1].endswith(trades[i^1][0]+' ('+trades[i^1][1]+')')
        elif i<44:
            label='Wash Lace upstairs '+row[0].split(' / ')[-1]+' pieces'
            root=Path('Assets/Nightjar/Keelhouse')
            path=next(path for d in ('Outer Works','Spool','Winnow') if (path:=root/d/(label+'.asset')).exists())
            text=path.read_text()
            count=int(re.search(r'm_VertexCount: (\d+)',text)[1])
            raw=bytes.fromhex(re.search(r'_typelessdata: (\w+)',text)[1])
            m=np.ndarray((count,3),'<f4',buffer=raw,strides=(len(raw)//count,4))-p
            # Turned post shaft immediately above and below the bracket centre.
            for y,r in ((.173,.109),(1.03,.073)):
                assert ((np.abs(m[:,1]-y)<.001)&(np.abs(np.linalg.norm(m[:,[0,2]],axis=1)-r)<.001)).sum()>=8,label
    assert not f.read()
 print('Read 61 binary settings. Verified 32 receiving marks and 12 original lamp shafts.')
def tables():
 selected=json.loads((base/'Worktops.json').read_text())
 names={r[0] for r in selected.values()}
 data=Path('Tools/SurfaceReview/Output/current')
 streams={j:src for src in map(json.loads,open(data/'source.jsonl')) for j in src['ids']}
 with open(data/'source.bin','rb') as f:
    for r in map(json.loads,open(data/'renderers.jsonl')):
        if r['path'] not in names:continue
        f.seek(streams[r['id']]['offset'])
        _,n,k=struct.unpack('<iii',f.read(12))
        v=np.fromfile(f,'<f4',3*n).reshape(-1,3)
        m=np.array(r['matrix']).reshape(3,4)
        v=v@m[:,:3].T+m[:,3]
        a=v[np.fromfile(f,'<u4',k).reshape(-1,3)]
        for j,row in selected.items():
            if r['path']!=row[0]:continue
            q=np.array(row[1])
            h=a[np.max(abs(a[:,:,1]-q[1]),axis=1)<.001]-q
            t=np.roll(h,1,axis=1)
            sides=h[:,:,0]*t[:,:,2]-h[:,:,2]*t[:,:,0]
            assert np.any(((sides.min(1)>=-1e-6)|(sides.max(1)<=1e-6))&(np.abs(sides.sum(1))>.00001)),j
        names.remove(r['path'])
 assert not names,names
 print('Verified 17 placement centres in scene survey.')
if __name__=='__main__':
 readmodel()
 if Path('Tools/SurfaceReview/Output/current/source.bin').exists():tables()
