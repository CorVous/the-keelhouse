"""Compare reimported scene geometry against TackleBefore and two independent draw tests."""
from tackle_plan import *
import shutil
E=T/'Evidence/Tackle'
E.mkdir(exist_ok=True,parents=True)
def read(stage,name):
 return list(csv.reader((O/('Tackle'+stage)/(name+'.tsv')).open(encoding='utf-8-sig'),delimiter='\t'))
for tag in ('Set','Check'):
 for k in ('Plate','Selection','Shots','Items','Swaps','Views'):
  if tag=='Check' and k=='Items':
   # In-memory preview clones have no asset path or collider. Match saved file bindings to the parent.
   assert len(read(tag,k))==len(read('Blind',k))==len(read('Rig',k))==45
   for saved,preview,base in zip(read(tag,k),read('Rig',k),read('Blind',k)):
    assert saved[:6]==preview[:6] and saved[7]==preview[7]
    assert saved[:7]==base[:7] and saved[8:]==base[8:]
  else:assert read(tag,k)==read('Rig',k),(tag,k)
before,after=read('Blind','Shots'),read('Check','Shots')
assert len(before)==len(after)==384
assert all(x[:6]==y[:6] and int(y[-1])==0 for x,y in zip(before,after))
report=[]
def summary(*row):report.append('\t'.join(map(str,row)))
for group in ('Horn','Lace',''):
 for hold in (False,True):
  def sample(rows):
   return [int(r[7]) for r in rows if r[0].startswith(group) and any(key in r[0] for key in ['Pass','Outside','Stern'])==hold]
  a=sample(before);b=sample(after)
  summary(group or 'All','Reserved' if hold else 'Original',len(a),sum(a),sum(b),max(a),max(b))
names=set()
for no,name,path,(v,n,col,ix) in records():
 names.add(name)
 u,m,d,j=geo(name,'Check')
 if no==3:
  assert len(u)==len(v)+232 and len(j)==len(ix)+116
  assert np.array_equal(j[:len(ix)],ix) and np.array_equal(n,m[:len(n)]) and np.array_equal(col,d[:len(col)])
  delta=v-u[:len(v)]
  changed=delta[(delta!=0).any(1)]
  assert changed.shape==(112,3) and np.allclose(changed,[.011,0,0],atol=.00005)
  assert np.isfinite(u).all() and np.isfinite(m).all() and j.max()<len(u)
 else:
  assert np.array_equal(v,u) and np.array_equal(n,m) and np.array_equal(col,d)
  assert np.array_equal(np.delete(ix,plan(no,v,n,col,ix),axis=0),j)
 summary(name,len(ix),len(j),len(j)-len(ix))
a,b=[{r[0]:r for r in read(stage,'Manifest')} for stage in ['Before','Check']]
assert a.keys()==b.keys() and len(a)==873
for key in a:
 if key in names:continue
 assert (O/'TackleBefore'/a[key][1]).read_bytes()==(O/'TackleCheck'/b[key][1]).read_bytes(),key
summary('Unchanged mesh dumps',len(a)-len(names))
for stage in ('First','Trial','Find','Survey','Before','Full','Blind','Rig','Set','Check'):
 src=O/('Tackle'+stage)
 dst=E/stage
 dst.mkdir(exist_ok=True)
 for f in src.glob('*.tsv'):shutil.copyfile(f,dst/f.name)
 if stage in ('Find','Before','Check'):
  for f in src.glob('*.jpg'):shutil.copyfile(f,dst/f.name)
(E/'Results.tsv').write_text('\n'.join(report)+'\n')
print(*report,sep='\n')
def paint_by_part(stage):
 from collections import Counter
 assets={r[2]:r[4] for r in read(stage,'Items')}
 totals=Counter()
 for pose,a,i,b,j,count,paint in read(stage,'Swaps'):
  if int(paint):
   key=' + '.join(sorted({assets[a],assets[b]}))
   totals[key]+=int(paint)
 return totals
old,new=map(paint_by_part,['Blind','Check'])
assert sum(old.values())==156445 and sum(new.values())==101
with (E/'Attribution.tsv').open('w',encoding='utf-8',newline='') as out:
 writer=csv.writer(out,delimiter='\t')
 writer.writerow(['Mesh','Before','Saved'])
 for name in sorted(old.keys()|new.keys(),key=lambda k:(-old[k],k)):
  writer.writerow([name,old[name],new[name]])

