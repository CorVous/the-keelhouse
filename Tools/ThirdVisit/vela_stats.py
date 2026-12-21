"""Keep visible changes separate from covered cameras and check all static batch copies."""
from pathlib import Path
from offing_load import read,save
from mirror_report import metrics
import csv,shutil,sys
t=Path(__file__).resolve().parent
e=t/'Evidence/Vela'
e.mkdir(parents=True,exist_ok=True)
o=t/'Output'
def take(name,items):
 p=o/('Vela'+name)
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
 p=take('Walk','Audit.tsv Roster.tsv Moves.tsv Cuts.tsv Pool.tsv Eyes.tsv Mask.tsv Models.tsv RYera16Prior.jpg RYera16Auto.jpg RYera20Prior.jpg RYera20Auto.jpg WYera13Prior.jpg WYera13Auto.jpg')
 prior=e.parent/'BelowDeck/Final/Walk'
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
 assert changed=={'2650':15,'2651':15,'2344':10},changed
 assert {i[0] for i,j in zip(read(p/'Pool.tsv'),read(prior/'Pool.tsv')) if i!=j}=={'2343','2344','2650','2651'}
 for k in (0,1,2):
  print('Masks',k,[sum(int(x[8])+int(x[9]) for x in rows if x[0] in ('2650','2651','2344') and int(x[1])==k) for rows in (old,masks)])
 for key in ('RYera16','RYera20','WYera13'):
  for suffix in ('Prior','Auto'):
   src=o/('BelowDeckFinalWalk/'+key+suffix+'.jpg')
   dest=e/'Walk'/('Stock'+key+suffix+'.jpg')
   if src.exists():shutil.copyfile(src,dest)
   assert dest.is_file()
if 'angles' in sys.argv or 'reach' in sys.argv:
 p=take('Pilot','Trial.tsv Objects.tsv v0a.jpg v0b.jpg v3a.jpg v3b.jpg')
 old=take('Stock','Angles.tsv Members.tsv')
 trial='reach' not in sys.argv
 name61='Final' if trial else 'Reach'
 new=take(name61,'Angles.tsv Members.tsv')
 rows=table(old/'Angles.tsv')
 updates=table(new/'Angles.tsv')
 assert len(rows)==130 and len(updates)==(260 if trial else 330)
 assert all(int(x['repeat'])==0 for x in rows+updates)
 def key(x):return (x['bank'],x['cut'],int(x['angle']))
 index={key(x):x for x in updates}
 assert len(index)==(260 if trial else 330)
 data=[['bank','cut','angle','prior_dist','new_dist','prior_visible','prior','fixed_visible','fixed','actual_visible','actual']]
 for x in rows:
  i,k,j=key(x)
  a=index[i,k,j+13];b=index[i,k,j]
  assert all(abs(float(x[z])-float(a[z]))<.001 for z in ('x','y','z','distance'))
  data.append([int(i),int(k),j,*map(float,[x['distance'],b['distance']]),*map(int,[x['shown'],x['changed'],a['shown'],a['changed'],b['shown'],b['changed']])])
 save(e/name61/'Cameras.tsv',data)
 out=[['bank','cut','version','exposed','total','peak','flags','worst_angle']]
 for i,k in sorted(set(tuple(x[:2]) for x in data[1:])):
  g=[x for x in data[1:] if x[:2]==[i,k]]
  assert len(g)==13
  for name,j in [('stock',6),('same',8),('actual',10)]:
   peak=max(g,key=lambda x:x[j])
   out.append([i,k,name,sum(x[j-1]>0 for x in g),sum(x[j] for x in g),peak[j],sum(x[j]>120 for x in g),peak[2]])
   if name!='same' and peak[j]>120:
    d=old if name=='stock' else new
    for suffix in 'ab':
     photo=f'V{i}L{k}D{peak[2]}{suffix}.jpg'
     shutil.copyfile(d/photo,e/d.name[4:]/photo)
  print(i,k,*(r[3:] for r in out[-3:]))
 save(e/name61/'Summary.tsv',out)
 for d in (old,new):
  meshes=table(d/'Members.tsv')
  print(d.name,[(i,[sum(int(r['triangles']) for r in meshes if r['bank']==i and int(r['level'])==j) for j in range(3)]) for i in ('2650','2651','2343','2344')])
if 'time' in sys.argv:
 def course(file):
  return {r['View']:float(r['MeanMs']) for r in table(file)}
 before=course(e.parent/'BelowDeck/BelowDeckDAreas.tsv')
 after=course(e/'VelaDAreas.tsv')
 assert before.keys()==after.keys() and len(after)==124
 delta=sorted([[k,before[k],after[k],round(after[k]-before[k],6)] for k in before],key=lambda r:-r[3])
 save(e/'Delta.tsv',[['location','below_deck','vela','delta'],*delta])
 print('Largest changes',delta[:3],delta[-3:])
 print('Lost',[k for k in before if before[k]<5<=after[k]],'Gained',[k for k in before if after[k]<5<=before[k]])

