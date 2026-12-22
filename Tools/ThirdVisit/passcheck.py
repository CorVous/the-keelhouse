from pathlib import Path
import numpy as np,sys
o=Path('Tools/ThirdVisit/Output');d=o/sys.argv[1]
q=np.array([[428.54,165,-1443.22],[439.52,165,-1456.78],[494.21,128,-1309.31],[617.69,115,-1067.61],[647.21,112,-828.76],[634.83,104,-936.27]])+[0,2.47,0]
u=np.array([[1,0,0],[-1,0,0],[1,0,0],[-1,0,0],[0,0,-1],[1,0,0]])
y=np.array([0,1,0]);w=np.cross(u,y)
def read(file):
 b=file.read_bytes()
 n,k=np.frombuffer(b,'<i',2)
 v=np.frombuffer(b,'<f',3*n,8).reshape(-1,3)
 c=np.frombuffer(b,'B',4*n,8+n*24).reshape(-1,4)
 t=np.frombuffer(b,'<i',k,8+n*28).reshape(-1,3)
 return v[t],c[t[:,0],:3]

from PIL import Image
trial=o/'PassTrial'
table=['tier\tpanel\tside\tsource\twordTriangles\tminPostCoverMM\tminInkLiftMM\tdayBright\tnightBright']
orig,cc=read(trial/'Base0.bin')
words=[]
def coords(v,i):return (v-q[i])@np.array([u[i],y,w[i]]).T
for i in range(6):
 p=coords(orig,i)
 chars=p[(np.abs(p.mean(1)[:,2]+.062)<.001)&(np.linalg.norm(p.mean(1),axis=1)<1.3)&(cc[:,1]==240)]
 assert len(chars)>=20
 words.append(chars[:,:,:2])
def bright(i,s):
 name=('Front' if s==-1 else 'Back')+str(i)+'.jpg'
 return [int((np.asarray(Image.open(d/(f+name)).convert('L'))[194:245,359:471]>52).sum()) for f in ('','Night')]
for l in range(3):
 path=d/f'Final{l}.bin'
 assert path.read_bytes()==(trial/path.name).read_bytes()
 v,c=read(path)
 for i in range(6):
  p=coords(v,i)
  nearby=np.linalg.norm(p.mean(1)+[0,.51,0],axis=1)<2.17
  poles=p[nearby&(c[:,0]==53)&(p.mean(1)[:,1]<.45)]
  assert poles.shape[0]>=12 and poles[:,:,1].min()<-2.46 and poles[:,:,1].max()>.58
  for s in [1,-1]:
   src=i if s<0 else [1,0,3,2,0,0][i]
   plate=p[nearby&(c[:,0]==32)&(abs(p[:,:,2]*s-.074)<.00025).all(1)]
   assert len(plate)==2
   edge=plate[:,:,0].max()
   ink=p[nearby&np.isin(c[:,0],[149,73,159])&(p.mean(1)[:,2]*s>0)]
   assert len(ink)>len(words[src])
   assert np.max(abs(ink[:,:,0]))<edge-.02 and np.max(abs(ink[:,:,1]))<.244
   cover=(plate[:,:,2]*s).min()-(poles[:,:,2]*s).max()
   lift=(ink[:,:,2]*s).min()-(plate[:,:,2]*s).max()
   assert cover>.008 and lift>.008
   glyph=ink[:len(words[src]),:,:2]*[-s,1]
   want=words[src].copy()
   want[:,:,0]-=(want[:,:,0].max()+want[:,:,0].min())/2
   want[:,:,0]*=min(1,(2*edge-.70)/np.ptp(want[:,:,0]))
   want[:,:,0]+=.213
   assert np.max(abs(glyph-want))<.0003,(i,s)
   counts=bright(i,s)
   assert min(counts)>40,(i,s,counts)
   table.append('\t'.join(map(str,[l,i,s,src,len(glyph),round(cover*1000,3),round(lift*1000,3),*counts])))
(d/'Check.tsv').write_text('\n'.join(table)+'\n')
print(len(table)-1,'face checks passed')

