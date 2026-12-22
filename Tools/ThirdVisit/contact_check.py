from pathlib import Path
import shutil
t=Path(__file__).resolve().parent
o=t/'Output'
e=t/'Evidence'/'ContactRefresh'
e.mkdir(exist_ok=True)
def read(k):
    f=o/(k+'.tsv')
    rows=[s.split('\t') for s in f.read_text(encoding='utf-8-sig').splitlines()]
    shutil.copyfile(f,e/f.name)
    return rows
reg=read('CollisionList')
assert len(reg)==425 and all(x[4]=='active' for x in reg)
def measured(k):
    return {int(a[0]):list(map(int,a[1:])) for a in read(k)}
before,controls,after,retry=map(measured,['CollisionScan','CollisionControl','CollisionAfter','CollisionRetry'])
assert len(before)==len(after)==len(retry)==425
assert set(controls)=={i for i,v in before.items() if v[1]!=v[2]}
assert all(after[i]==controls.get(i,before[i]) for i in before)
stale=[i for i in before if before[i]!=after[i]]
assert len(stale)==6 and all(reg[i][1].startswith('Splice Lift apron ') for i in stale)
assert all(retry[i][0:3]==[100]*3 and retry[i][-2:]==[26,0] for i in stale)
for k,a in [('before',before),('after',after),('retry',retry)]:
    print(k,[sum(v) for v in zip(*a.values())])
gaps,depth=read('CollisionGaps'),read('CollisionDepth')
assert len(gaps)==len(depth)==84 and all(d[4]=='0' for d in depth)
assert {tuple(d[:3]) for d in depth}=={tuple(d[:3]) for d in gaps}
print('parallel contacts',sum(float(d[7])<=.0001 and float(d[8])>.999 for d in depth))
for tag in ['FootStale','FootCentre','FootDiagnostic','FootRefresh','FootCollision']:
    rows=read(tag)
    if tag in ('FootRefresh','FootCollision'):
        assert sum(int(v[1]) for v in rows)==3432 and all(v[1]==v[2] and float(v[3])<.00025 for v in rows)
for p in (o/'GallerySurvey').glob('*.tsv'):shutil.copyfile(p,e/p.name)

