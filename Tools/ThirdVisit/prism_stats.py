"""Keep visible changes separate from covered cameras and check all static batch copies."""
from pathlib import Path
from offing_load import read,save
from mirror_report import metrics
import csv,shutil,sys
t=Path(__file__).resolve().parent
e=t/'Evidence/Prism'
e.mkdir(parents=True,exist_ok=True)
o=t/'Output'
def take(name,items):
 p=o/('Prism'+name)
 if name!='Family':
  msg=p.with_suffix('.txt').read_text(encoding='utf-8-sig')
  assert all(k in msg for k in ['restored = True','isDirty = False','same = True','Count = 1370']),msg
  shutil.copyfile(p.with_suffix('.txt'),e/(name+'.txt'))
 (e/name).mkdir(exist_ok=True)
 for file in items.split():shutil.copyfile(p/file,e/name/file)
 return p
def table(path):
 with path.open(encoding='utf-8-sig') as f:return list(csv.DictReader(f,delimiter='\t'))
if 'check' in sys.argv:
 take('Family','Family.tsv')
 take('Survey','Layers.tsv RQuay35Near.jpg RQuay35Far.jpg RYera23Near.jpg RYera23Far.jpg')
 p=take('Check','Check.tsv Models.tsv RQuay35WalkNear.jpg RQuay35WalkMid.jpg RQuay35WalkFar.jpg RYera23WalkNear.jpg RYera23WalkMid.jpg')
 rows=table(p/'Check.tsv')
 assert len(rows)==101 and all(int(r['reset'])==0 for r in rows)
 print('Diagnostic',rows[:2])
 for label,group in [('Signs',[r for r in rows if r['target'].startswith('Board') and r['group']!='Single']),('Single',[r for r in rows if r['group']=='Single']),('Tower',[r for r in rows if r['target'].startswith('Tower')])]:
  exposed=[r for r in group if int(r['visible'])>0]
  print(label,'objects',len({r['target'] for r in group}),'views',len(group),'exposed',len(exposed),'objects visible',len({r['target'] for r in exposed}))
  for s in ['change1','change2']:
   worst=sorted(((int(r[s]),r['target'],r['view']) for r in group),reverse=True)
   print(s,sum(a>120 for a,b,c in worst),worst[:3])
 for label in ['Tower0','Tower3','Tower5','Tower8','Board1','Board10','Board14','Board34']:
  for file in p.glob(label+('A' if label.startswith('Tower') else 'Left')+'*.jpg'):shutil.copyfile(file,e/'Check'/file.name)
if 'walk' in sys.argv:
 p=take('Walk','Audit.tsv Roster.tsv Moves.tsv Cuts.tsv Pool.tsv Eyes.tsv Mask.tsv Models.tsv RQuay35Prior.jpg RQuay35Auto.jpg RYera23Prior.jpg RYera23Auto.jpg')
 prior=o/'OffingWalk'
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
 assert len(masks)==len(old)+165 and masks[:len(old)]==old
 for idx in [2477,2478,2479,2480,2482,2484,2921]:
  for level in range(1+(idx==2921)):
   s=[(int(r[6]),int(r[7]),int(r[8]),int(r[9])) for r in masks if int(r[0])==idx and int(r[1])==level]
   print('isolated',idx,level,len(s),[sum(f) for f in zip(*s)])
if 'frames' in sys.argv:
 p=take('Frames','Check.tsv Tower1BNear.jpg Tower1BFar.jpg Tower4CrossNear.jpg Tower4CrossFar.jpg Tower8CNear.jpg Tower8CFar.jpg')
 cuts=table(p/'Check.tsv')
 assert len(cuts)==36 and all(int(r['change1'])==0 and int(r['reset'])==0 for r in cuts)
 for x in ['A','B','C','Cross']:
  a=[r for r in cuts if r['view']==x]
  assert len(a)==9
  print(x,'exposed',sum(int(r['visible'])>0 for r in a),'peak',max(int(r['change2']) for r in a),'total',sum(int(r['change2']) for r in a))
if 'time' in sys.argv:
 def course(file):
  return {r['View']:float(r['MeanMs']) for r in table(file)}
 before=course(e.parent/'Basin/BasinDAreas.tsv')
 after=course(e/'PrismDAreas.tsv')
 assert before.keys()==after.keys() and len(after)==124
 delta=sorted([[k,before[k],after[k],round(after[k]-before[k],6)] for k in before],key=lambda r:-r[3])
 save(e/'Delta.tsv',[['location','basin','prism','delta'],*delta])
 print('Largest changes',delta[:3],delta[-3:])
 print('Lost',[k for k in before if before[k]<5<=after[k]],'Gained',[k for k in before if after[k]<5<=before[k]])
if 'cost' in sys.argv:
 import statistics
 p=take('Cost','Costs.tsv Pixels.tsv')
 times=table(p/'Costs.tsv')
 pixels=table(p/'Pixels.tsv')
 out=[['site','groups','removed_pixels','changed_pixels','original','current','median_paired_delta','min_paired','max_paired']]
 for row in pixels:
  name=row['site']
  assert not int(row['reset'])
  seq=[[float(r['ms']) for r in times if r['site']==name and r['mode']==k] for k in ('original','current')]
  assert all(len(v)==8 for v in seq)
  diff=[b-a for a,b in zip(*seq)]
  out.append([name,row['groups'],row['removed'],row['before'],*(round(v,5) for v in (statistics.median(seq[0]),statistics.median(seq[1]),statistics.median(diff),min(diff),max(diff)))])
  print(*out[-1])
 save(e/'Paired.tsv',out)
if 'planks' in sys.argv:
 d=o/'PlankSurvey'
 msg=d.with_suffix('.txt').read_text(encoding='utf-8-sig')
 assert 'restored = True' in msg and 'isDirty = False' in msg
 for name in ['Layers.tsv','RQuay82924Near.jpg','RQuay82924Far.jpg','Tower1A2921Near.jpg','Tower1A2921Far.jpg']:
  shutil.copyfile(d/name,e/('Deck'+name))
 shutil.copyfile(d.with_suffix('.txt'),e/'Deck.txt')

