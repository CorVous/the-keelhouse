from sound import *
def audit(phase):
 c=[0,0];total=[0,0]
 for f in D.glob('bank*.dat'):
  rawdata=f.read_bytes()
  n,k=struct.unpack_from('<ii',rawdata)
  v=[V(*r[:3])for r in struct.iter_unpack('<3f4s',rawdata[8:8+n*16])]
  t=list(struct.iter_unpack('<iii',rawdata[8+n*16:]))
  assert len(t)*3==k
  for a,b,d in t:
   normal=(v[b]-v[a]).cross(v[d]-v[a])
   if normal.dot(normal)<1e-14:raise ValueError((f,a,b,d,v[a]))
  s=int(f.stem.endswith('C'))
  total[s]+=len(t)
  c[s]+=len(v)
 assert len(list(D.glob('bank*.dat')))==18
 print('Visual and distant vertices',c,'triangles',total)
 dep=table(phase+'Depth')
 routes=table(phase+'Lanes')
 links=table(phase+'Links')
 print('Feet',len(dep),'min depth',min(float(p[-1])for p in dep),'top joints',len(links),'routes',len(routes))
 assert len(dep)==757 and all(float(r[-1])>.35 for r in dep)
 assert len(routes)==29 and not any(r[-1]=='None'for r in routes)
 assert len(links)==990 and all(r[-1]=='ok'for r in links)
 walks=table(phase)
 assert len(walks)==264 and not any(r[6]for r in walks)
 assert (D/(phase+'.bin')).read_bytes()==Path('Tools/Spatway/Output/Saved.bin').read_bytes()
 dive=(D/(phase+'Dive.txt')).read_text(encoding='utf-8-sig').splitlines()
 print('Walks',len(walks),'Route to pearl',len(dive)-1,'m')
if __name__=='__main__':audit(sys.argv[1])
