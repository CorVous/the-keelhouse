from pathlib import Path
import re,collections
files=[Path('Assets/Scenes')/(n+'.unity')for n in ['Keelhouse','Keelhouse Trials']]
raw=[p.read_bytes()for p in files]
def guid(p):return re.search(rb'^guid: (\w+)',Path(str(p)+'.meta').read_bytes(),re.M)[1]

import sys,subprocess
sys.path.insert(0,str(Path(__file__).resolve().parents[1]))
from Range.verify import split
def original(file):
 return subprocess.check_output(['git','show','3830b1ce:'+file.as_posix()])
pages=list(Path('Assets/Nightjar/Keelhouse').rglob('*.cs'))
names={guid(p.with_suffix('.asset')):p.stem for p in pages if p.with_suffix('.asset.meta').exists()}
def field(d,k,default=b''):
 m=re.search(rb'(?m)^  '+k+rb': ([^\n]*)',d)
 return m[1] if m else default
def link(d,k):
 f=field(d,k);return int(f.split(b' ')[1].rstrip(b'},'))if f else 0
def key(d,k):return field(d,k).split(b'guid: ')[-1].split(b',')[0]
def scene(data):
 global docs,objs,par,go,live,labels,beh
 docs=split(data)
 objs={i:d for (t,i),d in docs.items() if t==1}
 par={i:link(d,b'm_Father')for(t,i),d in docs.items()if t in (4,224)}
 go={i:link(d,b'm_GameObject')for(t,i),d in docs.items()if t in (4,224)}
 live={0:True}
 labels={i:field(d,b'm_Name').decode()for i,d in objs.items()}
 def active(i):
  if i not in live:live[i]=field(objs.get(go[i],b''),b'm_IsActive')==b'1' and active(par[i])
  return live[i]
 live={go[i]:active(i) for i in par}
 beh=[]
 for (t,i),d in docs.items():
  if t!=114 or b'programSource:' not in d:continue
  g=link(d,b'm_GameObject');k=key(d,b'programSource')
  beh.append((names.get(k,k.decode()),field(d,b'proximity').decode(),live.get(g,False) and field(d,b'm_Enabled')==b'1',labels[g],i))


def tree(name):
 root,=[k for k,v in go.items() if labels.get(v)==name]
 ids={root}
 while True:
  extra={k for k,v in par.items() if v in ids}-ids
  if not extra:break
  ids.update(extra)
 members={go[i]for i in ids}
 return root,{k:d for k,d in docs.items() if k[1] in members or link(d,b'm_GameObject') in members}
def trial():
 scene(raw[0])
 subsets=[tree(s) for s in ('Leeward 2','Cushions 2')]
 ids={k[1]for _,sub in subsets for k in sub}
 remap={i:83167200225667100+n for n,i in enumerate(sorted(ids))}
 assert len(ids)==105,len(ids)
 assert key(docs[114,1637521272],b'programSource')==guid(Path('Assets/Nightjar/Keelhouse/Tide/KeelTide.asset'))
 water=key(docs[114,1637521273],b'm_Script')
 orig=original(files[1]);scene(orig)
 assert not {i for t,i in docs}.intersection(remap.values())
 assert key(docs[114,1637521273],b'm_Script')==water
 assert link(docs[114,1637521273],b'_udonSharpBackingUdonBehaviour')==1637521272
 parent=1125332417
 d=docs[4,parent]
 assert b'm_LocalPosition: {x: 0, y: 0, z: 0}'in d
 dec=lambda x:str(x).encode()
 ptr=b'';out=b''
 for root,sub in subsets:
  ptr+=b'  - {fileID: '+dec(remap[root])+b'}\n'
  for (t,i),data in sub.items():
   if i==root:
    for k,v in [(b'm_Father',b'{fileID: 1125332417}'),(b'm_LocalRotation',b'{x: 0, y: 1, z: 0, w: 0}'),(b'm_LocalPosition',b'{x: 46.7, y: 0, z: -97.5}'),(b'm_LocalEulerAnglesHint',b'{x: 0, y: 180, z: 0}')]:
     data=re.sub(rb'(?m)^  '+k+rb': .*',b'  '+k+b': '+v,data)
   def ref(m):
    i=int(m[1]);assert i in ids or i in (0,1637521272,1637521273,1125332417),i
    return b'{fileID: '+dec(remap.get(i,i))+b'}'
   data=re.sub(rb'\{fileID: (-?\d+)\}',ref,data)
   out+=data.replace(b'&'+dec(i)+b'\n',b'&'+dec(remap[i])+b'\n',1)
 anchor=b'  m_Father:'
 assert d.count(anchor)==1
 final=orig.replace(d,d.replace(anchor,ptr+anchor))+out
 parsed=split(final)
 assert len(parsed)==len(docs)+len(remap)
 assert [k for k in docs if docs[k]!=parsed[k]]==[(4,parent)]
 return final
