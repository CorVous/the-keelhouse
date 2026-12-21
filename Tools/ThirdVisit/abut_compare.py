"""Compare per-site, per-turn and cold-start data, retaining all slow frames in the mean."""
from pathlib import Path
from statistics import median
import csv, shutil, sys
T=Path(__file__).resolve().parent
E=T/'Evidence'
U=T.parent/'Visit'/'Output'/'bench'/'Output'
a='AbutRepeat' if sys.argv[1:]==['aisle'] else 'TrussWalk'
b='AisleWalk' if sys.argv[1:]==['aisle'] else 'AbutRepeat' if sys.argv[1:]==['repeat'] else 'AbutWalk'
if sys.argv[1:]==['shore']:a,b='AisleWalk','ShoreWalk'
if sys.argv[1:]==['veil']:a,b='ShoreWalk','VeilWalk'
if sys.argv[1:]==['samphire']:a,b='VeilWalk','SamphireWalk'
if sys.argv[1:]==['operculum']:a,b='SamphireWalk','OperculumWalk'
if sys.argv[1:]==['bend']:a,b='OperculumWalk','BendWalk'
if sys.argv[1:]==['sextant']:a,b='BendWalk','SextantWalk'
if sys.argv[1:]==['spanreach']:a,b='SextantWalk','SpanReachWalk'
if sys.argv[1:]==['quay']:a,b='SpanReachWalk','QuayWalk'
if sys.argv[1:]==['quayrepeat']:a,b='QuayWalk','QuayRepeat'
def read(p):
 with p.open(encoding='utf-8-sig') as f:return list(csv.DictReader(f,delimiter='\t'))
def integrity(k):
 s=(U/(k+'.txt')).read_text(encoding='utf-8-sig')
 assert all(x in s for x in ['restored = True','isDirty = False','Count = 1370','same = True','reverted = 0'])
 assert s.split('activeUndo = ')[1].split(',')[0]==s.split('afterUndo = ')[1].split(',')[0]
 sky=read(U/k/'Skyline.tsv')
 if k in ('QuayWalkD','QuayRepeatD'):
  prior=read(U/'SpanReachWalkD'/'Skyline.tsv')
  assert len(sky)==36 and len(prior)==35
  assert sky[2]['district']=='12' and sky[2]['full']=='30868' and sky[2]['reduced']=='7044'
  assert all(int(x['index'])==i for i,x in enumerate(sky))
  assert [dict(r,index=str(i)) for i,r in enumerate(sky[:2]+sky[3:])]==prior
  visits=read(U/k/'SkylineViews.tsv')
  before=read(U/'SpanReachWalkD'/'SkylineViews.tsv')
  assert len(visits)==len(before)==362
  for x,y in zip(visits,before):
   mask=int(x['mask'])
   assert x['view']==y['view'] and ((mask&3)|((mask>>3)<<2))==int(y['mask'])
   assert int(x['faces_removed'])-int(y['faces_removed'])==(30868-7044 if mask&4 else 0)
 elif k in ('SextantWalkD','SpanReachWalkD'):
  pack=read(E/'Bundlefef7dfc0/Candidate/Serialized.tsv')
  assert len(sky)==len(pack)==35 and sky==read(E/'Bundlefef7dfc0/Sextant/Skyline.tsv')
  assert all(x[f]==y[f] for x,y in zip(sky,pack) for f in ('index','district','near','far','full','reduced'))
  visits=read(U/k/'SkylineViews.tsv')
  route=read(E/'Bundlefef7dfc0/Candidate/Route.tsv')
  assert len(visits)==len(route)==362
  assert all((x['view'],x['mask'],x['faces_removed'])==(y['view'],y['packageMask'],y['packageSaved']) for x,y in zip(visits,route))
 elif k in ('OperculumWalkD','BendWalkD'):
  assert len(sky)==35 and sky[:-1]==read(U/'SamphireWalkD'/'Skyline.tsv')
  assert [int(sky[-1][f]) for f in ('index','district','near','far','full','reduced')]==[34,1,1300,1324,52800,8950]
 else:assert len(sky)==34
 for i,n in [(11,53278),(324,34172),(325,24206)]:
  r,=[x for x in sky if int(x['district'])==i]
  assert int(r['full'])==n and 0<int(r['reduced'])<n
for k in (b+'D',):
 integrity(k)
 for item in ('Skyline.tsv','Aspects.txt','Ranges.txt'):
  shutil.copyfile(U/k/item,E/b/(k+item))

def sites(k):
 d={r['View']:r for r in read(E/k/(k+'DAreas.tsv'))}
 assert len(d)==124 and sum(int(r['Renders']) for r in d.values())==20796
 assert sum(int(r['Turns']) for r in d.values())==362
 return d
p,q=sites(a),sites(b)
assert p.keys()==q.keys()
def mean(d,k):return float(d[k]['MeanMs'])
def state(d,k):return 'over' if mean(d,k)>=5 else 'under'
hdr='site\tbefore\tafter\tdelta\tbefore_state\tafter_state\tmissed_turns\tturns'
lines=[hdr]
for k in sorted(q,key=lambda v:mean(q,v),reverse=True):
 assert p[k]['Renders']==q[k]['Renders'] and p[k]['Turns']==q[k]['Turns']
 lines.append('\t'.join([k,p[k]['MeanMs'],q[k]['MeanMs'],f'{mean(q,k)-mean(p,k):+.6f}',state(p,k),state(q,k),q[k]['TurnsAtLeast5'],q[k]['Turns']]))
(E/b/'Paired.tsv').write_text('\n'.join(lines)+'\n',encoding='utf8')
for state1,state2 in [('under','over'),('over','under')]:
 print(state1,'to',state2,[k for k in q if state(p,k)==state1 and state(q,k)==state2])
print('Median delta',median(mean(q,k)-mean(p,k) for k in q))
print('Total mean', sum(mean(q,k)*int(q[k]['Renders']) for k in q)/20796)
for k in ['Pier','Right','Harp','ReverseCanal','Lark']:
 print(k,p[k]['MeanMs'],q[k]['MeanMs'])
print('Paired median of slow prior sites',median(mean(q,k)-mean(p,k) for k in q if state(p,k)=='over'))

