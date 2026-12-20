"""Compare controller reports, ray tests, and geometry. Run from the project root with numpy and Pillow."""
from pathlib import Path
import numpy as np
from PIL import Image
O=Path("Tools/ThirdVisit/Output")
def read(s):return (O/s/'Mesh.tsv').read_text(encoding='utf-8-sig').splitlines()
for s in ['BowFull','BowSaved','PliesWalk','BowFamily']:
 a=[r.split('\t') for r in read(s)]
 x=np.array([r[:11] for r in a],float)
 print(s,len(a),x[:,3:7].sum(0), (x[:,4:7].sum(1)==0).sum(),x[:,7:10].max(0),x[:,8].min())
 if s=="BowFamily":
  for r,t in zip(a,x):
   if t[4:7].sum():print(*r)
assert [r for r in read("PliesWalk") if not r.startswith("3\t")]==[r for r in read("BowFamily") if not r.startswith("3\t")]
assert read("BowSaved")==read("BowTrial")

for s in ['BowTrial','BowApply','BowSaved']:
 a=np.loadtxt(O/s/'Levels.tsv')
 assert a.shape==(6,7) and np.all(a[:,3]==0) and np.all(a[:,4]<.0002) and np.all(a[:,6]==9720)
 assert np.array_equal(a,np.loadtxt(O/'BowTrial/Levels.tsv'))
 print(s,'triangle counts',a[:,2].astype(int),'max error mm',1000*np.max(a[:,4]))
for p in (O/"BowSaved").glob("*.jpg"):
 diff=np.abs(np.array(Image.open(p),float)-np.asarray(Image.open(O/'BowTrial'/p.name)))
 print(p.name,(diff.max(2)>8).sum(),diff.mean())
r=np.array([l.split('\t')[:11] for l in read('BowWidth')],float)
print("width",r.shape,r[:,3:7].sum(0),np.unique(r[r[:,4:7].sum(1)>0,0],return_counts=True))
A,B=np.split(np.loadtxt(O/"BowData/3.tsv"),2)
for side in A,B:
 pitch=np.linalg.norm(np.diff(side[26:,2:5],axis=0),axis=1)/np.diff(side[26:,8])
 print('end section pitches',pitch)
 assert pitch.min()>.14 and pitch.max()<.41
 assert np.all(side[-1,3:5]==[165,-1457])
assert np.array_equal(A[:,8],B[:,8])
assert abs(A[-1,2]-B[-1,2]-3.94)<.0001

