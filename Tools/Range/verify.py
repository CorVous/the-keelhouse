"""Check saved scene invariants and the renderer stamps from matched Unity cameras."""
from pathlib import Path
import csv, subprocess, collections, re, sys
here=Path(__file__).resolve().parent
base=here/'Output'
project=here.parents[1]
def git(*args):
    return subprocess.check_output(['git',*args],cwd=project)
def split(data):
    keys=list(re.finditer(rb'^--- !u!(\d+) &(-?\d+)',data,re.M))
    return {(int(m[1]),int(m[2])):data[m.start():keys[i+1].start() if i+1<len(keys) else None] for i,m in enumerate(keys)}
def compare():
    scene='Assets/Scenes/Keelhouse.unity'
    before=split(git('show','0ecab22b:'+scene))
    after=split((project/scene).read_bytes())
    delta={k for k in before if before[k]!=after.get(k)}
    fresh=after.keys()-before.keys()
    print('Updated',collections.Counter(k[0]for k in delta))
    print('Added',collections.Counter(k[0]for k in fresh))
    assert not before.keys()-after.keys()
    assert all(k[0] in (1,4,1001) for k in delta)
    for k in delta:
        if k[0] in (1,4):
            pattern=rb'(?m)^  - component: \{fileID: (-?\d+)\}\r?\n' if k[0]==1 else rb'(?m)^  - \{fileID: (-?\d+)\}\r?\n'
            def strip_added(data):
                def replace(match):
                    return b'' if (205 if k[0]==1 else 4,int(match[1])) in fresh else match[0]
                return re.sub(pattern,replace,data).replace(b'm_Children: []',b'm_Children:')
            assert strip_added(before[k])==strip_added(after[k]),k
        else:
            def without_additions(data):
                return data.split(b'm_AddedGameObjects:')[0],data.split(b'm_SourcePrefab:')[-1]
            assert without_additions(before[k])==without_additions(after[k]),k
    assert all(k[0] in (1,4,23,33,205) for k in fresh)
    assert collections.Counter(k[0]for k in fresh if b' stripped' not in after[k].split(b'\n',1)[0])=={1:141,4:141,23:141,33:141,205:141}
    assert sum(1 for k in fresh if k[0]==205)==141
    assert not git('diff','--name-only','0ecab22b','--','Assets/Scenes/Keelhouse Trials.unity')
    print('No original renderers, meshes, LOD groups, colliders, lighting settings or scripts replaced. Trials unchanged.')
def rows(name):
    with (base/name).open(encoding='utf-8-sig',newline='')as f:return list(csv.reader(f,delimiter='\t'))
def summary():
    def selected(phase):
        meshes=rows(phase+'/Stock.tsv')
        costs={k:(int(m),int(n))for k,m,n in rows(phase+'/Cost.tsv')}
        views={}
        for k,values in rows(phase+'/Visible.tsv'):
            items=[meshes[int(i)]for i in values.split(',')]
            assert costs[k]==(len(items),sum(int(r[4])for r in items))
            views[k]=items
        return views,costs
    a,c=selected('Before')
    b,d=selected('After')
    tests={r[0]:r[1:] for r in rows('Pixels.tsv')}
    assert len(a)==24 and a.keys()==b.keys()==tests.keys()
    seen=set()
    lines=[['View','Source triangles','Saved triangles','Avoided','Distance models','Pixels above 12','Pixels above 48','Largest channel change','Mean max change']]
    mapping={r[2]:r[1] for r in rows('../Accepted.tsv')}
    for key in a:
        hits=[r for r in b[key] if '/Across/' in r[6]]
        assert all(r[2].startswith('Across - ') for r in hits)
        seen.update(r[2]for r in hits)
        def identity(r):
            return (r[1],mapping[r[2][9:]]) if '/Across/' in r[6] else (r[1],r[2])
        assert collections.Counter(map(identity,a[key]))==collections.Counter(map(identity,b[key])),key
        lines.append([key,c[key][1],d[key][1],c[key][1]-d[key][1],len(hits),*tests[key]])
    with (base/'Report.tsv').open('w',encoding='utf8',newline='')as f:
        csv.writer(f,delimiter='\t',lineterminator='\n').writerows(lines)
    print('Observed distance models',len(seen),'of',len(rows('Bindings.tsv')))
    assert len(seen)==len(rows('Bindings.tsv'))==len(mapping)==141
    print('Total',sum(x[1]for x in lines[1:]),'to',sum(x[2]for x in lines[1:]))
    print('Largest gain',max(lines[1:],key=lambda t:t[3])[:5])
    print('Increases',[x[:5]for x in lines[1:]if x[3]<0])
if __name__=='__main__':
    if '--report' not in sys.argv:compare()
    if '--scene' not in sys.argv:summary()
