"""Check exported world-space faces independently of the edit's mesh indices."""
from pathlib import Path
import sys, numpy as np
O=Path(__file__).parent/'Output'
mode=sys.argv[1]
assert mode in ('Test','Live')
rows=[]
def note(*a):
    rows.append('\t'.join(map(str,a)))
def load(tag):
    p=O/('Lark'+tag)
    mesh=np.fromfile(p.with_suffix('.bin'),'<f4').reshape(-1,3,3).astype(float)
    mesh-=[207.5,25,-3149]
    byname={x[6]:mesh[int(x[0]):int(x[1])] for x in (l.split('\t') for l in p.with_suffix('.tsv').read_text().splitlines()) if x[1]!=x[0]}
    pairs=[l.split('\t') for l in p.with_suffix('.hits').read_text().splitlines()]
    note(tag,len(mesh),len(pairs),sum(l[-1]=='False' for l in pairs),round(sum(float(l[2]) for l in pairs),4))
    if tag.startswith('Live'):
        assert p.with_suffix('.bin').read_bytes()==(O/('Lark'+tag.replace('Live','Test')+'.bin')).read_bytes()
    return byname
note('stage','triangles in bounds','overlaps','same direction','area sum m2')
for suffix in ('','Far'):
    a=load('Before'+suffix)
    b=load(mode+suffix)
    roof='Railspan 18' if suffix else 'Inverted hull lantern'
    def cover(data):
        m=data[roof]
        # Wide panels between the ribs, excluding the long ridge battens.
        u=m[(np.ptp(m[:,:,2],axis=1)>1.9)&(np.ptp(m[:,:,2],axis=1)<10.1)&(m[:,:,1].max(axis=1)>-.30)]
        assert len(u)==288,len(u)
        from collections import Counter
        keys=Counter(tuple(sorted(map(tuple,f))) for f in u)
        # Opposite skins have different diagonals. Test face planes at centre and every vertex.
        diffs=[]
        for i in range(0,len(u),4):
            n=np.cross(u[i,1]-u[i,0],u[i,2]-u[i,0]);n/=np.linalg.norm(n)
            diffs.extend(abs((u[i+2:i+4].reshape(-1,3)-u[i,0])@n))
        return np.min(diffs),np.max(diffs)
    before=cover(a);after=cover(b)
    assert before[1]<.0001 and .0419<after[0]<=after[1]<.0421
    note(roof,'thickness m',*[round(x,6) for x in after])
    # Count distinct posts at each original flight endpoint, including cross-mesh joins.
    def supports(data):
        keys=['Railspan 52','Railspan 33','Railspan 50','Railspan'] if suffix else ['Upper gates and bridge','Six tides stair','Swim walk','Bathing steps and sunshade']
        m=np.concatenate([data[key] for key in keys])
        d=np.ptp(m,axis=1)
        u=m[(abs(d[:,1]-1.14)<.0001)&(abs(d[:,0]-(.106 if suffix else .099))<.0001)&(d[:,2]<.0001)]
        c=(u.max(1)+u.min(1))*.5
        pts=[]
        for x,z in [(10.5,i) for i in (-17,-10,17,10)]+[(20.5,i+11.8*j) for i in (10,17.6) for j in range(6)]+[(25,124)]:
            if x!=10.5:z=-z
            for sign in (-1,1):
                n=((abs(c[:,0]-(x+sign*1.41))<.004)&(abs(c[:,2]-z)<.06)).sum()
                pts.append(n/4)
        return np.array(pts)
    before=supports(a);after=supports(b)
    assert np.all(before==2) and np.all(after==1),(before,after)
    note(roof,'paired posts',sum(before==2),sum(after==2),'single',sum(after==1))
    if suffix:
        for stage,data in [('before',a),('after',b)]:
            m=data['Railspan 52'];d=np.ptp(m,axis=1)
            u=m[(abs(m[:,:,1].mean(1)+3.4)<.003)&(d[:,1]<.0001)&(d[:,0]>14)]
            area=np.linalg.norm(np.cross(u[:,1]-u[:,0],u[:,2]-u[:,0]),axis=1).sum()/2
            note(stage,'deck m2',round(area,4))
            assert area>500 if stage=='before' else abs(area-300)<.001
    else:
        for key,count in zip(('Upper gates and bridge','Six tides stair','Bathing steps and sunshade'),(40,120,22)):
            def front(data):
                m=data[key];d=np.ptp(m,axis=1)
                def faces(x,y):return m[(abs(d[:,0]-x)<.0001)&(abs(d[:,1]-y)<.0001)&(d[:,2]<.0001)].mean(1)
                strip=faces(2.98,.054);wood=faces(3,.212)
                assert len(strip)==4*count
                # Find the outer edge closest to a riser in the corresponding height band.
                return np.sort(np.where(abs(strip[:,1,None]-wood[None,:,1])<.14,abs(strip[:,2,None]-wood[None,:,2]),999).min(1))[:2*count]
            start,end=front(a),front(b)
            assert max(start)<.0005 and min(end)>.0115 and max(end)<.0125,(key,min(end),max(end))
            note(key,count,'edge projection m',round(min(end),6),round(max(end),6))
print('\n'.join(rows))
(O/('LarkApproved.tsv' if mode=='Test' else 'LarkReport.tsv')).write_text('\n'.join(rows)+'\n',encoding='utf8')

