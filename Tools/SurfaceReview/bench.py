"""Trim the trailing end of both bench and desk at the upper boarding point."""
from frame_mesh import scene,field,replace,Path,np
import sys
edits={}
for i,n in [(1146806077,208),(1995875457,144),(852586977,32),(1060501654,2),(233038163,2)]:
 o=scene[i];path=Path(o['asset']);b=path.read_bytes()
 header=('--- !u!43 &'+str(o['local'])+'\n').encode()
 assert b.count(header)==1
 src=b.split(header)[1].split(b'--- !u!')[0]
 v=np.frombuffer(bytearray.fromhex(field(src,b'_typelessdata').decode()),'<f4').reshape(int(field(src,b"m_VertexCount")),-1)
 p=v[:,:3]+np.array(o['matrix']).reshape(3,4)[:,3]
 sel=(abs(p[:,0]-430.4)<.2)&(abs(p[:,1]-165.46)<.55)&(abs(p[:,2]+1445.34)<1.2)
 print(path,sel.sum())
 assert sel.sum()==n
 v[sel,0]-=1.16
 dst=replace(src,b'_typelessdata',v.tobytes().hex().encode())
 edits[path]=b.replace(header+src,header+dst)
if '--apply' in sys.argv:
 for path,data in edits.items():path.write_bytes(data)
