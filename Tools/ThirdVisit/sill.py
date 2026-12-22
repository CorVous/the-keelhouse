"""Check the two galley surfaces against the ring independently of Unity physics."""
from pathlib import Path
import sys,numpy as np
root=Path(__file__).parent/'Output'
def read(tag,i):
 return np.fromfile(root/tag/('Floor%d.bin'%i),'<f4').reshape(-1,3,3).astype(float)
def loc(a):
 return (a-[125.,25.,-3250.])@np.array([[-.5,0,-np.sqrt(.75)],[0,1,0],[np.sqrt(.75),0,-.5]])+[0,0,36.53]
def seam(x,edge):
 return np.interp(x,edge[:,0],edge[:,2])
tag=sys.argv[1]
data=['tier\told_faces\tnew_faces\tremoved_m2\tmax_deviation_mm\texact_interior_joints\tidentical_to_trial']
for i in range(2):
 b=read('SillBefore',i)
 a=read(tag,i)
 assert np.array_equal(a[:4],b[:4]) and np.array_equal(a[4:-12],b[6:])
 t=loc(a[-12:])
 assert abs(t[:,:,1]).max()==0
 area=np.cross(t[:,1]-t[:,0],t[:,2]-t[:,0])[:,1]/2
 assert area.min()>5
 edge=np.vstack((t[::2,1],t[-2,2]))
 raw=np.fromfile(root/tag/'Deck.bin','<f4').reshape(7,3).astype(float)
 ring=loc(raw)
 assert np.array_equal(a[-12::2,1][1:],raw[1:-1])
 delta=abs(edge[:,2]-seam(edge[:,0],ring))
 # The two trimmed outer ends interpolate between existing deck vertices.
 assert delta.max()<.00035,delta
 assert np.all(t[:-2:2,2]==t[2::2,1])
 assert np.allclose(edge[1:-1,:][:,[0,2]],ring[1:-1,:][:,[0,2]],atol=.0003)
 diff=abs(np.cross(b[4:6,1]-b[4:6,0],b[4:6,2]-b[4:6,0])[:,1]).sum()/2-area.sum()
 assert 21<diff<31,diff
 assert np.array_equal(a,read('SillTrial',i))
 data.append(f'{i}\t{len(b)}\t{len(a)}\t{diff:.5f}\t{delta.max()*1000:.5f}\t5\tyes')
assert np.array_equal(read(tag,0)[-12:],read(tag,1)[-12:])
print(*data,sep='\n')
(root/tag/'Geometry.tsv').write_text('\n'.join(data)+'\n')

