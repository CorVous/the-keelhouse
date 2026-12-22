"""Test free patches of actual furniture against other visible v5 mesh faces."""
from survey import *
import pickle
def rows(s): return csv.DictReader(open(to/(s+'.tsv'),encoding='utf8'),delimiter='\t')
def load():
 b=list(rows('faces'))
 return {int(x['i']):dict(b[int(x['i'])],**x) for x in rows('hands')}
def generate():
 h=load()
 opts={}
 for i,r in h.items():
  p=r['path'].split('/')[-1]
  if not re.search('keeper table|Gallery (DRAFT|CLAY|REEF|NORTH)|Work surface|Counting tables|Gable windows|Mess hall windows|Refectory|watch bunks|returning crew|return loft|seed collection|listening seat|dinner and|drying stall|supper kiosk|late dinner|ledger stall|Harp watch|Harp sheds|teaching pillow|drafting tables|sampling|Knot locker|Trade samples|sorting tables|low bench|retired casts|Tea in the lee|two inlets|Herring|Narrows|split mouth|tide reader|cherry seats|lash house|tide room|retired winds|strip desk|lunch for five|mixing tables|ware cart|Tea at the edge|Lantern Archive|seed shelter|observation house|Wire house instruments|recording room instruments|lofting floor instruments|Watch bench|Keepers hood|weather log|sleepers and sample|brine pumps|Great Reel|Eight dressing|Lido Striped|Gantry|Wick (Twist|Comb|Splice|Test)|Winter|lesson|Pattern books|ferry models|Parcel room|shift galley|Soundings |Tea break|Lace [0-9].*joinery|Lace upstairs.*fittings|House mark|Hearth Living room|Hearth Stall|Ridge Wind seats',p,re.I): continue
  if 'Hearth' in p: continue
  xyz=np.array([float(r[k]) for k in ('x','y','z')])
  u=np.array([float(r['ax']),0,float(r['az'])]);f=np.cross(u,[0,1,0])*float(r['sign'])
  span=float(r['width'])*.5;depth=float(r['depth'])*.5
  if depth<.138:continue
  opts[i]=[xyz+u*dx*(span-.183)+f*dz*(depth-.129) for dx in (.88,-.88,.5,-.5,0) for dz in (.67,-.75,0)]
 pts=np.array([h[0]*0+np.mean(h,axis=0) for h in opts.values()]);keys=np.array(list(opts))
 box=np.array([float(h[i]['width'])/2+1 for i in keys])
 obstacles=collections.defaultdict(list)
 for r,v,t in items():
  if len(v)==0 or re.search('Long views/|Keelhouse - Quarters/|/Cabin/',r['path']):continue
  lo=v.min(axis=0);hi=v.max(axis=0)
  take=np.nonzero(((pts+box[:,None]>lo)&(pts-box[:,None]<hi)).all(axis=1))[0]
  if not len(take):continue
  q=v[t];a=q.min(axis=1);b=q.max(axis=1)
  for j in take:
   i=keys[j];p=pts[j]
   z=(a[:,1]<p[1]+.364)&(b[:,1]>p[1]+.003)&(a[:,0]<p[0]+box[j])&(b[:,0]>p[0]-box[j])&(a[:,2]<p[2]+box[j])&(b[:,2]>p[2]-box[j])
   if z.any():obstacles[i].append((a[z],b[z]))
 hits={};sites=list(csv.reader(open('Tools/UpperVisit/Sites.tsv',encoding='utf8'),delimiter='\t'))[1:];other=np.array([list(map(float,l[5:8])) for l in sites])
 for i,choices in opts.items():
  if obstacles[i]:a,b=map(np.vstack,zip(*obstacles[i]))
  for p in choices:
   if np.linalg.norm(other-p,axis=1).min()<.77:continue
   if obstacles[i] and ((a[:,0]<p[0]+.157)&(b[:,0]>p[0]-.157)&(a[:,2]<p[2]+.157)&(b[:,2]>p[2]-.157)).any():continue
   hits[i]=(h[i],p);break
 pickle.dump(hits,open(to/'room.pkl','wb'))
 print(len(opts),len(hits))
 with open(to/'patches.tsv','w',encoding='utf8') as f:
  for i,(r,p) in hits.items():print(i,r['path'],*np.round(p,2),r['height'],r['width'],r['depth'],sep='\t',file=f)
if __name__=='__main__':generate()
