"""Index horizontal, shared-height conflicts in the offline survey for inspection."""
from pathlib import Path
from math import sqrt
import csv, json, mmap,struct
root=Path('Tools/SurfaceReview/Output')
rend={r['id']:r for r in map(json.loads,open(root/'renderers.jsonl',encoding='utf8'))}
maps={i:s for s in map(json.loads,open(root/'source.jsonl')) for i in s['ids']}
def shape(i,face,buf):
    if i not in maps:return None
    s=maps[i]
    _,n,count=struct.unpack_from('<iii',buf,s['offset'])
    assert 3*face<count
    start=s['offset']+12
    ids=struct.unpack_from('<iii',buf,start+n*12+face*12)
    m=rend[i]['matrix']
    def point(idx):
        x,y,z=struct.unpack_from('<fff',buf,start+idx*12)
        return [m[j]*x+m[j+1]*y+m[j+2]*z+m[j+3] for j in [0,4,8]]
    return [point(k) for k in ids]
def level(r):
    return 'distant' if r['zone']<0 or any(t[1]>0 for t in r['lod']) else 'near'
rows=[]
with open(root/'source.bin','rb') as f,mmap.mmap(f.fileno(),0,access=mmap.ACCESS_READ) as buf,open(root/'world.tsv',encoding='utf8') as src:
    for r in csv.DictReader(src,delimiter='\t'):
        if not r['path_b'] or float(r['peak_m2'])<.01 or not int(r['same']) or float(r['gap_m'])>1e-6:continue
        a,b=int(r['renderer_a']),int(r['renderer_b'])
        if a==b or level(rend[a])!='near' or level(rend[b])!='near':continue
        pa,pb=shape(a,int(r['face_a']),buf),shape(b,int(r['face_b']),buf)
        if not pa or not pb:continue
        y=[q[1] for q in pa+pb]
        if max(y)-min(y)>.0001:continue
        def up(t):
            u,v,w=t
            return (v[2]-u[2])*(w[0]-u[0])-(v[0]-u[0])*(w[2]-u[2])>0
        def slot(k):
            return (rend[k]['zone'],rend[k]['lod'])
        rows.append(dict(coupling='shared' if slot(a)==slot(b) else 'independent',winding='up' if up(pa) else 'down',**r))
rows.sort(key=lambda r:-float(r['peak_m2']))
with open(root/'joints.tsv','w',encoding='utf8',newline='') as f:
    w=csv.DictWriter(f,fieldnames=list(rows[0]),delimiter='\t')
    w.writeheader()
    w.writerows(rows)
print(len(rows),'primary renderer pairs with a horizontal peak hit of at least 0.01 m²')
for r in rows[:8]:print(r['coupling'],r['peak_m2'],r['path_a'][-48:],r['path_b'][-48:])

