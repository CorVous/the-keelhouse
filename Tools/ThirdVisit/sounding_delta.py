"""Isolate the saved sounding bed root, keeping the previous scene's unrelated SDK metadata in Git."""
from pathlib import Path
import re, subprocess
out=Path('Tools/ThirdVisit/Output')
path='Assets/Scenes/Keelhouse.unity'
def split(d):
    chunks=re.split(br'(?m)(?=^--- !u!)',d)
    values={item.split(b'\n',1)[0]:item for item in chunks}
    assert len(values)==len(chunks)
    return values
before=(out/'BeforePitch.unity').read_bytes()
after=Path(path).read_bytes()
base=subprocess.check_output(['git','cat-file','blob','1d4b2203:'+path])
b,a,g=map(split,[before,after,base])
new=a.keys()-b.keys()
changed={k for k in b if a.get(k)!=b[k]}
root=list(b)[-1]
print(len(new),len(changed),root, list(changed)[:5])
assert list(b)==[k for k in a if k in b] and list(b)==list(g)
assert b[root]==g[root] and changed=={root}
assert len(new)==65 and sum(1 for k in new if k.startswith(b'--- !u!1 '))==16
assert all(b'm_ObjectHideFlags: 0\n' in a[k] for k in new)
assert a[root].startswith(b[root])
link=a[root][len(b[root]):]
match=re.fullmatch(rb'  - \{fileID: (\d+)\}\n',link)
assert match
top=b'--- !u!4 &'+match[1]
obj=b'--- !u!1 &'+re.search(rb'm_GameObject: \{fileID: (\d+)\}',a[top])[1]
assert top in new and obj in new and b'm_Name: Sounding cradles\n' in a[obj]
scoped=b''.join(a[k] if k in new or k==root else g[k] for k in a)
(out/'PitchScoped.unity').write_bytes(scoped)
print('Isolated',len(scoped)-len(base),'added bytes, omitted',sum(1 for k in b if b[k]!=g[k]),'unrelated chunks')
