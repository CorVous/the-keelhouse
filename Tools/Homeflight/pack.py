"""Assemble only the paired inspection photos, caption file and offline guide."""
from pathlib import Path
from zipfile import ZipFile,ZIP_DEFLATED
import re
here=Path(__file__).resolve().parent
dest=here.parents[1]/'Concepts/Keelhouse/Incline'
index=here.joinpath('guide.html').read_text(encoding='utf8')
labels=re.findall(r"^\['([A-Za-z ]+)',",index,re.M)
assert len(labels)==len(set(labels))==26
assets=['Index.html','Notes.txt']
for name in labels:
    for phase in ['Before','Saved']:
        key=phase+'/'+name+'.jpg'
        assert (dest/key).read_bytes()[:2]==b'\xff\xd8'
        assets.append(key)
checks=(here/'Output/Verified.txt').read_text(encoding='utf-8-sig')
assert 'All ten meshes' in checks and '10360 samples, 0 missed, 0 obstructions' in checks
(dest/'Index.html').write_text(index,encoding='utf8')
(dest/'Notes.txt').write_text("""Keelhouse · The Returning Fish

Open Index.html locally and select any of the 26 matching editor views.
The entrances are on the Salt incline at (324, 692, 310) and (333, 716, 382).
Rota means return and nu means fish. Follow the two enamel seals.
The cloth is tensioned by hoops and the craft table is scenery.
The 180 m detour climbs 23.6 m. A few cameras are outside the walk to show the structure.
The original road stays open.

Saved Unity checks
"""+checks+"""
The floor and obstruction checks cover five lines along the crossing
and eight extra lines on the work floor. A second editor test temporarily
used the detailed visual meshes for contact and found no intrusions.
Check railing transitions, distant detail changes and comfort in VRChat.
This archive contains the guide only.
""",encoding='utf8')
with ZipFile(dest/'The Returning Fish.zip','w',ZIP_DEFLATED) as z:
    for f in assets:z.write(dest/f,f)
with ZipFile(dest/'The Returning Fish.zip')as z:
    assert z.testzip() is None and len(z.namelist())==54
    print('Verified',len(assets),'files',z.fp.seek(0,2),'bytes')