if 'angles' in sys.argv or 'reach' in sys.argv:
 import math,itertools
 def pos(s):return tuple(float(v) for v in s.strip('()').split(','))
 pivots={int(r[0]):pos(r[3]) for r in read(e.parent/'BelowDeck/Final/Walk/Pool.tsv')}
 clearance=[['group','max_bounds_corner_m','before_m','after_m','before_margin_m','after_margin_m']]
 for bank in [2650,2651,2343,2344]:
  boxes=[r for r in meshes if r['bank']==str(bank) and r['level']=='0']
  dist=max(math.dist(pivots[bank],corner) for r in boxes for corner in itertools.product(*zip(pos(r['min']),pos(r['max']))))
  row=next(x for x in data[1:] if x[:3]==[bank,0,2])
  clearance.append([bank,round(dist,4),row[3],row[4],round(row[3]-dist,4),round(row[4]-dist,4)])
 print('Margins',clearance[1:])
 save(e/name61/'Clearance.tsv',clearance)

 if not trial:
  test=[['bank','cut','exposed','sum','peak','over_120','peak_angle']]
  for bank,cut in sorted(set(tuple(x[:2]) for x in data[1:])):
   group=[index[str(bank),str(cut),j] for j in range(26,33)]
   worst=max(group,key=lambda r:int(r['changed']))
   test.append([bank,cut,sum(int(r['shown'])>0 for r in group),sum(int(r['changed']) for r in group),int(worst['changed']),sum(int(r['changed'])>120 for r in group),worst['angle']])
   if int(worst['changed'])>120 or (bank in (2650,2344) and cut==0):
    for suffix in 'ab':
     pose=worst['angle'] if int(worst['changed'])>120 else '26'
     name=f'V{bank}L{cut}D{pose}{suffix}.jpg'
     shutil.copyfile(new/name,e/name61/name)
  save(e/name61/'Reserved.tsv',test)
  print('Reserved',test[1:])
  for num in (6,8,10):
   print(num,'shown/total/over120/max',sum(x[num-1]>0 for x in data[1:]),sum(x[num] for x in data[1:]),sum(x[num]>120 for x in data[1:]),max(x[num] for x in data[1:]))
  for num in (8,10):
   print('Regressions over 120', [x for x in data[1:] if x[num]>120 and x[num]>x[6]])
  for name in ('V2650L1D6','V2650L0D30','V2344L0D30'):
   for suffix in 'ab':
    q=new/(name+suffix+'.jpg')
    if q.exists():shutil.copyfile(q,e/name61/q.name)

if 'repeat' in sys.argv:
 names=['BelowDeck','Vela','VelaRepeat']
 def read_run(label,kind):
  return table(e.parent/label/((label+'D' if kind=='Areas' else '')+kind+'.tsv'))
 means=[{x['View']:float(x['MeanMs']) for x in read_run(name,'Areas')} for name in names]
 assert all(len(a)==124 and a.keys()==means[0].keys() for a in means)
 compare=[]
 for v in means[0]:
  values=[a[v] for a in means]
  compare.append([v,*values,min(values),max(values),sum(z>=5 for z in values)])
 compare.sort(key=lambda x:-x[4])
 save(e/'Recurring.tsv',[['site','prior','first','repeat','min','max','at_least_5'],*compare])
 print('Slow all',[(x[0],x[3]) for x in compare if x[6]==3])
 print('Slow both Vela',[(x[0],x[3]) for x in compare if x[3]>=5 and x[2]>=5 and x[1]<5])
 print('New slow repeat',[(x[0],x[3]) for x in compare if x[3]>=5 and x[2]<5])
 print('Under target again',[(x[0],x[3]) for x in compare if x[3]<5 and x[2]>=5])
 episodes=[{(x['view'],x['pass'],int(x['index'])):float(x['interval_ms']) for x in read_run(name,'AlignedIntervals')} for name in names]
 print('Hitches',[len(z) for z in episodes])
 print('Same frame',set(episodes[1]).intersection(episodes[2]))
 print('Same test',{k[:2] for k in episodes[1]}.intersection(k[:2] for k in episodes[2]))
 print('Longest',sorted(episodes[-1].items(),key=lambda x:-x[1])[:3])
 dist=[{(x['view'],x['pass']):x for x in read_run(n,'Distributions')} for n in names]
 assert all(len(a)==362 and a.keys()==dist[0].keys() for a in dist)
 result=[]
 for k in dist[0]:
  d=[a[k] for a in dist]
  assert len(set(x['observations'] for x in d))==1
  ms=[float(x['median']) for x in d]
  result.append([*k,int(d[0]['observations']),*ms,sum(z>=5 for z in ms),*[float(x['peak']) for x in d]])
 save(e/'RecurringTurns.tsv',[['view','pass','samples','prior_p50','first_p50','repeat_p50','median_over','prior_peak','first_peak','repeat_peak'],*sorted(result,key=lambda r:-min(r[3:6]))])
 print('Slow medians all',sum(r[6]==3 for r in result))
 print('ReverseCanal', [r for r in result if r[0]=='ReverseCanal'])