import gzip
def clearances():
 def xyz(d,k):return tuple(float(s) for s in re.findall(rb': ([-.0-9]+)',field(d,k)))
 def bounds(p,size):return [(v-r*.5,v+r*.5) for v,r in zip(p,size)]
 pier,=[g for g,n in labels.items() if n=='Rehearsal pier']
 parts=[bounds(xyz(d,b'm_Center'),xyz(d,b'm_Size')) for (t,i),d in docs.items() if t==65 and link(d,b'm_GameObject')==pier]
 root,sub=tree('Leeward 2')
 x,y,z=xyz(docs[4,root],b'm_LocalPosition')
 assert (x,y,z)==(46.7,0,-97.5) and xyz(docs[4,root],b'm_LocalRotation')==(0,1,0,0)
 for (t,i),d in sub.items():
  if t!=65:continue
  a,b,c=xyz(docs[4,next(j for j,g in go.items() if g==link(d,b'm_GameObject'))],b'm_LocalPosition')
  parts.append(bounds((x-a,b,z-c),xyz(d,b'm_Size')))
 def point(u,v):
  assert any(y1==0 and x0<u<x1 and z0<v<z1 for (x0,x1),(y0,y1),(z0,z1) in parts)
  for (x0,x1),(y0,y1),(z0,z1) in parts:
   if y1>.04 and y0<2.30:
    assert max(0,x0-u,u-x1)**2+max(0,z0-v,v-z1)**2>.36**2,(u,v)
 for (t,i),d in tree('Cushions 2')[1].items():
  if t!=4 or labels[go[i]]!='Stand':continue
  a,b,c=xyz(docs[4,par[i]],b'm_LocalPosition')
  f,h,k=xyz(d,b'm_LocalPosition')
  assert abs(h+b-.045)<.001 and f==0
  point(x-a-(k if a>0 else -k),z-c)
 for u in (45.15,48.25,49.8):
  for j in range(101):point(u,-102.5+j*.1)
 print('Trials pier, 8 exits and 303 approach points clear of the pier and shelter boxes')
def verify():
 source=Path('Assets/Nightjar/Keelhouse/Tide/KeelBench.cs')
 asset=source.with_suffix('.asset')
 program=Path('Assets/SerializedUdonPrograms')/(guid(asset).decode()+'.asset')
 assert guid(program) in asset.read_bytes() and guid(source) in asset.read_bytes()
 assert b'compiledVersion: 2' in asset.read_bytes() and b'hasInteractEvent: 1' in asset.read_bytes()
 bytecode=gzip.decompress(bytes.fromhex(re.search(r'serializedProgramCompressedBytes: ([a-f0-9]+)',program.read_text())[1])).replace(b'\0',b'')
 for op in (b'UseStation',b'ExitStation',b'LocalPlayer',b'occupied',b'_onStationEntered',b'_onStationExited',b'_interact'):
  assert op in bytecode,op
 for op in (b'TeleportTo',b'_update',b'SetVelocity'):
  assert op not in bytecode,op
 for idx,number in enumerate((80,8)):
  scene(raw[idx])
  seats=[(p,a,l,i) for name,p,a,l,i in beh if name=='KeelBench']
  assert len(seats)==number
  links=set()
  for p,a,l,i in seats:
   d=docs[114,i]
   assert a and p=='1.78' and field(d,b'interactText')==b'use' and guid(program) in d
   g=link(d,b'm_GameObject')
   parts=[int(x) for x in re.findall(rb'component: {fileID: (\d+)',objs[g])]
   tr,col,st,proxy,ud=parts
   assert i==ud and len(parts)==5
   assert guid(source) in docs[114,proxy] and link(docs[114,proxy],b'water')==1637521273
   assert link(docs[114,proxy],b'seat')==st and link(docs[114,proxy],b'_udonSharpBackingUdonBehaviour')==i
   assert (b'publicVariablesUnityEngineObjects:\n  - {fileID: '+str(st).encode()+b'}\n  - {fileID: 1637521272}') in d
   assert field(docs[65,col],b'm_IsTrigger')==b'1' and field(docs[65,col],b'm_Enabled')==b'1'
   spec=docs[114,st]
   for keyname,v in [(b'PlayerMobility',b'1'),(b'disableStationExit',b'0'),(b'canUseStationFromStation',b'1'),(b'seated',b'1')]: assert field(spec,keyname)==v
   for k,n in [(b'stationEnterPlayerLocation','Sit'),(b'stationExitPlayerLocation','Stand')]:
    target=link(spec,k)
    assert par[target]==tr and target not in links and labels[go[target]]==n
    links.add(target)
   assert labels[go[par[tr]]].startswith('Cushions ')
  print(files[idx],len(seats),'active seats,',len(links),'unique entry and exit anchors')
  if idx:clearances()
  if not idx:
   before=split(original(files[0]))
   assert [k for k in before if before[k]!=docs.get(k)]==[(1660057539,9223372036854775807)]
   # Limit the addition count to the seat tree so later districts can add roots.
   _,new=tree('Gale - bench stations')
   assert not new.keys()&before.keys()
   assert collections.Counter(t for t,i in new)=={1:251,4:251,114:240,65:80,33:10,23:10}
if __name__=='__main__':
 target=trial()
 if '--install' in sys.argv:
  assert raw[1]==original(files[1])==files[1].read_bytes()
  raw[1]=target
  verify()
  assert files[1].read_bytes()==original(files[1])
  files[1].write_bytes(target)
 else:
  assert raw[1]==target
  verify()

