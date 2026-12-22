"""Keep visible changes separate from covered cameras and check all static batch copies."""
from pathlib import Path
from offing_load import read,save
from mirror_report import metrics
import csv,shutil,sys
t=Path(__file__).resolve().parent
e=t/'Evidence/BelowDeck/Final'
e.mkdir(parents=True,exist_ok=True)
o=t/'Output'
def take(name,items):
 p=o/('BelowDeckFinal'+name)
 if name!='Source':
  msg=p.with_suffix('.txt').read_text(encoding='utf-8-sig')
  assert all(k in msg for k in ['restored = True','isDirty = False','same = True','Count = 1370']),msg
  shutil.copyfile(p.with_suffix('.txt'),e/(name+'.txt'))
 (e/name).mkdir(exist_ok=True)
 for file in items.split():shutil.copyfile(p/file,e/name/file)
 return p
def table(path):
 with path.open(encoding='utf-8-sig') as f:return list(csv.DictReader(f,delimiter='\t'))
if 'walk' in sys.argv:
 p=take('Walk','Audit.tsv Roster.tsv Moves.tsv Cuts.tsv Pool.tsv Eyes.tsv Mask.tsv Models.tsv RQuay8Prior.jpg RQuay8Auto.jpg')
 prior=e.parent.parent/'PileDive/Walk'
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
 print('Total changed pixels, steps flagged',[(sum(r[k] for r in data),sum(r[k]>120 for r in data)) for k in (1,2)])
 print('Lower, equal, higher',*[sum((r[3]>0)-(r[3]<0)==k for r in data) for k in (-1,0,1)])
 print('New',[r for r in data if r[-1]>r[-2]],'worst regressions',sorted(data,key=lambda r:-r[3])[:4])
 masks=read(p/'Mask.tsv')
 old=read(prior/'Mask.tsv')
 assert len(masks)==len(old)==857 and all(a==b or 2929<=int(a[0])<=2933 for a,b in zip(masks,old))
 results=[['idx','level','visible','next','lost','gained','max_change']]
 for idx in [793,794,795,796,797,798,800,801,802,803,2923,2924,2929,2930,2931,2932,2933]:
  for level in range(1+(idx>=2923)):
   group=[list(map(int,r[6:10])) for r in masks if int(r[0])==idx and int(r[1])==level]
   assert len(group)==11
   results.append([idx,level,*map(sum,zip(*group)),max(r[2]+r[3] for r in group)])
 save(e/'Groups.tsv',results)
 print('Largest',sorted(results[1:],key=lambda r:-r[-1])[:4])
if 'check' in sys.argv:
 p=take('Check','Geometry.tsv Controller.tsv Skyline.tsv')
 g=table(p/'Geometry.tsv')
 c=table(p/'Controller.tsv')
 assert len(c)==32 and len(g)==14 and len({x['group'] for x in g})==5
 assert all(int(r['passes'])==8 and int(r['changes'])==16 and int(r['teleports'])==16 and float(r['max_m'])<=40 for r in c)
 assert all(float(r['min_margin'])>51.998 and float(r['max_delta'])<0.0005 and int(r['outside'])==0 for r in g)
 old=read(e.parent.parent/'PileDive/Walk/Skyline.tsv') if (e.parent.parent/'PileDive/Walk/Skyline.tsv').exists() else read(o/'PileDiveWalk/Skyline.tsv')
 assert read(p/'Skyline.tsv')[:19]==old
 print('indices, vertices, extra bytes',*[sum(int(r[k]) for r in g) for k in ('indices','vertices','newbytes')])
 print('vertex error',max(float(r['max_delta']) for r in g),'controller lag',max(float(r['max_m']) for r in c[18:]))
 print('calls, changes, jumps',*[sum(int(r[k]) for r in c) for k in ('calls','changes','teleports')])
