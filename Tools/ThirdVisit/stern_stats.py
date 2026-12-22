"""Measure walk flags, every isolated transition and the actual mesh cost."""
import collections, csv, shutil, sys
from pathlib import Path
from offing_load import read,save
from mirror_report import metrics
t=Path(__file__).resolve().parent
o=t/'Output'
e=t/'Evidence/Stern'
e.mkdir(parents=True,exist_ok=True)
def take(name,items):
 p=o/('Stern'+name)
 msg=p.with_suffix('.txt').read_text(encoding='utf-8-sig')
 assert all(k in msg for k in ['restored = True','isDirty = False','same = True','Count = 1370']),msg
 shutil.copyfile(p.with_suffix('.txt'),e/(name+'.txt'))
 (e/name).mkdir(exist_ok=True)
 for file in items.split():shutil.copyfile(p/file,e/name/file)
 return p
def table(path):
 with path.open(encoding='utf-8-sig') as f:return list(csv.DictReader(f,delimiter='\t'))
candidate='first' in sys.argv
report_dir='Pilot' if candidate else ''
e=e/report_dir
e.mkdir(exist_ok=True,parents=True)
if 'steps' in sys.argv:
 take('Trial','Spans.tsv')
 take('Roof','Spans.tsv')
 flags=[]
 for name in ('Stock','Test' if candidate else 'Panel'):
  p=take(name,'Family.tsv Steps.tsv Parts.tsv')
  obs=table(p/'Steps.tsv')
  flags.append(obs)
  for a in obs:
   for k in (a['prior'],a['current']):
    item=a['flag']+'L'+k+'.jpg'
    shutil.copyfile(p/item,e/name/item)
 assert len(flags[0])==len(flags[1])==6
 changes=[['view','group','old','new','delta']]
 for x,y in zip(*flags):
  assert [x[k] for k in ('flag','group','prior','current')]==[y[k] for k in ('flag','group','prior','current')]
  changes.append([x['flag'],x['group'],x['changed'],y['changed'],int(y['changed'])-int(x['changed'])])
 save(e/'Isolated.tsv',changes)
 for r in changes:print(*r)
if 'family' in sys.argv:
 index={a['id']:a for a in table(o/'SternStock/Family.tsv')}
 update={a['id']:a for a in table(o/('SternTest' if candidate else 'SternPanel')/'Family.tsv')}
 assert len(index)==58 and index.keys()==update.keys()
 def family(g):
  return next(label for label,prefix in [('car','Cabin '),('wayfinding',''),('roof','Hearth '),('meridian','Gauge walk'),('market','Inlay ')] if (index[g]['name'].endswith(' chart') if not prefix else index[g]['name'].startswith(prefix)))
 a,b=[take(n,'Models.tsv Mask.tsv Audit.tsv') for n in ('Baseline','Final' if candidate else 'Panel')]
 for p in (a,b):
  audit=table(p/'Audit.tsv')
  assert len(audit)==1370 and not any(any(v for k,v in metrics(r).items() if k!='unbatched') for r in audit)
 x,y=[read(p/'Mask.tsv') for p in (a,b)]
 assert len(x)==len(y)==sum(7*int(i['levels']) for i in index.values())
 assert all(r[:5]==s[:5] for r,s in zip(x,y))
 shifted={r[0] for r,s in zip(x,y) if r[5]!=s[5]}
 assert shifted==({'2266','2267','2268','2269','2628','2629'} if candidate else {'2266','2267','2268','2269','2627','2628','2629'}),shifted
 locked=take('Locked' if candidate else 'Panel','Models.tsv Mask.tsv' if candidate else 'Fixed.tsv')
 pairs={tuple(row[:3]):row for row in read(locked/('Mask.tsv' if candidate else 'Fixed.tsv'))}
 assert len(pairs)==sum(7*int(index[g]['levels']) for g in shifted)
 save(e/'RangeChanges.tsv',[['group','step','angle','old_m','new_m','auto_before','auto_after']]+[
  [*r[:3],r[5],s[5],int(r[8])+int(r[9]),int(s[8])+int(s[9])] for r,s in zip(x,y) if r[5]!=s[5]])
 y=[pairs[tuple(row[:3])] if row[0] in shifted else row for row in y]
 assert all(r[:6]==s[:6] for r,s in zip(x,y))
 def delta(row):return int(row[8])+int(row[9])
 rows=[['group','family','partition','step','before','after','delta','worst_increase','views_worse','old_faces','new_faces']]
 summary=collections.defaultdict(collections.Counter)
 for g,i in index.items():
  k=update[g]
  assert all(i[key]==k[key] for key in ('name','partition','levels'))
  assert i['triangles'].split()[0]==k['triangles'].split()[0]
  f=family(g)
  for j in range(int(i['levels'])):
   pairs=[(delta(r),delta(s)) for r,s in zip(x,y) if r[:2]==[g,str(j)]]
   assert len(pairs)==7
   old,new=map(sum,zip(*pairs))
   change=[v-u for u,v in pairs]
   kind=('probe' if f in ('market','roof') else 'retire') if j+1==int(i['levels']) else ('first' if j==0 else 'second')
   old_n=int(i['triangles'].split()[j]);new_n=int(k['triangles'].split()[j])
   rows.append([g,f,i['partition'],kind,old,new,new-old,max(change),sum(c>0 for c in change),old_n,new_n])
   for tag in ((f,kind),(i['partition'],kind),('all',kind)):
    summary[tag].update(groups=1,old=old,new=new,larger=sum(c>0 for c in change),lower=sum(c<0 for c in change),old_faces=old_n,new_faces=new_n)
 save(e/'GroupChanges.tsv',rows)
 report=[['family','step','groups','before','after','lower','higher','old_faces','new_faces']]
 for (f,k),q in sorted(summary.items()):
  report.append([f,k,q['groups'],q['old'],q['new'],q['lower'],q['larger'],q['old_faces'],q['new_faces']])
  print(*report[-1])
 save(e/'Totals.tsv',report)
 print('Largest increases',sorted(rows[1:],key=lambda r:-r[7])[:4])
