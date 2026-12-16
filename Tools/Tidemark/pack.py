from pathlib import Path
import csv,zipfile,json,shutil
here=Path(__file__).resolve().parent
dest=here.parents[1]/'Concepts/Keelhouse/Striped returns'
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
for n in [16,12,13,10,14,1,2,3,4,5,6,7,8,9,11,15,20]:
 for key,label in [('Sky','Plan'),('Top','Approach'),('Land','From the water'),('Below','Underwater')]:
  t='The flared sides give the diagonal turn extra room.' if n in (3,4,6,12) else 'The gold kerb ends on either side of the opening.' if n>=13 else 'The first board follows the angle at the pier.'
  note={'Sky':t,'Top':'The wave plate sits on a level landing ahead of the slope.','Land':'The ramp ends at the through walk. Compare the clearance and sightline across the threshold.','Below':'Follow the painted edges up from the toe of the ramp. The cross strips stay clear of the walking surface.'}[key]
  add(here,'Before','Saved',key+str(215+3*(n-1)),f'{n:02}   {label}',note)
from motion import runs,stats
before,after=[list(runs(k))for k in ['Before','Saved']]
assert len(before)==len(after)==680 and not any(s[-1] for s in after)
diff=0
lines=['Path\tHeight\tDirection\tOriginal completed\tSaved completed\tSamples\tPeak change in rise (mm)']
for phase in ['Final','Save','Saved']:
 assert (here/'Output'/(phase+'Bath.bin')).read_bytes()==(here.parent/'Spatway/Output/Saved.bin').read_bytes()
for a,b,c,d in zip(before,after,runs('Save'),runs('Final'),strict=True):
 assert d[:3]==b[:3] and len(d[3])==len(b[3])
 for row in (b,c,d):
  assert not row[4] and max(x for x,n in stats(row[3]))<6
  assert all(x[:3]==y[:3]for x,y in zip(d[3],row[3]))
  diff=max(diff,max(abs(x-y)for p,q in zip(d[3],row[3])for x,y in zip(p,q)))
 assert a[:3]==b[:3]==c[:3] and len(b[3])==len(c[3])
 assert all(x[:3]==y[:3]for x,y in zip(a[3],b[3]))
 diff=max(diff,max(abs(x-y)for p,q in zip(b[3],c[3])for x,y in zip(p,q)))
 peak=max(x for x,n in stats(b[3]))
 assert peak<6
 lines.append('\t'.join([*b[:3],str(not a[-1]),'True',str(len(b[3])),f'{peak:.4f}']))
assert diff<.002
print('Preview to saved maximum coordinate difference',round(1000*diff,3),'mm')
(dest/'Walks.tsv').write_text('\n'.join(lines)+'\n')
plot='<svg viewBox="0 0 900 180" width="100%" role="img" aria-label="Rise per sample along the boardwalk at return 16">'
for i in range(-60,81,20):
 y=95-i
 plot+=f'<path d="M42 {y} H884" stroke="#426365"/><text x="6" y="{y+4}" fill="#b9d4d3">{i}</text>'
for col,data in [('#ffa352',before),('#68f0db',after)]:
 pts=next(r[3]for r in data if r[:3]==('Deck16 0','1.85','1'))
 ps=' '.join(f'{42+i*840/(len(pts)-2):.2f},{95-1000*(q[4]-p[4]):.2f}'for i,(p,q)in enumerate(zip(pts,pts[1:])))
 plot+=f'<polyline fill="none" points="{ps}" stroke="{col}" stroke-width="2.5"/>'
(dest/'Index.html').write_text((here/'Guide.html').read_text(encoding='utf-8').replace('@rows@',json.dumps(rows)).replace('@plot@',plot+'</svg>'),encoding='utf-8')
(dest/'Notes.txt').write_text("""THE STRIPED RETURNS   /   WHITE BEDS

Extract the folder and open Index.html. Use the slider to compare
matched Unity views. The arrow keys change the camera. There are four
views of each exit. The three Conch Baths exits, 17 to 19, were
fitted earlier. They have their own comparison in Bath walks.

The saved landing tests cover 170 lines in both directions at heights
of 1.13 and 1.85 m. Each exit has five descending lines, three lines
across the dry lane and two turning paths. A Unity CharacterController
with a 27 cm radius samples the surface roughly every 4 cm. The graph
shows signed rise at each sample for the 1.85 m controller passing 16.

Walks.tsv includes the maximum change in rise between two successive
samples. The local regression limit is 6 mm. Verification allows less
than 2 mm between controller coordinates on repeated editor runs,
using identical target points. A walk stops for horizontal deviation
over 32 cm or vertical deviation over 25.5 cm. New slope profiles
change the reference height, so an incomplete original run alone does
not establish that a player would have been blocked.

264 existing Conch Baths controller walks also matched their saved
trajectories. The underwater runs test contact with solid geometry.
Buoyancy, swimming transitions and comfort require a headset test.

No VRChat build or upload was made.
""",encoding="utf-8")
files+=['Notes.txt','Walks.tsv','Index.html']
archive=dest/'Striped returns.zip'
with zipfile.ZipFile(archive,'w',zipfile.ZIP_DEFLATED)as z:
 for f in files:z.write(dest/f,f)
with zipfile.ZipFile(archive)as z:
 assert len(z.namelist())==139 and z.testzip()is None
print(len(rows),'pairs',archive.stat().st_size,'bytes')
