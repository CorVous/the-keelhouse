"""Compare complete and reserved approaches without discarding terminal culls."""
from pathlib import Path
import csv, shutil, collections
from mirror_report import metrics
t=Path(__file__).resolve().parent
e=t/'Evidence'/'Yard'
def read(f):
 return list(csv.reader(f.read_text(encoding='utf-8-sig').splitlines(),delimiter='\t'))
def load(tag,files,frames=None):
 f=t/'Output'/('Yard'+tag)
 msg=f.with_suffix('.txt').read_text(encoding='utf-8-sig')
 assert all(s in msg for s in ['restored = True','isDirty = False','same = True','Count = 1370']),msg
 if frames:assert f'built = {frames},' in msg
 a=list(csv.DictReader((f/'Audit.tsv').read_text(encoding='utf-8-sig').splitlines(),delimiter='\t'))
 singles={r['group'] for r in a if metrics(r)['unbatched']}
 assert singles==(set() if tag=='Stock' else {'Long view 1220','Long view 1221'}),singles
 assert len(a)==1370 and not any(any(v for k,v in metrics(r).items() if k!='unbatched') for r in a)
 p=e/tag
 p.mkdir(exist_ok=True,parents=True)
 if tag!='Stock':
  roster=read(f/'Roster.tsv')
  baseline=read(t.parent/'Tenth'/'JoinedList.tsv')
  assert {r[0] for r in roster if r[2]=='False'}=={'953960914','1032070106'}
  assert sorted((r[0],r[1],r[3]) for r in roster)==sorted((r[0],r[1],r[3]) for r in baseline)
  shutil.copyfile(f/'Roster.tsv',p/'Roster.tsv')
 for item in ['Audit',*files]:shutil.copyfile(f/(item+'.tsv'),p/(item+'.tsv'))
 shutil.copyfile(f.with_suffix('.txt'),p/'Run.txt')
 return p
def save(f,rows):
 with f.open('w',newline='',encoding='utf8') as out:csv.writer(out,delimiter='\t',lineterminator='\n').writerows(rows)
def masks(tag):
 p=load(tag,['Selection','Mask','Models'],2316)
 data={tuple(map(int,r[:3])):r[3:] for r in read(p/'Mask.tsv')}
 groups={}
 for r in read(p/'Models.tsv'):
  groups.setdefault(int(r[0]),[]).append((int(r[1]),r[2],r[3],int(r[5]),float(r[-1])))
 assert len(groups)==71 and len(data)==1158
 return data,groups
if __name__=='__main__':
 before,x=masks('Stock')
 after,y=masks('Saved')
 assert before.keys()==after.keys() and x.keys()==y.keys()
 lines=[['id','family','sample','switch','direction','fov','bias','stock_range','saved_range','stock_px','saved_px','delta_px','stock_lost','saved_lost','stock_gained','saved_gained']]
 sums=collections.defaultdict(list)
 count=collections.Counter()
 distances=[]
 for i in x:
  a=x[i];b=y[i]
  n=a[0][1]
  family='landing' if n.endswith(' landing') else 'car' if n.startswith('Cabin ') else 'chart' if n.endswith(' chart') else 'brake' if i==2652 else 'bath'
  count[family]+=1
  assert [(r[0],r[1]) for r in a]==[(r[0],r[1]) for r in b]
  if [r[2:4] for r in a]==[r[2:4] for r in b]:print('untouched',i,n)
  for k in range(1+a[-1][0]):
   for d in range(6):
    u,v=before[i,k,d],after[i,k,d]
    assert u[:2]==v[:2]
    distances.append(abs(float(u[2])-float(v[2])))
    h='pilot' if i in {233,250,2703,3101,2652} else 'reserved'
    cut='cull' if k==a[-1][0] else 'first' if k==0 else 'second'
    s=sum(map(int,u[-2:]));z=sum(map(int,v[-2:]))
    lines.append([i,family,h,cut,d,*u[:3],v[2],s,z,z-s,u[-2],v[-2],u[-1],v[-1]])
    for group in ('all',h,family):
     for key in (cut,'model' if cut!='cull' else 'terminal'):
      if key!='terminal':sums[group,key].append((s,z))
 assert count==dict(landing=20,car=32,chart=9,brake=1,bath=9)
 print('Max distance delta',max(distances),'over 1cm',sum(d>.01 for d in distances))
 save(e/'Comparison.tsv',lines)
 summary=[['sample','switch','pairs','stock_px','saved_px','improved','equal','worse','worst_delta']]
 for (name,cut),pairs in sorted(sums.items()):
  s,z=map(sum,zip(*pairs))
  delta=[b-a for a,b in pairs]
  row=[name,cut,len(pairs),s,z,sum(d<0 for d in delta),delta.count(0),sum(d>0 for d in delta),max(delta)]
  if name in ('all','reserved') or cut=='model':print(*row)
  summary.append(row)
 save(e/'Summary.tsv',summary)

