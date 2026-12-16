import csv,collections
from pathlib import Path
out=Path("Tools/Sills/Output")
def road(phase):
 rows=list(csv.reader((out/('Road'+phase+'.tsv')).read_text(encoding='utf-8-sig').splitlines(),delimiter='\t'))
 allhits=collections.defaultdict(list)
 for n,j,l,h,p,y,items in rows:
  if not items:continue
  for x in items.split('|'):
   name,idx,depth=x.rsplit(':',2)
   allhits[(name,j)].append((float(depth),l,p,int(idx)))
 print(len(rows),len(allhits),sum(r[5]=='none' for r in rows))
 for k,ls in sorted(allhits.items(),key=lambda r:-len(r[1]))[:19]:print(*k,len(ls),*max(ls))

def test(phase):
 def read(tag):
  with (out/(tag+'.tsv')).open(encoding='utf-8-sig')as f:return list(csv.reader(f,delimiter='\t'))
 for key in ['Treads','Treads'+phase,'Ends'+phase]:
  profile=collections.defaultdict(list)
  for name,lane,h,p,hits in read(key):
   profile[name,int(lane)].append(float(hits.split('|')[0].split(':')[-1])if hits else -100)
  print(key,len(profile))
  for kind in set(n if not n.startswith('Wash')else 'Wash'for n,l in profile):
   s=[(max(abs(a-b)for a,b in zip(v,v[1:])),min(v),max(v),n,j)for (n,j),v in profile.items()if n.startswith(kind)]
   print(kind,max(s),min(v[1]for v in s))
 road(phase)

def joints(phase):
 import statistics
 data=collections.defaultdict(list)
 for k,y,b,t,*extra in csv.reader((out/('Joints'+phase+'.tsv')).read_text(encoding='utf-8-sig').splitlines(),delimiter='\t'):
  _,name,lane,s=k.split()
  data[name,int(lane)].append((float(b)-float(y),float(t)-float(y)))
 print(len(data),collections.Counter(len(v)for v in data.values()))
 for j in range(2):
  steps={k:max(abs(a[j]-b[j])for a,b in zip(v,v[1:]))for k,v in data.items()}
  print(['bed','scene'][j],len([v for v in steps.values()if v>.012]),sorted(steps.items(),key=lambda r:-r[1])[:4])
 return data
def charts(phase):
 data=collections.defaultdict(list)
 for k,x,y,z,b,t in csv.reader((out/('Charts'+phase+'.tsv')).read_text(encoding='utf-8-sig').splitlines(),delimiter='\t'):
  data[k].append((float(b),t))
 steps={k:max(abs(a[0]-b[0])for a,b in zip(v,v[1:]))for k,v in data.items()}
 print('charts',phase,len(steps),max(steps.values()),len([j for j in steps.values()if j>.01]),sorted(steps.items(),key=lambda r:-r[1])[:4])
 return data
from pathlib import Path
import csv,collections,math
folder=Path('Tools/Sills')
def grid(phase):
 d=collections.defaultdict(dict)
 for n,l,h,x,z,y,s in csv.reader((folder/'Output'/('Profile'+phase+'.tsv')).read_text(encoding='utf-8-sig').splitlines(),delimiter='\t'):
  d[n][int(l),int(h)]=(float(x),float(z),float(y) if s else None,s)
 return d


def steps(tag):
 for n,v in grid(tag).items():
  if n.split()[1] not in ('Bellows','West','Wind','Strainer'):continue
  width=6 if n.endswith('Strainer')else 16
  print(n,max((round(abs(v[i,j][2]-v[i,j-1][2]),5),i,j,v[i,j][3])for i in range(-width,width+1)for j in range(-39,61)))
steps('Saved')
import csv,collections
from pathlib import Path
out=Path("Tools/Sills/Output")
def results(tag):
 rows=(out/('Walk'+tag+'.txt')).read_text(encoding='utf-8-sig').splitlines()
 print(rows[0],len(rows)-1)
 print(collections.Counter(x.split()[0]for x in rows[1:]))
 print(collections.Counter(x.split('\t')[0]for x in rows[1:]).most_common(6))
 return set(rows[1:])
import struct
def routes():
 it=Path('Tools/Meridian/Output/Samples.tsv').read_text(encoding='utf-8-sig').splitlines()
 return [r.split('\t')for r in it if r.startswith(('Door ','Through ','Junction '))]
def series(t):return list(struct.iter_unpack('ff',(out/('Run'+t+'.bin')).read_bytes()))
rs=routes();old=series("Baseline");new=series('Saved')

def check():
 assert len(new)==len(rs)==len(old)==232844
 a=results('Baseline');b=results('Saved')
 assert a==b and len(b)==8 and all(r.startswith('Junction Orchard Inside neck')for r in b)
 for tag in ('Through ','Door ','Junction '):
  print(tag,len({v[0]for v in rs if v[0].startswith(tag)}))
 print((out/'CoverageSaved.txt').read_text())
 assert (out/'CoverageSaved.txt').read_text().splitlines()==['325512','309090']
 for k,p in joints('Saved').items():
  assert len(p)==21 and max(abs(a[1]-b[1])for a,b in zip(p,p[1:]))<.009
 for p in charts('Saved').values():
  assert max(abs(a[0]-b[0])for a,b in zip(p,p[1:]))<.006
 for k,span in [('Bellows',16),('Wind',16),('Strainer',6),('West arc',16)]:
  d=grid('Saved')['Door '+k]
  assert max(abs(d[i,j][2]-d[i,j-1][2])for i in range(-span,span+1)for j in range(-39,61))<.006
 test('Saved')
check()
