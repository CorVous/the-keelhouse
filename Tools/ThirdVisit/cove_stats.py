"""Keep visible changes separate from covered cameras and check all static batch copies."""
from pathlib import Path
from offing_load import read,save
from mirror_report import metrics
import csv,shutil,sys
t=Path(__file__).resolve().parent
e=t/'Evidence/Cove'
e.mkdir(parents=True,exist_ok=True)
o=t/'Output'
def take(name,items):
 p=o/('Cove'+name)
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
 prior=o/'PrismWalk'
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
 assert len(masks)==len(old)+11*(10*2+7*3) and masks[:len(old)]==old
 results=[['idx','level','visible','next','lost','gained','max_change']]
 for idx in [793,794,795,796,797,798,800,801,802,803,2923,2924,2929,2930,2931,2932,2933]:
  for level in range(1+(idx>=2923)):
   group=[list(map(int,r[6:10])) for r in masks if int(r[0])==idx and int(r[1])==level]
   assert len(group)==11
   results.append([idx,level,*map(sum,zip(*group)),max(r[2]+r[3] for r in group)])
 save(e/'Groups.tsv',results)
 print('Largest',sorted(results[1:],key=lambda r:-r[-1])[:4])
if 'angles' in sys.argv:
 p=take('Angles','Angles.tsv Route2924L0a.jpg Route2924L0b.jpg Swim2924L0b.jpg Below2929L0a.jpg Below2929L0b.jpg')
 rows=table(p/'Angles.tsv')
 assert len(rows)==108 and all(int(r['reset'])==0 for r in rows)
 for site in ('Over','Water','Deep','Other','Route','Swim','Below'):
  group=[r for r in rows if r['site']==site]
  print(site,len(group),sum(int(r['visible'])>0 for r in group),'changed',sum(int(r['change']) for r in group),'max',max(int(r['change']) for r in group))
 for r in sorted(rows,key=lambda r:-int(r['change']))[:6]:
  print(r['site'],r['idx'],r['level'],r['visible'],r['change'])
  for suffix in 'ab':
   name=r['site']+r['idx']+'L'+r['level']+suffix+'.jpg'
   if (p/name).exists():shutil.copyfile(p/name,e/'Angles'/name)
if 'pilot' in sys.argv:
 take('Source','Family.tsv')
 take('Cost','Probe.tsv Geometry.tsv')
 take('Pilot','Pilot.tsv Route2924Stock.jpg Route2924Close.jpg Swim2924Stock.jpg Below2929Stock.jpg')
if 'time' in sys.argv:
 def course(file):
  return {r['View']:float(r['MeanMs']) for r in table(file)}
 before=course(e.parent/'Prism/PrismDAreas.tsv')
 after=course(e/'CoveDAreas.tsv')
 assert before.keys()==after.keys() and len(after)==124
 delta=sorted([[k,before[k],after[k],round(after[k]-before[k],6)] for k in before],key=lambda r:-r[3])
 save(e/'Delta.tsv',[['location','prism','cove','delta'],*delta])
 print('Largest changes',delta[:3],delta[-3:])
 print('Lost',[k for k in before if before[k]<5<=after[k]],'Gained',[k for k in before if after[k]<5<=before[k]])

if 'cost' in sys.argv:
 import statistics
 p=take('Paired','Costs.tsv Pixels.tsv Before.tsv')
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
