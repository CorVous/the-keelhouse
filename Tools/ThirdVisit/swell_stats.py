"""Measure walk flags, every isolated transition and the actual mesh cost."""
import collections, csv, shutil, sys
from pathlib import Path
from offing_load import read,save
from mirror_report import metrics
t=Path(__file__).resolve().parent
o=t/'Output'
e=t/'Evidence/Swell'
e.mkdir(parents=True,exist_ok=True)
def take(name,items):
 p=o/('Swell'+name)
 msg=p.with_suffix('.txt').read_text(encoding='utf-8-sig')
 assert all(k in msg for k in ['restored = True','isDirty = False','same = True','Count = 1370']),msg
 shutil.copyfile(p.with_suffix('.txt'),e/(name+'.txt'))
 (e/name).mkdir(exist_ok=True)
 for file in items.split():shutil.copyfile(p/file,e/name/file)
 return p
def table(path):
 with path.open(encoding='utf-8-sig') as f:return list(csv.DictReader(f,delimiter='\t'))
if 'walk' in sys.argv:
 p=take('Walk','Audit.tsv Roster.tsv Moves.tsv Cuts.tsv Pool.tsv Eyes.tsv Mask.tsv Models.tsv RShore31Prior.jpg RShore31Auto.jpg')
 prior=e.parent/'Stern/Walk'
 assert read(p/'Eyes.tsv')==read(prior/'Eyes.tsv')
 a=table(p/'Audit.tsv')
 assert len(a)==1370 and not any(any(v for k,v in metrics(r).items() if k!='unbatched') for r in a)
 print('Changes of visible limits',[(r[0],r[1]) for r,q in zip(read(p/'Pool.tsv'),read(prior/'Pool.tsv')) if r!=q][:12])
 b=read(prior/'Moves.tsv')
 d=read(p/'Moves.tsv')
 assert len(b)==len(d)==850 and all(i[0]==j[0] and i[2]==j[2]=='0' for i,j in zip(b,d))
 data=[[i[0],int(i[1]),int(j[1]),int(j[1])-int(i[1]),int(int(i[1])>120),int(int(j[1])>120)] for i,j in zip(b,d)]
 header=['step','before','after','delta','before_flag','after_flag']
 save(e/'FullRoute.tsv',[header,*data])
 save(e/'Review.tsv',[header,*sorted([r for r in data if r[-1] or r[-2]],key=lambda r:-r[2])])
 for key in ("RRoad66","WCloth59","RCloth71","RUpper4","WYera13","RQuay27"):
  for suffix in ("Prior","Auto"):
   file=key+suffix+".jpg"
   shutil.copyfile(p/file,e/'Walk'/file)
 print('Total changed pixels, steps flagged',[(sum(r[k] for r in data),sum(r[k]>120 for r in data)) for k in (1,2)])
 print('Lower, equal, higher',*[sum((r[3]>0)-(r[3]<0)==k for r in data) for k in (-1,0,1)])
 print('New',[r for r in data if r[-1]>r[-2]],'worst regressions',sorted(data,key=lambda r:-r[3])[:4])
 masks=read(p/'Mask.tsv')
 old=read(prior/'Mask.tsv')
 assert len(masks)==len(old)==857 and all(a[:5]==b[:5] for a,b in zip(masks,old))
 from collections import Counter
 changed=Counter(a[0] for a,b in zip(masks,old) if a!=b)
 print('Isolated changes in the 857-view walk panel',changed)
 assert set(changed)<=set(r['id'] for r in table(e.parent/'Stern/Stock/Family.tsv'))
 before,after=read(prior/'Pool.tsv'),read(p/'Pool.tsv')
 assert len(before)==len(after) and all(i[:4]==j[:4] for i,j in zip(before,after))
 changes=[[i[0],i[2].split(' | ')[0],i[4],j[4]] for i,j in zip(before,after) if i!=j]
 save(e/'Ranges.tsv',[['id','name','before','after'],*changes])
 expected={(r['id'],r['name']) for r in table(e.parent/'Stern/Stock/Family.tsv') if r['name'].endswith(' chart') or r['name'].startswith('Hearth Roof and frame ')}
 assert len(changes)==len(expected)==19 and {(r[0],r[1]) for r in changes}==expected
 assert all(a.split()[::2]==b.split()[::2] and float(a.split()[1])<float(b.split()[1]) for _,_,a,b in changes)

