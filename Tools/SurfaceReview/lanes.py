"""Extract three walking lines along each recognizable four-sided span.
Read the latest mesh snapshot, including the actual flares. Write short runs for
the physics editor pass, and an unrounded copy of the cross sections for review.
"""
import collections,csv,json,struct
from pathlib import Path
import numpy as np

root=Path('Tools/SurfaceReview/Output/current')
sources={i:m for m in map(json.loads,open(root/'source.jsonl')) for i in m['ids']}
total=0
count=0
regions=collections.Counter()
with open(root/'source.bin','rb') as mesh,open(root/'lanes.tsv','w',encoding='utf8',newline='') as f:
    w=csv.writer(f,delimiter='\t',lineterminator='\n')
    w.writerow(['route','section','lane','ax','ay','az','bx','by','bz','path'])
    for r in map(json.loads,open(root/'renderers.jsonl')):
        i=r['id']
        if i not in sources or r['zone']<0 or any(l[1]>0 for l in r['lod']):continue
        s=sources[i]
        if s['faces']<16 or s['faces']%8 or s['faces']>4096:continue
        mesh.seek(s['offset'])
        k,n,m=struct.unpack('<iii',mesh.read(12))
        if n!=(s['faces']+8)*2:continue
        v=np.fromfile(mesh,'<f4',n*3).reshape(n,3)
        t=np.fromfile(mesh,'<u4',m).reshape(-1,3)
        if not np.array_equal(t[:-8].reshape(-1,8,3)[:,4:6],np.array([[8,9,10],[8,10,11]])+16*np.arange(len(t)//8-1)[:,None,None]):continue
        if not np.allclose(v[10:-32:16][:-1],v[9:-32:16][1:],rtol=0,atol=.0005):continue
        mat=np.array(r['matrix']).reshape(3,4)
        v=v@mat[:,:3].T+mat[:,3]
        spans=v[:-32].reshape(-1,16,3)[:,8:12]
        if np.min(np.linalg.norm(spans[:,1]-spans[:,0],axis=1))<1.18:continue
        if np.max(abs(spans[:,1,1]-spans[:,0,1]))>.02:continue
        regions[r['path'].split('/')[0]]+=1
        for j,(a,b,c,d) in enumerate(spans):
            # Interpolate on the real diagonal (a-c), so splayed elbows and
            # variable slope remain on the tessellated top face in both halves.
            for lane,u in [(-1,.23),(0,.50),(1,.77)]:
                p=a+(b-a)*u
                q=d+(c-d)*u
                mid=a+(c-a)*u
                for side,(start,end) in enumerate([(p,mid),(mid,q)]):
                    run=np.linalg.norm((end-start)[[0,2]])
                    if run<.005:continue
                    if lane==0:
                        total+=run
                        count+=1
                    w.writerow([i,2*j+side,lane,*map(lambda x:f'{x:.8f}',[*start,*end]),r['path']])
print(sum(regions.values()),'meshes',count,'half-spans',round(total,1),'m at center',regions)