if 'dives' in sys.argv:
 p=take('Dives','Dives.tsv BiasOne2932oldA.jpg BiasOne2932oldB.jpg BiasOne2932K0a.jpg BiasOne2932K0b.jpg')
 r=table(p/'Dives.tsv')
 assert len(r)==480 and len(set((x['site'],x['idx'],x['k']) for x in r))==480
 assert all(int(x['reset'])==0 for x in r)
 assert len(set(x['idx'] for x in r))==5
 out=[['test','cuts','exposed','old','new','old_peak','new_peak','old_flags','new_flags','worst','group','cut']]
 for label,f in [
   ('Desktop',lambda x:int(x['k'])<2 and float(x['bias'])==2 and x['site']!='ToeHigh'),
   ('Low prior',lambda x:int(x['k'])<2 and x['site']=='BiasOne'),
   ('Low reserve',lambda x:int(x['k'])<2 and x['site'] in ('LowWall','LowChannel')),
   ('Medium reserve',lambda x:int(x['k'])<2 and float(x['bias'])==1.5 and x['site']!='ToeMid'),
   ('Toe',lambda x:int(x['k'])<2 and x['site'].startswith('Toe')),('Late',lambda x:x['k']=='5'),('Cull',lambda x:x['k']=='2'),('Enter',lambda x:x['k']=='3'),('Leave',lambda x:x['k']=='4')]:
  rows=[x for x in r if f(x)]
  worst=max(rows,key=lambda x:int(x['change']))
  line=[label,len(rows),sum(int(x['visible'])>0 for x in rows)]
  for fn in (sum,max,lambda a:sum(x>120 for x in a)):
   for k in ('old','change'):
    line.append(fn(int(x[k]) for x in rows) if k=='change' or label not in ('Cull','Enter','Leave','Late') else '-')
  line.extend([worst[k] for k in ('site','idx','k')])
  print(*line)
  out.append(line)
  for row in (worst,*[x for x in rows if int(x['change'])>120]):
   for suffix in 'ab':
    name=row['site']+row['idx']+'K'+row['k']+suffix+'.jpg'
    if (p/name).exists():shutil.copyfile(p/name,e/'Dives'/name)
 save(e/'Summary.tsv',out)
 assert sum(row[1] for row in out[1:])==480
 print('Residuals',[(x['idx'],x['site'],x['k'],x['change']) for x in r if int(x['change'])>120][:20])
if 'time' in sys.argv:
 e=e.parent
 def course(file):
  return {r['View']:float(r['MeanMs']) for r in table(file)}
 before=course(e.parent/'PileDive/PileDiveDAreas.tsv')
 after=course(e/'BelowDeckDAreas.tsv')
 assert before.keys()==after.keys() and len(after)==124
 delta=sorted([[k,before[k],after[k],round(after[k]-before[k],6)] for k in before],key=lambda r:-r[3])
 save(e/'Delta.tsv',[['location','pile_dive','below_deck','delta'],*delta])
 print('Largest changes',delta[:3],delta[-3:])
 print('Lost',[k for k in before if before[k]<5<=after[k]],'Gained',[k for k in before if after[k]<5<=before[k]])
if 'swim' in sys.argv:
 e=t/'Evidence/BelowDeck/Final'
 p=take('Swim','Dives.tsv Curves.tsv ToeMid2932S2a.jpg ToeMid2932S2b.jpg')
 r=table(p/'Dives.tsv')
 c=table(p/'Curves.tsv')
 assert len(r)==320 and len(set((x['site'],x['idx'],x['k']) for x in r))==320
 assert all(int(x['reset'])==0 and int(x['active'])>0 for x in r)
 assert len(c)==640 and len(set((x['idx'],x['mps'],x['fps'],x['phase']) for x in c))==640
 out=[['mps','fps','approaches','updates','max_lag','views','exposed','change','peak','over_120','bank','heading']]
 for k,(mps,fps) in enumerate([('2.35','90'),('2.35','60'),('2.35','30'),('3.2','20')]):
  g=[x for x in c if x['fps']==fps and x['mps']==mps]
  pts=[x for x in r if int(x['k'])==k]
  assert len(g)==160 and len(pts)==80
  worst=max(pts,key=lambda x:int(x['change']))
  result=[mps,fps,len(g),sum(int(x['calls']) for x in g),max(float(x['lag']) for x in g),len(pts),sum(int(x['visible'])>0 for x in pts),sum(int(x['change']) for x in pts),int(worst['change']),sum(int(x['change'])>120 for x in pts),worst['idx'],worst['site']]
  out.append(result)
  print(*result)
  for row in (worst,*[x for x in pts if int(x['change'])>120]):
   for suf in 'ab':
    name=row['site']+row['idx']+'S'+row['k']+suf+'.jpg'
    if (p/name).exists():shutil.copyfile(p/name,e/'Swim'/name)
 save(e/'Pace.tsv',out)

if 'sky' in sys.argv:
 e=t/'Evidence/BelowDeck/Final'
 w=table(o/'PileDiveWalk/SkylineViews.tsv')
 v=table(o/'BelowDeckFinalWalk/SkylineViews.tsv')
 assert len(w)==len(v)==2568
 assert all(x['view']==y['view'] and int(y['mask'])&262143==int(x['mask']) for x,y in zip(w,v))
 from collections import Counter
 masks=Counter(int(y['mask'])>>18 for y in v)
 print(len(v),'matching prior skyline states',masks)
 for m in masks:
  for q,n in ((0,4),(4,3),(7,3),(10,2),(12,2)):
   assert (m>>q)&((1<<n)-1) in (0,(1<<n)-1)
 save(e/'SkylineStates.tsv',[['view','original_mask','current_original_mask','dive_mask'],*[[x['view'],x['mask'],int(y['mask'])&262143,int(y['mask'])>>18] for x,y in zip(w,v)]])

