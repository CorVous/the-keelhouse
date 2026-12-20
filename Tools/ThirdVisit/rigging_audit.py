"""Compare frozen Slings routes. Use 'trial' before installation, 'saved' after GPU verification."""
from pathlib import Path
import sys, hashlib, re, subprocess, shutil
T=Path(__file__).resolve().parent
O=T/'Output'
R=O/'Rigging'
mode=sys.argv[1]
assert mode in ('trial','saved','report')
D=T/'Evidence'/'Rigging' if mode=='saved' else R
D.mkdir(exist_ok=True)
def table(path):
 return [s.split('\t') for s in path.read_text(encoding='utf-8-sig').splitlines()]
def digest(path):return hashlib.sha256(path.read_bytes()).hexdigest()
def write(path,rows):path.write_text(''.join('\t'.join(map(str,row))+'\n' for row in rows),encoding='utf8')
def keep(p):
 if mode=='saved':
  dst=D/p.relative_to(O)
  dst.parent.mkdir(exist_ok=True,parents=True)
  shutil.copyfile(p,dst)
def check(name,n):
 folder=O/name
 result=O/(name+'.txt')
 text=result.read_text(encoding='utf-8-sig')
 assert all(k in text for k in ('isDirty = False','restored = True','same = True','reverted = 0'))
 assert len(table(folder/'Eyes.tsv'))==n
 assert len(table(folder/'Groups.tsv'))==14
 traces=table(folder/'Route.tsv')
 assert len(traces)==14*n
 rows=table(folder/'Events.tsv')
 assert all(int(t[4])==0 for t in rows)
 for f in ('Eyes','Groups','Events','Route'):keep(folder/(f+'.tsv'))
 keep(result)
 return rows,traces
metrics=[('route','group','baseline switches','revision switches','sum before','sum after','peak before','peak after')]
for outer,n in [(False,1915),(True,644)]:
 prefix='RiggingOuter' if outer else 'Rigging'
 pre=prefix+'Before'
 trial=prefix+'TrialThree'
 post=prefix+'Saved' if mode=='saved' else trial
 a,_=check(pre,n)
 b,record=check(post,n)
 assert (O/pre/'Eyes.tsv').read_bytes()==(O/post/'Eyes.tsv').read_bytes()
 assert len(a)==(186 if outer else 142)
 # No gap allowed at any active local district pose. Outside it the quarter takes over.
 for row,name,k,enabled,dist in record:
  if name in ('Slings Approach trusses','Slings Backstays','Slings Long collar','Slings Short collar') and enabled=='True':assert int(k)>=0
 for tag in sorted(set(t[1] for t in a+b)):
  x,y=[[int(t[-1]) for t in l if t[1]==tag] for l in (a,b)]
  metrics.append((prefix,tag,len(x),len(y),sum(x),sum(y),max(x or [0]),max(y or [0])))
  print(*metrics[-1])
  if mode!='report':
   if tag in ('Slings Short collar','Slings Long collar'):
    assert not y
    continue
   assert len(y)>0 and max(y)<=max(x)+50,(tag,max(x),max(y))
   if tag=='District180':assert max(y)<=5
   if tag in ('Slings Approach trusses','Slings Backstays','Slings Orchard head','Slings Facing ends','Slings Through the lintel'):
    last=3 if tag in ('Slings Facing ends','Slings Through the lintel') else 2
    cuts=[int(z[-1]) for z in b if z[1]==tag and set(map(int,z[2:4]))=={last,last-1}]
    if cuts:assert max(cuts)<=12,(tag,cuts)
 if mode=='saved':
  t,_=check(trial,n)
  assert (O/trial/'Eyes.tsv').read_bytes()==(O/post/'Eyes.tsv').read_bytes()
  assert [s[:5] for s in b]==[s[:5] for s in t]
  assert max(abs(int(i[-1])-int(j[-1])) for i,j in zip(b,t))<=25
 print(prefix,len(a),len(b),sum(int(z[-1]) for z in a),sum(int(z[-1]) for z in b))
 keep(O/trial/'Parts.tsv')
write(D/'Comparison.tsv',metrics)
if mode=='report':sys.exit(0)
floor=table(R/'Floor.tsv')
assert len(floor)==38 and sum(int(x[2]) for x in floor)==55134 and max(float(x[-1]) for x in floor)<.12 and not any(int(x[6]) for x in floor)
parts=table(O/'RiggingTrialThree/Parts.tsv')
assert parts==table(O/'RiggingOuterTrialThree/Parts.tsv')
assert len([p for p in parts if p[1]=='combined'])==6
assert max(float(p[4]) for p in parts if p[1]!='combined')<.00001
if mode=='trial':
 paths=sorted({t[-1] for t in table(R/'Stock.tsv') if t[0] in ('652_2_0','653_2_0','654_2_0','1369_3_0','1370_3_0','Q180')})
 assert len(paths)==4
 backups=[]
 for path in paths:
  p=Path(path)
  old=subprocess.check_output(['git','show','c1ff829b:'+path],text=True)
  sha=re.search('sha256:([0-9a-f]{64})',old)[1]
  assert sha==digest(p)
  save=R/('Backup-'+p.name)
  if not save.exists():shutil.copyfile(p,save)
  assert sha==digest(save)
  backups.append((path,save.name,sha))
 write(R/'Backups.tsv',backups)
 (O/'RiggingTrialThree/Passed.txt').write_text(digest(R/'Comparison.tsv'))
else:
 bufs=table(R/'Buffers.tsv')
 assert len(bufs)==6 and all(t[2]=='False' and len(t)==5 and all(x.startswith('0/') for x in t[3:]) for t in bufs)
 for name in ('Stock','Floor','Buffers','Hashes','Backups'):keep(R/(name+'.tsv'))
 hashes=table(R/'Hashes.tsv')
 assert len(hashes)==6 and all(t[2]!=t[3] for t in hashes)
 current=[(p,h,digest(Path(p)),Path(p).stat().st_size-(R/file).stat().st_size) for p,file,h in table(R/'Backups.tsv')]
 assert all(t[1]!=t[2] for t in current)
 write(D/'Assets.tsv',current)
 for base,keys in [('Rigging',['Reverse99_4','Walk7A20_3','Walk7A22_10','Road180_4','Reverse178_District180']),('RiggingOuter',['Cross0x55_3','Cross3x154_4'])]:
  for suffix in ('Before','Saved'):
   for key in keys:
    for s in ('Prior','Auto'):keep(O/(base+suffix)/(key+s+'.jpg'))

