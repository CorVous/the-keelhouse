from pathlib import Path
import re, csv, shutil
T=Path(__file__).resolve().parent
O=T/'Output'
E=T/'Evidence'/'WallDrains'
E.mkdir(exist_ok=True)
def rows(o,k):return [x.split('\t') for x in (o/(k+'.tsv')).read_text(encoding='utf-8-sig').splitlines()]
for name in ['RivetPilot','RivetTrial','RivetLite','RivetAudit']:
    o=O/name
    e=E/name
    e.mkdir(exist_ok=True)
    report=(O/(name+'.txt')).read_text(encoding='utf-8-sig')
    assert all(t in report for t in ('same = True','restored = True','isDirty = False'))
    assert re.search(r'activeUndo = (\d+), afterUndo = \1,',report)
    (e/'Run.txt').write_text(report,encoding='utf8')
    for f in o.iterdir():
        if f.suffix=='.tsv' or f.suffix=='.jpg' and name!='RivetAudit':shutil.copyfile(f,e/f.name)
r=rows(o,'Register')
assert len(r)==14 and len(set(t[0] for t in r))==14
assert all(t[6:8]==['0','True'] and int(t[3])<int(t[4])<int(t[2]) for t in r)
print('runs, near, old far, new far, new verts:',[sum(int(t[i]) for t in r) for i in range(1,6)])
m=rows(o,'Metrics')
assert len(m)==59 and all(int(t[-1])==0 for t in m)
keep={'Rise33','Rise67','Return107'}
summary=[]
for tag,views in [('Bell',[v for v in m if v[0] in keep]),('Bell synthetic',[v for v in m if v[1]=='Starboard05' and v[0] not in keep]),('Held',[v for v in m if v[1]!='Starboard05'])]:
    scores=sorted([(int(x[3])-int(x[2]),x[0],int(x[2]),int(x[3])) for x in views])
    visible=[x for x in views if int(x[4])>120]
    worse=[t for t in scores if t[0]>0]
    print(tag,len(views),'visible',len(visible),'before',sum(i[2] for i in scores),'after',sum(i[3] for i in scores),'worse',len(worse),worse[-3:],'best',scores[:2])
    for t in scores[:2]+scores[-2:]:keep.add(t[1])
    summary.append([tag,len(views),len(visible),sum(i[2] for i in scores),sum(i[3] for i in scores),len(worse)])
for k in keep:
    for mode in ('Full','Far','Fit'):
        f=k+mode+'.jpg'
        shutil.copyfile(o/f,e/f)
(E/'Summary.tsv').write_text('group\tviews\tvisible\tbefore\tafter\tincreases\n'+''.join('\t'.join(map(str,t))+'\n' for t in summary),encoding='utf-8')
shutil.copyfile(O/'Rivet'/'Pairs.tsv',E/'Pairs.tsv')
