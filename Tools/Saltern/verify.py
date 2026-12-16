"""Check the Salt Harp installation against the state immediately before fitting it."""
from pathlib import Path
import sys,collections,re,csv,hashlib
here=Path(__file__).resolve().parent
sys.path.insert(0,str(here.parent))
from Range.verify import git,split,project
def lines(name):
    return list(csv.reader((here/'Output'/(name+'.tsv')).read_text().splitlines(),delimiter='\t'))
def main():
    base='cd7f3087'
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
    assert (1,go) in fresh and b'm_Name: Salt Harp - The six grades' in after[(1,go)]
    assert count=={1:89,4:89,23:20,33:20,65:67,205:6}
    assert not git('diff','--name-only',base,'--','Assets/Scenes/Keelhouse Trials.unity')
    for name,_,x,y,z,v,t,digest in lines('Specs'):
        data=(here/'Output'/(name+'.bin')).read_bytes()
        assert int(v)*28+int(t)*6==len(data) and hashlib.sha256(data).hexdigest()==digest
        meta=(project/'Assets/Nightjar/Keelhouse/Saltern'/(name+'.asset.meta')).read_bytes()
        guid=re.search(rb'guid: (\w+)',meta)[1]
        saved=(project/'Assets/Nightjar/Keelhouse/Saltern'/(name+'.asset')).read_bytes()
        tri=bytes.fromhex(re.search(rb'm_IndexBuffer: (\w+)',saved)[1].decode())
        packed=bytes.fromhex(re.search(rb'_typelessdata: (\w+)',saved)[1].decode())
        stride=44 if name.endswith('Split stair and grading floor') else 28
        assert len(packed)==int(v)*stride and tri==data[int(v)*28:],name
        assert b''.join(packed[i:i+28]for i in range(0,len(packed),stride))==data[:int(v)*28],name
        assert sum(guid in after[k] for k in fresh if k[0]==33)==1,name
    assert len(lines('Contacts'))==67 and len(lines('Walk'))==1233
    assert not (here/'Output/Audit.txt').read_text(encoding='utf-8-sig').strip()
    print("Original objects and Trials preserved. Twenty new meshes referenced. Clear walking audit.")
if __name__=='__main__':main()
