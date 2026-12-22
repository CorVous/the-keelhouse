"""Validate complete coverage and retain the exceptions, camera settings and example views."""
from sill_report import *
def proof():
 rows=read(e/'Pairs.tsv')[1:]
 stats=[['id','family','name','switches','visible_pairs','px_before','px_after','rises','flags_before','flags_after','before_mid_faces','after_mid_faces','before_final_faces','after_final_faces','near_identity']]
 before=read(e/'Old'/'Models.tsv')
 after=read(e/'New'/'Models.tsv')
 review=read(e/'Course'/'FullRoute.tsv')[1:]
 pool=read(e/'Walk'/'Pool.tsv')
 expected={int(r[0]) for r in pool if r[2].split(' | ')[0].split('+')[0].startswith('Tally - tide brake ') or
           r[2].split(' | ')[0].split('+')[0].endswith(' chart') or
           r[2].split(' | ')[0].startswith(('Sound ','Salt ','Gale ')) and r[2].split(' | ')[0].endswith((' landing',' canopy')) or
           r[2].split(' | ')[0].startswith('Cabin ') and len(r[2].split(' | ')[0])==8 or
           any(n.startswith('Return ') and len(n)==9 and n[7:].isdigit() and 1<=int(n[7:])<=20 for n in r[2].split(' | ')[0].split('+'))}
 observed={int(r[1]) for r in rows}
 print('Extra roster candidates',expected-observed,observed-expected)
 assert expected==observed and len(expected)==92
 assert set(int(r[0]) for r in read(e/'Course'/'Bounds.tsv')[1:])<=expected
 for i in sorted(observed):
  models=[[r for r in group if int(r[0])==i] for group in [before,after]]
  near1,near2=[[r[1:9] for r in model if r[1]=='0'] for model in models]
  assert near1==near2, (near1,near2)
  charts=[r for r in rows if int(r[1])==i and r[-1]!='']
  steps=1+max(int(r[1]) for r in models[0])
  assert len(charts)==steps*4
  old,new=[list(map(int,(r[k] for r in charts))) for k in [-3,-2]]
  stats.append([i,charts[0][0],near1[0][1],steps,len(charts),sum(old),sum(new),sum(y>x for x,y in zip(old,new)),sum(x>120 for x in old),sum(x>120 for x in new),*[sum(int(r[5]) for r in model if int(r[1])==k) for k in [1,steps-1] for model in models],True])
 save(e/'Family.tsv',stats)
 print('Groups worse',[(x[0],x[5],x[6]) for x in stats[1:] if x[6]>x[5]])
 print('Fifth arm',[x for x in stats if x[0]==2653])
 print('Paired upper views beyond pilots')
 subset=[r for r in rows if r[2]=='other' and r[3]=='high' and r[-1]!='']
 print(len(subset),[sum(int(r[n]) for r in subset) for n in (-3,-2)],sum(int(r[-1])>0 for r in subset))
 for name in ('Old','New'):
  for key in ('G3101L0D7','G2703L2D7','G2703L2D9','G2653L0D2','G234L0D7'):
   for side in ('a','b'):
    f=key+side+'.jpg'
    shutil.copyfile(t/'Output'/('Sill'+name)/f,e/name/f)
 assert len(review)==850
 if (e/'SillD.txt').is_file():
  clock=t.parent/'Visit'/'Output'/'bench'/'Output'/'SillD'/'Roster.tsv'
  assert sorted(read(clock))==sorted(read(e/'Walk'/'Roster.tsv'))
  shutil.copyfile(clock,e/'TimingRoster.tsv')
  print('Matching timing roster')
if __name__=='__main__':proof()

