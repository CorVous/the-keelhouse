from pathlib import Path
import csv,zipfile,json,shutil
here=Path(__file__).resolve().parent
dest=here.parents[1]/'Concepts/Keelhouse/Bath walks'
dest.mkdir(exist_ok=True)
for d in ['Before','After']:(dest/d).mkdir(exist_ok=True)
def read(src):
 return list(csv.reader(src.read_text(encoding='utf-8-sig').splitlines(),delimiter='\t'))
rows=[]
files=[]
def add(folder,left,right,key,label,caption):
 name=str(len(rows)+1).zfill(2)
 for main,sub in [('Before',left),('After',right)]:
  f=folder/'Output'/sub/(key+'.jpg')
  path=main+'/'+name+'.jpg'
  assert f.stat().st_size>5000
  shutil.copyfile(f,dest/path);files.append(path)
 rows.append((name,label,caption))
for key,title,note in [
 ('Fan','01   Follow the shell','The scallop marks a turn to the baths without putting a raised plate underfoot.'),
 ('Over','02   South boardwalk','The tapered board meets the sloping through lane along its full width.'),
 ('Basin','03   The bend','Rope follows the sweep of the boardwalk. Look at the inside of the bend.'),
 ('Porch','04   The bath','The end boards follow the rim of the round gallery.'),
 ('Cross','05   Paired scallops','Two angled approaches face each other across the through lane. Look at the clearance between posts.'),
 ('East','06   East arm','Both corners of the opening meet the slope of the boards beyond.'),
 ('North','07   Long way home','The longer path curves around to the linen house.'),
 ('Linen','08   The brass drain','A grated drain replaces the raised workshop threshold.'),
 ('Hoist','09   From above','Compare the line of the entrance against the curve of the walk.'),
 ('Return18','10   Out of the water','Flat turning space separates the through lane from the descent.'),
 ('Foot','11   Below water','The stripes follow the curve of the ramp.'),
 ('Sleeve','12   The water mark','Painted sleeves and tiny mussel colonies mark the lower end. Older supports in the distance still hang above the bed.')]:
 add(here,'Before','Saved',key,title,note)
from motion import runs,stats
before,after=[list(runs(k))for k in ['Before','Saved']]
assert len(before)==len(after)==264 and not any(s[-1] for s in after)
assert (here/'Output/Save.bin').read_bytes()==(here/'Output/Final.bin').read_bytes()
diff=0
lines=['Path\tHeight\tDirection\tOriginal completed\tSaved completed\tSamples\tPeak change in rise (mm)']
for a,b,c in zip(before,after,runs('Save'),strict=True):
 assert a[:3]==b[:3]==c[:3] and len(b[3])==len(c[3])
 assert all(x[:3]==y[:3]for x,y in zip(a[3],b[3]))
 diff=max(diff,max(abs(x-y)for p,q in zip(b[3],c[3])for x,y in zip(p,q)))
 peak=max(x for x,n in stats(b[3]))
 assert peak<6
 lines.append('\t'.join([*b[:3],str(not a[-1]),'True',str(len(b[3])),f'{peak:.4f}']))
assert diff<.002
print('Preview to saved maximum coordinate difference',round(1000*diff,3),'mm')
(dest/'Walks.tsv').write_text('\n'.join(lines)+'\n')
plot='<svg viewBox="0 0 900 180" width="100%" role="img" aria-label="Rise per sample along the south boardwalk">'
for i in range(-60,81,20):
 y=95-i
 plot+=f'<path d="M42 {y} H884" stroke="#426365"/><text x="6" y="{y+4}" fill="#b9d4d3">{i}</text>'
for col,data in [('#ffa352',before),('#68f0db',after)]:
 pts=next(r[3]for r in data if r[:3]==('AcrossSouth 0.91','1.85','1'))
 ps=' '.join(f'{42+i*840/(len(pts)-2):.2f},{95-1000*(q[4]-p[4]):.2f}'for i,(p,q)in enumerate(zip(pts,pts[1:])))
 plot+=f'<polyline fill="none" points="{ps}" stroke="{col}" stroke-width="2.5"/>'
(dest/'Index.html').write_text((here/'Guide.html').read_text(encoding='utf-8').replace('@rows@',json.dumps(rows)).replace('@plot@',plot+'</svg>'),encoding='utf-8')
(dest/'Notes.txt').write_text("""THE CONCH BATHS   /   WHITE BEDS

Extract the folder and open Index.html. Use the slider to compare
matched Unity views. The arrow keys move between camera positions.

Three paths meet the round bath. From the south walk take the long
curve past the linen house, cross the main deck at the scallop signs
and follow the short arm back. Try all three side ramps.

The 264 Unity controller walks cover 66 lines in both directions at
heights of 1.13 and 1.85 m. The controller has a 27 cm radius. Movement
is sampled roughly every 4 cm. Horizontal deviation over 32 cm or
vertical deviation over 25.5 cm ends the run. Some routes changed
position, especially in the water. Original completion counts include
those changes. Only compare motion where both walks finished.

The last column shows the largest change in rise between successive
samples. The plot shows signed vertical movement on the south deck.
The controller is 1.85 m tall and walks 91 cm off centre in this plot.
The underwater runs test solid ground contact. Headset comfort, actual
swimming and buoyancy still need in-client checks.

No VRChat build or upload was made.
""",encoding="utf-8")
files+=['Notes.txt','Walks.tsv','Index.html']
archive=dest/'Bath walks.zip'
with zipfile.ZipFile(archive,'w',zipfile.ZIP_DEFLATED)as z:
 for f in files:z.write(dest/f,f)
with zipfile.ZipFile(archive)as z:
 assert len(z.namelist())==27 and z.testzip()is None
print(len(rows),'pairs',archive.stat().st_size,'bytes')
