"""Build a remote-view version of the three braided lines, keeping the original ends."""
from pathlib import Path
import struct
import math

out = Path('Tools/SaltReach/Output')
out.mkdir(exist_ok=True)
mesh = Path('Assets/Nightjar/Keelhouse/Outer Works/Splice The long splice.asset')
src = mesh.read_text()
verts = bytes.fromhex(src.split('_typelessdata: ')[1].splitlines()[0])
indices = bytes.fromhex(src.split('m_IndexBuffer: ')[1].splitlines()[0])
v = list(struct.iter_unpack('<6f4B', verts))
t = list(struct.iter_unpack('<III', indices))
assert len(v) == 134352 and len(t) == 66816
# Preserve the fittings, suspended lengths and capped bends byte for byte.
dst = bytearray(verts[:2160*28])
tris = list(t[:720])
assert max(max(face) for face in tris) < 2160
worst = 0
for strand in range(3):
    start = 2160 + strand*1836*24
    def ring(i, side):
        return start + 24*min(i,1835) + 4*side + (3 if i == 1836 else 0)
    # One complete turn every eight sections. Keep the actual final half turn.
    # Copy each side separately so the flats keep their own normals and dye.
    for i in range(1836):
        for side in range(6):
            j = ring(i, side)
            index = 720 + (strand*1836+i)*12 + 2*side
            assert t[index:index+2] == [(j,j+1,j+2),(j,j+2,j+3)]
            assert v[j][6:] == v[start][6:]
            assert v[j+3][:3] == v[ring(i+1,side)][:3]
            if i < 1832:
                worst = max(worst,math.dist(v[j][1:3], v[ring(0,side)][1:3]))
    for lo, hi in [(0,1832),(1832,1833),(1833,1834),(1834,1835),(1835,1836)]:
        for side in range(6):
            j = ring(lo,side)
            k = ring(hi-1,side)
            n = len(dst)//28
            for index in (j,j+1,k+2,k+3):
                dst.extend(verts[index*28:index*28+28])
            tris.extend([(n,n+1,n+2),(n,n+2,n+3)])
assert worst < .091
assert len(dst) == 2520*28 and len(tris) == 900
# Unity constructs the mesh and material links. No edits to the source.
with (out/'Strands.bin').open('wb') as f:
    f.write(dst)
    for face in tris:
        f.write(struct.pack('<III',*face))
print('Maximum transverse displacement in metres', round(worst,6))
print('Original',len(t),'distant',len(tris),'saved',len(t)-len(tris))
