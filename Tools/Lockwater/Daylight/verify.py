"""Compare the installed Unity UVs, geometry and light bindings with the bake inputs."""
from pathlib import Path
import re, struct, csv, hashlib
here = Path(__file__).resolve().parent
project = here.parents[2]
folder = project / 'Assets/Nightjar/Keelhouse/Lockwater'
scene = (project / 'Assets/Scenes/Keelhouse.unity').read_bytes()
def guid(path):
    return re.search(rb'guid: (\w+)',Path(str(path)+'.meta').read_bytes())[1]
material = folder/'Lockwater daylight.mat'
atlas = folder/'Lockwater daylight.asset'
assert guid(atlas) in material.read_bytes() and b'_QUAY_LIGHT' in material.read_bytes()
assert scene.count(guid(material)) == 85
meshes = vertices = triangles = 0
for kit in (here.parent, here.parent/'Lower'):
    for row in csv.reader((kit/'Specs.tsv').read_text().splitlines(), delimiter='\t'):
        n,m = map(int,row[5:7])
        mesh = folder/(row[0]+'.asset')
        assert scene.count(guid(mesh)) == 1, row[0]
        data = mesh.read_bytes()
        indices = bytes.fromhex(re.search(rb'm_IndexBuffer: ([0-9a-f]+)',data)[1].decode())
        raw = bytes.fromhex(re.search(rb'_typelessdata: ([0-9a-f]+)',data)[1].decode())
        assert len(indices)==m*6 and len(raw)==n*36, row[0]
        src,coords = bytearray(),bytearray()
        for vertex,uv in struct.iter_unpack('<28s8s',raw):
            src.extend(vertex)
            coords.extend(uv)
        assert hashlib.sha256(src+indices).hexdigest()==row[7], row[0]
        assert coords==(here/'Output'/(row[0]+'.bin')).read_bytes(), row[0]
        meshes+=1
        vertices+=n
        triangles+=m
print(f'{meshes} saved meshes, {vertices:,} vertices, {triangles:,} triangles with verified light coordinates and unchanged geometry')
