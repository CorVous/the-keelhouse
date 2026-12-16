"""Check the Salt Harp sampling line against the state immediately before fitting it."""
from pathlib import Path
import sys,collections,re,csv,hashlib
here=Path(__file__).resolve().parent
sys.path.insert(0,str(here.parent))
from Range.verify import git,split,project
def lines(name):
    return list(csv.reader((here/'Output'/(name+'.tsv')).read_text().splitlines(),delimiter='\t'))
def main():
    base='29abdb84'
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
    assert (1,go) in fresh and b'm_Name: Salt Harp - The six draws' in after[(1,go)]
    assert count=={1:33,4:33,23:32,33:32,205:16}
    assert not git('diff','--name-only',base,'--','Assets/Scenes/Keelhouse Trials.unity')
    for name,_,x,y,z,v,t,digest in lines('Specs'):
        data=(here/'Output'/(name+'.bin')).read_bytes()
        assert int(v)*28+int(t)*6==len(data) and hashlib.sha256(data).hexdigest()==digest
        meta=(project/'Assets/Nightjar/Keelhouse/Saltlines'/(name+'.asset.meta')).read_bytes()
        guid=re.search(rb'guid: (\w+)',meta)[1]
        assert sum(guid in after[k] for k in fresh if k[0]==33)==1,name
    assert len(lines('Specs'))==32
    assert len(lines('Samples'))==9983
    for k in fresh:
        if k[0]==205:
            assert b'screenRelativeHeight: 0\n' in after[k]
    out=here/'Output'
    assert not (out/'SavedFlags.txt').read_text(encoding='utf-8-sig').strip()
    print((out/'SavedReport.txt').read_text(encoding='utf-8-sig'))
    print("New root and all 32 mesh bindings verified. Existing records unchanged.")
if __name__=='__main__':main()
