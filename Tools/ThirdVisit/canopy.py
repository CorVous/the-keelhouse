from pathlib import Path
import sys
import numpy as np,collections
O=Path(__file__).parent/'Output'
import csv
folder=O/'GroveBefore'
def read(folder):
 pts=np.fromfile(folder/'Tree.bin',np.float32).reshape(-1,3,3)
 meta=list(csv.DictReader((folder/'Trees.tsv').open(),delimiter='\t'))
 layers=collections.defaultdict(list)
 begin=0
 for a in (folder/'Tree.tsv').read_text().splitlines():
  a=a.split('\t')
  n=int(a[3]);layers[a[0]].append(pts[begin:begin+n]);begin+=n
 assert begin==len(pts)
 return meta,{k:np.concatenate(v) for k,v in layers.items()}
meta,geo=read(folder)
from PIL import Image,ImageDraw
def screen(g,eye,aim,width=640,height=360,fov=70):
 eye=np.array(eye,dtype=float)
 def unit(x):return x/np.linalg.norm(x)
 f=unit(np.array(aim)-eye);side=unit(np.cross([0,1,0],f));up=np.cross(f,side)
 q=(g-eye)@np.stack([side,-up,f],axis=-1)
 q=q[(q[:,:,2]>.05).all(axis=1)]
 q=q[:,:,:2]/q[:,:,2:]*height/(2*np.tan(np.deg2rad(fov)*.5))+[width/2,height/2]
 q=q[((q.max(1)>=0)&(q.min(1)<[width,height])).all(1)]
 im=Image.new('L',(width,height))
 dr=ImageDraw.Draw(im)
 for t in np.rint(q).astype(int).reshape(-1,6).tolist():dr.polygon(t,fill=255)
 return np.asarray(im)>0

label=sys.argv[1]
out=O/label
_,after=read(out)
assert set(geo)==set(after)
changed={k for k in geo if not np.array_equal(geo[k],after[k])}
ids=range(180,189)
keys={f'{i}.{k}' for i in ids for k in (1,2)}|{'D236'}
assert changed==keys
if label!='GroveTrial':
 _,trial=read(O/'GroveTrial')
 assert all(np.array_equal(after[k],trial[k]) for k in keys)
def components(tris):
 pts,ix=np.unique(tris.reshape(-1,3),return_inverse=True,axis=0)
 ix=ix.reshape(-1,3)
 parent=np.arange(len(pts))
 for a,b,c in ix:
  while a!=parent[a]:a=parent[a]
  while b!=parent[b]:b=parent[b]
  while c!=parent[c]:c=parent[c]
  parent[a]=parent[b]=parent[c]=min(a,b,c)
 while not np.array_equal(parent,parent[parent]):parent=parent[parent]
 return [pts[parent==k] for k in np.unique(parent)]
def rooted(g):return [p for p in components(g) if np.min(p[:,1])<-.99 and np.max(p[:,1])>12]
def match(before,model):
 def foot(p):return p[p[:,1]<-1.99].mean(0)
 roots=np.array([foot(p) for p in before])
 new=np.array([foot(p) for p in rooted(model)])
 dist=np.linalg.norm(roots[:,None]-new[None,:],axis=2)
 assert len(np.unique(dist.argmin(1)))==len(before)==len(new)
 return round(dist.min(1).max(),5)
def compare(a,b):
 return round(100*np.sum(a^b)/np.sum(a|b),3),round(b.sum()/a.sum(),5)
def measure(g,eye,aim):return screen(g,eye,aim,1152,648)
sheets=['id\tlevel\tazimuth\tbefore_diff_pct\tafter_diff_pct\tbefore_ratio\tafter_ratio']
def examine(name,level,yaw,base,old,new,eye,aim):
 a=measure(base,eye,aim)
 ob,rb=compare(a,measure(old,eye,aim));ne,rn=compare(a,measure(new,eye,aim))
 sheets.append('\t'.join(map(str,[name,level,yaw,ob,ne,rb,rn])))
feet=['id\ttrunks\tworst_root_m\tbefore_medium_triangles\tafter_medium_triangles']
allroots=[]
for i in ids:
 g=geo[f'{i}.0']; m=after[f'{i}.1']; f=after[f'{i}.2']
 assert np.array_equal(m,f)
 roots=rooted(g);allroots+=roots
 feet.append('\t'.join(map(str,[i,len(roots),match(roots,m),len(geo[f'{i}.1']),len(m)])))
 for k in [1,2]:
  row=next(r for r in meta if r['id']==str(i) and r['level']==str(k))
  pivot=np.array([float(row[x]) for x in 'xyz'])
  for az in (0,40,-55,105,165,-120):
   th=np.deg2rad(az)
   d=np.array([np.cos(th),-.24,np.sin(th)])
   pos=pivot+d/np.linalg.norm(d)*float(row['range'])
   examine(i,k,az,g,geo[f'{i}.{k}'],m,pos,pivot)
assert len(allroots)==84
ft=match(allroots,after['D236'])
feet.append(f"D236\t84\t{ft}\t{len(geo['D236'])}\t{len(after['D236'])}")
pivot=np.array([-156.8708,112.6087,-160.9088])
bundle=np.concatenate([geo[f'{i}.0'] for i in ids])
for k,dist in enumerate((366.0762,430.0762)):
 for az in (0,35,-35,70,-75,120,175,-130):
  th=np.deg2rad(az);d=np.array([np.cos(th),-.20,np.sin(th)])
  pos=pivot+d/np.linalg.norm(d)*dist
  examine('D236',k,az,bundle,geo['D236'],after['D236'],pos,pivot)
(out/'Masks.tsv').write_text('\n'.join(sheets)+'\n')
(out/'Roots.tsv').write_text('\n'.join(feet)+'\n')
print(len(changed),len(geo)-len(changed),len(allroots),ft)
for name,rows in [('stand 1',sheets[1:109:1]),('district',sheets[109:])]:
 ratios=np.array([a.split('\t')[3:] for a in rows],float)
 print(name,len(rows),'median',np.median(ratios,0),'worse',np.sum(ratios[:,0]<ratios[:,1]),'min',ratios.min(0),'max',ratios.max(0))

