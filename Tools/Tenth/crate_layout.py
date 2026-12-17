"""Check vertex channel layouts against the last extracted Windows bundle.
The search accepts matching Unity 2022.3 vertex count, attribute count,
position format, channel offsets, vertex stride and total buffer length.
It does not reconstruct the asset or estimate headset times.
"""
from pathlib import Path
from collections import Counter
import mmap
import struct

root = Path("Library/NightjarReview/Keelhouse-304b7f0d.vrcw_data")
def buffers(f):
    signature = bytes.fromhex("0e000000 00000003 000c")
    with f.open("rb") as handle, mmap.mmap(handle.fileno(), 0, access=mmap.ACCESS_READ) as file:
        i = 0
        while True:
            start = file.find(signature, i)
            if start == -1:
                return
            i = start+1
            n, = struct.unpack_from("<I",file,start-4)
            if not 3 <= n < 10000000:
                continue
            size, = struct.unpack_from("<I",file,start+60)
            stride,rem = divmod(size,n)
            if rem or stride<16 or stride>256 or stride%4:
                continue
            attr=list(struct.iter_unpack("4B",file[start+4:start+60]))
            yield n, stride, attr[1][2:], attr[3][1:], attr[4][1:],attr[7][1:]

for f in sorted(root.glob("BuildPlayer-Keelhouse*")):
    if f.suffix not in ("",".sharedAssets") or not f.stat().st_size:
        continue
    stats = Counter()
    count = Counter()
    for n, stride, normal, color, uv, deck in buffers(f):
        key=(stride,normal,color,uv,deck)
        stats[key]+=n
        count[key]+=1
    print(f.name,sum(count.values()),sum(stats.values()))
    for key, n in stats.most_common(14):
        print(n,count[key],*key)
