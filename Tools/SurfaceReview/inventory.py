"""Read-only index of explicit scene renderers for an offline geometry survey.
This only sees serialized state. Reconcile prefab, runtime and build-only renderers in Unity.
Run in Nightjar. The snapshot is deliberately outside Assets.
"""
from pathlib import Path
import re, csv, struct, sys, collections, json, functools
from itertools import groupby
scene=Path("Assets/Scenes/Keelhouse.unity")
out=Path("Tools/SurfaceReview/Output")
out.mkdir(exist_ok=True)
objects={}; transforms={}; parents={}; meshes={}; renderers={}; lods={}; slots={}
def fid(s,key):
    return int(re.search(key+r': \{fileID: (-?\d+)',s)[1])
def vector(s,key):
    return [float(n) for n in re.findall(r'[xyzw]: ([-0-9.eE+]+)',re.search(key+r': (.*)',s)[1])]
def matrix(s):
    x,y,z,w=vector(s,'m_LocalRotation')
    sx,sy,sz=vector(s,'m_LocalScale')
    a,b,c=vector(s,'m_LocalPosition')
    return [(1-2*(y*y+z*z))*sx,2*(x*y-w*z)*sy,2*(x*z+w*y)*sz,a,
            2*(x*y+w*z)*sx,(1-2*(x*x+z*z))*sy,2*(y*z-w*x)*sz,b,
            2*(x*z-w*y)*sx,2*(y*z+w*x)*sy,(1-2*(x*x+y*y))*sz,c]
def mul(a,b):
    return [sum(a[4*i+k]*b[4*k+j] for k in range(3))+(a[4*i+3] if j==3 else 0) for i in range(3) for j in range(4)]
def parse(header,s):
    if 'stripped' in header:return
    kind,i=map(int,re.match(r'^--- !u!(\d+) &(-?\d+)',header).groups())
    if kind==1:
        objects[i]=(re.search(r'\n  m_Name: (.*)',s)[1],'\n  m_IsActive: 1' in s)
    elif kind==4:
        go=fid(s,'m_GameObject')
        transforms[go]=i
        parents[i]=(go,fid(s,'m_Father'),matrix(s))
    elif kind==33:
        match=re.search(r'm_Mesh: \{fileID: (-?\d+), guid: (\w+)',s)
        if match:meshes[fid(s,'m_GameObject')]=match.groups()
    elif kind==23:
        renderers[i]=(fid(s,'m_GameObject'),'\n  m_Enabled: 1' in s)
    elif kind==205 and '\n  m_Enabled: 1' in s:
        for level,part in enumerate(s.split('- screenRelativeHeight:')[1:]):
            for r in re.findall(r'renderer: \{fileID: (-?\d+)',part):
                if int(r):lods.setdefault(int(r),[]).append([i,level])
    elif kind==114 and '\n  details:\n' in s and '\n  distant:\n' in s and '\n  starts: ' in s:
        def members(k):
            section=re.search(r'\n  '+k+r':\n((?:  - \{fileID: -?\d+\}\n)+)',s)[1]
            return [int(n) for n in re.findall(r'fileID: (-?\d+)',section)]
        near,far=members('details'),members('distant')
        starts=[v[0] for v in struct.iter_unpack('<i',bytes.fromhex(re.search(r'\n  starts: (\w+)',s)[1]))]
        assert len(starts)==len(far)+1 and starts[-1]==len(near)
        for j,r in enumerate(far):
            slots[r]=-(j+1)
            for t in near[starts[j]:starts[j+1]]:slots[t]=j+1
with scene.open(encoding='utf-8-sig') as f:
    header=None;lines=[]
    for line in f:
        if line.startswith('--- !u!'):
            if header:parse(header,''.join(lines))
            header=line;lines=[]
        else:lines.append(line)
    if header:parse(header,''.join(lines))
@functools.lru_cache(None)
def world(i):
    go,parent,local=parents[i]
    name,active=objects[go]
    if not parent:return name,active,local
    prefix,enabled,mat=world(parent)
    return prefix+'/'+name,active and enabled,mul(mat,local)
print('explicit scene renderers, native LOD members, distance members:',len(renderers),len(lods),len(slots),flush=True)
assert slots and lods
paths={}
cache=out/'assets.json'
if cache.exists() and '--refresh' not in sys.argv:paths=json.loads(cache.read_text(encoding='utf8'))
else:
    for file in Path('Assets/Nightjar').rglob('*.asset.meta'):
        with file.open('rb') as f: match=re.search(rb'\bguid: (\w+)',f.read(256))
        if match:paths[match[1].decode()]=file.with_suffix('').as_posix()
    cache.write_text(json.dumps(paths),encoding='utf8')
counts=collections.Counter()
with (out/'renderers.jsonl').open('w',encoding='utf8') as target:
    for rid,(go,enabled) in renderers.items():
        if go not in meshes or go not in transforms:counts['no explicit mesh or transform']+=1;continue
        try:path,active,mat=world(transforms[go])
        except KeyError:counts['missing hierarchy']+=1;continue
        if not active or not(enabled or rid in slots):counts['disabled']+=1;continue
        fileid,guid=meshes[go]
        file=paths.get(guid,'')
        counts['resolved' if file else 'external or builtin']+=1
        target.write(json.dumps(dict(id=rid,path=path,asset=file,local=int(fileid),guid=guid,matrix=mat,zone=slots.get(rid,0),lod=lods.get(rid,[])))+'\n')
print(counts)

