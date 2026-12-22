from pathlib import Path
import subprocess, hashlib, re
out=Path('Tools/ThirdVisit/Output')
path='Assets/Scenes/Keelhouse.unity'
before=(out/'BeforeChord.unity').read_bytes()
after=Path(path).read_bytes()
base=subprocess.check_output(['git','cat-file','blob','e25b0e82:'+path])
def split(d):
 lines=re.split(br'(?m)(?=^--- !u!)',d)
 return {q.split(b'\n',1)[0]:q for q in lines}
b,a,g=map(split,[before,after,base])
new=a.keys()-b.keys()
changed={k for k in b if a.get(k)!=b[k]}
print(len(new),len(changed),len(b.keys()-a.keys()), len(b),len(g))
root=list(a)[-1]
assert list(b)==[k for k in a if k in b] and list(b)==list(g)
assert len(new)==127 and changed=={root}
assert a[root]==b[root]+b'  - {fileID: 443474509}\n'
assert b[root]==g[root] and b''.join(b.values())==before and b''.join(g.values())==base
assert sum(1 for k in new if k.startswith(b'--- !u!1 '))==33
assert all(b'm_ObjectHideFlags: 0\n' in a[k] for k in new)
scoped=b''.join(a[k] if k in new or k==root else g[k] for k in a)
(out/'ChordScoped.unity').write_bytes(scoped)
print("Isolated",len(scoped)-len(base),"bytes, skipped",sum(1 for k in b if b[k]!=g[k]),"unrelated chunks")
import struct
lines=['Profile\tTotalBefore\tRemoved\tTotalAfter']
for j in [0,1,2,4,5,7,8,10,11]:
 d=(out/f'ChordLand/M{j}.bin').read_bytes()
 nv,nt=struct.unpack('<ii',d[:8])
 start=8+nv*(12 if j==1 else 28)
 cut=(out/f'ChordData/cut{j}.bin').read_bytes()
 drop=set(struct.unpack('<'+'i'*(len(cut)//4),cut))
 keep=b''.join(d[start+t*12:start+t*12+12] for t in range(nt//3) if t not in drop)
 expectation=struct.pack('<ii',nv,len(keep)//4)+d[8:start]+keep+d[start+4*nt:]
 assert expectation==(out/f'ChordSaved/After{j}.bin').read_bytes()
 lines.append(f'{j}\t{nt//3}\t{len(drop)}\t{len(keep)//12}')
(out/'ChordSaved/Portals.tsv').write_text('\n'.join(lines)+'\n')
print(*lines,sep='\n')

