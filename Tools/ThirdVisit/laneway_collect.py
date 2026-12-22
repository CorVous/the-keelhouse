"""Preserve the actual district transitions, including failures and unreadable controls."""
from pathlib import Path
import shutil, csv, re
T=Path(__file__).resolve().parent
O=T/'Output'
E=T/'Evidence'/'Laneway'
def read(folder,key):
 with (folder/(key+'.tsv')).open(encoding='utf-8-sig') as f:
  return list(csv.DictReader(f,delimiter='\t'))
def copy(name,*keys):
 d=E/name
 d.mkdir(parents=True,exist_ok=True)
 log=(O/(name+'.txt')).read_text(encoding='utf-8-sig')
 assert all(x in log for x in ('isDirty = False','restored = True','reverted = 0','Count = 1370'))
 (d/'Session.txt').write_text(log,encoding='utf-8')
 for k in keys:shutil.copyfile(O/name/(k+'.tsv'),d/(k+'.tsv'))
 return d
for name,n in [('Laneway',650),('Tidemark',147)]:
 d=copy(name,'Views','Models')
 rows=read(d,'Views')
 assert len(rows)==n and all(int(x[c])==0 for x in rows for c in ('forcedNearError','forcedFarError','repeat'))
d=copy('Sounding','Districts')
assert len(read(d,'Districts'))==533
with (d/'Members.tsv').open('w',encoding='utf-8') as f:
 for l in (O/'Sounding'/'Census.tsv').read_text(encoding='utf-8-sig').splitlines():
  if l.split('\t')[0] in ('id','11','324','325'):print(l,file=f)
out=['session\tvariant\tquarter\tcount\tvisible\tover120\tmax\tworst']
for name,n in [('Tidemark',2),('Spar',6),('SparHigh',5),('SparRange',6)]:
 d=copy(name,'Trials','Survey' if name=='Tidemark' else 'Sizes')
 rows=read(d,'Trials')
 assert len(rows)==48*n and all(int(x['repeat'])==0 for x in rows)
 groups=sorted({x['key'].split('e0v')[0].split('e1v')[0] for x in rows})
 assert len(groups)==n
 for k in groups:
  a=[x for x in rows if x['key'].startswith(k+'e')]
  assert len(a)==48
  peak=max(a,key=lambda x:int(x['change']))
  count=sum(int(x['nearArea'])+int(x['farArea'])>0 for x in a)
  assert count>0
  out.append('\t'.join(map(str,[name,*k.split('District'),len(a),count,sum(int(x['change'])>120 for x in a),peak['change'],peak['key']])))
  for mode in ['Near','Far']:
   filename=peak['key']+mode+'.jpg'
   shutil.copyfile(O/name/filename,d/filename)
(E/'Trials.tsv').write_text('\n'.join(out)+'\n',encoding='utf-8')
print('\n'.join(out))
