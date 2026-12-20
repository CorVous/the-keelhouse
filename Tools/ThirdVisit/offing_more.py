"""Audit independent poses at desktop resolution, plus 2x2 box-filtered comparisons."""
from offing_load import *
def parse(f):
 return list(csv.DictReader(f.read_text(encoding='utf-8-sig').splitlines(),delimiter='\t'))
def ints(f):return [{k:int(v) for k,v in r.items()} for r in parse(f)]
p=load('Edges',['Skyline','SkylineViews','Edges'],540)
assert read(p/'Skyline.tsv')==read(e/'Verify'/'Skyline.tsv')
rows=parse(p/'Edges.tsv')
keys={(int(r['district']),int(r['direction']),int(r['pass'])) for r in rows}
inventory={a['district']:a for a in ints(p/'Skyline.tsv')}
assert len(rows)==len(keys)==180 and keys=={(i,d,k) for i in inventory for d in range(5) for k in (0,1)}
assert all(int(r['range'])==inventory[int(r['district'])]['near' if r['pass']=='0' else 'far'] for r in rows)
assert all(r['control']=='0' for r in rows)
for k in ('pixels540','pixels1080'):
 x=[int(r[k]) for r in rows]
 print(k,sum(x),'maximum',max(x),'above 120',sum(a>120 for a in x))
worst=sorted(rows,key=lambda r:-int(r['pixels540']))
for r in worst[:4]:print(list(r.values()))
save(e/'Additional.tsv',[list(worst[0])]+[list(r.values()) for r in worst])
for f in (t/'Output'/'OffingEdges').glob('*.jpg'):
 shutil.copyfile(f,p/f.name)

