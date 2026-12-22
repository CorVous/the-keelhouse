"""Run from Nightjar. Checks contact against the original SurfaceReview survey."""
import sys,csv
sys.dont_write_bytecode=True
from pathlib import Path
import json,struct,numpy as np, collections
folder=Path('Tools/SurfaceReview/Output')
r={row['path']:row for row in map(json.loads,open(folder/'renderers.jsonl',encoding='utf8'))}
idx={i:row for row in map(json.loads,open(folder/'source.jsonl',encoding='utf8')) for i in row['ids']}
def mesh(name):
 rec=r[name]
 f=open(folder/'source.bin','rb')
 f.seek(idx[rec['id']]['offset'])
 _,n,k=struct.unpack('<iii',f.read(12))
 x=np.frombuffer(f.read(n*12),'<f4').reshape(-1,3)
 a=np.array(rec['matrix']).reshape((3,4))
 return x@a[:,:3].T+a[:,3],np.frombuffer(f.read(k*4),'<u4').reshape(-1,3)

root=Path(__file__).resolve().parent
sys.path.insert(0,str(root.parent/'UpperVisit'))
import check as geometry
assert geometry.verify(root/'Keeper.bin')==0
def support_on_triangle(name,p,t,q,axis=1):
    # Plane hit at the exact tested point in the other two dimensions.
    i,j=(axis+1)%3,(axis+2)%3
    a,b,c=p[t].transpose(1,0,2)
    u=b-a;v=c-a;w=q-a
    d=u[:,i]*v[:,j]-v[:,i]*u[:,j]
    d[np.abs(d)<1e-8]=np.nan
    alpha=(w[:,i]*v[:,j]-v[:,i]*w[:,j])/d
    beta=(u[:,i]*w[:,j]-w[:,i]*u[:,j])/d
    hit=(alpha>=-1e-5)&(beta>=-1e-5)&(alpha+beta<=1.00001)
    if not hit.any():raise AssertionError(name)
    dz=(w[:,axis]-alpha*u[:,axis]-beta*v[:,axis])[hit]
    gap=np.min(np.abs(dz))
    assert gap<.0015,(name,gap)
    samples.append(gap)
samples=[]
rows=list(csv.reader(open(root/'Sites.tsv'),delimiter='\t'))[1:]
assert len(rows)==29
for row in rows[1:11]:
    name=row[0]
    p,t=mesh('The eleven voices/'+name+'/'+name+' keeper table')
    q=(p.min(0)+p.max(0))*.5
    q[1]=round(q[1]-1.131)+.967
    support_on_triangle(name,p,t,q)
support_on_triangle('interval',*mesh('First Voice - tidal organ/Keepers hood and tea'),np.array([-477.93814,7.2225,988.93]))
support_on_triangle('seat',*mesh('The Gills/Watch seat'),np.array([438.912,11.76460,2564.628]))
support_on_triangle('post',*mesh('The Gills/Tide reader'),np.array([441.11158,12.157604,2571.53]))
cape=mesh('Cape/Cape Returning crew')
rack=mesh('Cape/Cape Bunk timbers')
for i in range(6):
    d=[12.42,15.15,17.88][i//2]
    k=4+i%3
    height=51.362+(i%2)*1.21+.139+.021*np.sin(k*1.73+d*3)+.013*np.cos(k*3)
    support_on_triangle('quilt '+str(i),*cape,np.array([1177.728,height,-3418.12+k*.086-d]))
    support_on_triangle('rack '+str(i),*rack,np.array([1171.37+i*.895,51.68,-3428.76]))
spindle=mesh('Whistling road/Spindle/Spindle Watch bunks')
for i,(west,side,width,hand) in enumerate([(33.28,11.91,1.62,1),(37.77,12.42,1.17,1),(40.31,8.47,1.62,-1),(44.67,8.47,1.62,-1)]):
    support_on_triangle('cot '+str(i),*spindle,np.array([-354-west+(-1 if i%2==0 else 1)*width/2,742.307,1745+side+.25*hand]),0)
print(len(samples),'support probes; greatest coordinate delta %.3f mm'%(max(samples)*1000))

