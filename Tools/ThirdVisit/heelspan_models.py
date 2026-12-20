"""Rebuild the reduced Heel runs and annular decks from the fitted close sections."""
from pathlib import Path
import numpy as np,sys,hashlib,subprocess
T=Path(__file__).resolve().parent
O=T/'Output'
import csv
def geo(key,stage="Scan"):
 p=O/("Heelspan"+stage)
 f=next(r[1] for r in csv.reader((p/"Manifest.tsv").open(encoding='utf-8-sig'),delimiter="\t") if r[0]==key)
 with open(p/f,'rb') as a:
  n,m=np.fromfile(a,'i',2)
  v,t=np.fromfile(a,'f',n*6).reshape(2,n,3)
  ncol=np.fromfile(a,'i',1)[0]
  color=np.fromfile(a,'B',ncol*4).reshape(-1,4)
  ids=np.fromfile(a,'i',m).reshape(-1,3)
 return v.astype(float),t.astype(float),color,ids

def polar(v):
 x,y,z=(v-[125,0,-3250]).T
 return np.c_[np.degrees(np.arctan2(z,x))%360,y,np.hypot(x,z)]

def source(key):
 v,n,c,ix=geo(key)
 if key.startswith('Long view'):v+=np.array(next(r[15:18] for r in csv.reader((O/'HeelspanScan/Manifest.tsv').open(),delimiter='\t') if r[0]==key),dtype='f')
 return v,n,c,ix

catalog={r[0]:r for r in csv.reader((O/'HeelspanScan/Manifest.tsv').open(encoding='utf-8-sig'),delimiter='\t')}
def location(key):return np.asarray(catalog[key][15:18],dtype='f').astype(float)
def begin(v,n,ix,r,s):
 p=polar(v)[ix,2]
 return np.flatnonzero((abs(p[:,0]-r)<.001)&(abs(p[:,1]-s)<.001)&(abs(p[:,2]-s)<.001)&(abs(n[ix[:,0],1])>.9))
def unit(d):return d/np.linalg.norm(d)
def radial(a):
 a=np.radians(a)
 return np.array([np.cos(a),0,np.sin(a)])
def H(a,r,h):return np.array([125,h,-3250])+radial(a)*r
Y=np.array([0.,1.,0.])
green=[53,78,82,255];iron=[52,67,75,255];rail=[191,121,72,255];gilt=[241,187,106,255]
class Shape:
 def __init__(self):self.parts=[]
 def take(self,src,tri):
  v,n,c,t=src
  keys,ti=np.unique(t[tri].ravel(),return_inverse=True)
  self.parts.append((v[keys],n[keys],c[keys],ti.reshape(-1,3)))
 def quad(self,a,b,c,d,col):
  pts=np.array([a,b,c,d])
  norm=unit(np.cross(b-a,c-a))
  self.parts.append((pts,np.tile(norm,(4,1)),np.tile(col,(4,1)),np.array([[0,1,2],[0,2,3]])))
 def beam(self,a,b,across,thickness,col,thin=False):
  # Open ends meet the post or the heel. Keep actual width on both axes.
  d=unit(b-a);r=unit(np.cross(d,across))*thickness/2
  x=unit(np.cross(d,r))*thickness/2
  if thin:
   self.quad(a-r,b-r,b+r,a+r,col)
   self.quad(a-x,b-x,b+x,a+x,col)
  else:
   off=[x+r,x-r,-x-r,-x+r]
   for i in range(4):
    h,k=off[i-1],off[i];self.quad(a+h,b+h,b+k,a+k,col)
 def finish(self,key):
  v,n,c,t=[],[],[],[];count=0
  for p,q,l,f in self.parts:
   v.append(p);n.append(q);c.append(l);t.append(f+count);count+=len(p)
  return (np.vstack(v)-location(key)).astype('f'),np.vstack(n).astype('f'),np.vstack(c).astype('B'),np.vstack(t).astype('i')
def panels(x):
 return (np.array(x)[:,None]+np.arange(8)).ravel()
def sleeve(key):
 v,n,c,ix=geo(key)
 ref=geo(key.removeprefix('Reach '))
 orig=begin(v,n,ix,27.54,31.12)
 orig=orig[(orig%8)==0]
 # Reject a contact with a handrail.
 orig=[i for i in orig if np.array_equal(c[ix[i,0]],[174,171,159,255])]
 target=begin(ref[0],ref[1],ref[3],27.55,31)
 assert len(orig)==len(target)==2
 for a,b in zip(orig,target):
  k=ix[a:a+8].ravel();j=ref[3][b:b+8].ravel()
  assert len(np.unique(k))==16 and not np.isin(np.delete(ix,np.arange(a,a+8),axis=0),k).any()
  v[k]=ref[0][j];n[k]=ref[1][j];c[k]=ref[2][j]
 return v.astype('f'),n.astype('f'),c,ix
