"""Assemble only the paired inspection photos, caption file and offline guide."""
from pathlib import Path
from zipfile import ZipFile,ZIP_DEFLATED
import re
here=Path(__file__).resolve().parent
dest=here.parents[1]/'Concepts/Keelhouse/Verge'
index=here.joinpath('guide.html').read_text(encoding='utf8')
labels=re.findall(r'^\["([A-Za-z0-9 ]+)",',index,re.M)
assert len(labels)==len(set(labels))==42
assets=['Index.html','Notes.txt']
for name in labels:
    for phase in ['Before','Saved']:
        key=phase+'/'+name+'.jpg'
        assert (dest/key).read_bytes()[:2]==b'\xff\xd8'
        assets.append(key)
checks=(here/'Output/Verified.txt').read_text(encoding='utf-8-sig')
assert 'All 58 meshes' in checks and '0 through route flags and 0 Lantern connection flags' in checks
point=(here/'Output/Point/Verified.txt').read_text(encoding='utf-8-sig')
assert 'Both meshes' in point and '4082 positions, 0 missed, 0 steps' in point
(dest/'Index.html').write_text(index,encoding='utf8')
(dest/'Notes.txt').write_text("""Keelhouse · Walking Salt

Unzip the folder and open Index.html. The first six views compare the end of the
road before and after adding the lookout. The remaining 36 start with the
original road before both changes. Select a camera and drag across the image.
The lookout starts at X 466, Y 707, Z 2960 on the far side of Ridge.

Unity checks for the high road
"""+checks+"""
The two continuous paths sampled 69,548 positions. The path from Lantern
station to the lower fish entrance sampled another 2,206. Both sets passed.
The larger survey intentionally crosses stairways and supports. At Ridge
14 rays first hit bracing. Other straight lines hit stairs or uprights.
Separate checks found deck at all 31,608 joint positions. The gate probes
test clearance against the new railing at each of 21 openings.

The Last Sounding
"""+point.splitlines()[0]+"\n"+point.splitlines()[2]+"""
The sighting rings are fixed. Walk around each base and try the two approaches
from the ramp with a friend. Check the transition from concrete to the rose.
The editor checks leave headset comfort and client locomotion to be tested.
This ZIP contains only a comparison guide.
""",encoding='utf8')
with ZipFile(dest/'Walking Salt.zip','w',ZIP_DEFLATED) as z:
    for f in assets:z.write(dest/f,f)
with ZipFile(dest/'Walking Salt.zip')as z:
    assert z.testzip() is None and len(z.namelist())==86
    print('Verified',len(assets),'files',z.fp.seek(0,2),'bytes')