if 'check' in sys.argv:
 p=take('Check','Geometry.tsv Controller.tsv Skyline.tsv')
 rows=table(p/'Geometry.tsv')
 assert len(rows)==14 and min(float(r['min_margin']) for r in rows)>=67.99
 print('largest error', max(float(r['max_delta']) for r in rows))
 take('Pilot','Pilot.tsv LowChannel0D8a.jpg LowChannel0D8b.jpg LowChannel16D8a.jpg LowChannel16D8b.jpg')
 take('Sight','Color.tsv')
 pilot=table(o/'SwellPilot/Pilot.tsv')
 assert len(pilot)==1008 and all(r['reset']=='0' for r in pilot)
 for m in range(0,25,4):
  v=[int(r['change']) for r in pilot if int(r['extra'])==m]
  print(m,len(v),max(v),sum(a>120 for a in v))
if 'water' in sys.argv:
 p=take('Water','Dives.tsv Swim.tsv Angles.tsv Curves.tsv')
 curve=table(p/'Curves.tsv')
 assert len(curve)==640
 print('max lag',max(float(r['lag']) for r in curve))
 out=[['test','banks','mode','pairs','under_5px','over_120px','max','sum']]
 for file,symbol,n in [('Dives','K',6),('Swim','S',4),('Angles','J',6)]:
  data=table(p/(file+'.tsv'))
  assert len(data)==80*n and len(set((r['idx'],r['k'],r['site']) for r in data))==80*n
  assert all(int(r['reset'])==0 for r in data)
  for key in ['2932','other','all']:
   for k in range(n):
    part=[r for r in data if int(r['k'])==k and (key=='all' or (key=='2932')==(r['idx']=='2932'))]
    v=[int(r['change']) for r in part]
    out.append([file,key,k,len(v),sum(int(r['visible'])<5 for r in part),sum(x>120 for x in v),max(v),sum(v)])
    if key=='all': print(*out[-1])
  for r in data:
   if int(r['change'])>120 or (file!='Swim' and r['site']=='LowChannel' and r['k']=='5'):
    for side in 'ab':
     name=r['site']+r['idx']+symbol+r['k']+side+'.jpg'
     shutil.copyfile(p/name,e/'Water'/name)
 save(e/'Banks.tsv',out)

if 'proof' in sys.argv:
 p=take('Proof','Color.tsv')
 before=table(e.parent/'Stern/Proof/Color.tsv')
 after=table(p/'Color.tsv')
 assert len(before)==448 and len(after)==524
 assert len(set((r['group'],r['step'],r['dir']) for r in after))==524
 totals=[['set','pairs','under_5px','over_120px','max','sum']]
 for name,data in [('prior',before),('repeat',[r for r in after if int(r['dir'])<4]),('fresh',[r for r in after if int(r['dir'])>=4])]:
  v=[int(r['difference']) for r in data]
  totals.append([name,len(v),sum(max(int(r['visible_near']),int(r['visible_far']))<5 for r in data),sum(a>120 for a in v),max(v),sum(v)])
  print(*totals[-1])
  if name!='prior':
   for r in data:
    if int(r['difference'])>120 or (r['step']=='1' and r['dir'] in '145' and r['group'] in ['1072','2703','1090','2712']):
     for side in 'ab':
      file=r['group']+'L'+r['step']+'D'+r['dir']+side+'.jpg'
      shutil.copyfile(p/file,e/'Proof'/file)
     if int(r['difference'])>120:print('review',file,r['difference'])
 save(e/'ColorTotals.tsv',totals)
