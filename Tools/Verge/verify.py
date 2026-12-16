"""Check the Salt incline against the state immediately before fitting it."""
from pathlib import Path
import sys,collections,re,csv,hashlib
here=Path(__file__).resolve().parent
sys.path.insert(0,str(here.parent))
from Range.verify import git,split,project
def lines(name):
    return list(csv.reader((here/'Output'/(name+'.tsv')).read_text().splitlines(),delimiter='\t'))
def main():
    base='6489b1eb'
    scene='Assets/Scenes/Keelhouse.unity'
    before=split(git('show',base+':'+scene))
    after=split(git('show','5e911924:'+scene))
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
    assert (1,go) in fresh and b'm_Name: Salt - Tide rail and joints' in after[(1,go)]
    assert count=={1:60,4:60,23:58,33:58,64:1,205:29}
    assert not git('diff','--name-only',base,'--','Assets/Scenes/Keelhouse Trials.unity')
    for name,_,x,y,z,v,t,digest in lines('Specs'):
        data=(here/'Output'/(name+'.bin')).read_bytes()
        assert int(v)*28+int(t)*6==len(data) and hashlib.sha256(data).hexdigest()==digest
        meta=(project/'Assets/Nightjar/Keelhouse/Verge'/(name+'.asset.meta')).read_bytes()
        guid=re.search(rb'guid: (\w+)',meta)[1]
        assert sum(guid in after[k] for k in fresh if k[0]==33)==1,name
    meta=(project/'Assets/Nightjar/Keelhouse/Verge/Verge deck and rails.asset.meta').read_bytes()
    guid=re.search(rb'guid: (\w+)',meta)[1]
    assert sum(guid in after[k] for k in fresh if k[0]==64)==1
    assert len(lines('Specs'))==58 and len(lines('Gates'))==21
    checks=lines('Samples')
    assert len(checks)==189502
    assert sum(a[0].startswith('Through ') for a in checks)==69548
    assert sum(a[0]=='Gate to fish' for a in checks)==2206
    out=here/'Output'
    issues=(out/'Saved.txt').read_text(encoding='utf-8-sig').splitlines()
    assert all(not s.startswith(('Through ','Gate to fish')) and 'Salt kerbs and aprons' not in s for s in issues)
    report=(out/'Verified.txt').read_text(encoding='utf-8-sig')
    assert '4851 gate probes, 0 issues' in report and 'lateral rays, 0 missed' in report
    assert '31608 joint positions, 0 uncovered' in report and 'All 58 meshes' in report
    current=split((project/scene).read_bytes())
    assert [k for k in after if after[k]!=current.get(k)]==[roots]
    fresh=current.keys()-after.keys()
    assert collections.Counter(k[0] for k in fresh)=={1:4,4:4,23:2,33:2,64:1,205:1}
    assert current[roots].startswith(after[roots])
    assert any(b'Salt - The Last Sounding' in current[k] for k in fresh)
    for mesh in ['Last sounding','Last sounding distant','Sounding deck and rails']:
        meta=(project/'Assets/Nightjar/Keelhouse/Sounding'/(mesh+'.asset.meta')).read_bytes()
        guid=re.search(rb'guid: (\w+)',meta)[1]
        assert sum(guid in current[k] for k in fresh)==1
    assert len(lines('Point/Samples'))==4082
    assert not (out/'Point/Saved.txt').read_text(encoding='utf-8-sig').strip()
    assert 'Both meshes' in (out/'Point/Verified.txt').read_text(encoding='utf-8-sig')
    print("Original objects and Trials preserved. Two continuous routes and Lantern connection passed.")
if __name__=='__main__':main()
