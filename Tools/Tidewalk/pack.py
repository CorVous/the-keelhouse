"""Pack a standalone guide with true distances and a schematic for easier selection."""
from channel import *
import zipfile,shutil,json
from inlay import marks,slips
target=src/'Tidewalk'
target.mkdir(exist_ok=True,parents=True)
coords={'Sound':[64,247],'Nest':[93,351],'Coils':[219,414],'Flume':[227,245],'Plume':[253,121],'Rookery':[378,60],'Quiet':[380,189],'Spore':[443,318],'Corks':[516,65],'Winnowing':[620,142],'Sorting':[567,425],'Inlet':[355,503],'Punt':[684,366],'Strand':[682,503],'Bird':[735,161],'Heron':[843,159],'Crab':[773,407],'Fiddler':[877,412],'Gate':[963,321],'Basket':[958,212],'Mud':[735,276],'Wood':[1062,321]}
trips={};links=[]
for n in graph:
 for k,v in graph[n].items():
  if k>n:links.append([n,k,round(distance(v),1)])
 for k in graph:
  length,names=solve(n,k)
  assert abs(length-distance(course(names)))<1e-4
  trips[n+'-'+k]=[round(length,1),names]
data=[coords,links,trips,marks,directions,list(slips)]
assert set(coords)==set(graph) and len(links)==28
files=['Index.html']
def copy(phase,tag):
 name=phase+'/'+tag+'.jpg'
 (target/phase).mkdir(exist_ok=True)
 assert (out/name).stat().st_size>5000
 shutil.copyfile(out/name,target/name)
 files.append(name)
for n in coords:
 if n in markers:
  for state in ['Base','Saved']:copy(state,'Dial'+n)
  copy('Saved','Read'+n)
 for k in graph[n]:copy('Leaving',n+'-'+k)
html=(here/'guide.html').read_text(encoding='utf-8').replace('/*ROUTES*/',json.dumps(data,ensure_ascii=False,separators=(',',':')))
(target/'Index.html').write_text(html,encoding='utf-8')
with zipfile.ZipFile(target/'Tidewalk.zip','w',zipfile.ZIP_DEFLATED)as z:
 for name in files:z.write(target/name,name)
with zipfile.ZipFile(target/'Tidewalk.zip')as z:
 assert z.testzip()==None and len(z.namelist())==len(set(files))
print(len(trips)-len(coords),'journeys',len(files),'files',round((target/'Tidewalk.zip').stat().st_size/1e6,1),'MB')

