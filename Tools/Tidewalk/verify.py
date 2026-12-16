"""Check the tide compasses against the state immediately before fitting it."""
from pathlib import Path
import sys,collections,re,csv,hashlib
here=Path(__file__).resolve().parent
sys.path.insert(0,str(here.parent))
from Range.verify import git,split,project
def lines(name):
    return list(csv.reader((here/'Output'/(name+'.tsv')).read_text().splitlines(),delimiter='\t'))
def main():
    base='5866c708'
    scene='Assets/Scenes/Keelhouse.unity'
    before=split(git('show',base+':'+scene))
    after=split((project/scene).read_bytes())
    delta=[k for k in before if before[k]!=after.get(k)]
    fresh=after.keys()-before.keys()
    print("Old records changed",len(delta),delta[:4])
    count=collections.Counter(k[0]for k in fresh)
    print("New records",count)
    roots=(1660057539,9223372036854775807)
    assert delta==[roots] and after[roots].startswith(before[roots])
    row=re.fullmatch(rb'  - \{fileID: (\d+)\}\r?\n',after[roots][len(before[roots]):])
    assert row and (4,int(row[1])) in fresh
    root=after[(4,int(row[1]))]
    go=int(re.search(rb'm_GameObject: \{fileID: (\d+)\}',root)[1])
    assert (1,go) in fresh and b'm_Name: First Soil - tide compasses' in after[(1,go)]
    assert count=={1:41,4:41,23:40,33:40,205:20}
    assert not git('diff','--name-only',base,'--','Assets/Scenes/Keelhouse Trials.unity')
    for name,_,x,y,z,v,t,digest in lines('Specs'):
        data=(here/'Output'/(name+'.bin')).read_bytes()
        assert int(v)*28+int(t)*6==len(data) and hashlib.sha256(data).hexdigest()==digest
        meta=(project/'Assets/Nightjar/Keelhouse/Tidewalk'/(name+'.asset.meta')).read_bytes()
        guid=re.search(rb'guid: (\w+)',meta)[1]
        assert sum(guid in after[k] for k in fresh if k[0]==33)==1,name
    assert len(lines('Specs'))==40
    assert len(lines('SavedWalk'))==284 and all(r[-1]=='' for r in lines('SavedWalk'))
    assert lines('BaseWalk')==lines('SavedWalk')
    assert (here/'Output/SavedSurface.txt').read_text(encoding='utf-8-sig').strip()==''
    from channel import markers,solve,directions,graph,views
    for here0 in markers:
        for endpoint in ('Wood','Sound'):
            p=here0;chain=[p]
            while p!=endpoint:
                k=directions[p][endpoint]
                assert k in graph[p] and k not in chain
                chain.append(k);p=k
            assert chain==solve(here0,endpoint)[1]
    for key,*_ in views():
        for state in ['Base','Saved']:
            assert (here/'Output'/state/(key+'.jpg')).stat().st_size>5000
    print('Verified 40 installed meshes, all sign chains and 284 matched walking tests.')
if __name__=='__main__':main()

