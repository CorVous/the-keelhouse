from pathlib import Path
import re,gzip
def guid(path):
 return re.search(r'^guid: ([a-f0-9]+)',Path(str(path)+'.meta').read_text(),re.M)[1]
source=Path('Assets/Nightjar/Keelhouse/Tide/KeelTide.cs')
asset=source.with_suffix('.asset')
program=Path('Assets/SerializedUdonPrograms')/(guid(asset)+'.asset')
for title in ('Keelhouse','Keelhouse Trials'):
 raw=Path('Assets/Scenes',title+'.unity').read_bytes()
 counts=[raw.count(guid(p).encode())for p in (source,asset,program)]
 print(title,counts)
 assert counts==[1,1,1]
compressed=re.search(r'serializedProgramCompressedBytes: ([a-f0-9]+)',program.read_text())[1]
binary=gzip.decompress(bytes.fromhex(compressed)).replace(b'\0',b'')
for method in (b'heldDepth',b'surfacing',b'submerged',b'SetVelocity',b'GetTrackingData'):
 assert method in binary,method
assert b'SetGravityStrength'not in binary
print('Both scenes reference the same saved dive program.',len(binary))
