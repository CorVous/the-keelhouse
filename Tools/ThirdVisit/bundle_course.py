"""Replay completed per-eye skyline decisions using the real controller anchors in our Windows package."""
from bundle_skyline import T,O,read,write
import base64,struct,re,sys,math
def centers(rev):
 p=(O/('Local'+rev)/'Profile.bin').read_bytes()
 m,=re.finditer(rb'[a-zA-Z0-9+/]{50000,}={0,2}',p)
 d=base64.b64decode(m.group(),validate=True)
 key='centers'.encode('utf-16-le')
 assert d.count(key)==1
 k=d.index(key)+len(key)
 assert 'UnityEngine.Vector3[]'.encode('utf-16-le') in d[k:k+160]
 i=d.index(b'\x06'+struct.pack('<Q',533),k,k+320)+9
 ty='UnityEngine.Vector3, UnityEngine.CoreModule'.encode('utf-16-le')
 j=d.index(ty,i,i+160)+len(ty)
 a=[]
 for n in range(533):
  v=d[j:j+22]
  assert v[:15:5]==b'   ' and v[15]==5 and (v[16:]==b'\x04\x30\x0c\0\0\0' if n<532 else v[16:19]==b'\x07\x05\x07')
  a.append(struct.unpack_from('<xfxfxf',v))
  j+=22
 assert len(set(a))>450 and all(math.isfinite(x) for v in a for x in v)
 return a
def route():
 tools=T.parent
 poses={'Right':(0,1.7,-5.65),'Pier':(0,1.7,-1.15)}
 for tag,src in (('','Traverse'),('Water_','Shore')):
  for line in (tools/f'Tenth/{src}.tsv').read_text(encoding='utf-8-sig').splitlines():
   a=line.split()
   if a:poses[tag+a[0]]=tuple(map(float,a[1:4]))
 assert len(poses)==124
 raw=read(tools/'Visit/Output/bench/Output/BendWalkD/SkylineViews.tsv')
 assert len(raw)==362
 path=[]
 for q in raw:
  name=q['view']
  while name not in poses and '_' in name:name=name.rsplit('_',1)[0]
  path.append((q,poses[name]))
 return path
def simulate(rows,anchors,path):
 state=[q.get('initial','full' if j<20 else 'reduced')=='reduced' for j,q in enumerate(rows)]
 last=None
 for rec,p in path:
  if last is None or math.dist(last,p)>=8:
   last=p
   for i,q in enumerate(rows):
    dist=math.dist(p,anchors[int(q['district'])])
    if dist<float(q['near']):state[i]=False
    if dist>float(q['far']):state[i]=True
  mask=sum(1<<j for j,low in enumerate(state) if low)
  diff=sum(int(q['full'])-int(q['reduced']) for q,low in zip(rows,state) if low)
  yield mask,diff
def compare(rev):
 folder=O/('Local'+rev)
 pack=read(folder/'Serialized.tsv')
 anchor=centers(rev)
 before=centers('c4e6611e')
 assert before==anchor
 preview=read(T/'Evidence/BendWalk/BendWalkDSkyline.tsv')
 cases=route()
 actual=list(simulate(preview,anchor,cases))
 for j,((q,p),(mask,delta)) in enumerate(zip(cases,actual)):
  assert (int(q['mask']),int(q['faces_removed']))==(mask,delta),(j,q,p,mask,delta)
 assert len(pack) in [34,35]
 out=[]
 for j,((q,p),(a,delta),(b,other)) in enumerate(zip(cases,simulate(preview[:len(pack)],anchor,cases),simulate(pack,anchor,cases))):
  out.append(dict(sequence=j,view=q['view'],exchange_m=round(math.dist(p,anchor[319]),4),previewMask=a,packageMask=b,changedMask=a^b,previewSaved=delta,packageSaved=other,deltaSaved=other-delta))
 write(folder/'Route.tsv',out)
 changes=[x['view'] for x in out if x['changedMask']]
 print('All',len(cases),'recorded masks and savings recovered. Comparing',len(pack),'slots. Different masks',len(changes),changes[:12])
 print('Savings change envelope',min(q['deltaSaved'] for q in out),max(q['deltaSaved'] for q in out))
if __name__=='__main__':
 if not __debug__:raise RuntimeError('Run with assertions')
 compare(sys.argv[1])
