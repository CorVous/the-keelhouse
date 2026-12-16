from pathlib import Path
import csv,zipfile,json,shutil
here=Path(__file__).resolve().parent
dest=here.parents[1]/'Concepts/Keelhouse/Luggage bridge'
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
 ('Luggage','01   The luggage ramp','The cross braces and overhead boards are gone from the climb to the courtyard.'),
 ('Drop','02   At the compass','Look down the length of the new span to the old station clocks.'),
 ('Gate','03   The west entrance','A pair of enamel posts frames the five metre opening in the rail.'),
 ('Arch','04   Between the piers','Three pairs of timber piles carry the crossing into the silt.'),
 ('Tag','05   Brass diamonds','The luggage tags pick up the diamonds from the platform guard.'),
 ('Return','06   The platform','The hall opens up ahead. Follow the gold edge of the old track or take the ramp to the courtyard.'),
 ('Crest','07   Back to the pier','At the crest, look for the compass in the boards.'),
 ('Wharf','08   Four ways across','The steel ramp used to descend across the way from the market. It now stops at the edge of the tiles.'),
 ('Low','09   The promenade','The full width of the market ramp now meets level ground.'),
 ('Road','10   From the high road','New handrails flank the shorter descent. Try turning right at the bottom.'),
 ('Seam','11   The first board','Compare the two corners where the White Beds planks meet the blue tiles.'),
 ('Beds','12   White Beds','The end boards are tapered across the width of the crossing.')]:
 add(here,'Before','Saved',key,title,note)
from analyze_motion import runs,stats
before,after=[list(runs(k))for k in ['Before','Saved']]
assert len(before)==len(after)==352 and not any(s[-1] for s in after)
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
plot='<svg viewBox="0 0 900 180" width="100%" role="img" aria-label="Vertical movement up the fly loft steps">'
for i in range(0,26,5):
 y=155-5*i
 plot+=f'<path d="M42 {y} H884" stroke="#426365"/><text x="6" y="{y+4}" fill="#b9d4d3">{i}</text>'
for col,data in [('#ffa352',before),('#68f0db',after)]:
 pts=next(r[3]for r in data if r[:3]==('Fly1 0','1.85','1'))
 ps=' '.join(f'{42+i*840/(len(pts)-2):.2f},{155-5000*(q[4]-p[4]):.2f}'for i,(p,q)in enumerate(zip(pts,pts[1:])))
 plot+=f'<polyline fill="none" points="{ps}" stroke="{col}" stroke-width="2.5"/>'
(dest/'Index.html').write_text((here/'Guide.html').read_text(encoding='utf-8').replace('@rows@',json.dumps(rows)).replace('@plot@',plot+'</svg>'),encoding='utf-8')
(dest/'Notes.txt').write_text("""THE LUGGAGE BRIDGE   /   LOCKWATER

Extract the folder and open Index.html. Move the slider between matched
Unity editor photographs. Use the arrows for the next or previous view.

The original railway bridge went through the luggage ramp. Its replacement
lands at platform level. The full route runs down the new bridge and up
past the luggage lockers. At the Orchard, the steeper steel link leaves
the full crossing available for through traffic. Test it both ways.

352 Unity controller walks include the five old promenades, eight fly loft
flights, the whole tower, the new bridge, all four wharf approaches and
two linked journeys. Width probes use five lines, two directions and
heights of 1.13 and 1.85 m. Runs use a radius of 0.27 m at approximately
4 cm horizontal intervals. A run ends on an error greater than 32 cm
horizontally or 25.5 cm vertically. The old layout could not complete
120 of these walks. Some routes follow the new alignments. This is a
count of test cases, not a count of distinct obstacles.

The motion column measures the largest absolute change in vertical
movement between successive samples. Small values mean steadier climbs
for these test conditions. The 6 mm project threshold is a diagnostic.
Test both speeds and the fit of feet on stair treads in a headset.
The new motion record does not measure VR comfort or network behaviour.

No VRChat build or upload was made.
""",encoding="utf-8")
files+=['Notes.txt','Walks.tsv','Index.html']
archive=dest/'Luggage bridge.zip'
with zipfile.ZipFile(archive,'w',zipfile.ZIP_DEFLATED)as z:
 for f in files:z.write(dest/f,f)
with zipfile.ZipFile(archive)as z:
 assert len(z.namelist())==27 and z.testzip()is None
print(len(rows),'pairs',archive.stat().st_size,'bytes')
