"""After heel.py, inset the gate runners, mast and boom from their steel jackets."""
from frame_mesh import scene,field,replace,Path,np
import sys
path=Path(scene[947242712]['asset'])
b=path.read_bytes()
v=np.frombuffer(bytearray.fromhex(field(b,b'_typelessdata').decode()),'<f4').reshape(-1,7)
x,y,z=v[:,:3].T
r=abs(x-530)
for off in range(419,544,31):
 m=(abs(abs(r-off)-4.5)<.001)&(abs(y-84)<=74.5)&(abs(z+3358)<=23)
 if not m.any():continue
 print(off,m.sum(),np.unique(y[m]),np.unique(z[m]))
 x[m]-=.21*np.sign(x[m]-530)*np.sign(r[m]-off)
m=(y==656)&(abs(r-420)<=24)&(abs(z+2480)<=21)
assert 8<=m.sum()<=64
y[m]-=.46
m=(abs(z+2480)==27.5)&(r>=174)&(r<=420)&(abs(y-545)==17.5)
assert 8<=m.sum()<=60
z[m]-=np.sign(z[m]+2480)*.24
b=replace(b,b'_typelessdata',v.tobytes().hex().encode())
if '--apply' in sys.argv:path.write_bytes(b)
print('fitted',path)
