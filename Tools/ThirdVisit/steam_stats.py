"""Keep visible changes separate from covered cameras and check all static batch copies."""
from pathlib import Path
from offing_load import read,save
from mirror_report import metrics
import csv,shutil,sys
t=Path(__file__).resolve().parent
e=t/'Evidence/Steam'
e.mkdir(parents=True,exist_ok=True)
o=t/'Output'
def take(name,items):
 p=o/('Steam'+name)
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
 p=take('Walk','Audit.tsv Roster.tsv Moves.tsv Cuts.tsv Pool.tsv Eyes.tsv Mask.tsv Models.tsv RShore31Prior.jpg RShore31Auto.jpg')
 prior=e.parent/'Vela/Walk'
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
 assert len(masks)==len(old)==857 and all(a[:5]==b[:5] for a,b in zip(masks,old))
 from collections import Counter
 changed=Counter(a[0] for a,b in zip(masks,old) if a!=b)
 # The panel includes the connecting walks and crane frames in 2921.
 assert set(changed)<= {'2920','2921','2922'},changed
 split=[['group','transition','views','old_silhouette_delta','new_silhouette_delta']]
 for idx in sorted(changed):
  for level in ('0','1','2'):
   subset=lambda data:[x for x in data if x[0]==idx and x[1]==level]
   total=lambda data:sum(int(x[8])+int(x[9]) for x in subset(data))
   split.append([idx,level,len(subset(masks)),total(old),total(masks)])
 save(e/'Silhouettes.tsv',split)
 print('Changed silhouettes',changed,split[1:])
 assert read(p/'Pool.tsv')==read(prior/'Pool.tsv')

if 'decks' in sys.argv or 'grade' in sys.argv:
 grade='grade' in sys.argv
 prefix='Rise' if grade else 'Deck'
 if not grade:take('Check','Checks.tsv Side1L0.jpg Side1L1.jpg Side1L2.jpg Side-1L0.jpg Side-1L1.jpg Side-1L2.jpg')
 baseline=take('Grade' if grade else 'Base','Geometry.tsv Deck.tsv')
 test=take('Rise' if grade else 'Test','Geometry.tsv Deck.tsv')
 if not grade:take('Rays','Gaps.tsv Rays.tsv')
 if not grade:take('Pilot','Objects.tsv Study.tsv Level0.jpg Level1.jpg Level2.jpg Level3.jpg Diff0.jpg')
 assert read(baseline/'Geometry.tsv')!=read(test/'Geometry.tsv')
 counts=[]
 for x in [baseline,test]:
  rows=table(x/'Geometry.tsv')
  counts.append([(a['index'],a['level'],a['name'],a['parent'],a['material'],a['triangles']) for a in rows])
 # Covered-face removal is keyed to the exact input geometry. Refit
 # invalidates some reductions. Account for every restored triangle.
 cost=[['group','level','parent','before','after','difference']]
 assert len(counts[0])==len(counts[1])
 for x,y in zip(*counts):
  assert x[:-1]==y[:-1] and (x[1]!='0' or x==y)
  if x!=y:cost.append([x[0],x[1],x[3],x[-1],y[-1],int(y[-1])-int(x[-1])])
 save(e/(prefix+'Cost.tsv'),cost)
 print('Net change in triangles',sum(r[-1] for r in cost[1:]))
 from collections import Counter
 summary=Counter()
 checks=['jetty\tlevel\tsample\tnear\toriginal\tfit']
 rows=[['jetty','set','level','samples','near_contacts','near_missing','before_extra','after_extra','new_extra','before_missing','after_missing','before_pixel_change','after_pixel_change']]
 if grade:
  for tag in ('Grade','Rise'):
   take(tag,' '.join(f'Ramp{side}L{k}.jpg' for side in (-1,1) for k in range(3)))
 for jet in range(3,16):
  label='crossing' if jet<7 else 'pilot' if jet<10 else 'reserve'
  def heights(p,k):return list(map(float,(p/f'Heights{jet}L{k}.txt').read_text(encoding='utf-8-sig').splitlines()))
  src=heights(baseline,0)
  assert heights(test,0)==src
  for k in (1,2):
   a,b=heights(baseline,k),heights(test,k)
   assert len(a)==len(b)==len(src)>0
   checks.extend(f'{jet}\t{k}\t{j}\t{x}\t{y}\t{z}' for j,(x,y,z) in enumerate(zip(src,a,b)))
   # Exclude contact already present at full detail. All heights are from top-facing slat centroids.
   def contacts(h):return {i for i,y in enumerate(h) if y>=-.002}
   old=contacts(a)-contacts(src)
   now=contacts(b)-contacts(src)
   def misses(h):return sum(x < -90 for x in h)
   def pixels(p):return int(next(x for x in table(p/'Deck.tsv') if int(x['jetty'])==jet and int(x['level'])==k)['jump0'])
   rows.append([jet,label,k,len(src),len(contacts(src)),misses(src),len(old),len(now),len(now-old),misses(a),misses(b),pixels(baseline),pixels(test)])
   if grade:
    for split in [0,1,2]:
     slots=set(range(split,len(src),3))
     summary['audit',jet,k,split]=[len(slots),len(old&slots),len(now&slots),len((now-old)&slots)]
   for name in ('all',label):
    for metric,v in zip(rows[0][3:],rows[-1][3:]):summary[name,metric]+=v
   for p in [baseline,test]:
    if jet in (4,9,11,15):
     for z in (0,k):
      item=f'Cross{jet}L{z}.jpg'
      shutil.copyfile(p/item,e/p.name[5:]/item)
 save(e/(prefix+'Review.tsv'),rows)
 import gzip
 (e/(prefix+'Samples.tsv.gz')).write_bytes(gzip.compress(('\n'.join(checks)+'\n').encode(),mtime=0))
 totals=[['set',*rows[0][3:]]]+[[label,*[summary[label,key] for key in rows[0][3:]]] for label in ['pilot','crossing','reserve','all']]
 save(e/(prefix+'Totals.tsv'),totals)
 for r in totals:print(*r)
 print('Larger visual deltas',[r[:3]+r[-2:] for r in rows[1:] if r[-1]>r[-2]])
 if grade:
  save(e/'Offsets.tsv',[['jetty','level','position','samples','before_extra','after_extra','new_extra'],*[[jet,k,h,*summary['audit',jet,k,h]] for jet in range(3,16) for k in [1,2] for h in [0,1,2]]])
