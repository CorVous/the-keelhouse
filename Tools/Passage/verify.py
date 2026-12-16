"""Check Wickspan crossing against the state immediately before fitting it."""
from pathlib import Path
import sys,collections,re,csv,hashlib
here=Path(__file__).resolve().parent
sys.path.insert(0,str(here.parent))
from Range.verify import git,split,project
def lines(name):
    return list(csv.reader((here/'Output'/(name+'.tsv')).read_text().splitlines(),delimiter='\t'))
def main():
    base='1cbbd5de'
    scene='Assets/Scenes/Keelhouse.unity'
    before=split(git('show',base+':'+scene))
    after=split((project/scene).read_bytes())
    delta=[k for k in before if before[k]!=after.get(k)]
    fresh=after.keys()-before.keys()
    print("Old records changed",len(delta),delta[:4])
    count=collections.Counter(k[0]for k in fresh)
    print("New records",count)
    roots=(1660057539,9223372036854775807)
    assert collections.Counter(k[0]for k in delta)=={roots[0]:1,33:13,64:1} and after[roots].startswith(before[roots])
    row=re.fullmatch(rb'  - \{fileID: (\d+)\}\r?\n',after[roots][len(before[roots]):])
    assert row and (4,int(row[1])) in fresh
    root=after[(4,int(row[1]))]
    go=int(re.search(rb'm_GameObject: \{fileID: (\d+)\}',root)[1])
    assert (1,go) in fresh and b'm_Name: Rain - Wickspan' in after[(1,go)]
    assert count=={1:58,4:58,23:56,33:56,205:28,64:1}
    assert not git('diff','--name-only',base,'--','Assets/Scenes/Keelhouse Trials.unity')
    for name,_,x,y,z,v,t,digest in lines('Specs')+lines('Altered'):
        data=(here/'Output'/(name+'.bin')).read_bytes()
        assert int(v)*28+int(t)*6==len(data) and hashlib.sha256(data).hexdigest()==digest
        meta=(project/'Assets/Nightjar/Keelhouse/Wickspan'/(name+'.asset.meta')).read_bytes()
        guid=re.search(rb'guid: (\w+)',meta)[1]
        assert sum(guid in after[k] for k in list(fresh)+delta if k[0]==33)==1,name
    assert len(lines('Specs'))==56
    assert len(lines('Samples'))==58022
    for k in fresh:
        if k[0]==205:
            assert b'screenRelativeHeight: 0\n' in after[k]
    out=here/'Output'
    assert not (out/'SavedClearance.txt').read_text(encoding='utf-8-sig').strip()
    print((out/'SavedReport.txt').read_text(encoding='utf-8-sig'))
    assert not (out/'Saved.txt').read_text(encoding='utf-8-sig').strip()
    for k in delta:
        if k==roots:continue
        strip=lambda s:re.sub(rb'(?m)^  m_Mesh: .*$',b'',s)
        assert strip(before[k])==strip(after[k]),k
    for name,keys in [('Joined roads',delta),('Passage deck and rails',fresh)]:
        meta=(project/'Assets/Nightjar/Keelhouse/Wickspan'/(name+'.asset.meta')).read_bytes()
        guid=re.search(rb'guid: (\w+)',meta)[1]
        assert sum(guid in after[k] for k in keys if k[0]==64)==1
    a=(out/'PriorOriginal.txt').read_text(encoding='utf-8-sig').splitlines()
    b=(out/'PriorSaved.txt').read_text(encoding='utf-8-sig').splitlines()
    delta=collections.Counter(b)-collections.Counter(a)
    print(len(a),len(b),len(delta),list(delta)[:3])
    assert not delta
    print('Only the 13 expected renderer references, road surface and root list changed.')
if __name__=='__main__':main()
