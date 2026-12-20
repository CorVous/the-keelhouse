"""Run after both Unity dumps and Plate scans. Keep weighted contacts separate from visible evidence."""
from span_dups import *
import span_dups,shutil
e=t/'Evidence'/'Span'
e.mkdir(exist_ok=True,parents=True)
def copy(src,dst):
 dst.parent.mkdir(exist_ok=True,parents=True);shutil.copyfile(src,dst)
def counts(tag):
 folder=t/'Output'/tag
 span_dups.o=folder
 sources,_,_=readfile('Source')
 rows,p,c=readfile('Built')
 hits=list(csv.reader((folder/'Built.hits').open(),delimiter='\t'))
 source=np.repeat(np.arange(len(sources)),[int(r[2]) for r in sources])
 ids=np.array([x[:2] for x in hits],int)
 assert len(source)==len(p)
 assert sources[8][3]=='Market Calcite' and sources[4][3]=='Market pierced toe'
 cut=np.cumsum([int(r[2]) for r in sources])
 assert np.array_equal(cut,np.cumsum([int(r[2]) for r in rows])[np.searchsorted(np.cumsum([int(r[2]) for r in rows]),cut)])
 stats=collections.defaultdict(list)
 for i,(j,k) in enumerate(source[ids]):
  stats[min(j,k),max(j,k),hits[i][-1]].append(float(hits[i][2]))
 with (e/(tag+'Contacts.tsv')).open('w',newline='') as f:
  w=csv.writer(f,delimiter='\t',lineterminator='\n')
  w.writerow(['first','second','opposite','contacts','overlapSum'])
  for (a,b,reverse),areas in sorted(stats.items()):
   w.writerow([sources[a][3],sources[b][3],reverse,len(areas),round(sum(areas),5)])
   if 8 in [a,b]:print(tag,a,b,reverse,len(areas),sum(areas))
 print(tag,len(rows),len(p),len(hits),sum(1 for r in hits if r[-1]=='True'))
 for name in ['Sources.tsv','SourceDup.tsv','BuiltDup.tsv']:
  copy(folder/name,e/tag/name)
 copy(folder.with_suffix('.txt'),e/tag/'Restore.txt')
 return {k:(len(v),round(sum(v),4)) for k,v in stats.items()}
a=counts('SpanScan');b=counts('SpanAfter')
print('unrelated differences',[(k,a.get(k),b.get(k)) for k in set(a)|set(b) if 8 not in k[:2] and a.get(k)!=b.get(k)][:10])
for name in ['Installed.txt','All/Patches.tsv']:
 copy(o/name,e/Path(name).name)
for tag in ['CoatWest','CoatTrim','CoatAll','CoatEast','CoatFinal']:
 folder=t/'Output'/tag
 copy(folder.with_suffix('.txt'),e/tag/'Restore.txt')
 copy(folder/'Checks.tsv',e/tag/'Checks.tsv')
 rows=list(csv.DictReader((folder/'Checks.tsv').open(),delimiter='\t'))
 for label in ['old','new']:
  r=[x for x in rows if x['version']==label]
  print(tag,label,len(r),sum(int(x['visible'])>0 for x in r),sum(int(x['order8']) for x in r),sum(int(x['order32']) for x in r))
 for key in {'CoatWest':['Lip'],'CoatTrim':['Lip'],'CoatAll':['EastLip'],'CoatEast':['Base','Lower'],'CoatFinal':['Lip','Yard','EastLip','Base','Lower','Behind','Buttress']}[tag]:
  for v in ['old','new']:
   copy(folder/(key+v+'.jpg'),e/tag/(key+v+'.jpg'))

import hashlib
def archive(folder):
 view=t/'Output'/folder
 rows=list(csv.reader((view/'Sources.tsv').open(encoding='utf-8-sig'),delimiter='\t'))
 pairs=collections.Counter()
 for r in csv.reader((view/'Built.hits').open(),delimiter='\t'):
  i,j=map(int,r[:2])
  def remap(x):
   if x<230449:return x
   if x<(259249 if folder=='SpanScan' else 247509):return -1
   return x+(0 if folder=='SpanScan' else 11740)
  p=sorted([remap(i),remap(j)])
  if min(p)>=0:pairs[(*p,r[-1])]+=1
 digests=[]
 for stage in ['Source','Built']:
  for suffix,stride in [('bin',36),('data',48)]:
   data=(view/(stage+'.'+suffix)).read_bytes()
   others=data[:230449*stride]+data[(259249 if folder=='SpanScan' else 247509)*stride:]
   digests.append([stage,suffix,hashlib.sha256(others).hexdigest()])
 return pairs,digests
p,d=archive('SpanScan');q,g=archive('SpanAfter')
with (e/'Unchanged.tsv').open('w') as report:
 for a,b in zip(d,g):print(*a,b[2],a==b,sep='\t',file=report)
 print('Unrelated pairs before, after, missing, new',sum(p.values()),sum(q.values()),sum((p-q).values()),sum((q-p).values()),sep='\t',file=report)
print((e/'Unchanged.tsv').read_text())
