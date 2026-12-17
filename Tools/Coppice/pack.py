from pathlib import Path
from collections import Counter
import json,zipfile,shutil
base=Path(__file__).resolve().parent
D=base/'Output'
dest=base.parents[1]/'Concepts/Keelhouse/Drowned forest'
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
   if m[2].startswith('Coppice - '):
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
assert old.keys()==new.keys() and len(new)==67
diff={}
report=['Camera\tRenderers\tBefore\tSaved\tSaved triangles\tSubstitutions']
for k,(counts,n,swaps)in new.items():
 assert old[k][0]==counts and len(set(swaps))==len(swaps),k
 delta=diff[k]=old[k][1]-n
 assert delta==sum(int(selected[i][3])-int(selected[i][4]) for i in swaps)
 report.append(f'{k}\t{sum(counts.values())}\t{old[k][1]}\t{n}\t{delta}\t{len(swaps)}')
print(len(diff),sum(x>0 for x in diff.values()),sum(diff.values()))
assert old['Harp'][1]==10969181 and diff['Offshore']==0
assert len(table('Shapes'))==len(selected)==48 and len(table('FinalEdges'))==96
assert sum(int(x.split(',')[4])for r in table('SavedSilhouettes') for x in r[1:])==6
assert len(table('Pixels'))==28 and all(int(r[1])<=79 for r in table('Pixels'))
print([l for l in report if l.startswith(('Harp','Lark','North','Intake','RootSpine','RootSpires'))])
rows=[]
files=[]
for key,title in [('Spires','White Forest from the water'),('Grove','Trunk arcade'),('Pool','Listening Pool'),('Nightglass','Between the hanging shells'),('Rim','The fluted legs'),('Fork','Beneath the fork'),('Bend','An arch below the tide'),('Cavern','The drowned coast'),('Spine','From the high crossing'),('WhiteLine','From the east'),('Watch','The return watch'),('Ferry','Salt Harp looking in')]:
 for batch,label in [('Near','Before'),('Far','After')]:
  f=dest/label/(key+'.jpg')
  f.parent.mkdir(exist_ok=True)
  shutil.copyfile(D/'Trial'/(batch+key+'.jpg'),f)
  files.append(f)
 n=len(new['Root'+key][2])
 note=f'{title} · '+(f'{n} of 48 distant replacements selected. {diff["Root"+key]:,} fewer triangles across the view.' if n else 'This view keeps the original meshes.')
 rows.append((key,title,note))
def save(name,s):
 f=dest/name
 f.write_text(s,encoding='utf-8')
 files.append(f)
save('Index.html',(base/'Index.html').read_text(encoding='utf-8').replace('@rows@',json.dumps(rows,ensure_ascii=False)))
save('Cameras.tsv','\n'.join(report)+'\n')
save('Pixels.tsv','View\tPixels over 12\tPixels over 48\tPeak channel difference\tMean maximum channel difference\n'+(D/'Pixels.tsv').read_text(encoding='utf-8-sig'))
save('Notes.txt',f"""KEELHOUSE   /   THE LIVING BANKS
Unity 2022.3.22f1   ·   16 December 2026

Open Index.html locally. Each pair shows the original scene and a temporary reconstruction of its detail groups in a single editor frame at 1280 × 720. The JPEGs are for visual inspection. Pixels.tsv compares uncompressed frames. Across 28 views at most 79 pixels changed by over 12 levels in any colour channel. Bright facets can shift in distant views. The difference is easiest to see from the high crossing.

The independent camera recorder counts selected mesh triangles in the saved scene with a detail bias of two. Counts improve in {sum(x>0 for x in diff.values())} of 67 views. The rest are unchanged. All selected renderers match the originals after accounting for the new distance versions. Facing into the Keelhouse from Salt Harp saves {diff['Harp']:,} triangles. Facing out to sea saves none. Each view includes all districts that Unity selects, even behind a wall or below the water.

The 48 distant meshes take 105,436 triangles together, compared with 245,794 for the previous farthest versions. Nearby meshes and collision surfaces are untouched. At the screen size used for the isolated profile test, 829 coverage pixels changed over 288 silhouettes. Six had no corresponding coverage within one pixel in the other mesh.

Headset comfort, frame time and the final upload size still need checking. No upload is part of this study.
""")
z=dest/'Drowned forest.zip'
with zipfile.ZipFile(z,'w',zipfile.ZIP_DEFLATED)as out:
 for f in files:out.write(f,f.relative_to(dest).as_posix())
with zipfile.ZipFile(z)as check:
 assert len(check.namelist())==28 and check.testzip()is None
print(z,z.stat().st_size)
