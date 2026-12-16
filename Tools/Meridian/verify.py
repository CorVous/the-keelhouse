"""Check the Meridian roads against the state immediately before fitting it."""
from pathlib import Path
import sys,collections,re,csv,hashlib
here=Path(__file__).resolve().parent
sys.path.insert(0,str(here.parent))
from Range.verify import git,split,project
def lines(name):
    return list(csv.reader((here/'Output'/(name+'.tsv')).read_text().splitlines(),delimiter='\t'))
def main():
    base='cdcb842e'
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
    assert (1,go) in fresh and b'm_Name: Sound - Meridian walks' in after[(1,go)]
    assert count=={1:96,4:96,23:94,33:94,64:1,205:47}
    assert not git('diff','--name-only',base,'--','Assets/Scenes/Keelhouse Trials.unity')
    for name,_,x,y,z,v,t,digest in lines('Specs'):
        data=(here/'Output'/(name+'.bin')).read_bytes()
        assert int(v)*28+int(t)*6==len(data) and hashlib.sha256(data).hexdigest()==digest
        meta=(project/'Assets/Nightjar/Keelhouse/Meridian'/(name+'.asset.meta')).read_bytes()
        guid=re.search(rb'guid: (\w+)',meta)[1]
        assert sum(guid in after[k] for k in fresh if k[0]==33)==1,name
    meta=(project/'Assets/Nightjar/Keelhouse/Meridian/Meridian deck and rails.asset.meta').read_bytes()
    guid=re.search(rb'guid: (\w+)',meta)[1]
    assert sum(guid in after[k] for k in fresh if k[0]==64)==1
    assert len(lines('Specs'))==94 and len(lines('Gates'))==43
    checks=lines('Samples')
    assert len(checks)==425652
    assert sum(a[0].startswith('Through ') for a in checks)==219576
    assert sum(a[0].startswith('Door ') for a in checks)==1616
    out=here/'Output'
    issues=(out/'Saved.txt').read_text(encoding='utf-8-sig').splitlines()
    assert all(not s.startswith(('Through ','Door ')) and '\tmissing\t' not in s and '\tblocked\tMeridian traffic deck' not in s for s in issues)
    report=(out/'Verified.txt').read_text(encoding='utf-8-sig')
    assert '9933 gate probes, 0 issues' in report and 'lateral rays, 0 missed' in report
    assert '29030 joint positions, 0 uncovered' in report and 'All 94 meshes' in report
    print("Original objects and Trials preserved. Eleven through routes in both directions and all 43 gateways passed.")
if __name__=='__main__':main()