def ramp(out,side,far):
 key='Heel '+('Upper' if side==1 else 'Oil')+' run'
 src=geo(key)
 v,n,c,t=src
 starts=begin(v,n,t,24.45,27.55)
 transfer=begin(v,n,t,27.55,31)
 assert len(starts)==26 and len(transfer)==2
 out.take(src,panels(np.r_[starts,transfer]))
 # Retain the outside edge at the free ends of the two flat landings.
 for i,j in [(starts[0],0),(starts[-1],1)]:
  q=v[t[i:i+2]]
  l,r=(q[0,0],q[0,1]) if j==0 else (q[1,2],q[1,1])
  out.quad(l,r,r+Y*.443,l+Y*.443,iron)
 base=265 if side==1 else 85
 def pt(i,r):return H(base+i*5,r,25+side*20*np.clip((i-1)/24,0,1))
 if not far:
  for i in range(26):
   for r in [24.45,27.55]:
    if r>26 and i in (0,25):continue
    a,b=pt(i,r),pt(i+1,r)
    out.beam(a+Y*1.06,b+Y*1.06,Y,.089,rail,True)
    out.beam(a,a+Y*1.06,radial(base+i*5),.083,green,True)
  for i in [0,1,25,26]:
   a=pt(i,27.55);b=pt(i,31)
   out.beam(a+Y*1.06,b+Y*1.06,Y,.087,rail,True)
   out.beam(b,b+Y*1.06,radial(base+i*5),.08,green,True)
   if i in (0,26):out.beam(pt(i,24.45)+Y*1.06,a+Y*1.06,Y,.087,rail,True)
 for i in range(4,27,4):
  d=radial(base+5*i)
  p=pt(i,26)-Y*.67
  out.beam(p-d*1.46,p+d*1.46,Y,.438,green,far)
  out.beam(H(base+i*5,26,-4),p,d,.472,iron,False)
  if not far:
   for s in [-1,1]:out.beam(p+s*d*1.43,p-Y*3,d,.194,rail,True)
def deck(out,y,far):
 src=geo('Heel deck '+str(y));v,n,c,t=src
 starts=begin(v,n,t,31,37.4)
 assert len(starts)==72
 out.take(src,panels(starts))
 gates={5:{42},25:{17,35,36,53},45:{6}}[y]
 for j in range(72):
  a=j*5
  if not far:
   for r in [31.18,37.16]:
    if r<32 and j in gates or r>32 and y==25 and j in [0,3,4,5,6,7,8,58,71]:continue
    p=H(a,r,y);q=H(a+5,r,y)
    out.beam(p+Y*1.06,q+Y*1.06,Y,.083,rail,True)
    out.beam(p,p+Y*1.06,radial(a),.081,green,True)
    out.beam(p+Y*.49,q+Y*.49,Y,.046,green,True)
  if j%3:continue
  out.beam(H(a,31,y-.74),H(a,44,y-.74),Y,.54,green,far)
  out.beam(H(a,31,y-.71),H(a,43,y-5),Y,.372,iron,far)
  if not far and (y!=25 or j>9):
   o=H(a,37.08,y)
   out.beam(o,o+Y*3.23,radial(a),.113,green,True)
   out.beam(o+Y*3.21,H(a,35.66,y+3.21),Y,.124,rail,True)
   out.beam(H(a,35.80,y+3.21),H(a,35.80,y+2.72),radial(a),.30,gilt,True)
