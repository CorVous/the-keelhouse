"""Set the stone core back inside the Long Splice jacket at both ferrules."""
import numpy as np,sys
from frame_mesh import scene,field,replace,Path
path=Path(scene[947242712]['asset'])
b=path.read_bytes()
v=np.frombuffer(bytes.fromhex(field(b,b'_typelessdata').decode()),'<f4').reshape(-1,7)
t=np.frombuffer(bytearray.fromhex(field(b,b'm_IndexBuffer').decode()),'<u2').reshape(-1,3)
assert len(v)==4207 and len(t)==2234
out=v.copy()
for sign in [-1,1]:
 for side in [-1,1]:
  a=np.array([530+sign*659,116,-2480+side*398])
  c=np.array([530+sign*420,512,-2480])
  axis=c-a
  f=axis/np.linalg.norm(axis)
  def cap(pt):
   m=(abs((v[:,:3]-pt)@f)<.001)&(np.linalg.norm(v[:,:3]-pt,axis=1)<52)
   ids=np.where(m[t.clip(max=len(v)-1)].all(1))[0]
   assert len(ids)==4
   return ids[0]
  j=cap(a)-8
  assert cap(c)==j+12
  group=t[j:j+16]
  ix,order=np.unique(group,return_inverse=True)
  q=v[ix].copy()
  dist=(q[:,:3]-a)@f
  assert np.all(np.minimum(abs(dist),abs(dist-np.linalg.norm(axis)))<.001)
  q[:,:3]+=np.where(dist[:,None]<1,.48,-.48)*f
  group[:]=len(out)+order.reshape(-1,3)
  out=np.vstack((out,q))
used,ix=np.unique(t,return_inverse=True)
out=out[used]
for k,n in [(b'm_VertexCount',len(out)),(b'vertexCount',len(out)),(b'm_DataSize',out.nbytes)]:
 b=replace(b,k,str(n).encode())
b=replace(b,b'_typelessdata',out.tobytes().hex().encode())
b=replace(b,b'm_IndexBuffer',ix.astype('<u2').tobytes().hex().encode())
print('paired gates',len(out),'vertices')
if '--apply' in sys.argv:path.write_bytes(b)
