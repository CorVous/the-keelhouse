"""Compare production and restored angles. Include the separate Nursery test and sea cutouts."""
from pathlib import Path
from shutil import copyfile
import numpy as np
t=Path(__file__).resolve().parent
O=t/'Output'
e=t/'Evidence/Basin'
e.mkdir(parents=True,exist_ok=True)
import csv,struct
p=O/'BasinSurvey'
roster=list(csv.DictReader((p/'Roster.tsv').read_text(encoding='utf-8-sig').splitlines(),delimiter='\t'))
def raw(i):
 buf=(p/f'{i}.raw').read_bytes()
 n,m=struct.unpack_from('<ii',buf)
 v=np.frombuffer(buf,'<f4',n*3,8).reshape((-1,3)).astype(np.float64)
 t=np.frombuffer(buf,'<i4',m,8+n*12).reshape((-1,3))
 return v,t

assert [roster[i]['name'] for i in [10,11]]==['17 Nursery pool','18 Sling pool']
copyfile(p/'Roster.tsv',e/'Water.tsv')
sea=np.concatenate([v[f] for v,f in map(raw,range(4,10))])
vertical=np.ptp(sea[:,:,1],axis=1)>.025
assert vertical.sum()==16
tri=sea[~vertical][:,:,[0,2]]
# Separating axes for a convex triangle against each horizontal water panel.
rows=['pool\televation\twidth\tlength\tintersections\tvertical_sea_faces']
for i in [11,10]:
 v,f=raw(i)
 assert len(f)==2 and len(v)==4 and np.allclose(v[:,1],-.548)
 a=v[:,[0,2]]
 size=np.ptp(a,axis=0)
 assert len(set(map(tuple,a)))==4
 edge=tri-np.roll(tri,1,axis=1)
 normals=edge[:,:,[1,0]]*[1,-1]
 x=np.einsum('ijk,ilk->ijl',normals,tri)
 y=np.einsum('ijk,lk->ijl',normals,a)
 overlap=np.minimum(x.max(2),y.max(2))-np.maximum(x.min(2),y.min(2))
 box=np.minimum(tri.max(1),a.max(0))-np.maximum(tri.min(1),a.min(0))
 hits=int(((overlap>1e-7).all(1)&(box>1e-7).all(1)).sum())
 rows.append(f"{roster[i]['name']}\t{v[0,1]:.3f}\t{size[0]}\t{size[1]}\t{hits}\t{vertical.sum()}")
 assert not hits
(e/'WaterCuts.tsv').write_text('\n'.join(rows)+'\n')
for phase,names in dict(Pilot='AirCurrent AirSea',Roof='OverCurrent OverAll',Ends='OverAll',Check='OverBefore OverFixed BridgeFixed Side1_2Fixed Side2_1Fixed Side2_3Fixed NurseryFixed RoomFixed').items():
 stem='Basin'+phase
 assert 'isDirty = False' in (O/(stem+'.txt')).read_text()
 for key in ['Pixels.tsv']+[s+'.jpg' for s in names.split()]+(['Over.tsv'] if phase=='Roof' else []):
  copyfile(O/stem/key,e/(phase+key))
 copyfile(O/(stem+'.txt'),e/(phase+'.txt'))
with (e/'CheckPixels.tsv').open() as stream:
 data=list(csv.DictReader(stream,delimiter='\t'))
 assert len(data)==13*4
 for r in data:
  if r['study']=='Again' or r['name'] in ['Room','Nursery'] or r['study']=='Reference' and r['name']!='Front':
   assert int(r['above60'])<10, r
  if r['study']=='Before':print(r['name'],r['above60'])
with (O/'BasinFurther/Pixels.tsv').open() as stream:
 more=list(csv.DictReader(stream,delimiter='\t'))
 assert len(more)==9*4
 for r in more:
  if r['study']=='Again' or r['name']=='Nursery':
   assert int(r['above60'])<10, r
  if r['study']=='Before':print(r['name'],r['above60'])
for key in ['Pixels.tsv','NurseryFixed.jpg','PierFixed.jpg','West2Fixed.jpg','North1Fixed.jpg','South2Fixed.jpg']:
 copyfile(O/'BasinFurther'/key,e/('Further'+key))
copyfile(O/'BasinFurther.txt',e/'Further.txt')
def areas(file):
 with file.open() as f:return {r['View']:float(r['MeanMs']) for r in csv.DictReader(f,delimiter='\t')}
before=areas(e.parent/'Offing/OffingDAreas.tsv')
after=areas(e/'BasinDAreas.tsv')
assert len(before)==124 and before.keys()==after.keys()
rank=sorted(before,key=lambda k:after[k]-before[k],reverse=True)
(e/'Compare.tsv').write_text('location\tOffing\tBasin\tdelta_ms\n'+''.join(f'{k}\t{before[k]:.6f}\t{after[k]:.6f}\t{after[k]-before[k]:+.6f}\n' for k in rank))
print('Lost', [k for k in rank if before[k]<5<=after[k]], 'Gained', [k for k in rank if after[k]<5<=before[k]])

