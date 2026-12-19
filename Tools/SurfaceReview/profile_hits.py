"""Classify local coplanar candidates by footprint. Use after a source.bin self scan."""
from pathlib import Path
from itertools import groupby
import collections,json,struct
import numpy as np

p=Path("Tools/SurfaceReview/Output")
sources={m['n']:m for m in map(json.loads,open(p/'source.jsonl'))}
names={r['id']:r for r in map(json.loads,open(p/'renderers.jsonl'))}
def mesh(f,i):
    f.seek(sources[i]['offset'])
    k,n,m=struct.unpack('<iii',f.read(12))
    assert i==k
    return np.fromfile(f,'<f4',3*n).reshape(-1,3),np.fromfile(f,'<u4',m).reshape(-1,3)

def profile():
    rows=collections.Counter()
    with open(p/'source.bin','rb') as f,open(p/'self.tsv','rb') as t,open(p/'coverage.tsv','w',encoding='utf8') as o:
        next(t)
        o.write('source\tn\tarea\texact\tcontained\tidentical\tflat\topen\tpath\n')
        parsed=((int(s[0]),int(s[1]),int(s[2]),float(s[3]),float(s[4])) for s in (l.split(b'\t',5) for l in t if l.rstrip().endswith(b'same')))
        for i,lines in groupby(parsed,key=lambda a:a[0]):
            hits=np.array(list(lines))
            v,ix=mesh(f,i)
            a,b,c=v[ix].astype(float).transpose(1,0,2)
            norm=np.cross(b-a,c-a)
            area=np.linalg.norm(norm,axis=1)*.5
            ids=hits[:,1:3].astype(int)
            flat=np.all(np.max(abs(norm[ids]),axis=2)==area[ids]*2,axis=1)
            ratio=hits[:,3,None]/area[ids]
            exact=hits[:,4]<1e-7
            cover=exact&(ratio.max(1)>.999999)
            same=cover&(ratio.min(1)>.999999)
            stats=dict(n=len(hits),area=round(hits[:,3].sum(),4),exact=exact.sum(),contained=cover.sum(),identical=same.sum(),flat=flat.sum(),open=(~cover&exact).sum())
            rows.update(stats)
            path=names[sources[i]['ids'][0]]['path']
            o.write('\t'.join(map(str,[i,*stats.values(),path]))+'\n')
    print(rows)

if __name__=='__main__': profile()

