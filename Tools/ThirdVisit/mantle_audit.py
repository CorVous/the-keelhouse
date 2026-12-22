"""Verify the Slings' closed and open nacre profiles and all eight lanes on frozen cameras."""
import re,sys,shutil
from pathlib import Path
from collections import defaultdict
T=Path(__file__).resolve().parent
O=T/'Output'
saved='saved' in sys.argv
D=T/'Evidence'/'Mantle' if saved else O/'Mantle'
D.mkdir(exist_ok=True)
walks=['Slings '+x for x in ('East descent','Between the shells','Loop to the lintel','Loop to the lintel','Seed tunnel','Seed tunnel','Bobbin landing','Loop to the lintel')]
shell='Slings Mending shell'
seed='Slings Seed case'
def read(f):
 return [row.split('\t') for row in f.read_text(encoding='utf-8-sig').splitlines()]
def write(name,rows):
 (D/name).write_text(''.join('\t'.join(map(str,row))+'\n' for row in rows),encoding='utf8')
def copy(p):
 if not saved:return
 to=D/p.relative_to(O)
 to.parent.mkdir(exist_ok=True,parents=True)
 shutil.copyfile(p,to)
issues=[]
def require(ok,msg):
 if not ok:issues.append(msg)
family=read(O/'Mantle/Family.tsv')
assert len(family)==774 and {x[0] for x in family if x[2] in ('Lustre','Celadon')}=={shell,seed,'Reachline - 3537'}
copy(O/'Mantle/Family.tsv')
metrics=[['group','course','before cuts','after cuts','before total','after total','before peak','after peak','worst new cut']]
lanes=[['test','walk','owner','samples','wrong tier','disabled','greatest distance','lowest shell detail at <230m']]
summary=[['course','samples','cuts','above threshold','peak','deck samples','coarse deck','disabled deck','shell within 230m','coarse shell within 230m']]
for suffix,n in (('',2857),('Reserve',6020),('Bank',3684)):
 prefix='Mantle'+suffix
 baseline=prefix+'Before'
 trial=prefix+('Trial' if suffix=='Bank' else 'TrialTwo')
 post=prefix+'Saved' if saved else trial
 tests=list(dict.fromkeys([baseline]+([prefix+'Trial'] if suffix!='Bank' else [])+[trial,post]))
 scores={};ev={}
 for test in tests:
  f=O/test
  report=O/(test+'.txt')
  assert all(t in report.read_text(encoding='utf-8-sig') for t in ('same = True','isDirty = False','restored = True','reverted = 0'))
  assert (f/'Eyes.tsv').read_bytes()==(O/baseline/'Eyes.tsv').read_bytes()
  eyes=read(f/'Eyes.tsv')
  assert len(eyes)==n and len({x[0] for x in eyes})==n
  assert len(read(f/'Groups.tsv'))==14
  data=read(f/'Route.tsv')
  assert len(data)==n*14
  deck=defaultdict(list);contact=defaultdict(list)
  bysite={};profiles=defaultdict(int)
  for site,group,l,active,dist in data:
   profiles[group]+=1
   m=re.search(r'Walk(\d)',site)
   if group==shell and float(dist)<230:
    contact[site]=(l,active)
   if group==seed or group==shell:
    if test==post:assert int(l)>=0 and active=='True'
   if m and group==walks[int(m[1])]:
    assert site not in bysite
    bysite[site]=int(m[1])
    deck[site.startswith('Low'),int(m[1])].append((int(l),active,float(dist),site))
  assert len(profiles)==14 and set(profiles.values())=={n}
  assert len(bysite)==(2444 if suffix else 1222) and len(deck)==(16 if suffix else 8)
  bad=hidden=0
  for (low,idx),items in sorted(deck.items()):
   coarse=sum(x[0]!=0 for x in items)
   disabled=sum(x[1]!='True' for x in items)
   bad+=coarse;hidden+=disabled
   minimum=max([int(contact[x[3]][0]) for x in items if x[3] in contact],default='-')
   lanes.append([test+(' low' if low else ''),idx,walks[idx],len(items),coarse,disabled,round(max(x[2] for x in items),3),minimum])
  coarseShell=sum(x!=('0','True') for x in contact.values())
  if test==post:require(bad+hidden+coarseShell==0,(test,bad,hidden,coarseShell))
  events=read(f/'Events.tsv')
  assert events and all(int(x[4])==0 for x in events)
  ev[test]=events
  total=sum(int(x[5]) for x in events)
  scores[test]=defaultdict(list)
  for row in events:scores[test][row[1]].append((int(row[5]),row[0]))
  summary.append([test,n,len(events),total,max(int(x[5]) for x in events),len(bysite),bad,hidden,len(contact),coarseShell])
  print(*summary[-1])
  for fname in ('Groups.tsv','Events.tsv'):copy(f/fname)
  if test in (post,baseline):
   copy(f/'Eyes.tsv')
   for g,items in scores[test].items():
    peak,site=max(items)
    if peak>=40:
     for mode in ('Auto','Prior'):copy(f/(site+mode+'.jpg'))
   for key in ('Cross1x87','Reverse187','Walk1B71','Reverse94','WideWalk1A90','LowWideWalk1B71'):
    if (f/(key+'.jpg')).is_file():copy(f/(key+'.jpg'))
   copy(report)
  if test in (baseline,post):
   write(test+'Walks.tsv',[[x[3],walks[idx],*x[:3]] for (_,idx),items in deck.items() for x in items])
 if saved:
  assert [x[:5] for x in ev[post]]==[x[:5] for x in ev[trial]]
  require(max(abs(int(a[5])-int(b[5])) for a,b in zip(ev[post],ev[trial]))<=50,('preview drift',post))
 for group in sorted(set(scores[baseline])|set(scores[post])):
  x=scores[baseline][group];y=scores[post][group]
  a=sum(i for i,_ in x);b=sum(i for i,_ in y)
  high=max(x,default=(0,''))[0];peak,label=max(y,default=(0,'-'))
  metrics.append([group,prefix,len(x),len(y),a,b,high,peak,label])
  if group.startswith('District'):
   print('district',*metrics[-1])
  else:
   require(b<a and peak<high,metrics[-1])
 require(sum(int(row[5]) for row in ev[post])<.1*sum(int(row[5]) for row in ev[baseline]),('aggregate',post))
write('Comparison.tsv',metrics)
write('Coverage.tsv',lanes)
write('Summary.tsv',summary)
assert not issues,issues

