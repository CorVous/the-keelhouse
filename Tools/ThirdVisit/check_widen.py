"""Report each transition, including regressions. A flag is a review cue."""
from pathlib import Path
import csv,statistics
T=Path(__file__).resolve().parent
E=T/'Evidence/Widen'
def table(p):return list(csv.reader(p.open(encoding='utf-8-sig'),delimiter='\t'))
def report(rows):
 n=len(rows)
 x=[int(a[1]) for a in rows]
 assert n==425 and len({a[0] for a in rows})==n
 assert all(int(a[2])==0 for a in rows)
 return [n,sum(v>120 for v in x),sum(x),max(x),rows[x.index(max(x))][0]]
def write(p,rows):
 with p.open('w',encoding='utf8',newline='') as f:csv.writer(f,delimiter='\t',lineterminator='\n').writerows(rows)
def compare(a,b):
 x,y=[table(E/t/'Moves.tsv') for t in [a,b]]
 assert [r[0] for r in x]==[r[0] for r in y]
 for f in ('Eyes.tsv','Profile.tsv'):
  assert (E/a/f).read_bytes()==(E/b/f).read_bytes()
 rows=[['step','before','after','status']]
 for (name,before,*_),(other,after,*_) in zip(x,y):
  if max(int(before),int(after))<=120:continue
  kind='new' if int(before)<=120 else 'cleared' if int(after)<=120 else 'remains'
  rows.append([name,before,after,kind])
 print(a,b,{k:sum(r[3]==k for r in rows) for k in ('new','cleared','remains')})
 write(E/(a+'To'+b+'.tsv'),rows)
def cost():
 raw=table(E/'Cost/Probe.tsv')
 vals={}
 for place,mode,run,start,ms,peak in raw:
  vals.setdefault((place,mode),{}).setdefault(int(run),[]).append(float(peak))
 assert len(vals)==28
 out=[['turn','control','all','exceptTrack','repeat','deltaFromMeanControl']]
 for site,mode in vals:
  if mode!='Normal':continue
  median=[]
  for name in ('Normal','Edge','Walk','Full'):
   sample=vals[site,name]
   assert len(sample)==6
   assert all(len(row)==36 for row in sample.values())
   median.append(statistics.median(statistics.mean(row) for row in sample.values()))
  out.append([site,*[round(m,4) for m in median],round(median[1]-(median[0]+median[3])/2,4)])
 write(E/'Cost/Median.tsv',out)
def family():
 import math
 expected=table(E/'Proof/Pool.tsv')
 original=table(E/'Low/Pool.tsv')
 missing=[]
 rows=[['index','group','old','trial','installed','match']]
 assert len(expected)==len(original)==4124
 for tag,scale in [('Saved',1),('Return',1.5),('High',2)]:
  saved=table(E/tag/'Pool.tsv')
  assert len(saved)==len(expected)
  for i,(a,b,c) in enumerate(zip(original,expected,saved)):
   assert a[:4]==b[:4]==c[:4] and int(a[0])==i
   target=b[4].split()
   actual=c[4].split()
   matches=len(target)==len(actual) and all(math.isclose(float(x),float(y)/scale,rel_tol=.00001) for x,y in zip(target,actual))
   if tag=='Saved' and (not matches or a[4]!=b[4]):
    rows.append([a[0],a[1],a[4],b[4],c[4],matches])
   if not matches:missing.append((tag,a[0],a[1],target,actual))
 write(E/'Coverage.tsv',rows)
 assert not missing, missing[:5]
 print(len(rows)-1,'changed groups on Low, all three profiles match')
def high():
 first=E.parent/'FarSide/Walk'
 assert (first/'Eyes.tsv').read_bytes()==(E/'High/Eyes.tsv').read_bytes()
 a=table(first/'Moves.tsv')
 b=table(E/'High/Moves.tsv')
 assert len(a)==len(b)==850 and [r[0] for r in a]==[r[0] for r in b]
 assert all(int(r[2])==0 for r in b)
 rows=[['step','old','new']]+[[x[0],x[1],y[1]] for x,y in zip(a,b)]
 write(E/'HighComparison.tsv',rows)
 print('High',len(b),'flags',sum(int(r[1])>120 for r in b),'peak',max(int(r[1]) for r in b))
if __name__=='__main__':
 summary=[['pass','steps','over120','changedPixels','peak','worstStep']]
 for tag in ['Low','Retest','Both','Proof','Medium','Cross','Saved','Return']:
  if not (E/tag/'Moves.tsv').is_file():continue
  audit=(E/tag/'Restore.txt').read_text(encoding='utf-8-sig')
  assert all(key in audit for key in ('same = True','isDirty = False','restored = True'))
  summary.append([tag,*report(table(E/tag/'Moves.tsv'))])
  if tag in ('Saved','Proof'):compare('Low',tag)
  if tag in ('Return','Cross'):compare('Medium',tag)
 write(E/'Summary.tsv',summary)
 if (E/'Cost/Probe.tsv').exists():cost()
 if (E/'High/Pool.tsv').exists():
  family()
  high()

