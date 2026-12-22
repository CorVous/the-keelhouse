"""Screen Quarters with the four-float board layout for opposed horizontal quads. Run at project root."""
from pathlib import Path
import numpy as np
p=Path('Assets/Nightjar/Keelhouse/Quarters/Range 01.asset')
def decode(s):
 def field(q):return s.split(q+': ',1)[1].split('\n')[0]
 n=int(field('m_VertexCount'))
 i=np.frombuffer(bytes.fromhex(field('m_IndexBuffer')),dtype='<u2' if field('m_IndexFormat')=='0' else '<u4').reshape(-1,3)
 v=np.frombuffer(bytes.fromhex(field('_typelessdata')),dtype='<f4').reshape(n,-1)
 return i,v
def pairs(i,v):
 if not len(i):return []
 pos=v[:,:3]
 # Consecutive rectangular pairs in authored order, reversing winding.
 a=i[:-1];b=i[1:]
 ok=(a[:,0]==b[:,0])&(a[:,2]==b[:,1])
 idx=np.flatnonzero(ok)
 four=np.column_stack((a[idx],b[idx,2]))
 loc=pos[four]
 # restrict to true horizontal planes, independent of triangle diagonal
 subset=(np.ptp(loc[:,:,1],axis=1)==0)&(np.ptp(loc[:,:,0],axis=1)>.01)&(np.ptp(loc[:,:,2],axis=1)>.01)
 hit={}
 out=[]
 for k in np.flatnonzero(subset):
  x=tuple(sorted(map(tuple,loc[k])))
  if x in hit:
   j=hit[x]
   if float(v[four[k,0],4]*v[four[j,0],4])<-.98:
    out.append((idx[j],idx[k],v[four[j,0],10],v[four[k,0],10],float(np.linalg.norm(np.cross(loc[k,1]-loc[k,0],loc[k,2]-loc[k,0])))))
  else:hit[x]=k
 return out
T=Path(__file__).resolve().parent
E=T/'Evidence'/'PlankSides'
E.mkdir(parents=True,exist_ok=True)
output=['Asset\tMesh\tTriA\tTriB\tCodeA\tCodeB\tSpanX\tSpanZ\tLocalY\tClass']
survey=['Asset\tScanned\tOtherLayout\tMatches']
for q in sorted(p.parent.glob('Range *.asset')):
 n=other=total=0
 for s in q.read_text().split('--- !u!43')[1:]:
  i,v=decode(s)
  if v.shape[1]!=11:
   other+=1;continue
  n+=1
  for a,b,x,y,area in pairs(i,v):
   name=s.split('m_Name: ')[1].splitlines()[0]
   pts=v[i[a:a+2].ravel(),:3]
   span=np.ptp(pts,axis=0)
   label='strip' if x==0 and y==42 and b==a+2 and v[i[a,0],4]<0 else 'other'
   output.append('\t'.join(map(str,[q.name,name,a,b,x,y,span[0],span[2],pts[0,1],label])))
   total+=1
 survey.append(f'{q.name}\t{n}\t{other}\t{total}')
(E/'Opposed.tsv').write_text('\n'.join(output)+'\n')
(E/'Survey.tsv').write_text('\n'.join(survey)+'\n')
print('pairs',len(output)-1,'plank strips',sum(x.endswith('strip') for x in output))

