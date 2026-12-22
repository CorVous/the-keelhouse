from seat_form import *
from silk import close,facing
tag=sys.argv[1]
out=O/tag
rows=[]
def collect(i):
 if tag not in ['SeatSave','SeatRead','SeatFit','SeatProof','SeatEqual','SeatLast','SeatReload']:raise ValueError(tag)
 return src(i,tag)
for i in range(4):
 v,t=collect(i);old,ot=src(i)
 x=v['p'].astype(float)[t]
 assert (t[:len(ot)]==ot).all()
 change=(v[:len(old)]!=old)
 assert not change.any() or abs(v['p'][:len(old)][change]-old['p'][change]).max()<3.0
 sel=np.r_[change[ot].any(1),np.ones(len(t)-len(ot),bool)]
 tri=x[sel]
 n,area=facing(tri)
 assert np.isfinite(n).all() and area.min()>1e-6
 align=(n[:,None]*v['n'][t[sel]]).sum(2)
 print(i,'angles',round(align.min(),5),'degenerates',np.sum(align.min(1)<.6))
 hits=set()
 for a,b in close(tri,x):
  a=np.flatnonzero(sel)[a]
  if a!=b:hits.add(tuple(sorted([int(a),int(b)])))
 print(i,'overlaps',len(hits),sorted(hits)[:5])
 rows.append([i,len(t),len(tri),align.min(),area.min(),len(hits)])
(out/'Pairs.tsv').write_text(''.join('\t'.join(map(str,row))+'\n' for row in rows))

