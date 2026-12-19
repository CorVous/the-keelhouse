from pathlib import Path
import numpy as np, collections
O=Path('Tools/ThirdVisit/Output')
data=np.fromfile(O/'coast.bin',dtype=[('pt','<f4',3),('col','u1',4)]).reshape(-1,3)
meshes={}
offset=0
for row in (O/'CoastGeo.tsv').read_text().splitlines():
 name,m,n,*_=row.split('\t'); n=int(n)
 meshes[name]=data[offset:offset+n]; offset+=n
assert offset==len(data)
def colors(mesh):return [bytes(x[:3]).hex() for x in mesh['col'][:,0]]
loc=np.loadtxt(O/'CoastStations.tsv')

# Read the enamel rings directly from the mesh export, without the tooling's angle/height file.
tables=['Chartmakers','Long gauge','Tea in the lee','The retired casts']
charts=['Ochre spit','Herring','Narrows','The bird tide']
meta={}
for row in Path('Concepts/Keelhouse/Soundings/Coasts.tsv').read_text().splitlines()[1:]:
 name,pt,w,h,ang,*_=row.split('\t')
 meta[name]=np.fromstring(pt.strip('()'),sep=','),float(w)/2,float(h)/2,np.deg2rad(float(ang))
for row in (O/'CoastViews.tsv').read_text().splitlines():
 name,*flds=row.split('\t')
 if name.startswith('Study') and name[-1].isdigit() and not 'Other' in name:
    meta[tables[int(name[-1])]]=np.array(flds[3:6],float),1.254,.68,-np.pi/2
res=['mesh\tkey_deg\tivory_deg\tadded_triangles']
base=np.fromfile(O/'BeforeSockets.bin',dtype=data.dtype).reshape(-1,3)
offset=0; signatures={}; unchanged=0; extra=0
for row in (O/'BeforeSockets.tsv').read_text().splitlines():
 name,m,n,*_=row.split('\t'); n=int(n)
 a=meshes[name]
 assert np.array_equal(base[offset:offset+n],a[:n]),name
 offset+=n
 if len(a)==n:
    unchanged+=1
    continue
 assert name.startswith('near ') and name[5:] in tables+charts
 c,w,h,angle=meta[name[5:]]
 p=a[n:]['pt'].astype(float)
 extra+=len(p)
 assert np.linalg.norm(np.cross(p[:,1]-p[:,0],p[:,2]-p[:,0]),axis=1).min()>1e-8
 code=np.array(colors(a[n:]))
 result=[]
 for col,faces in [('f44e20',24),('f9e7b1',16)]:
    t=p[code==col].reshape(-1,faces*3,3).mean(1)-c
    radial=t@np.array([np.sin(angle),np.cos(angle),0])/h
    x=t[:,2]/w
    bearing=np.degrees(np.arctan2(radial,x))%360
    assert abs(bearing-np.rint(bearing)).max()<.05
    assert np.all((np.hypot(x,radial)>.95)&(np.hypot(x,radial)<1.11))
    vals=sorted(np.rint(bearing).astype(int).tolist())
    left=[v for v in vals if v<180]
    assert left and vals==left+[v+180 for v in left]
    result.append(','.join(map(str,vals)))
 signatures[name[5:]]=tuple(result)
 res.append('\t'.join([name,*result,str(len(p))]))
assert offset==len(base) and unchanged==49 and extra==6288
assert len(set(signatures.values()))==4
for i,(small,large) in enumerate(zip(tables,charts),1):
 assert signatures[small]==signatures[large]
 assert len(signatures[small][1].split(','))==2*i
print('Unchanged geometry groups',unchanged,'additional triangles',extra)
print('\n'.join(res))
(O/'PlateRings.tsv').write_text('\n'.join(res)+'\n')

