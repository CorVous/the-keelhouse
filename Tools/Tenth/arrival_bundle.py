"""Check the distance controller inside the unpacked 304b7f0d Windows world.

Run from the Unity project root after WebExtract and binary2text. This is a
regression check for this export, not a general Unity or Odin deserializer.
"""
import base64
import hashlib
from pathlib import Path
import re
import struct
import sys

sys.path.insert(0, "Tools")
from Range.verify import split

root = Path("Tools/Tenth/Output")
snapshot = (root / "Finial/Arrival.unity").read_bytes()
assert hashlib.sha256(snapshot).hexdigest() == "dacb6d6bd98013a6993be0fa3ff136bb7c1c94edd5072bafee613d0ce9958abd"
scene = split(snapshot)
proxy = scene[114, 1164375804]
program = scene[114, 1164375803]
preset = (root / "ArrivalPreset.txt").read_text().strip()
assert len(preset) == 533 and set(preset) == set("01")
bundle = Path("Library/NightjarReview/Keelhouse-304b7f0d.vrcw")
with bundle.open("rb") as stream:
    assert hashlib.file_digest(stream, "sha256").hexdigest() == "b03f8ab0c152bfd6df3312dc74159c05391ff02cf737de433549c3d55b10ac89"
dump = Path(str(bundle) + "_data/ArrivalDump.txt").read_bytes().replace(b"\r\n", b"\n")
parts = re.split(rb"(?m)^ID: (\d+) \(ClassID: (\d+)\) ", dump)
objects = {(int(cls), int(key)): obj for key, cls, obj in zip(parts[1::3], parts[2::3], parts[3::3])}
[controller] = [obj for (cls, _), obj in objects.items() if cls == 114 and b"size 14184 (int)" in obj]
assert b"m_Enabled 1 (UInt8)" in controller
details = re.findall(rb"  - {fileID: (\d+)}", proxy.split(b"  details:")[1].split(b"  distant:")[0])
distant = re.findall(rb"  - {fileID: (\d+)}", proxy.split(b"  distant:")[1].split(b"  starts:")[0])
starts = bytes.fromhex(re.search(rb"  starts: ([a-f0-9]+)", proxy)[1].decode())
offsets = struct.unpack("<534i", starts)
assert offsets[0] == 0 and offsets[-1] == len(details) == 13651 and len(distant) == len(preset)
assert all(a < b for a, b in zip(offsets, offsets[1:]))
assert len(set(details + distant)) == 14184

# Udon rewrites the public variable table at export. Match each array by
# symbol, size and its complete run of external reference indices.
data = base64.b64decode(re.search(rb'serializedPublicVariablesBytesString "([^"]+)"', controller)[1])
source = base64.b64decode(re.search(rb"  serializedPublicVariablesBytesString: (\S+)", program)[1])
packed = re.findall(rb"m_PathID (\d+)", controller.split(b"publicVariablesUnityEngineObjects")[1])
assert len(packed) == len(set(packed)) == 14184
for stream in (data, source):
    assert stream.count(starts) == 1
for symbol in ("enterSquared", "leaveSquared"):
    def values(stream):
        offset = stream.index(struct.pack("<Bii", 8, len(preset), 4), stream.index(symbol.encode("utf-16le"))) + 9
        return stream[offset:offset + len(preset) * 4]
    assert values(data) == values(source)
refs = {}
for key, ids, first in (("distant", distant, 0), ("details", details, len(distant))):
    sequence = struct.pack("<Bq", 6, len(ids)) + b"".join(struct.pack("<Bi", 12, j) for j in range(first, first + len(ids)))
    assert 0 < data.index(sequence) - data.index(key.encode("utf-16le")) < 300
    refs.update(zip(ids, packed[first:first + len(ids)]))


def verify(key, expected):
    renderer = objects[23, int(refs[key])]
    assert int(re.search(rb"m_Enabled ([01]) ", renderer)[1]) == expected, key
    obj = objects[1, int(re.search(rb"m_PathID (\d+)", renderer)[1])]
    assert b"m_IsActive 1 (bool)" in obj
    original = scene[23, int(key)]
    if b" stripped\n" in original[:65]:
        return 0  # Prefab link, no inline GameObject name in the snapshot.
    go = scene[1, int(re.search(rb"m_GameObject: {fileID: (\d+)", original)[1])]
    assert re.search(rb"m_Name: (.*)", go)[1] == re.search(rb'm_Name "(.*)" \(string\)', obj)[1]
    return 1


named = disabled = 0
for i, bit in enumerate(preset):
    far = int(bit)
    named += verify(distant[i], far)
    group = details[offsets[i]:offsets[i + 1]]
    for key in group:
        named += verify(key, 1 - far)
    disabled += len(group) * far
assert (preset.count("1"), disabled, named) == (362, 9408, 14133)
print(f"{len(refs)} flags matched, {named} inline names checked")
print(f"{preset.count('1')} distant meshes and {len(details) - disabled} detailed renderers enabled")
