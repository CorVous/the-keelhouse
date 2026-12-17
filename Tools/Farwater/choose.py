from pathlib import Path
p=Path('Tools/Farwater/Output/Before')
rows=[l.split('\t')for l in(p/'Masks.tsv').read_text().splitlines()]
def merit(r):
 u,d,w,m,x=map(int,r[7:])
 return max(w/(u+30),x/(u+60),.55*m/(u+50),.165*d/(u+50))

import sys
review=Path('Tools/Farwater/Review.tsv')
keep={l.split('\t')[1] for l in review.read_text().splitlines()} if '--first' not in sys.argv else set()
names={l.split('\t')[0]:l.split('\t')[1]for l in (p/'Levels.tsv').read_text().splitlines()}
out=[]
for r in rows:
 if r[0] in keep: continue
 old,cap=map(float,r[2:4])
 e=merit(r)
 # Large, poorly matched screens stay at their authored distances.
 if e>.125 or int(r[7])<28 or int(r[-1])>1200: continue
 gain=2.25 if e<=.025 else 1.95 if e<=.055 else 1.64 if e<=.085 else 1.36
 if keep and names[r[0]].startswith(('Court ','Bloom White trunks','Bloom Tuning beds','Bloom Breathing eyes')):
  gain=min(gain,1.3)
 new=min(gain*old,cap)
 out.append('\t'.join(r[:3]+[f'{new:.8g}']+r[4:]))
Path('Tools/Farwater/Selected.tsv').write_text('\n'.join(out)+'\n',newline='\n')
print('Selected',len(out))
