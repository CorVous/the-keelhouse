"""Baseline survey. Use just DRAFT 1 for diagnosis, reserve the remaining galleries."""
from pathlib import Path
import sys,numpy as np,collections
from silk import close,facing
o=Path(__file__).resolve().parent/'Output'/sys.argv[1]
def read(tag):
    dt=np.dtype([('id','<i4'),('pos','3<f4'),('n','3<f4'),('rgba','4u1'),('uv','4<f4')])
    return np.fromfile(o/(tag+'.bin'),dt).reshape(-1,3)
def inspect(tag):
    v=read(tag)
    xyz=v['pos'].astype(float)
    n,area=facing(xyz)
    color=v['rgba'][:,0]
    matches=close(xyz,xyz,True)
    rows=[]
    for i,j in matches:
        if n[i]@n[j]<0:continue
        a,b=(i,j) if area[i]>=area[j] else (j,i)
        rows.append([a,b,*color[a].tolist(),*color[b].tolist(),float(area[a]/2),float(area[b]/2),*xyz[b].mean(0).tolist()])
    print(tag,'pairs',len(matches),'same-facing',len(rows),'contrasting',sum(x[2:6]!=x[6:10] for x in rows))
    print(collections.Counter(tuple(x[2:10]) for x in rows).most_common(5))
    return rows
if __name__=='__main__':
    for key in ['Gallery DRAFT 1','Gallery DRAFT 1 distant']:
        rows=inspect(key)
        (o/(key+' pairs.tsv')).write_text('large\tsmall\tR\tG\tB\tA\tr\tg\tb\ta\tarea1\tarea2\tx\ty\tz\n'+''.join('\t'.join(map(str,r))+'\n' for r in rows),encoding='utf-8')

