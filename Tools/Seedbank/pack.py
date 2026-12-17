from pathlib import Path
from collections import Counter
import json,zipfile,shutil
base=Path(__file__).resolve().parent
D=base/'Output'
dest=base.parents[1]/'Concepts/Keelhouse/Western beds'
dest.mkdir(exist_ok=True)
def table(k):return [r.split('\t')for r in (D/(k+'.tsv')).read_text(encoding="utf-8-sig").splitlines()]
orig=table('Before/Stock')
selected={r[0]:r for r in table('SavedBuffers')}
def measure(phase):
 stock=table(phase+'/Stock')
 hits=dict(table(phase+'/Visible'))
 out={}
 for key,n,t in table(phase+'/Cost'):
  rings=Counter()
  total=0
  swaps=[]
  for i in map(int,hits[key].split(',')):
   m=stock[i]
   total+=int(m[4])
   if m[2].startswith('Seedbank - '):
    k=m[2].split(' - ')[1]
    swaps.append(k)
    a=orig[int(k)]
    assert m[1]==a[1] and m[8:]==a[8:] and m[4]==selected[k][4]
    m=a
   rings[tuple(m[1:7]+m[8:])]+=1
  assert sum(rings.values())==int(n) and total==int(t)
  out[key]=(rings,total,swaps)
 return out
old=measure('Before')
new=measure('After')
assert old.keys()==new.keys() and len(new)==39
diff={}
report=['Camera\tRenderers\tBefore\tSaved\tSaved triangles\tSubstitutions']
for k,(counts,n,swaps)in new.items():
 assert old[k][0]==counts and len(set(swaps))==len(swaps),k
 delta=diff[k]=old[k][1]-n
 assert delta==sum(int(selected[i][3])-int(selected[i][4]) for i in swaps)
 report.append(f'{k}\t{sum(counts.values())}\t{old[k][1]}\t{n}\t{delta}\t{len(swaps)}')
print(len(diff),sum(x>0 for x in diff.values()),sum(diff.values()))
assert diff['Harp']==77000 and new['Harp'][1]==10969181
assert len(table('Shapes'))==len(selected)==18 and len(table('FinalEdges'))==36
assert all(int(x.split(',')[4])==0 for r in table('SavedSilhouettes') for x in r[1:])
assert all(int(r[1])<=28 for r in table('Pixels'))
rows=[]
files=[]
for key,title in [('Slip','Across the slips'),('Crown','From the southern edge'),('Canopy','The western channels'),('Banks','The settling basins'),('Pier','Through the saplings'),('Mud','At the waterline'),('Wake','Among the roots'),('NorthSea','From the north'),('Cut','Under the high walk'),('Harp','Facing in from Salt Harp')]:
 for batch,label in [('Near','Before'),('Far','After')]:
  f=dest/label/(key+'.jpg')
  f.parent.mkdir(exist_ok=True)
  shutil.copyfile(D/'Trial'/(batch+key+'.jpg'),f)
  files.append(f)
 n=len(new[key][2])
 note=f'{title} · '+(f'{n} of 18 distant replacements selected. {diff[key]:,} fewer triangles across the view.' if n else 'This view keeps the original meshes.')
 rows.append((key,title,note))
def save(name,s):
 f=dest/name
 f.write_text(s,encoding='utf-8')
 files.append(f)
save('Index.html',(base/'Index.html').read_text(encoding='utf-8').replace('@rows@',json.dumps(rows,ensure_ascii=False)))
save('Cameras.tsv','\n'.join(report)+'\n')
save('Pixels.tsv','View\tPixels over 12\tPixels over 48\tPeak channel difference\tMean maximum channel difference\n'+(D/'Pixels.tsv').read_text(encoding='utf-8-sig'))
save('Notes.txt',"""KEELHOUSE   /   FIRST SOIL
Unity 2022.3.22f1   ·   16 December 2026

Open Index.html locally. Each pair uses an original and a temporary distance pair in the same editor frame at 1280 × 720. The JPEGs are for visual inspection. Pixels.tsv counts differences in the uncompressed 8-bit frames. Across 24 views, the largest change above 12 levels in any colour channel was 28 pixels in the north view. Most views are deliberately close matches.

The separate camera recorder counts selected mesh triangles in the original and saved scene, with a level of detail bias of two. All 39 views matched renderer for renderer after accounting for the 18 possible substitutions. Facing inward at Salt Harp the count falls from 11,046,181 to 10,969,181. The 77,000 saved there are about 0.7 percent of the entire view. Facing out to sea it stays at 270,553.

The numbers describe mesh selection. A hidden surface can still cost geometry. They do not measure fragment cost, FPS, stereo comfort, actual memory use or the final upload size. The bridges, trees, roots, rails and collision surfaces remain unchanged.
""")
z=dest/'Western beds.zip'
with zipfile.ZipFile(z,'w',zipfile.ZIP_DEFLATED)as out:
 for f in files:out.write(f,f.relative_to(dest).as_posix())
with zipfile.ZipFile(z)as check:
 assert len(check.namelist())==24 and check.testzip()is None
print(z,z.stat().st_size)
