from pathlib import Path
import re,sys,hashlib
sys.path.insert(0,'Tools')
from Range.verify import split,git
from SoundingLine.programs import verify,D,names,prog,root,guid
scene='Assets/Scenes/Keelhouse.unity'
base=split(git('show','e54d1d65:'+scene))
before=split((D/'Before.unity').read_bytes())
data=Path(scene).read_bytes()
after=split(data)
assert base.keys()==before.keys()==after.keys()
def same(k,a,b):
 if k[0]==108 and b'm_UseBoundingSphereOverride: 0' in b:
  return re.sub(rb'  m_BoundingSphereOverride: [^\n]+',b'',a)==re.sub(rb'  m_BoundingSphereOverride: [^\n]+',b'',b)
 return k[0]==114 and a.replace(b'  _syncMethod: 0\n',b'  _syncMethod: 1\n')==b
dirty=[k for k in base if base[k]!=before[k]]
assert all(same(k,base[k],before[k])for k in dirty)
desc,=[k for k in base if b'  RespawnHeightY: -26\n'in base[k]]
assert desc not in dirty and after[desc]==base[desc].replace(b'  RespawnHeightY: -26\n',b'  RespawnHeightY: -106\n')
changed=[k for k in before if before[k]!=after[k]and k!=desc]
assert all(same(k,before[k],after[k])for k in changed)
print('One descriptor updated. Local flags',len(dirty),'other serialization changes',len(changed))
def for_git():
 out=git('show','e54d1d65:'+scene).replace(base[desc],after[desc])
 assert split(out)[desc]==after[desc]
 return out
assert verify()==(D/'Programs.ok').read_text()
assert b'  RespawnHeightY: -9' in Path('Assets/Scenes/Keelhouse Trials.unity').read_bytes()
files=[]
for name in names:
 for p in [root/(name+'.cs'),root/(name+'.asset'),prog(name)]:
  assert data.count(guid(p).encode())==1,(name,p)
  tracked=git('show','e54d1d65:'+p.as_posix())
  if tracked.startswith(b'version https://git-lfs.github.com/spec/v1'):
   assert hashlib.sha256(p.read_bytes()).hexdigest().encode()in tracked
  elif p.read_bytes().replace(b'\r',b'')!=tracked.replace(b'\r',b''):files.append(p.as_posix())
for phase in ['Test','Saved']:
 phase0,n,segments,blocked,passes,y=(D/(phase+'Report.tsv')).read_text(encoding='utf-8-sig').split('\t')
 assert phase0==phase and n=='20'and int(segments)>20000 and blocked=='0'and passes=='9'
 assert float(y)==(-106 if phase=='Saved'else -26)
print('Serialized updates',files)
