"""Rebuild distant Second Wash timberwork from the installed walking geometry."""
from pathlib import Path
import sys,csv,hashlib
import numpy as np,collections
from PIL import Image,ImageDraw
root=Path(__file__).resolve().parent
O=root/'Output'
D=O/'Halts'
def read(key):
 with (O/'Halts'/(key+'.bin')).open('rb') as f:
  n,k=np.fromfile(f,'i4',2)
  v,r,u,c,t=[np.fromfile(f,dt,n*x if x else k).reshape(-1,x or 3) for x,dt in [(3,'f4'),(3,'f4'),(4,'f4'),(4,'u1'),(0,'i4')]]
 return v,r,u,c,t
def parts(v,c,t):
 links=list(range(len(v)))
 def root(i):
  while links[i]!=i:
   links[i]=links[links[i]]
   i=links[i]
  return i
 point={}
 for i,x in enumerate(v):
  k=(x.tobytes(),c[i].tobytes())
  links[i]=point.setdefault(k,i)
 for a,b,d in t:
  links[root(a)]=root(b)
  links[root(d)]=root(b)
 groups=collections.defaultdict(list)
 for j,(a,b,d) in enumerate(t):groups[root(a)].append(j)
 for ids in groups.values():
  yield ids,np.unique(t[ids])

def rebuild(near):
 v,r,u,c,t=near
 tg=u[t[:,0],3]
 # Retain the original planks, substrate, transverse beams, stringers and rails.
 keep=(tg==41)|(tg==1)|((tg==0)&(c[t[:,0],0]==94))
 posts=[]
 for ids,I in parts(v,c,t):
  if len(ids)!=28 or u[I[0],3]!=1:continue
  tint=c[I[0]].tobytes().hex()
  if tint not in ['4a847bff','d49d56ff']:continue
  p=v[I].astype(float)
  if max(np.ptp(p,axis=0)[[0,2]])>.18:continue
  keep[ids]=False
  if tint=='4a847bff':
   assert 1.19<np.ptp(p[:,1])<1.31
   posts.append((np.unique(p[:,[0,2]],axis=0),p[:,1].min(),p[:,1].max()))
  else:assert .10<np.ptp(p[:,1])<.15
 # Condense four-way rectangular end fans to a single diagonal.
 faces=[];j=0
 while j<len(t):
  ix=t[j:j+4]
  if not keep[j]:j+=1;continue
  if len(ix)==4 and keep[j:j+4].all() and np.all(ix[:,0]==ix[0,0]) and len(np.unique(ix))==5:
   p=v[ix[0,0]]
   ring=[ix[0,1],ix[0,2]]
   for k in range(3):
    nxt=[b for _,a,b in ix if a==ring[-1]]
    assert len(nxt)==1
    ring.append(nxt[0])
   assert ring[-1]==ring[0] and np.linalg.norm(p-v[ring[:4]].mean(0))<.003
   faces.extend(([ring[0],ring[1],ring[2]],[ring[0],ring[2],ring[3]]));j+=4
  else:faces.append(t[j]);j+=1
 ids,back=np.unique(np.asarray(faces).reshape(-1),return_inverse=True)
 V,N,U,C=[x[ids].tolist() for x in [v,r,u,c]];T=back.reshape(-1,3).tolist()
 # Square section, with one narrow bronze band and a closed top.
 for xz,lo,hi in posts:
  center=xz.mean(0)
  ring=xz[np.linalg.norm(xz-center,axis=1)>.035]
  assert len(ring)==7
  x,z=ring.mean(0);i=len(V)
  for level,y in enumerate((lo,hi-.087,hi+.031 if hi-lo>1.25 else hi)):
   radius=.052 if level<2 else .061
   for a,b in [(-1,-1),(1,-1),(1,1),(-1,1)]:
    V.append([x+a*radius,y,z+b*radius]);N.append([a*2**-.5,0,b*2**-.5])
    U.append([0,0,0,1]);C.append([74,132,123,255] if level<2 else [212,157,86,255])
  for l in (0,4):
   for j in range(4):
    a=i+l+j;b=i+l+(j+1)%4
    T.extend(([a,a+4,b],[b,a+4,b+4]))
  T.extend(([i,i+1,i+2],[i,i+2,i+3],[i+8,i+10,i+9],[i+8,i+11,i+10]))
 out=[np.asarray(x,dtype) for x,dtype in zip((V,N,U,C,T),('f4','f4','f4','u1','i4'))]
 assert len(posts)>=20 and len(T)<len(t)*.68 and set(np.unique(out[2][:,3]))<={0,1,41}
 return out,len(posts)

def packed(arr):
 return np.array([len(arr[0]),arr[-1].size],'i4').tobytes()+b''.join(x.tobytes() for x in arr)
def digest(arr):return hashlib.sha256(packed(arr)).hexdigest()
def masks(data,axes,mid,side):
 pos=(data[0]-mid)@axes*side
 pixels=(pos+[1250,630]).round().astype(int)
 canvas=Image.new('1',(2500,1260))
 draw=ImageDraw.Draw(canvas)
 for t in pixels[data[-1]]:draw.polygon(t.reshape(-1).tolist(),fill=1)
 return np.asarray(canvas)
def test(name,near,far,after):
 v=near[0].astype(float)
 mid=(v.min(0)+v.max(0))*.5
 _,_,dirs=np.linalg.svd(v[:,[0,2]]-mid[[0,2]],full_matrices=False)
 vx=np.array([dirs[0,0],0,dirs[0,1]])
 vy=np.array([0.,1.,0.]);vz=np.cross(vx,vy)
 scale=min(2350/np.linalg.norm(np.ptp(v,axis=0)),1180/(np.ptp(v[:,1])+.1))
 for label,angle in [('side',0),('top',90),('below',-38),('above',25)]:
  rad=np.deg2rad(angle)
  axes=np.column_stack((vx,vy*np.cos(rad)+vz*np.sin(rad)))
  a,b,h=[masks(obj,axes,mid,scale) for obj in (near,far,after)]
  if name=='Wash South bend 2':
   trip=np.vstack([a[::-1],b[::-1],h[::-1]])
   Image.fromarray(trip).convert('L').resize((1050,1588)).save(D/(label+'.png'))
  yield (name,label,round(scale,3),a.sum(),(b^a).sum(),(h^a).sum(),(h&~a).sum(),(a&~h).sum())
def main():
 assert sys.argv[1] in ("pilot","family")
 pilot=sys.argv[1]=='pilot'
 data=list(csv.reader((D/'Scan.tsv').open(),delimiter='\t'))
 entries=[];check=[]
 for fields in data:
  name=fields[0][:-5]
  if not fields[0].endswith(' near') or 'legs' in name or pilot and name!='Wash South bend 2':continue
  near=read(name+' near')
  if np.all(near[3]==[213,192,148,255],axis=1).any():continue
  far=read(name+' far')
  new,posts=rebuild(near)
  print(name,len(far[-1]),len(new[-1]),posts)
  entries.append([name,len(far[-1]),len(new[-1]),posts,digest(near),digest(far),digest(new)])
  check.extend(test(name,near,far,new))
  (D/(name+'.next')).write_bytes(packed(new))
 assert len(entries)==(1 if pilot else 12)
 for file,table in [('Plan',entries),('Outline',check)]:
  with (D/(file+'.tsv')).open('w',newline='') as f:csv.writer(f,delimiter='\t',lineterminator='\n').writerows(table)
 print('pre/post',sum(t[4] for t in check),sum(t[5] for t in check))
if __name__=='__main__':main()
