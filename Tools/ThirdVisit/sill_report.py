"""Audit paired switches at each model's own cut, in isolation and inside the ship."""
from pathlib import Path
import csv,shutil,collections,sys
from mirror_report import metrics
t=Path(__file__).resolve().parent
e=t/'Evidence'/'Sill'
def read(f):
 return list(csv.reader(f.read_text(encoding='utf-8-sig').splitlines(),delimiter='\t'))
def save(f,rows):
 with f.open('w',newline='',encoding='utf8') as out:csv.writer(out,delimiter='\t',lineterminator='\n').writerows(rows)
def load(tag,files,frames=None):
 f=t/'Output'/('Sill'+tag)
 msg=f.with_suffix('.txt').read_text(encoding='utf-8-sig')
 assert all(s in msg for s in ['restored = True','isDirty = False','same = True','Count = 1370']),msg
 if frames:assert f'built = {frames},' in msg
 a=list(csv.DictReader((f/'Audit.tsv').read_text(encoding='utf-8-sig').splitlines(),delimiter='\t'))
 singles={r['group'] for r in a if metrics(r)['unbatched']}
 print('unbatched',tag,singles)
 assert singles<={'Long view 1220','Long view 1221'}
 assert len(a)==1370 and not any(any(v for k,v in metrics(r).items() if k!='unbatched') for r in a)
 p=e/tag
 p.mkdir(exist_ok=True,parents=True)
 roster=read(f/'Roster.tsv')
 baseline=read(t.parent/'Tenth'/'JoinedList.tsv')
 assert {r[0] for r in roster if r[2]=='False'}<={'953960914','1032070106'}
 assert sorted((r[0],r[1],r[3]) for r in roster)==sorted((r[0],r[1],r[3]) for r in baseline)
 for item in ['Audit','Roster',*files]:shutil.copyfile(f/(item+'.tsv'),p/(item+'.tsv'))
 shutil.copyfile(f.with_suffix('.txt'),p/'Run.txt')
 return p
def masks(tag):
 p=load(tag,['Selection','Mask','Models','Visible'],244*28)
 data={tuple(map(int,r[:3])):r[3:] for r in read(p/'Mask.tsv')}
 vis={tuple(map(int,r[:3])):r[3:] for r in read(p/'Visible.tsv')}
 groups={}
 for r in read(p/'Models.tsv'):
  groups.setdefault(int(r[0]),[]).append((int(r[1]),r[2],r[3],int(r[5]),float(r[-1])))
 assert len(groups)==92 and len(data)==2440 and len(vis)==976
 return data,groups,vis
pilot={233,234,250,2652,2703,3101}
if __name__=='__main__':
 a,g,v=masks('Old')
 if 'old' in sys.argv:
  for i in sorted(pilot):
   print(i,g[i][0][1],[(k,d,int(v[i,k,d][1]),sum(map(int,a[i,k,d][-2:]))) for k in range(1+g[i][-1][0]) for d in (0,2)])
  sys.exit()
 b,h,w=masks('New')
 assert a.keys()==b.keys() and g.keys()==h.keys() and v.keys()==w.keys()
 sums=collections.defaultdict(list)
 result=[['family','group','sample','angle','step','direction','distance_before','distance_after','shape_before','shape_after','active_before','active_after','visible_before','visible_after','visible_delta']]
 kinds=collections.Counter()
 for i,li in g.items():
  n=li[0][1]
  key='chart' if n.endswith(' chart') else 'landing' if n.endswith(' landing') else 'roof' if n.endswith(' canopy') else 'car' if n.startswith('Cabin ') else 'brake' if n.startswith('Tally - tide brake ') else 'bath'
  kinds[key]+=1
  assert [(x[0],x[1]) for x in li]==[(x[0],x[1]) for x in h[i]]
  assert [x[:4] for x in li if x[0]==0]==[x[:4] for x in h[i] if x[0]==0]
  for k in range(1+li[-1][0]):
   cut='cull' if k==li[-1][0] else 'first' if k==0 else 'second'
   for d in range(10):
    j=(i,k,d)
    assert a[j][:2]==b[j][:2]
    aa,bb=[sum(map(int,src[j][-2:])) for src in (a,b)]
    sample='pilot' if i in pilot else 'other'
    angle='high' if d>=6 else 'level'
    row=[key,i,sample,angle,cut,d,a[j][2],b[j][2],aa,bb]
    if j in v:
     u,z=[int(src[j][1]) for src in (v,w)]
     row.extend([v[j][0],w[j][0],u,z,z-u])
    else:row.extend(['']*5)
    result.append(row)
    for who in ('all',key,sample,angle):
     for part in ('all',cut):
      sums['mask',who,part].append((aa,bb))
      if j in v:sums['scene',who,part].append((u,z))
 assert kinds==dict(bath=9,brake=2,car=32,chart=9,landing=20,roof=20),kinds
 save(e/'Pairs.tsv',result)
 ranking=sorted([r for r in result[1:] if r[-1]!=''],key=lambda r:-r[-1])
 save(e/'Regressions.tsv',[result[0]]+[r for r in ranking if r[-1]>0])
 print('worst scene rises',[(r[1],r[4],r[5],*r[-3:]) for r in ranking[:6]])
 summary=[['test','sample','step','n','before','after','better','same','worse','flags_before','flags_after','worst_before','worst_after']]
 for (test,who,part),pairs in sorted(sums.items()):
  u,z=zip(*pairs)
  row=[test,who,part,len(pairs),sum(u),sum(z),sum(y<x for x,y in pairs),sum(y==x for x,y in pairs),sum(y>x for x,y in pairs),sum(x>120 for x in u),sum(x>120 for x in z),max(u),max(z)]
  if who=='all' or test=='scene' and part=='all':print(*row)
  summary.append(row)
 save(e/'Summary.tsv',summary)

