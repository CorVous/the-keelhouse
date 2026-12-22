from pathlib import Path
import csv,shutil
t=Path(__file__).resolve().parent
p=t/'Output'/'WarpSight'
d=t/'Evidence'/'Warp'/'Sight'
d.mkdir(parents=True,exist_ok=True)
def read(q):return list(csv.DictReader(q.read_text(encoding='utf-8-sig').splitlines(),delimiter='\t'))
ranges=read(t/'Evidence'/'Rib'/'SavedRanges.tsv')
lookup={r['id']:r['group'] for r in ranges}
lookup.update({'Raft'+k:'Long view '+k for k in ('805','1382','1383')})
s=read(p/'Sight.tsv')
assert len(s)==340 and len({(r['id'],r['view'],r['from']) for r in s})==340
summary=[['id','group','district','faraway','max_near','max_far','sum_near','sum_far','residual']]
for id,name in lookup.items():
 g=[r for r in s if r['id']==id]
 assert len(g)==20 and all(r['name']==name for r in g)
 a,b=([int(r['signal']) for r in g if r['from'].endswith(side)] for side in ['Near','Far'])
 assert len(a)==len(b)==10
 summary.append([id,name,g[0]['owner'],sum(r['proxy_on']=='True' for r in g),max(a),max(b),sum(a),sum(b),max(int(r['restored']) for r in g)])
 print(*summary[-1])
 shutil.copy(p/(id+'Scene.jpg'),d/(id+'Scene.jpg'))
with (d/'Overview.tsv').open('w',newline='') as f:csv.writer(f,delimiter='\t',lineterminator='\n').writerows(summary)
shutil.copy(p/'Sight.tsv',d/'Sight.tsv')
shutil.copy(p.parent/'WarpSaved.txt',d/'Restore.txt')
