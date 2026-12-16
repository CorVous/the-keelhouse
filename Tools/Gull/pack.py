"""Assemble only the paired inspection photos, caption file and offline guide."""
from pathlib import Path
from zipfile import ZipFile,ZIP_DEFLATED
import re
here=Path(__file__).resolve().parent
dest=here.parents[1]/'Concepts/Keelhouse/Gull'
index=here.joinpath('guide.html').read_text(encoding='utf8')
labels=re.findall(r"^\['(\w+)',",index,re.M)
assert len(labels)==len(set(labels))==20
assets=['Index.html','Notes.txt']
for name in labels:
    for phase in ['Before','Saved']:
        key=phase+'/'+name+'.jpg'
        assert (dest/key).read_bytes()[:2]==b'\xff\xd8'
        assets.append(key)
checks=(here/'Output/Circuit.txt').read_text(encoding='utf-8-sig')
assert '3664 probes, 0 issues' in checks and '2672 samples, 0 missed, 0 obstructions' in checks
(dest/'Index.html').write_text(index,encoding='utf8')
(dest/'Notes.txt').write_text("""Keelhouse · The archive of storms

Open Index.html locally. The before and after pictures use matched Unity cameras.
The sea walk end is near (1675.6, 68.5, -1946.5) on Gale between Reef and Draft.
The 35.35 m span takes about 18 seconds at 2 m/s. It rises 1.63 m above its ends.
The recorder and exhibit show a past storm. They are static models.
No extra textures, scripts or prompts. The bench is scenery.
The lettered gates show teku for archive and vaha for Gale.

Saved Unity checks
"""+checks+"""
The approach circuit uses a 70 cm wide, 2.4 m high capsule. It tests the deck
and space above it in both directions. It does not simulate VRChat locomotion.
Check the ramps, turning room and the metal edges in a headset.
""",encoding='utf8')
with ZipFile(dest/'Archive of storms.zip','w',ZIP_DEFLATED) as z:
    for f in assets:z.write(dest/f,f)
with ZipFile(dest/'Archive of storms.zip')as z:
    assert z.testzip() is None and len(z.namelist())==42
    print('Verified',len(assets),'files',z.fp.seek(0,2),'bytes')

