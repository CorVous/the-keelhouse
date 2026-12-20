"""Compare matched camera cuts, including the full district and reserve views."""
from pathlib import Path
import collections, csv, shutil, statistics
t=Path(__file__).resolve().parent
o=t/'Output'
e=t/'Evidence/Crown'
e.mkdir(exist_ok=True,parents=True)
def rows(tag,name):
 p=o/('Crown'+tag)/(name+'.tsv')
 shutil.copyfile(p,e/(tag+name+'.tsv'))
 return list(csv.reader(p.read_text(encoding='utf-8-sig').splitlines(),delimiter='\t'))
def summarise(tag):
 events=rows(tag,'Events')
 district=rows(tag,'District')
 groups=rows(tag,'Groups')
 trace=rows(tag,'Route')
 assert len(groups)==9 and len(trace)==(2 if tag in ('Reserve','Last') else 5)*312*9
 assert len(district)==(8 if tag in ('Reserve','Last') else 20)
 assert all(int(z[4])==0 for z in events)
 assert all(int(z[3])==0 for z in district)
 result=[]
 for name in [z[0] for z in groups]+['Whole 160']:
  ds=[(int(z[5]),z[0]) for z in events if z[1]==name] if name!='Whole 160' else [(int(z[2]),z[0]) for z in district]
  peak,key=max(ds,default=(0,'-'))
  result.append([tag,name,len(ds),sum(a for a,b in ds),peak,key])
 count=sum(z[2] for z in result)
 pixels=sum(z[3] for z in result)
 print(tag,count,pixels,max(result,key=lambda z:z[4]))
 if tag!='Before':
  for name in ('Draft Thrust block 1','Draft Thrust block 2','Draft Thrust block 0','Pinion','Draft Ninety six teeth','Quarter 493'):
   visible=[z for z in trace if z[3]==name and (z[5]=='False' or name=='Quarter 493')]
   print(name,collections.Counter(z[4] for z in visible))
  assert not any(z[3] in ['Draft Thrust block 0','Draft Thrust block 1','Draft Thrust block 2','Pinion','Draft Ninety six teeth'] and z[5]=='False' and int(z[4])<0 for z in trace)
  assert all(int(z[4])==0 for z in trace if z[3]=='Quarter 493')
 return result
totals=[]
for tag in ['Before','After','Reserve','Final','Last']:
 totals+=summarise(tag)
h=rows('Last','Horizon')
previous=rows('Reserve','Horizon')
assert len(previous)==len(h)
assert all(a[:3]==b[:3] and a[4]==b[4] for a,b in zip(previous,h))
# New braces overlap this line of sight. Report every score change and compare the worst cut.
print('Horizon changes',[(a[0],int(b[3])-int(a[3])) for a,b in zip(previous,h) if b[3]!=a[3]])
assert max(int(z[3]) for z in h)<=max(int(z[3]) for z in previous)
assert len(h)==28 and all(int(z[-1])==0 for z in h)
print('Horizon maximum',max(h,key=lambda z:int(z[3])))
with (e/'Summary.tsv').open('w',newline='') as f:
 w=csv.writer(f,delimiter='\t',lineterminator='\n')
 w.writerow(['pass','part','crossings','changed_pixels','largest','view'])
 w.writerows(totals)
shutil.copyfile(o/'Crown/Stock.tsv',e/'Stock.tsv')
for tag,frames in {'Before':['In3737_2_0_76','Out614_2_0_76','Out618_0_0_76','Out490_7_0_76'],'After':['Out550_District_0_76','In3825_District_0_76']}.items():
 for frame in frames:
  for mode in ['Auto','Prior']:
   name=frame+mode+'.jpg'
   shutil.copyfile(o/('Crown'+tag)/name,e/(tag+name))
for path in (o/'CrownReserve').glob('*Recheck.jpg'):
 shutil.copyfile(path,e/path.name)

for a,b in [('After','Final'),('Reserve','Last')]:
 for name in ['Groups','Route']:
  left,right=rows(a,name),rows(b,name)
  assert len(left)==len(right)
  for prev,nxt in zip(left,right):
   if 'Quarter 160' not in prev:
    assert prev==nxt,(prev,nxt)
   elif name=='Groups':
    assert prev[0:2]==nxt[0:2] and 0<float(nxt[-1])-float(prev[-1])<17
   else:
    assert prev[:-1]==nxt[:-1] and abs(float(prev[-1])-float(nxt[-1]))<4.5
 change=rows(b,'Events')
 baseline=rows(a,'Events')
 assert [r[:5] for r in change]==[r[:5] for r in baseline]
 print('Local delta',max(abs(int(x[5])-int(y[5])) for x,y in zip(change,baseline)))
print('Totals including district',[(tag,sum(z[3] for z in totals if z[0]==tag)) for tag in ['Before','After','Reserve','Final','Last']])
for path in (o/'CrownLast').glob('*Recheck.jpg'):
 shutil.copyfile(path,e/('Final'+path.name))

