"""Keep visible changes separate from covered cameras and check all static batch copies."""
from pathlib import Path
from offing_load import read,save
from mirror_report import metrics
import csv,shutil,sys
t=Path(__file__).resolve().parent
e=t/'Evidence/PileDive'
e.mkdir(parents=True,exist_ok=True)
o=t/'Output'
def take(name,items):
 p=o/(('Sounding' if name=='Pilot' else 'PileDive')+name)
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
 prior=e.parent/'Cove/Walk'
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
if 'pilot' in sys.argv:
 p=take('Pilot','Pilot.tsv Dive50Near.jpg Dive50Auth.jpg Dive110Near.jpg Dive110Auth.jpg')
 rows=table(p/'Pilot.tsv')
 assert len(rows)==81 and all(int(r['reset'])==0 for r in rows)
if 'angles' in sys.argv:
 p=take('Angles','Dives.tsv')
 rows=table(p/'Dives.tsv')
 assert len(rows)==180 and all(int(r['reset'])==0 for r in rows)
 assert len({(r['idx'],r['site'],r['k'],r['pass']) for r in rows})==180
 results=[['site','old_visible','old_total','old_peak','new_visible','new_total','new_peak','new_bank','new_switch']]
 for site in dict.fromkeys(r['site'] for r in rows):
  record=[site]
  for step in '01':
   group=[r for r in rows if r['site']==site and r['pass']==step]
   assert len(group)==10
   worst=max(group,key=lambda r:int(r['change']))
   record.extend([sum(int(r['visible'])>0 for r in group),sum(int(r['change']) for r in group),int(worst['change'])])
   if int(worst['change'])>60 or site in ('Deep','Floor'):
    for suf in 'ab':
     name=site+worst['idx']+'L'+worst['k']+'P'+step+suf+'.jpg'
     shutil.copyfile(p/name,e/'Angles'/name)
  record.extend([worst['idx'],worst['k']])
  print(*record)
  results.append(record)
 save(e/'Directions.tsv',results)
 for key in ('normal','low'):
  def subset(k):
   return [int(r['change']) for r in rows if (float(r['bias'])==1)==(key=='low') and r['pass']==k]
  for k in '01':
   a=subset(k)
   print(key,k,'total, peak, over 120',sum(a),max(a),sum(x>120 for x in a))
if 'time' in sys.argv:
 def course(file):
  return {r['View']:float(r['MeanMs']) for r in table(file)}
 before=course(e.parent/'Cove/CoveDAreas.tsv')
 after=course(e/'PileDiveDAreas.tsv')
 assert before.keys()==after.keys() and len(after)==124
 delta=sorted([[k,before[k],after[k],round(after[k]-before[k],6)] for k in before],key=lambda r:-r[3])
 save(e/'Delta.tsv',[['location','cove','pile_dive','delta'],*delta])
 print('Largest changes',delta[:3],delta[-3:])
 print('Lost',[k for k in before if before[k]<5<=after[k]],'Gained',[k for k in before if after[k]<5<=before[k]])
