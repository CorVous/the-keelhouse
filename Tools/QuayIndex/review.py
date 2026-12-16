"""Assemble a portable viewer with clickable marks projected from the two physical maps."""
from pathlib import Path
import math, json, zipfile, shutil
from build import here,out,sites,board,tile_location,trades
base=here.parents[1]/'Concepts/Keelhouse/Runners'
base.mkdir(exist_ok=True,parents=True)
cameras={}
for line in (here/'Views.tsv').read_text().splitlines():
    key,*vals=line.split('\t')
    cameras[key]=list(map(float,vals))

def project(key,i):
    ox,oz,f,_=sites[int(key.startswith('North'))]
    u,y,z=board(*tile_location(i,f),.026)
    x0,y0,z0,x1,y1,z1,fov=cameras[key]
    assert z0==z1==oz
    depth=(ox-x0)*f+z
    height=2+y-y0
    pitch=math.atan2(y1-y0,abs(x1-x0))
    s,c=math.sin(pitch),math.cos(pitch)
    k=360/math.tan(math.radians(fov/2))/(depth*c+height*s)
    px,py=576+u*k,360-(height*c-depth*s)*k
    assert 0<px<1152 and 0<py<720
    return [round(px/11.52,3),round(py/7.2,3)]

charts=['SouthBoard','SouthLow','NorthBoard','NorthLow']
marks={key:[project(key,i) for i in range(32)] for key in charts}
for points in marks.values():
    for j,(x,y) in enumerate(points):
        for a,b in points[:j]:assert abs(x-a)>5.7 or abs(y-b)>7.1
items=[[t[0],t[1]] for t in trades]
assert len(items)==32
gallery=['Approach','Cart','Spools','Rack','Crockery','SouthClose','SouthRear','NorthClose','NorthSide','Pair','Return','Porter','Arch','Far']
gallery+= [k for k in cameras if k not in charts+gallery]
names=['South bridge','Thread barrow','Spools','Glaze rack','Parcel seals','South detail','Letter slots','North detail','North bridge','Arrival','Heading back','Porter’s route','Across the channel','Distant view']
labels=dict(zip(gallery,names))
data=json.dumps([items,marks,charts,gallery,labels],ensure_ascii=False)
html=(here/'review.html').read_text(encoding='utf-8').replace('/*DATA*/',data)
(base/'Index.html').write_text(html,encoding='utf-8')
files=['Index.html']
def copy(src,dst):
    (base/dst).parent.mkdir(exist_ok=True,parents=True)
    shutil.copyfile(src,base/dst)
    files.append(dst)
for phase in ['Before','Saved']:
    for key in cameras:copy(out/phase/(key+'.jpg'),phase+'/'+key+'.jpg')
for i in range(32):
    copy(here.parent/'Emblems/Output/Faces'/('%02dN.jpg'%i),'Signs/%d.jpg'%i)
with zipfile.ZipFile(base/'Runners.zip','w',zipfile.ZIP_DEFLATED) as z:
    for name in files:z.write(base/name,name)
with zipfile.ZipFile(base/'Runners.zip') as z:
    assert z.testzip() is None and len(set(z.namelist()))==len(files)==99
print(len(files),'files',round((base/'Runners.zip').stat().st_size/1e6,2),'MB',marks['SouthBoard'][0])
