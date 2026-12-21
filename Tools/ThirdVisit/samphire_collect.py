"""Audit the installed export, separate hidden views, and compare previous walks."""
from pathlib import Path
import csv, math, shutil, sys
from collections import Counter
t=Path(__file__).resolve().parent
e=t/'Evidence'/'Samphire'
o=t/'Output'
def read(p,header=True):
 with p.open(encoding="utf-8-sig") as f:
  return list((csv.DictReader if header else csv.reader)(f,delimiter='\t'))
def copy(p,q):
 q.parent.mkdir(exist_ok=True,parents=True)
 shutil.copyfile(p,q)
def session(label):
 p=o/('Samphire'+label+'.txt')
 txt=p.read_text(encoding="utf-8-sig")
 assert all(k in txt for k in ('same = True','isDirty = False','restored = True','Count = 1370','reverted = 0'))
 assert txt.split('activeUndo = ')[-1].split(',')[0]==txt.split('afterUndo = ')[-1].split(',')[0]
 copy(p,e/label/'Session.txt')
 return o/('Samphire'+label)
def coverage(g):
 visible=[r for r in g if int(r['visible_a'])+int(r['visible_b'])]
 return [len(g),len(visible),len(g)-len(visible),max(int(r['between']) for r in g),sum(int(r['between'])>120 for r in g)]
def saved(tag='Saved'):
 root=session(tag)
 for f in ['Angles.tsv','Inventory.tsv','Crown.txt','Side.tsv','Users.tsv','Aspects.txt','Skyline.tsv']:
  copy(root/f,e/tag/f)
 test=read(root/'Angles.tsv')
 pilot=read(e/'Check/Pilot.tsv')
 active={(r['id'],r['tier']):float(r['new']) for r in pilot}
 inv=read(root/'Inventory.tsv')
 got={(r['id'],r['level']):float(r['threshold']) for r in inv}
 assert got.keys()==active.keys()
 bad=[(k,got[k],active[k]) for k in active if not math.isclose(got[k],active[k],rel_tol=.00001)]
 print('Nominal cutoff mismatch',bad)
 assert len(test)==741 and len(set(r['name'] for r in test))==741
 assert all(int(r['redraw'])==0 for r in test)
 for key,idx in [('N','a'),('T','b')]:
  g=[r for r in test if r['name'][0]==key]
  wrong=[r['name'] for r in g if r[idx]!=r['choice'] or int(r['auto_'+idx])!=0]
  print(key,coverage(g),'choice mismatch',len(wrong),wrong[:5])
  print('Review',[(r['name'],r['between']) for r in g if int(r['between'])>120][:20])
 rows=['id\tpart\ttier\teyes\tobserved\tunobserved\tpeak\treview']
 for k in sorted(active):
  if math.isinf(active[k]):continue
  g=[r for r in test if (r['id'],r['a'])==k]
  part=next(r['raw'] for r in inv if r['id']==k[0])
  assert len(g)==19
  rows.append('\t'.join(map(str,[k[0],part,k[1],*coverage(g)])))
 (e/tag/'Summary.tsv').write_text('\n'.join(rows)+'\n')
 side=read(root/'Side.tsv')
 print('Eye steps',len(side),'peak',max(int(r['score']) for r in side),'redraw',max(int(r['redraw']) for r in side),'relevant',sum(bool(r['nursery']) for r in side))
 print('Side review',[(r['step'],r['score'],r['nursery']) for r in side if int(r['score'])>120][:20])
 assert len(side)==348 and len(set((r['eye'],r['step']) for r in side))==348
 assert not bad
def route(tag='Route'):
 root=session(tag)
 for label in ['Saved','Return','High']:
  old=e.parent/'Platform/PlatformFinal'/label
  new=root/label
  for f in ['Moves.tsv','Cuts.tsv','Eyes.tsv','Profile.tsv','Pool.tsv']:
   copy(new/f,e/tag/label/f)
  assert read(old/'Eyes.tsv',False)==read(new/'Eyes.tsv',False)
  a,b=[{x[0]:int(x[1]) for x in read(path/'Moves.tsv',False)} for path in [old,new]]
  assert a.keys()==b.keys()
  assert all(int(r[2])==0 for r in read(new/'Moves.tsv',False))
  print(label,len(b),'steps, peak',max(b.values()),'total',sum(a.values()),'to',sum(b.values()),'over 120',sum(k>120 for k in b.values()))
  print('Worst',Counter(b).most_common(5))
  changed=['eye\told\tnew\tdelta']+['\t'.join(map(str,[k,a[k],b[k],b[k]-a[k]])) for k in b if b[k]!=a[k]]
  (e/tag/label/'Changed.tsv').write_text('\n'.join(changed)+'\n')
  if label=='High':print('Quay 8',a['WQuay8'],b['WQuay8'])
if __name__=='__main__':
 {'saved':saved,'route':route,'final':lambda:saved('Final'),'return':lambda:route('Return')}[sys.argv[1]]()
