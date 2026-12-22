"""Compare pre-callback batches, the rendered source, and post-callback batches."""
from mirror_report import *
from collections import defaultdict
def load(name,key):
 return list(csv.reader((o/name/(key+'.tsv')).read_text(encoding='utf-8-sig').splitlines(),delimiter='\t'))
tags=('FluteWalk','BathAudit','MirrorControl','MirrorWalk')
keys=('Eyes','Pool','Mask','Moves','Cuts')
def write(key,data):
 with (e/(key+'.tsv')).open('w',newline='',encoding='utf-8') as f:csv.writer(f,delimiter='\t',lineterminator='\n').writerows(data)
for tag in tags:
 assert load(tag,'Eyes')==load(tags[0],'Eyes')
 assert load(tag,'Pool')==load(tags[0],'Pool')
 assert len(load(tag,'Mask'))==241 and [a[6:] for a in load(tag,'Mask')]==[b[6:] for b in load(tags[0],'Mask')]
 assert len(load(tag,'Moves'))==850
 if tag in tags[2:]:
  state=(o/(tag+'.txt')).read_text(encoding='utf-8-sig')
  extra=sum(int(r[-1])>=0 for r in load(tag,'Cuts'))
  assert 'built = '+str(3918+extra) in state,state
  for file in ('Moves','Cuts','Mask'):
   (e/(tag+file+'.tsv')).write_bytes((o/tag/(file+'.tsv')).read_bytes())
pool=load('MirrorWalk','Pool')
assert len(pool)==4124
cuts=defaultdict(list)
for step,idx,src,dst,n in load('MirrorWalk','Cuts'):
 if int(n)>0:cuts[step].append((int(n),int(idx),src,dst))
rows=[]
stats=defaultdict(list)
for group in zip(*(load(tag,'Moves') for tag in tags)):
 assert len({x[0] for x in group})==1 and all(x[2]=='0' for x in group)
 step=group[0][0]
 a,b,c,d=[int(x[1]) for x in group]
 best=sorted(cuts[step],reverse=True)
 n,i,src,dst=best[0] if best else (0,-1,'','')
 if d>120:stats[i].append((n,step))
 rows.append([step,a,b,c,d,d-c,d-a,i,n,src,dst,pool[i][2].split(' | ')[0] if i>=0 else ''])
write('Walk',[['step','legacy','nine_baths','source','batch','vs_source','vs_legacy','dominant','pixels','from','to','members']]+rows)
write('Leaders',[['group','members','over_120','sum','steps']]+[[i,pool[i][2].split(' | ')[0] if i>=0 else 'unattributed',len(v),sum(x[0] for x in v),' '.join(x[1] for x in sorted(v,reverse=True))] for i,v in sorted(stats.items(),key=lambda x:-sum(n for n,_ in x[1]))])
for i,tag in enumerate(tags,1):
 print(tag,'total',sum(x[i] for x in rows),'flags',sum(x[i]>120 for x in rows),'peak',max(x[i] for x in rows))
print('batch vs source',sum(x[5]==0 for x in rows),'exact steps','flag disagreements',[x[:6] for x in rows if (x[3]>120)!=(x[4]>120)][:12])
for field in (5,6,4):
 print('worst',field,[x[:7] for x in sorted(rows,key=lambda x:-abs(x[field]))[:6]])
print('new flags vs legacy',sum(x[4]>120>=x[1] for x in rows))
import shutil
for step in {x[0] for k in (4,5,6) for x in sorted(rows,key=lambda x:-abs(x[k]))[:3]}:
 for tag in tags:
  for suffix in ('Auto','Prior'):
   pic=o/tag/(step+suffix+'.jpg')
   if pic.is_file():shutil.copy(pic,e/(tag+pic.name))

