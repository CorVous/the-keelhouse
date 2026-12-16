from pathlib import Path
import csv,zipfile,json,shutil
here=Path(__file__).resolve().parent
dest=here.parents[1]/'Concepts/Keelhouse/Rain seat'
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
 ('Inward','01   Walk toward the arch','The rain walk begins at the edge of the through route. Follow the light planks straight ahead.'),
 ('Outward','02   Coming back','Compare the old step with the fitted first board between the two brass caps.'),
 ('Join','03   The joint','From overhead, the twenty dark boards follow the bend and leave the full width of the listening walk free.'),
 ('Profile','04   At ankle level','The old cut ends of the handrail and kickboard came out with the high ramp.'),
 ('Rain','05   The rain seat','The raindrops in the rails echo the bowls on the stage.'),
 ('Seat','06   Down the ramp','Look for the straight seam where the dark platform meets the first transverse plank.'),
 ('Cross','07   A place to linger','The platform floor is clear between the seat and the two banks of bowls.'),
 ('Side','08   In profile','The grade eases at each end. The planks and their pins are separate from the surface you walk on.'),
 ('Beneath','09   Forks','Twelve supports feed into a pair of piers. The more distant rows beyond this junction still need their own supports.'),
 ('Deep','10   Below the crossing','The two shafts extend to the silt shelf. This camera is underwater.'),
 ('Approach','11   The root walk','Three changes in pitch on this approach have a gentler curve in the collision mesh. The timber finish stays put.'),
 ('Bend','12   The listening path','Look up the slope from the first bend. The walking surface rounds three of its sharpest changes in grade.')]:
 add(here,'Before','Saved',key,title,note)
from trace_walks import runs,stats
before,after=[list(runs(k))for k in ['Before','Saved']]
assert len(before)==len(after)==120 and not any(s[-1] for s in after)

diff=0
lines=['Path\tHeight\tDirection\tOriginal completed\tSaved completed\tSamples\tOriginal peak change in rise (mm)\tSaved peak change in rise (mm)']
for a,b,c in zip(before,after,runs('Save'),strict=True):
 assert a[:3]==b[:3]==c[:3] and len(b[3])==len(c[3])
 assert all(x[:3]==y[:3]for x,y in zip(a[3],b[3]))
 diff=max(diff,max(abs(x-y)for p,q in zip(b[3],c[3])for x,y in zip(p,q)))
 peak=max(x for x,n in stats(b[3]))
 assert peak<6
 lines.append('\t'.join([*b[:3],str(not a[-1]),'True',str(len(b[3])),f'{max(x for x,n in stats(a[3])):.4f}',f'{peak:.4f}']))
assert diff<.002
print('Preview to saved maximum coordinate difference',round(1000*diff,3),'mm')
(dest/'Walks.tsv').write_text('\n'.join(lines)+'\n')
plot='<svg viewBox="0 0 900 180" width="100%" role="img" aria-label="Rise per sample past the rain seat">'
for i in range(-60,81,20):
 y=95-i
 plot+=f'<path d="M42 {y} H884" stroke="#426365"/><text x="6" y="{y+4}" fill="#b9d4d3">{i}</text>'
for col,data in [('#ffa352',before),('#68f0db',after)]:
 pts=next(r[3]for r in data if r[:3]==('Listening -0.9','1.85','1'))
 center=min(range(len(pts)),key=lambda n:abs(pts[n][0]+160.2))
 pts=pts[center-125:center+126]
 ps=' '.join(f'{42+i*840/(len(pts)-2):.2f},{95-1000*(q[4]-p[4]):.2f}'for i,(p,q)in enumerate(zip(pts,pts[1:])))
 plot+=f'<polyline fill="none" points="{ps}" stroke="{col}" stroke-width="2.5"/>'
(dest/'Index.html').write_text((here/'Guide.html').read_text(encoding='utf-8').replace('@rows@',json.dumps(rows)).replace('@plot@',plot+'</svg>'),encoding='utf-8')
(dest/'Notes.txt').write_text("""THE RAIN SEAT   /   WHITE FOREST

Extract the folder, open Index.html and drag the slider to compare.
The arrow keys cycle through matched Unity editor views.

Take the listening path from the compass toward the hanging shells.
Look for the teardrop rails among the trees. Try the turn on both sides,
continue to the bowls, and walk down toward the opposite railing.

The 120 Unity controller walks cover 30 lines in both directions at
heights of 1.13 and 1.85 m. The controller radius is 27 cm. The probes
sample at roughly 4 cm intervals. The reference trajectory uses the new
grade, so the old ramp has 45 cm of vertical tracking tolerance during
measurement. The saved surface has 25.5 cm. Both use 32 cm laterally.

The graph shows signed vertical movement along a ten metre section,
1.85 m tall and 90 cm toward the rain seat from centre. The last two
columns of Walks.tsv show the largest change between consecutive rises
over each entire walk. A walking test is an approximation. Check the
actual comfort in VR. Older submerged supports farther afield remain.

No VRChat build or upload was made.
""",encoding="utf-8")
files+=['Notes.txt','Walks.tsv','Index.html']
archive=dest/'Rain seat.zip'
with zipfile.ZipFile(archive,'w',zipfile.ZIP_DEFLATED)as z:
 for f in files:z.write(dest/f,f)
with zipfile.ZipFile(archive)as z:
 assert len(z.namelist())==27 and z.testzip()is None
print(len(rows),'pairs',archive.stat().st_size,'bytes')