if 'walk' in sys.argv:
 p=take('Walk','Audit.tsv Roster.tsv Moves.tsv Cuts.tsv Pool.tsv Eyes.tsv Mask.tsv Models.tsv RShore31Prior.jpg RShore31Auto.jpg')
 prior=e.parent/'Steam/Walk'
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
 assert set(changed)<=set(r['id'] for r in table(o/'SternStock/Family.tsv'))
 before,after=read(prior/'Pool.tsv'),read(p/'Pool.tsv')
 assert len(before)==len(after) and all(i[:4]==j[:4] for i,j in zip(before,after))
 assert {i[0] for i,j in zip(before,after) if i!=j}=={'2266','2267','2268','2269','2627','2628','2629'}

if 'color' in sys.argv:
 source='Color' if candidate else 'Proof'
 p=take(source,'Color.tsv' if candidate else 'Color.tsv Replay.tsv ShelfA.jpg ShelfB.jpg')
 cases=table(p/'Color.tsv')
 partition={r['id']:r['partition'] for r in table(o/'SternStock/Family.tsv')}
 # Classify any pose with both tiers hidden separately from visible matches.
 assert len(cases)==(224 if candidate else 448)
 assert len({(x['group'],x['step'],x['dir']) for x in cases})==len(cases)
 totals=[['set','angles','cases','both_under_5px','changed_gt120','largest','sum']]
 for key in ('pilot','reserve','all'):
  for angles in (['01'] if candidate else ['01','23']):
   part=[r for r in cases if r['dir'] in angles and (key=='all' or partition[r['group']]==key)]
   invisible=sum(max(int(r['visible_near']),int(r['visible_far']))<5 for r in part)
   values=[int(r['difference']) for r in part]
   totals.append([key,angles,len(values),invisible,sum(v>120 for v in values),max(values),sum(values)])
   print(*totals[-1])
 save(e/'ColorTotals.tsv',totals)
 flags=sorted([r for r in cases if int(r['difference'])>120],key=lambda r:-int(r['difference']))
 save(e/'ColorFlags.tsv',[list(cases[0]),*[list(r.values()) for r in flags]])
 for q in flags[:12]:
  file=q['group']+'L'+q['step']+'D'+q['dir']
  for suffix in ['a.jpg','b.jpg']:shutil.copyfile(p/(file+suffix),e/source/(file+suffix))
  print(file,q['visible_near'],q['difference'],round(float(q['fraction']),3))
 if not candidate:
  replays=table(p/'Replay.tsv')
  assert len(replays)==20 and all(x['level_left']==x['level_right'] for x in replays)
  print('repeat',max(int(x['jump']) for x in replays))
