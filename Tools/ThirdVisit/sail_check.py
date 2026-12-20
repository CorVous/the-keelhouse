from pathlib import Path
import numpy as np
O=Path("Tools/ThirdVisit/Output")
E=O.parent/"Evidence"/"Flight"
E.mkdir(exist_ok=True)
import csv
D=Path('Tools/Visit/Output/bench/Output/KiteLevels')
def read(D,filename='Kites.tsv'):
 data={}
 for line in csv.reader((D/filename).open(),delimiter='\t'):
  i,n,t=map(int,(line[0],line[3],line[4]));p=D/f'{i}.bin';vs=np.fromfile(p,'<f4',n*6).reshape(-1,6);tri=np.fromfile(p,'<i4',t,offset=24*n).reshape(-1,3);data[i]=vs,tri
 return data
data=read(D)
q=np.array([226.5722,539.2618,-176.6])
knots=q+np.array([[0,0,0],[-13,18,5],[-33,64,49],[-54,125,131],[-80,193,251],[-107,249,398]])
def lineat(i,t):
 return (1-t)*knots[i]+t*knots[i+1]-[0,(.52+i*.39)*4*t*(1-t),0]
def wire(i,nums):
 v=np.concatenate([data[num][0][data[num][1],:3] for num in nums])
 # minimum distance from each wire centre sample to the nearest actual triangle edge
 a=v.reshape(-1,3);u=(np.roll(v,1,axis=1)-v).reshape(-1,3)
 den=np.maximum((u*u).sum(axis=1),1e-16)
 out=[]
 for j in range(101):
  d=lineat(i,j/100)-a;k=np.clip((d*u).sum(axis=1)/den,0,1)
  out.append(np.sqrt(((d-u*k[:,None])**2).sum(axis=1).min()))
 return np.array(out)

def fly(p,t):
 lead=p-q
 reach=np.linalg.norm(lead,axis=-1)
 def smooth(v):
  a=v.clip(0,1)
  return a*a*(3-2*a)
 load=smooth((lead[...,1]-1)/14)*smooth(-lead[...,0]/9)
 time=t-reach*.014
 gust=np.sin(time*.71)+.39*np.sin(time*1.13+.63)
 wind=np.array([.76,.44,.24])
 lateral=wind-lead*(((lead*wind).sum(axis=-1)/np.maximum(1,reach**2))[...,None])
 return p+lateral*((load*np.minimum(.255,.0039*reach)*gust)[...,None])
def faces(pair):
 v,t=pair
 return v[t]
def pattern(i):
 v,t=ref[2*i+1]
 return v[t[(t[:,0]>=2760)|(v[t[:,0],5]==7)]]
def find(dataset,name):
 meta=list(csv.reader((dataset/'Kites.tsv').open(),delimiter='\t'))
 return next(int(row[0]) for row in meta if row[2]==name)
def check_stage(stage,folder,prev=False,auth=False):
 global data
 data=read(folder,'Mesh.tsv' if auth else 'Kites.tsv')
 target=[0,1,1,2,3] if auth else [find(folder,'Long view '+str(j)) for j in [1176,1175,1175,1174,1173]]
 qid=4 if auth else find(folder,'Quarter 512')
 for kind,ids in [('Long',target),('District',[qid]*4+[target[-1]])]:
  for i,j in enumerate(ids):
   r=wire(i,[j])
   axis.append([stage,kind,i+1,len(r),sum(r>.5),max(r)])
   if prev: continue
   assert max(r)<.11
   expected=pattern(i)
   actual=faces(data[j])
   preceding=sum(len(pattern(h)) for h in range(i) if ids[h]==j)
   start=len(actual)-sum(len(pattern(h)) for h in range(5) if ids[h]==j)+preceding
   candidate=actual[start:start+len(expected)]
   assert np.array_equal(candidate[:,:,3:],expected[:,:,3:]) and not np.any(expected[:,:,3])
   assert np.all(np.isfinite(candidate))
   delta=max(np.linalg.norm(fly(candidate[:,:,:3],t)-fly(expected[:,:,:3],t),axis=-1).max() for t in np.arange(0,30,.625))
   assert delta<.0005,delta
   gust.append([stage,kind,i+1,len(expected),48,delta])
ref=read(D)
axis=[];gust=[]
check_stage('OriginalBuild',D,True)
check_stage('Trial',O/'SailTrial',auth=True)
check_stage('Saved',O/'SailSaved',auth=True)
check_stage('InstalledBuild',D.parent/'KiteCross')
for path,header,rows in [('Wire','Stage Tier Sail Samples OverHalfMetre MaxEdgeDistance',axis),('Gust','Stage Tier Sail Triangles Phases MaxDeltaFromMedium',gust)]:
 with (E/(path+'.tsv')).open('w',newline='') as f:
  writer=csv.writer(f,delimiter='\t');writer.writerow(header.split());writer.writerows(rows)
 print(path,len(rows),max(row[-1] for row in rows if row[0]=='InstalledBuild'))