def clean(v,ix):
 pts=v[ix]
 drop=set()
 if True:
  seen={};occupied=set()
  for i in range(len(ix)-1):
   if i in drop or i+1 in drop:continue
   union=set(map(tuple,pts[i]))|set(map(tuple,pts[i+1]))
   if len(union)!=4:continue
   q=np.array(sorted(union))
   a,b=[set(map(tuple,t)) for t in pts[i:i+2]]
   if len(a&b)!=2:continue
   r,s=map(np.array,a&b);x,y=map(np.array,a^b)
   d=np.cross(s-r,x-r);e=np.cross(s-r,y-r)
   if d@e>=0 or np.cross(y-x,r-x)@np.cross(y-x,s-x)>=0:continue
   if abs(d@(y-r))>.00015*np.linalg.norm(d):continue
   key=tuple(map(tuple,q))
   if key in seen:
    j=seen[key]
    if j+1<i and not {j,j+1}.intersection(drop) and not {i,i+1}.intersection(occupied):
     occupied.update([j,j+1]);drop.update([i,i+1])
   else:seen[key]=i
  seen_panels=seen
  seen=set()
  for i,t in enumerate(pts):
   if i in drop:continue
   key=tuple(sorted(map(tuple,t)))
   if key in seen:drop.add(i)
   seen.add(key)
  # A collapsed piece can leave just one of the opposite two triangles.
  # Keep the two faces spanning the entire convex panel.
  from itertools import combinations
  owners={tuple(sorted(map(tuple,t))):i for i,t in enumerate(pts) if i not in drop}
  retained=set()
  for quad,j in seen_panels.items():
   if {j,j+1}.intersection(drop):continue
   for key in combinations(quad,3):
    k=owners.get(key)
    if k is None or k in retained or k in (j,j+1) or k in drop:continue
    drop.add(k)
    retained.update((j,j+1))

 return sorted(drop)
def make(key):
 if key.startswith('Reach Heel'):return sleeve(key)
 out=Shape()
 if key=='Long view 1468':
  for s in [-1,1]:ramp(out,s,True)
 elif key=='Long view 1469':
  # Preserve entrance, sample shelf and its gangway. Disjoint vertices from the old rings.
  src=source(key)
  ix=src[3]
  take=np.r_[1152:1362,1399:1427]
  assert len(ix)==1427 and not np.intersect1d(ix[take].ravel(),np.delete(ix,take,axis=0).ravel()).size
  # Remove coincident sheets in the retained entrance and sample rack.
  drop=clean(src[0],ix[take])
  # The roof was exported as four faces on the same plane. The diagonal
  # shared by the alternating faces spans a convex quadrangle.
  a,b,d,e=src[0][[621+4,621+1,621+3,621+5]]
  assert set(ix[take[[4,6]]].ravel())==set(ix[take[[5,7]]].ravel())=={622,624,625,626}
  assert np.dot(np.cross(b-a,d-a),np.cross(b-a,e-a))<0
  assert abs(unit(np.cross(b-a,d-a))@(e-a))<.0002
  assert not set(drop).intersection({4,6})
  out.take(src,np.delete(take,sorted(set(drop)|{5,7})))
  for y in (45,5,25):deck(out,y,True)
 elif key.endswith('run'):ramp(out,1 if 'Upper' in key else -1,False)
 elif ' deck ' in key:deck(out,int(key.split()[-1]),False)
 else:
  v,n,c,ix=geo(key);drop=clean(v,ix)
  if not drop:return None
  return v.astype('f'),n.astype('f'),c,np.delete(ix,drop,axis=0)
 return out.finish(key)
def plan(pilot):
 root=O/('HeelspanOil' if pilot else 'HeelspanParts')
 root.mkdir(exist_ok=True)
 lines=[]
 for key,row in catalog.items():
  if pilot and key not in ['Reach Heel Oil run','Gossamer Reach Heel Oil run']:continue
  if not (key.startswith(('Long view','Gossamer')) or key in ('Reach Heel Oil run','Reach Heel Upper run')):continue
  data=make(key)
  if data is None: continue
  v,n,c,ix=data
  assert len(v)==len(n)==len(c) and np.isfinite(v).all() and np.isfinite(n).all()
  assert ix.max()<len(v) and ix.min()>=0 and len(v)<65535
  path=row[5];digest=hashlib.sha256(Path(path).read_bytes()).hexdigest()
  assert digest in subprocess.check_output(['git','cat-file','-p','0d0c7dc7:'+path]).decode()
  binary=root/(str(len(lines))+'.bin')
  with binary.open('wb') as wr:
   for a in [np.array([len(v),ix.size],'i'),v,n,c,ix]:a.tofile(wr)
  lines.append([key,path,digest,binary.name,hashlib.sha256(binary.read_bytes()).hexdigest(),row[3],len(ix)])
  print(key,row[3],len(ix))
 with (root/'Parts.tsv').open('w',encoding='utf-8',newline='') as f:csv.writer(f,delimiter='\t',lineterminator='\n').writerows(lines)
if __name__=='__main__':plan(sys.argv[1]=='Oil')

