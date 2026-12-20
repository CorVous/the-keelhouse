"""Verify all named components and inspect held-out cameras."""
from loom_report import *
pool=read(e/'Walk'/'Pool.tsv')
prefixes=('Hearth Roof and frame ','Hearth Living room ','Hearth Workshop ','Hearth Stall ','Wash Needle causeway rails ','Wash Lace ','Wash Molt ')
expected={int(x[0]) for x in pool if any(u.startswith(prefixes) for u in x[2].split(' | ')[0].split('+'))}
models=[read(e/key/'Models.tsv') for key in ('Old','New')]
ref={int(r[0]) for r in models[0]}
assert len(ref)==74 and ref==expected
membership=[]
for tag in ('Old','New'):
 directory=e/tag
 members=read(directory/'Districts.tsv')[1:]
 membership.append([r[:5] for r in members])
assert membership[0]==membership[1]
review=read(e/'Pairs.tsv')[1:]
table=[['group','name','district','before_far_tris','after_far_tris','before_end','after_end','comparisons','first_before','first_after','total_before','total_after','worse']]
for i in sorted(expected):
 x,y=[[r for r in ms if int(r[0])==i] for ms in models]
 quarter={int(r[3]) for r in membership[0] if int(r[0])==i}
 assert len(quarter)==1 and -1 not in quarter
 assert [r[1:9] for r in x if r[1]=='0']==[r[1:9] for r in y if r[1]=='0']
 pair=[r for r in review if int(r[1])==i and r[-1]!='']
 assert pair
 table.append([i,x[0][2],quarter.pop(),x[-1][5],y[-1][5],x[-1][-1],y[-1][-1],len(pair),*[sum(int(r[k]) for r in pair if r[4]=='first') for k in (-3,-2)],*[sum(int(r[k]) for r in pair) for k in (-3,-2)],sum(int(r[-1])>0 for r in pair)])
save(e/'Family.tsv',table)
print('Finishing before district',[(r[0],r[6]) for r in table[1:] if r[6]!='Infinity'])
print('Worse',[(r[0],r[10],r[11]) for r in table[1:] if r[11]>r[10]])
high=[r for r in review if r[2]=='other' and r[3]=='high' and r[-1]!='']
print('Upper outside pilot',len(high),[sum(int(r[k]) for r in high) for k in (-3,-2)],sum(int(r[-1])>0 for r in high))
for tag in ('Old','New'):
 for key in ('G1066L0D0','G1067L0D7','G1671L0D0','G2747L1D7','G2760L1D0','G3210L2D7','G2744L1D2','G2745L0D2'):
  for side in 'ab':
   name=key+side+'.jpg'
   if tag=='Old' and key=='G2745L0D2':continue  # 23 changed pixels, below the capture threshold
   shutil.copyfile(t/'Output'/('Loom'+tag)/name,e/tag/name)
if (e/'LoomD.txt').is_file():
 clock=t.parent/'Visit'/'Output'/'bench'/'Output'/'LoomD'/'Roster.tsv'
 assert sorted(read(clock))==sorted(read(e/'Walk'/'Roster.tsv'))
 shutil.copyfile(clock,e/'TimingRoster.tsv')
 print('Matching timing roster')
