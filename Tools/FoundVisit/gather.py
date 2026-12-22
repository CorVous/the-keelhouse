from audit import *
import pickle
def nearby(mid,span):
 with open(src/'source.bin','rb') as stream:
  for r in map(json.loads,open(src/'renderers.jsonl')):
   if r['id'] not in data or r['zone']<0 or any(l[1] for l in r['lod']):continue
   s=data[r['id']];mat=np.array(r['matrix']).reshape(3,4)
   lo=np.array(s['lo']);hi=np.array(s['hi']);centre=mat[:,:3]@((lo+hi)*.5)+mat[:,3];rad=np.abs(mat[:,:3])@((hi-lo)*.5)
   if not ('Lace Exchange' in r['path'] or 'The trading marks/Marks' in r['path'] or (np.abs(mid-centre)<span+rad).all(1).any()):continue
   stream.seek(s['offset'])
   k,n,m=struct.unpack('<iii',stream.read(12))
   v=np.fromfile(stream,'<f4',n*3).reshape(n,3);t=np.fromfile(stream,'<u4',m).reshape(-1,3)
   yield r,v@mat[:,:3].T+mat[:,3],t
def gather():
 rows=load()
 cases={}
 for i,r in rows.items():
    if not re.search('The Storm Books/Readers$|The Rookery/The counting house|Conch baths/Line house|Draft Chart bench|Spindle Produce exchange|Lace upstairs|Imprint Daily record|Carrier pigeon delivery|The sample table|Mill Root beds|Four bunks and chabots|Wash court|Harp glazed cage|Retired winds|Tide room|Bell Tuning book|Three letters from the sea|Tally games|Cold tea|The Returning Fish|Loft piles|Offcut booth|Clamps bark|Wickspan/Drawing frames|Tide reader|Dyers cloth|The visitors book|Gale - archive|Refectory|Sorting tables',r['path'],re.I):continue
    p=pt(r);w=float(r['width']);d=float(r['depth'])
    if d<.214 or dist(p)<1.6:continue
    u=np.array([float(r['ax']),0,float(r['az'])]);f=np.cross(u,[0.,1,0])*float(r['sign'])
    cases[i]=(r['path'],p,u,f,w,d,float(r['height']),np.array([float(r['stand'+j]) for j in 'xyz'])+[0,1.55,0])
 keys=list(cases)
 mid=np.array([cases[i][1] for i in keys])
 span=np.array([cases[i][4]*.5+1 for i in keys]).reshape(-1,1)
 obs=collections.defaultdict(list);posts={}
 for r,v,t in nearby(mid,span):
    if not len(v) or re.search('Long views/|Keelhouse - Quarters/|/Cabin/',r['path']):continue
    if 'Lace Exchange' in r['path'] or re.search('The trading marks/Marks|Enamel|Trade sign|Trading sign',r['path']):posts[r['path']]=v
    lo=v.min(0);hi=v.max(0)
    near=np.where(((lo<mid+span)&(hi>mid-span)).all(1))[0]
    if not len(near):continue
    a=v[t].min(1);b=v[t].max(1)
    for j in near:
      x,y,z=mid[j];s=span[j,0]
      m=(b[:,0]>x-s)&(b[:,2]>z-s)&(a[:,0]<x+s)&(a[:,2]<z+s)&(a[:,1]<y+.33)&(b[:,1]>y+.002)
      if m.any():obs[keys[j]].append((a[m],b[m]))
 rmap={}
 for i,(name,p,u,f,w,d,h,eye) in cases.items():
    if obs[i]:a,b=map(np.vstack,zip(*obs[i]))
    for x in (.945,-.945,.67,-.67,.44,-.44,.18,-.18,0):
      for z in (.81,0,-.81):
       q=p+u*(w/2-.127)*x+f*(d/2-.103)*z
       if dist(q)<1.4:continue
       if obs[i] and ((b>q-[.128,0,.128])&(a<q+[.128,.262,.128])).all(1).any():continue
       rmap[i]=(name,q,f,eye)
       break
      if i in rmap:break
 with open(folder/'Clear.tsv','w') as f:
    for i,(name,q,_,_) in rmap.items():print(i,name,*np.round(q,3),cases[i][-2],sep='\t',file=f)
 pickle.dump((posts,rmap),open(folder/'open.pkl','wb'))
 print(len(cases),len(rmap),len(posts))
if __name__=='__main__':gather()

