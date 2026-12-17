from collections import Counter,defaultdict
from pathlib import Path
import re
def field(t,k):
 m=re.search(rb"^  "+k+rb": (.*)",t,re.M)
 return m[1]if m else b''
def ref(t,k):return field(t,k).split(b': ')[-1].strip(b'}')
def guid(t,k):
 m=re.search(rb'guid: (\w+)',field(t,k))
 return m[1] if m else b''
def records(b):
 it=re.finditer(rb'^--- !u!(\d+) &(-?\d+)',b,re.M)
 q=next(it)
 for r in it:
  yield int(q[1]),q[2],b[q.start():r.start()]
  q=r
 yield int(q[1]),q[2],b[q.start():]
p=Path('Assets/Nightjar/Keelhouse')
fs={m.read_bytes().splitlines()[1][6:]:f.stem for f in p.glob('*/*.cs') if (m:=f.with_suffix('.asset.meta')).exists()}

import json,hashlib,csv
from functools import lru_cache
def text(t): return t.decode('utf-8',errors='replace')
script_dir=Path(__file__).parent
D=script_dir/'Output'
D.mkdir(exist_ok=True)
def scene(path):
 b=path.read_bytes()
 names={};enabled={};trs={};parent={};positions={};scripts=[];colliders=set();kinds=Counter();assets={};rail=[];seats=set();materials=Counter()
 for kind,i,t in records(b):
  kinds[kind]+=1
  if kind==1:
   names[i]=text(field(t,b'm_Name'))
   enabled[i]=field(t,b'm_IsActive')==b'1'
  elif kind==4:
   g=ref(t,b'm_GameObject')
   trs[g]=i
   parent[i]=ref(t,b'm_Father')
   positions[i]=text(field(t,b'm_LocalPosition'))
  if kind in (64,65,135,136) and field(t,b'm_Enabled')==b'1':
   colliders.add(ref(t,b'm_GameObject'))
  elif kind==114:
   g=ref(t,b'm_GameObject')
   if b'interactText:' in t:
    pr=guid(t,b'programSource')
    scripts.append((g,fs.get(pr,text(pr)),text(field(t,b'interactText')),text(field(t,b'proximity')),field(t,b'm_Enabled')==b'1',text(guid(t,b'serializedProgramAsset'))))
   if b'm_Script: {fileID: 1073094524, guid: 661092b4961be7145bfbe56e1e62337b' in t:seats.add(g)
  if kind in (33,64):
   assets[(kind,ref(t,b'm_GameObject'))]=guid(t,b'm_Mesh')
  elif kind==23 and field(t,b'm_Enabled')==b'1':
   for m in re.findall(rb'^  - \{fileID: 2100000, guid: (\w+)',t,re.M):materials[m]+=1
 owners={v:k for k,v in trs.items()}
 @lru_cache(None)
 def lineage(g):
  f=parent[trs[g]]
  if f==b'0': return (g,)
  return (*lineage(owners[f]),g)
 counts=defaultdict(Counter);reach=defaultdict(Counter);status=defaultdict(Counter);assets_by_program=defaultdict(set)
 log=[];by_car=defaultdict(list)
 hits={'KeelPassenger','KeelPageant','KeelhouseHoist','KeelBench'}
 for g,code,prompt,prox,on,asset in scripts:
  ancestors=lineage(g)
  active=on and all(enabled[u]for u in ancestors)
  counts[code]['all']+=1
  if active:counts[code]['active']+=1
  assets_by_program[code].add(asset)
  if code not in hits:continue
  label=names[g]
  kind=code+' '+label.split(' ')[0]
  if code=='KeelPassenger' and label.startswith("Seat ")and active:
   by_car[ancestors[-2]].append(label)
  has=g in colliders
  status[kind]['live' if active and has else ('inactive'if not active else 'no collider')]+=1
  if active and has:
   assert prompt=='use',(kind,prompt)
   reach[kind][prox]+=1
  log.append([code,label,prompt,prox,active,has,g in seats,' / '.join(names[u]for u in ancestors),text(g)])

 # Call the fish is the automatic theatre clock, sharing the program of the audience seats.
 assert [r[1]for r in log if r[4] and not r[5]]==['Call the fish']
 assert all(r[4] and r[2]=='use'for r in log)
 assert all(r[6] for r in log if r[1].startswith('Seat '))
 assert all(r[6] for r in log if r[0]=='KeelBench')
 assert all('Cabin' not in r[7] for r in log if r[1].startswith('Cord '))
 bt=Counter()
 for g,labels in by_car.items():
  if names[g].startswith('Cabin '):
   assert sorted(labels)==['Seat A','Seat B','Seat C','Seat D'],(g,labels)
   bt[names[lineage(g)[-2]]]+=1
 count=sum(len(labels)==4 for labels in by_car.values())
 live=sum(e['live']for e in status.values())
 main=path.stem=='Keelhouse'
 assert count==(32 if main else 18)
 assert live==(308 if main else 105),live
 ids=re.findall(rb'^  blueprintId: (wrld_[a-f0-9-]+)',b,re.M)
 assert len(ids)==1 and ids[0].startswith(b'wrld_55b6eba0' if main else b'wrld_9cef8c0d')
 if main:
  gravel=Path('Assets/Nightjar/Keelhouse/Evenfall/Gravel.asset')
  key=Path(str(gravel)+'.meta').read_bytes().splitlines()[1].split()[1]
  assert sorted((k,names[g])for k,g in assets if assets[k,g]==key)==[(33,'Across - Rain Moraine'),(33,'Rain Moraine'),(64,'Rain Moraine')]
  for g,n in names.items():
   if n in ('Flight Shingle','Flight Bend','Flight Basket'):print(n,positions[trs[g]])
  assert sum(n in ('Flight Shingle','Flight Bend','Flight Basket') for n in names.values())==3
  assert hashlib.sha256(gravel.read_bytes()).hexdigest()=='51a5607c29985c7444d6763d8ee4c0fdf5ef0381f829c8c987bccbc12d3f61db'
 with (D/(path.stem+'.tsv')).open('w',encoding='utf-8',newline='')as out:
  w=csv.writer(out,delimiter='\t')
  w.writerow(['program','name','text','distance_m','active','collider','station','path','object_id'])
  w.writerows(sorted(log))
 print(path.stem, 'cabins',count,bt,'controls',live,'cord example',next(r[7] for r in log if r[1].startswith('Cord ')))
 return dict(sha256=hashlib.sha256(b).hexdigest(),cabins=count,networks=bt,live=live,counts=counts,reach=reach,programs={k:sorted(v)for k,v in assets_by_program.items()},audio=kinds[82],lod=kinds[205],probes=kinds[220])

if __name__=='__main__':
 for f in Path("Assets/Nightjar/Keelhouse").glob('*/*.cs'):
  if 'Editor' in str(f):continue
  assert bool(re.search(r'\bvoid\s+Interact\s*\(',f.read_text(encoding='utf-8-sig')))==(f.stem in {'KeelPassenger','KeelPageant','KeelhouseHoist','KeelBench'}),f
 data=[scene(Path('Assets/Scenes')/(s+'.unity'))for s in ('Keelhouse','Keelhouse Trials')]
 main,trial=data
 assert set(main['reach'])==set(trial['reach'])
 for k in main['reach']:
  assert set(main['reach'][k])==set(trial['reach'][k]),k
 for k in trial['programs']:
  assert main['programs'][k]==trial['programs'][k] and '' not in trial['programs'][k],k
 print('Same serialized program references',len(trial['programs']),'main only',main['programs'].keys()-trial['programs'].keys())
 (D/'result.json').write_text(json.dumps(data,indent=2))
